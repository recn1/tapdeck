using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace TapDeck;

public sealed class SystemMetrics
{
    public double CpuPercent { get; set; }
    public double RamPercent { get; set; }
    public double RamUsedGb { get; set; }
    public double RamTotalGb { get; set; }
    public double DiskPercent { get; set; }
    public double DiskFreeGb { get; set; }
    public double NetDownMbps { get; set; }
    public double NetUpMbps { get; set; }
    public string Gpu { get; set; } = "";
    public double? GpuPercent { get; set; }
    public string Uptime { get; set; } = "";
}

public static class Metrics
{
    private static long _lastIdle, _lastTotal;
    private static long _lastRx, _lastTx;
    private static DateTime _lastSample = DateTime.MinValue;
    private static SystemMetrics _cached = new();
    private static readonly object Lock = new();

    public static SystemMetrics Get()
    {
        lock (Lock)
        {
            if ((DateTime.Now - _lastSample).TotalSeconds < 1.5) return _cached;
            var now = DateTime.Now;
            var elapsed = _lastSample == DateTime.MinValue ? 1 : (now - _lastSample).TotalSeconds;
            _lastSample = now;

            var m = new SystemMetrics
            {
                CpuPercent = Math.Round(Cpu(), 0),
                Uptime = FormatUptime(),
            };
            (m.RamPercent, m.RamUsedGb, m.RamTotalGb) = Ram();
            (m.DiskPercent, m.DiskFreeGb) = Disk();
            (m.NetDownMbps, m.NetUpMbps) = Network(elapsed);
            (m.Gpu, m.GpuPercent) = Gpu();
            _cached = m;
            return m;
        }
    }

    private static string FormatUptime()
    {
        var up = TimeSpan.FromMilliseconds(Environment.TickCount64);
        return up.Days > 0
            ? $"{up.Days} nap {up.Hours} óra"
            : $"{up.Hours} óra {up.Minutes} perc";
    }

    private static double Cpu()
    {
        long idle = 0, total = 0;
        if (OperatingSystem.IsWindows())
        {
            if (GetSystemTimes(out var idleTime, out var kernelTime, out var userTime))
            {
                idle = idleTime.ToLong();
                total = kernelTime.ToLong() + userTime.ToLong();
            }
        }
        else if (File.Exists("/proc/stat"))
        {
            var parts = File.ReadLines("/proc/stat").First()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1)
                .Select(long.Parse).ToArray();
            idle = parts[3] + parts[4];
            total = parts.Sum();
        }
        if (total == 0) return 0;
        var idleDelta = idle - _lastIdle;
        var totalDelta = total - _lastTotal;
        _lastIdle = idle; _lastTotal = total;
        if (totalDelta <= 0) return _cached.CpuPercent;
        return Math.Clamp(100.0 * (1 - (double)idleDelta / totalDelta), 0, 100);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileTime
    {
        public uint Low, High;
        public long ToLong() => ((long)High << 32) | Low;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatus
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExtendedVirtual;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatus buffer);

    private static (double, double, double) Ram()
    {
        if (OperatingSystem.IsWindows())
        {
            var status = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
            if (GlobalMemoryStatusEx(ref status))
            {
                var totalGb = status.TotalPhys / 1073741824.0;
                var usedGb = (status.TotalPhys - status.AvailPhys) / 1073741824.0;
                return (status.MemoryLoad, Math.Round(usedGb, 1), Math.Round(totalGb, 1));
            }
        }
        if (File.Exists("/proc/meminfo"))
        {
            long totalKb = 0, availKb = 0;
            foreach (var line in File.ReadLines("/proc/meminfo"))
            {
                if (line.StartsWith("MemTotal:")) totalKb = long.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
                if (line.StartsWith("MemAvailable:")) availKb = long.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
            }
            if (totalKb > 0)
            {
                var usedGb = (totalKb - availKb) / 1048576.0;
                var totalGb = totalKb / 1048576.0;
                return (Math.Round(100.0 * (totalKb - availKb) / totalKb, 0),
                    Math.Round(usedGb, 1), Math.Round(totalGb, 1));
            }
        }
        return (0, 0, 0);
    }

    private static (double, double) Disk()
    {
        try
        {
            var root = Path.GetPathRoot(Environment.SystemDirectory) ?? "/";
            var drive = new DriveInfo(root);
            var used = drive.TotalSize - drive.AvailableFreeSpace;
            return (Math.Round(100.0 * used / drive.TotalSize, 0),
                Math.Round(drive.AvailableFreeSpace / 1073741824.0, 0));
        }
        catch { return (0, 0); }
    }

    private static (double, double) Network(double elapsedSeconds)
    {
        long rx = 0, tx = 0;
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus != OperationalStatus.Up) continue;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            var stats = ni.GetIPStatistics();
            rx += stats.BytesReceived;
            tx += stats.BytesSent;
        }
        var down = _lastRx == 0 ? 0 : Math.Max(0, (rx - _lastRx) * 8 / 1_000_000.0 / elapsedSeconds);
        var up = _lastTx == 0 ? 0 : Math.Max(0, (tx - _lastTx) * 8 / 1_000_000.0 / elapsedSeconds);
        _lastRx = rx; _lastTx = tx;
        return (Math.Round(down, 1), Math.Round(up, 1));
    }

    private static (string, double?) Gpu()
    {
        try
        {
            var psi = new ProcessStartInfo("nvidia-smi",
                "--query-gpu=name,utilization.gpu --format=csv,noheader,nounits")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var proc = Process.Start(psi);
            if (proc == null) return ("", null);
            var output = proc.StandardOutput.ReadToEnd();
            if (!proc.WaitForExit(1500)) { try { proc.Kill(); } catch { } return ("", null); }
            var parts = output.Trim().Split(',');
            if (parts.Length >= 2 && double.TryParse(parts[1].Trim(), out var pct))
                return (parts[0].Trim(), pct);
        }
        catch { }
        return ("", null);
    }
}

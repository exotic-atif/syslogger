using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using Microsoft.Win32;

class Program
{
    static string OutputPath = "device_profile.txt";

    static void Main()
    {
        if (File.Exists(OutputPath))
            File.Delete(OutputPath);

        WriteDeviceOverview();
        WriteUsers();
        WriteSystemDetails();
        WriteGpuInfo();
        WriteStorageInfo();
        WriteWindowsVersion();
        WriteNetworkInfo();
        WriteBatteryInfo();
        WriteBiosInfo();

        Console.WriteLine("\n🎉 Process complete.");
        Console.WriteLine($"📁 {OutputPath} generated successfully.");
        Console.ReadLine();
    }

    // ================= DEVICE OVERVIEW =================
    static void WriteDeviceOverview()
    {
        string content = "==== Device Overview ====\n";
        content += $"Device Name: {Environment.MachineName}\n";
        content += $"Logged-in User: {Environment.UserName}\n";
        content += $"Report Generated: {DateTime.Now}\n";
        content += "--------------------------------\n";

        File.AppendAllText(OutputPath, content);
    }

    // ================= USERS =================
    static void WriteUsers()
    {
        string content = "\n---- Users ----\n";
        content += $"Total Users: 1\n";
        content += $"Usernames: {Environment.UserName}\n";

        File.AppendAllText(OutputPath, content);
    }

    // ================= SYSTEM =================
    static void WriteSystemDetails()
    {
        string content = "\n----- System Details -----\n";
        content += $"Date: {DateTime.Now}\n";
        content += GetRamDetails() + "\n";
        content += GetCpuDetails() + "\n";

        File.AppendAllText(OutputPath, content);
    }

    static string GetRamDetails()
    {
        try
        {
            double totalRam = 0;
            string manufacturer = "Unknown";

            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory");
            foreach (ManagementObject obj in searcher.Get())
            {
                totalRam += Convert.ToDouble(obj["Capacity"]) / 1073741824.0;
                manufacturer = obj["Manufacturer"]?.ToString() ?? "Unknown";
            }

            return $"RAM Name: {manufacturer}\nTotal RAM: {totalRam:F2} GB\nAvailable RAM: {GetAvailableRam()} GB";
        }
        catch
        {
            return "RAM details unavailable.";
        }
    }

    static string GetAvailableRam()
    {
        try
        {
            using var pc = new PerformanceCounter("Memory", "Available MBytes");
            return (pc.NextValue() / 1024f).ToString("F2");
        }
        catch
        {
            return "N/A";
        }
    }

    static string GetCpuDetails()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
            foreach (ManagementObject obj in searcher.Get())
            {
                return $"CPU Name: {obj["Name"]}\n" +
                       $"Cores: {obj["NumberOfCores"]}\n" +
                       $"Threads: {obj["ThreadCount"]}\n" +
                       $"Base Speed: {Convert.ToDouble(obj["MaxClockSpeed"]) / 1000.0:F2} GHz\n";
            }
        }
        catch { }

        return "Unknown CPU\n";
    }

    // ================= GPU =================
    static void WriteGpuInfo()
    {
        string content = "\n---- GPU Info ----\n";

        try
        {
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Video");
            if (key != null)
            {
                foreach (string sub in key.GetSubKeyNames())
                {
                    using RegistryKey? subKey = key.OpenSubKey(sub + "\\0000");
                    if (subKey == null) continue;

                    string name = subKey.GetValue("DriverDesc")?.ToString() ?? "Unknown";
                    string mem = subKey.GetValue("HardwareInformation.qwMemorySize")?.ToString() ?? "0";
                    string driver = subKey.GetValue("DriverVersion")?.ToString() ?? "Unknown";

                    if (name != "Unknown")
                    {
                        content += $"GPU Name: {name}\n";
                        content += $"GPU Memory: {Convert.ToInt64(mem) / 1048576} MB\n";
                        content += $"Driver Version: {driver}\n";
                        content += "----------------------\n";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            content += "Error retrieving GPU info: " + ex.Message + "\n";
        }

        File.AppendAllText(OutputPath, content);
    }

    // ================= STORAGE =================
    static void WriteStorageInfo()
    {
        string content = "\n---- Storage Devices ----\n";

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady) continue;

            long total = drive.TotalSize / 1073741824;
            long free = drive.AvailableFreeSpace / 1073741824;
            long used = total - free;

            content += $"Drive: {drive.Name}\n";
            content += $"Type: {drive.DriveType}\n";
            content += $"File System: {drive.DriveFormat}\n";
            content += $"Total Space: {total} GB\n";
            content += $"Used Space: {used} GB\n";
            content += $"Free Space: {free} GB\n";
            content += "----------------------\n";
        }

        File.AppendAllText(OutputPath, content);
    }

    // ================= WINDOWS VERSION =================
    static void WriteWindowsVersion()
    {
        string content = "\n---- Windows Version ----\n";

        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
            foreach (ManagementObject obj in searcher.Get())
            {
                content += $"OS Name: {obj["Caption"]}\n";
                content += $"Version: {obj["Version"]}\n";
                content += $"Build Number: {obj["BuildNumber"]}\n";
                content += $"Architecture: {obj["OSArchitecture"]}\n";
                content += "----------------------\n";
            }
        }
        catch (Exception ex)
        {
            content += "Error retrieving Windows info: " + ex.Message + "\n";
        }

        File.AppendAllText(OutputPath, content);
    }

    // ================= NETWORK =================
    static void WriteNetworkInfo()
    {
        string content = "\n---- Network Info ----\n";

        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus != OperationalStatus.Up) continue;

            content += $"Adapter: {ni.Name}\n";
            content += $"Type: {ni.NetworkInterfaceType}\n";
            content += $"MAC Address: {ni.GetPhysicalAddress()}\n";

            foreach (var ip in ni.GetIPProperties().UnicastAddresses)
                content += $"IP Address: {ip.Address}\n";

            content += "----------------------\n";
        }

        File.AppendAllText(OutputPath, content);
    }

    // ================= BATTERY =================
    static void WriteBatteryInfo()
    {
        string content = "\n---- Battery Info ----\n";

        try
        {
            PowerStatus ps = SystemInformation.PowerStatus;

            if ((int)ps.BatteryChargeStatus == 128)
            {
                content += "This is a desktop computer (No battery detected).\n";
            }
            else
            {
                int percent = (int)(ps.BatteryLifePercent * 100);
                string source = ps.PowerLineStatus == PowerLineStatus.Online ? "Plugged in" : "On battery";

                content += $"Battery Percentage: {percent}%\n";
                content += $"Power Source: {source}\n";
            }
        }
        catch (Exception ex)
        {
            content += "Error retrieving battery info: " + ex.Message + "\n";
        }

        File.AppendAllText(OutputPath, content);
    }

    // ================= BIOS =================
    static void WriteBiosInfo()
    {
        string content = "\n---- BIOS Info ----\n";

        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
            foreach (ManagementObject obj in searcher.Get())
            {
                content += $"BIOS Vendor: {obj["Manufacturer"]}\n";
                content += $"BIOS Version: {obj["SMBIOSBIOSVersion"]}\n";
                content += $"BIOS Release Date: {obj["ReleaseDate"]}\n";
                content += $"BIOS Serial Number: {obj["SerialNumber"]}\n";
                content += "----------------------\n";
            }
        }
        catch (Exception ex)
        {
            content += "Error retrieving BIOS info: " + ex.Message + "\n";
        }

        File.AppendAllText(OutputPath, content);
    }
}
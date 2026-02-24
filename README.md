# 🖥️ Syslogger

> A lightweight Windows system profiling tool built with .NET 8.

Syslogger is a portable diagnostic utility that collects essential
hardware and system information and generates a structured report file
for troubleshooting and support purposes.

------------------------------------------------------------------------

## 🚀 Features

-   ✅ Device Overview (Machine Name, Logged-in User, Timestamp)
-   ✅ CPU Information
-   ✅ RAM Details
-   ✅ GPU Information
-   ✅ Storage Devices
-   ✅ Windows Version
-   ✅ Network Adapters
-   ✅ Battery Status
-   ✅ BIOS Information

The tool generates a structured report file:

    device_profile.txt

------------------------------------------------------------------------

## 📦 Use Cases

Syslogger is intended for:

-   🔧 Helping friends troubleshoot performance issues
-   🎮 Checking if a PC can run certain software or games
-   🛠 Quick hardware inspection before upgrades
-   📊 Basic diagnostic reporting
-   🧪 Educational purposes (learning system profiling)

------------------------------------------------------------------------

## ⚠️ Important Privacy & Security Notice

Syslogger collects **hardware-level identifiers**, including:

-   BIOS Serial Number
-   MAC Address
-   Device Name

These identifiers can uniquely identify a machine.

### ❗ Risks

-   BIOS Serial Number may be used in enterprise asset tracking.
-   MAC Address can uniquely identify a network interface.
-   Combined identifiers can theoretically be used for device
    fingerprinting.

### 🔒 Intended Usage

This tool is:

-   ✅ Designed for **local diagnostic use only**
-   ❌ NOT intended for remote monitoring
-   ❌ NOT intended for tracking users
-   ❌ NOT intended for data collection or surveillance

Do NOT publicly share generated reports unless sensitive fields are
removed.

------------------------------------------------------------------------

## 🛡️ Security Notes

-   The tool does **not** transmit data over the internet.
-   It does **not** modify system settings.
-   It performs **read-only queries** using Windows APIs.
-   All output is written locally to a text file.

------------------------------------------------------------------------

## 🧑‍💻 Technical Details

-   Built with: .NET 8
-   Platform: Windows x64
-   Uses: WMI, Registry, Performance Counters

------------------------------------------------------------------------

## 📂 Project Structure

    Syslogger/
    │
    ├── Program.cs
    ├── syslogger.csproj
    ├── syslogger.sln
    └── .gitignore

------------------------------------------------------------------------

## 🔨 Building

``` bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

------------------------------------------------------------------------

## 👨‍💻 Author

Developed by **Atif**\
GitHub: https://github.com/exotic-atif

------------------------------------------------------------------------

## 📜 License

This project is intended for educational and personal diagnostic use.

Use responsibly.

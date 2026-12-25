// RegistryHandleLeakDemo.cs
//
// Demonstrates the registry handle leak in ASCOM.Utilities.RegistryAccess (Platform 7.0.1 to 7.1.3).
//
// Test 1 creates and disposes the installed ASCOM.Utilities.Profile component.
// Test 2 isolates the cause, with no ASCOM dependency: the same Win32 open followed by three ways of closing.
// Test 3 shows why restoring the 2020 CloseHandle loop would not suit the current code.
//
// Read-only: nothing is written to the registry. No administrator rights needed.
// Uses C# 5 syntax so that the compiler supplied with Windows can build it (see BuildAndRun.bat).

using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

static class RegistryHandleLeakDemo
{
    const int ITERATIONS = 500;
    const int KEY_READ = 0x20019;
    const int KEY_WOW64_32KEY = 0x200;
    static readonly IntPtr HKEY_LOCAL_MACHINE = new IntPtr(unchecked((int)0x80000002));

    [DllImport("advapi32.dll", CharSet = CharSet.Auto)]
    static extern int RegOpenKeyEx(IntPtr hKey, string subKey, int options, int samDesired, out IntPtr result);

    [DllImport("kernel32.dll")]
    static extern int CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll")]
    static extern IntPtr GetCurrentProcess();

    [DllImport("kernel32.dll")]
    static extern bool GetProcessHandleCount(IntPtr process, out uint count);

    static void Main()
    {
        Console.WriteLine("CLR {0}, {1}bit process, {2} iterations per test", Environment.Version, IntPtr.Size * 8, ITERATIONS);

        Console.WriteLine("\nTest 1 - Installed Platform: new Profile() then Dispose()");
        TestInstalledProfile();

        Console.WriteLine("\nTest 2 - The cause in isolation");
        Measure("A. Current code:  ownsHandle = false, Close()", delegate
        {
            IntPtr raw = OpenRaw();
            Wrap(raw, false).Close();       // Does NOT call RegCloseKey
        });
        Measure("B. 2020 fix:      ownsHandle = false, Close() + CloseHandle()", delegate
        {
            IntPtr raw = OpenRaw();
            Wrap(raw, false).Close();
            CloseHandle(raw);               // This is the step that is missing today
        });
        Measure("C. Proposed fix:  ownsHandle = true, Close()", delegate
        {
            Wrap(OpenRaw(), true).Close();  // Calls RegCloseKey
        });

        Console.WriteLine("\nTest 3 - Key returned to a caller after RegistryAccess is disposed (as in Global.CreateClsidKey)");
        IntPtr handle = OpenRaw();
        RegistryKey key = Wrap(handle, false);
        CloseHandle(handle);                // What the 2020 loop would do in RegistryAccess.Dispose()
        TryUse("With the 2020 loop restored", key);
        key.Close();

        using (RegistryKey owned = Wrap(OpenRaw(), true))
            TryUse("With ownsHandle = true, no loop", owned);

        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("\nPress Enter to close.");
            Console.ReadLine();
        }
    }

    // Loaded by reflection so that this file compiles without an ASCOM reference
    static void TestInstalledProfile()
    {
        try
        {
            Assembly utilities = Assembly.Load("ASCOM.Utilities, Version=6.0.0.0, Culture=neutral, PublicKeyToken=565de7938946fba7");
            Console.WriteLine("  ASCOM.Utilities file version: {0}", FileVersionInfo.GetVersionInfo(utilities.Location).FileVersion);
            Type profileType = utilities.GetType("ASCOM.Utilities.Profile", true);
            Measure("Profile create + Dispose", delegate
            {
                ((IDisposable)Activator.CreateInstance(profileType)).Dispose();
            });
        }
        catch (Exception ex)
        {
            Exception cause = ex.InnerException ?? ex;
            Console.WriteLine("  Skipped - {0}: {1}", cause.GetType().Name, cause.Message);
        }
    }

    static IntPtr OpenRaw()
    {
        IntPtr raw;
        int result = RegOpenKeyEx(HKEY_LOCAL_MACHINE, "SOFTWARE", 0, KEY_READ | KEY_WOW64_32KEY, out raw);
        if (result != 0) throw new System.ComponentModel.Win32Exception(result);
        return raw;
    }

    // Public equivalent of RegistryAccess.PointerToRegistryKey(), which reaches the same constructors by reflection
    static RegistryKey Wrap(IntPtr raw, bool ownsHandle)
    {
        return RegistryKey.FromHandle(new SafeRegistryHandle(raw, ownsHandle), RegistryView.Registry32);
    }

    static void Measure(string name, Action action)
    {
        for (int i = 0; i < 5; i++) action();   // Warm up so that one-off handles are not counted
        long before = StableHandleCount();
        for (int i = 0; i < ITERATIONS; i++) action();
        long leaked = StableHandleCount() - before;
        Console.WriteLine("  {0,-62} handles gained: {1,5}", name, leaked);
    }

    // Collects first, so anything still counted is a real leak and not garbage awaiting finalisation
    static long StableHandleCount()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        uint count;
        if (!GetProcessHandleCount(GetCurrentProcess(), out count)) throw new System.ComponentModel.Win32Exception();
        if (count == 0) throw new NotSupportedException("Handle counting is not implemented here (Wine?). Please run on Windows.");
        return count;
    }

    static void TryUse(string name, RegistryKey key)
    {
        try
        {
            Console.WriteLine("  {0,-34} usable, {1} sub-keys", name, key.GetSubKeyNames().Length > 0 ? "has" : "no");
        }
        catch (Exception ex)
        {
            Console.WriteLine("  {0,-34} FAILS - {1}: {2}", name, ex.GetType().Name, ex.Message.Trim());
        }
    }
}

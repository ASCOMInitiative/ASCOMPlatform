using ASCOM.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RegistryHandleTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Get to a stable handle count
                for (int i = 0; i < 5; i++)
                {
                    PayLoad();
                }

                // Now measure the handle count before and after a number of iterations of the payload
                long startCount = StableHandleCount();
                for (int i = 0; i < 100; i++)
                {
                    PayLoad();
                }
                long endCount = StableHandleCount();

                // Display the outcome
                Console.WriteLine($"Handle count before: {startCount}, after: {endCount}, difference: {endCount - startCount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception {ex}");
            }

            Console.ReadKey();
        }

        // This is the payload that we are testing for handle leaks
        private static void PayLoad()
        {
            // Create a Profile object and set the device type to Telescope
            Profile profile = new Profile
            {
                DeviceType = "Telescope"
            };

            // Read a value from the registry using the Profile object
            string startupMode = profile.GetValue("ASCOM.Simulator.Telescope", "StartupMode", "");

            // Dispose of the Profile object to release the resources it holds
            profile.Dispose();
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

        [DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        static extern bool GetProcessHandleCount(IntPtr process, out uint count);

    }
}

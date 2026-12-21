using System;
using System.Diagnostics;
using System.Runtime;
using System.Threading;

namespace ASCOM.DynamicClients
{
    /// <summary>
    /// Watches for garbage collection opportunities and performs garbage collection at the specified interval.
    /// </summary>
    internal class GarbageCollection
    {
        private readonly int _intervalMs;
        private Stopwatch sw;

        /// <summary>
        /// Initializes a new instance of the <see cref="GarbageCollection"/> class with the specified interval in milliseconds.
        /// </summary>
        /// <param name="intervalMs">The interval in milliseconds between garbage collection checks.</param>
        public GarbageCollection(int intervalMs)
        {
            _intervalMs = intervalMs;
            sw = new Stopwatch();
        }

        /// <summary>
        /// Watches for garbage collection opportunities and performs garbage collection at the specified interval.
        /// </summary>
        /// <param name="token">A cancellation token to stop the garbage collection watch.</param>
        public void GCWatch(CancellationToken token)
        {
            if (token == CancellationToken.None)
            {
                throw new ArgumentException("GCWatch was called with a null cancellation token!");
            }

            // Flag to indicate whether the task has been cancelled and thus that the infinite loop must end.
            bool taskCancelled = false;

            try
            {
                // Loop until the cancellation token is signaled
                while (!taskCancelled)
                {
                    if (Server.GetImageCount() >= Server.NUMBER_OF_IMAGES_BEFORE_GARBAGE_COMPACTION) // If the number of images retrieved from the server exceeds the threshold, compact the large object heap
                    {
                        // Reset the image count on the server to avoid repeated compaction
                        int currentImageCount = Server.ResetImageCount();

                        // Compact the large object heap on the next compaction
                        GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;

                        sw.Restart();

                        // Force a garbage collection of generations 0 to 2 and compact the large object heap
                        GC.Collect(2, GCCollectionMode.Forced, true, true);
                        sw.Stop();
                        Server.LogMessage("GCWatch", $"Compacted the large object heap in {sw.Elapsed.TotalMilliseconds:0.0}ms. The camera had returned {currentImageCount} images. Compaction threshold: {Server.NUMBER_OF_IMAGES_BEFORE_GARBAGE_COMPACTION}.");
                    }
                    else // If the number of images retrieved from the server does not exceed the threshold, perform a normal garbage collection
                    {
                        GC.Collect();
                    }
                    // Sleep until the interval expires or we are cancelled.
                    taskCancelled = token.WaitHandle.WaitOne(_intervalMs);
                }
            }
            catch (Exception ex)
            {
                Server.LogMessage("GCWatch", $"Exception in GCWatch: {ex.Message}\r\n{ex}");
            }

            // Collect garbage one more time.
            GC.Collect();
        }
    }
}

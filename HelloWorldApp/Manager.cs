using System;
using System.Collections.Generic;

namespace HelloWorldApp
{
    public class Manager : INotifier
    {
        public void Run()
        {
            Console.WriteLine("Manager starting work...");
            IEnumerable<IWorker> workers = WorkerFactory.CreateWorkers(this);

            // one-to-many: Manager invokes all workers
            foreach (var worker in workers)
            {
                worker.Process();
            }
        }

        // many-to-one: workers call back here
        public void Notify(string message)
        {
            Console.WriteLine($"Manager received notification: {message}");
        }
    }
}

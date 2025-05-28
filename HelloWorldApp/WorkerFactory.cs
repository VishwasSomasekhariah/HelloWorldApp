using System.Collections.Generic;

namespace HelloWorldApp
{
    public static class WorkerFactory
    {
        public static IEnumerable<IWorker> CreateWorkers(INotifier notifier)
        {
            // create multiple workers, each knows how to call back
            return new List<IWorker>
            {
                new WorkerA(notifier),
                new WorkerB(notifier),
                new WorkerC(notifier)
            };
        }
    }
}

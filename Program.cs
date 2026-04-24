namespace Laba3
{
    class Program
    {
        private readonly int producersCount = 3;
        private readonly int consumersCount = 2;
        private readonly static int storageSize = 3;
        private readonly int itemsNeeded = 20;
        private int itemsNow = 0;
        private readonly List<string> storage = [];

        private readonly Semaphore access = new(1, 1);
        private readonly Semaphore workSpace = new(storageSize, storageSize);
        private readonly Semaphore availableProducts = new(0, storageSize);

        static void Main()
        {
            Program program = new();
            program.Start();
        }

        private void Start()
        {
            int tempChunkProducer = itemsNeeded / producersCount;
            int remainderProducer = itemsNeeded % producersCount;

            int tempChunkConsumer = itemsNeeded / consumersCount;
            int remainderConsumer = itemsNeeded % consumersCount;

            for (int i = 0; i < producersCount; i++)
            {
                int chunk = (i == producersCount - 1)
                    ? remainderProducer + tempChunkProducer
                    : tempChunkProducer;

                Thread threadProducer = new(() => Producer(i, chunk));
                threadProducer.Start();
            }

            for (int i = 0; i < consumersCount; i++)
            {
                int chunk = (i == consumersCount - 1)
                    ? remainderConsumer + tempChunkConsumer
                    : tempChunkConsumer;

                Thread threadConsumer = new(() => Consumer(i, chunk));
                threadConsumer.Start();
            }
        }

        private void Producer(int index, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                workSpace.WaitOne();
                access.WaitOne();

                storage.Add("item " + itemsNow);
                Console.WriteLine($"Producer {index} added item " + itemsNow);
                itemsNow++;

                access.Release();
                availableProducts.Release();
            }
        }

        private void Consumer(int index, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                availableProducts.WaitOne();
                Thread.Sleep(1000);
                access.WaitOne();

                string item = storage[0];
                storage.RemoveAt(0);

                access.Release();

                Console.WriteLine($"Consumer {index} took " + item);

                workSpace.Release();
            }
        }
    }
}
namespace Assignment_5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            Console.WriteLine("Can plant all flowers for [1, 0, 0, 0, 1], 1: " + CanPlantAllFlowers([1, 0, 0, 0, 1], 1));
            Console.WriteLine("Can plant all flowers for [1, 0, 0, 0, 1], 2: " + CanPlantAllFlowers([1, 0, 0, 0, 1], 2));
            Console.WriteLine("Can plant all flowers for [0], 1: " + CanPlantAllFlowers([0], 1));
            Console.WriteLine("Can plant all flowers for [1], 1: " + CanPlantAllFlowers([1], 1));
            Console.WriteLine("Can plant all flowers for [1, 0, 1], 1: " + CanPlantAllFlowers([1, 0, 1], 1));
            Console.WriteLine("Can plant all flowers for [1, 0], 1: " + CanPlantAllFlowers([1, 0], 1));
            Console.WriteLine("Can plant all flowers for [0, 0], 1: " + CanPlantAllFlowers([0, 0], 1));

            // 2.

            Console.WriteLine($"There are {NumOfDistinctWays(2)} ways to climb to the top.");
            Console.WriteLine($"There are {NumOfDistinctWays(3)} ways to climb to the top.");
            Console.WriteLine($"There are {NumOfDistinctWays(4)} ways to climb to the top.");
            Console.WriteLine($"There are {NumOfDistinctWays(5)} ways to climb to the top.");

            int n = 5;
            int[] arr = new int[n + 1];

            Console.WriteLine($"There are {NumOfDistinctWaysDP(n, arr)} ways to climb to the top.");
                    }

        public static bool CanPlantAllFlowers(int[] flowerbed, int n)
        {
            if (flowerbed.Length == 1 && flowerbed[0] == 0)
            {
                flowerbed[0] = 1;
                n--;

                return n > 0 ? false : true;
            }

            if (flowerbed[0] == 0 && flowerbed[1] == 0)
            {
                flowerbed[0] = 1;
                n--;
                if (n <= 0) return true;
            }

            if (flowerbed[flowerbed.Length - 1] == 0 && flowerbed[flowerbed.Length - 2] == 0)
            {
                flowerbed[flowerbed.Length - 1] = 1;
                n--;
                if (n <= 0) return true;
            }

            for (int i = 1; i < flowerbed.Length - 1; i++)
            {
                if (flowerbed[i] == 1 || flowerbed[i - 1] == 1 || flowerbed[i + 1] == 1) continue;

                flowerbed[i] = 1;
                n--;
                if (n <= 0) return true;
            }

            return n > 0 ? false : true;
        }

        public static int NumOfDistinctWays(int n)
        {
            if(n == 0 || n == 1) return 1;

            return NumOfDistinctWays(n - 1) + NumOfDistinctWays(n - 2);
        }

        public static int NumOfDistinctWaysDP(int n, int[] arr)
        {
            if (n == 1 || n == 0)
            {
                return 1;
            }

            if (arr[n] != 0)
                return arr[n];

            arr[n] = NumOfDistinctWaysDP(n - 1, arr) + NumOfDistinctWaysDP(n - 2, arr);
            return arr[n];
        }
    }
}

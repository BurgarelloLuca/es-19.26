
namespace es_19._26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list1 = new List<int>();
            List<int> list2 = new List<int>();
            int num1;
            do
            {
                Console.Write("Inserisci un numero intero (0 per terminare): ");
                while (!int.TryParse(Console.ReadLine(), out num1))
                {
                    Console.Write("Input non valido. Inserisci un numero intero (0 per terminare): ");
                }
                if (num1 != 0)
                {
                    list1.Add(num1);
                }
            } while (num1 != 0);
            int num2;
            do
            {
                Console.Write("Inserisci un numero intero (0 per terminare): ");
                while (!int.TryParse(Console.ReadLine(), out num2))
                {
                    Console.Write("Input non valido. Inserisci un numero intero (0 per terminare): ");
                }
                if (num2 != 0)
                {
                    list2.Add(num2);
                }
            } while (num2 != 0);
            List<int> mergedList = new List<int>();
            mergedList=unisci(list1, list2);
            Console.WriteLine("Prima lista");
            foreach (int num in list1)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\nSeconda lista");
            foreach (int num in list2)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\nLista unita");
            foreach (int num in mergedList)
            {
                Console.Write(num + " ");
            }
        }

        private static List<int> unisci(List<int> list1, List<int> list2)
        {
            List<int> mergedList = new List<int>();
            mergedList = list1.Intersect(list2).ToList();
            return mergedList;
        }
    }
}

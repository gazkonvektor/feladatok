namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dailyVisitors =new int[] { 120, 180, 150, 240, 300 };

            

            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                Console.WriteLine(dailyVisitors[i]);
            }

            Console.WriteLine();

            int totalVisitors = 0;
            for (int i = 0; i < dailyVisitors.Length; ++i)
            {
                totalVisitors += dailyVisitors[i];
                int totaltotal = totalVisitors;
                Console.WriteLine(totaltotal);
            }


        }
    }
}

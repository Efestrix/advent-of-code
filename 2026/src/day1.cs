namespace advent1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, int> listIDs = new Dictionary<int, int>();

            string[] lines = File.ReadAllLines("C:\\Users\\jacob\\OneDrive\\Desktop\\input_day1.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    int id = int.Parse(lines[i]);
                    if (listIDs.ContainsKey(id))
                    {
                        listIDs[id]++;
                    }
                    else
                    {
                        listIDs.Add(id, 1);
                    }
                }
            }

            var topThree = listIDs
                .OrderByDescending(x => x.Value)
                .Take(3);

            int result = 1;

            foreach (var item in topThree)
            {
                Console.WriteLine($"ID {item.Key}, Count: {item.Value}");
                result *= item.Key;
            }

            Console.WriteLine($"The result is: {result}");
        }
    }
}

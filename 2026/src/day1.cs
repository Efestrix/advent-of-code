namespace advent1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, int> listIDs = new Dictionary<int, int>();

            string[] lines = File.ReadAllLines("input.txt");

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
                result *= item.Key;

        }
    }
}

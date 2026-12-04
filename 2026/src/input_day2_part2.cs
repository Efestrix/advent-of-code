namespace advent1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[] colors = { 'r', 'o', 'y', 'g', 'b', 'v' };

            string input = File.ReadAllText(
                "input.txt"
                ).Trim();

            Dictionary<char, int> colorCounts = new Dictionary<char, int>();

            foreach (char color in colors)
                colorCounts.Add(color, 0);


            foreach (char color in input)
                colorCounts[color]++;

            int totalDistance = 0;
            int currentIndex = 0;

            for (int i = 0; i < input.Length; i++)
            {
                int bestDistance = -1;
                int bestIndex = -1;
                char bestColor = '\0';

                foreach (char color in colors)
                {
                    if (colorCounts[color] == 0)
                        continue;

                    int nextIndex = Array.IndexOf(colors, color);

                    int steps = (nextIndex - currentIndex + colors.Length) 
                        % colors.Length;

                    if (steps == 0)
                        steps = colors.Length;

                    if (steps > bestDistance)
                    {
                        bestDistance = steps;
                        bestIndex = nextIndex;
                        bestColor = color;
                    }
                }
                totalDistance += bestDistance;
                colorCounts[bestColor]--;
                currentIndex = bestIndex;
            }
        }
    }
}

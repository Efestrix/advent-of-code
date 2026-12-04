namespace advent1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[] colors = { 'r', 'o', 'y', 'g', 'b', 'v' };

            char[] input = File.ReadAllText(
                "input.txt"
                ).Trim().ToCharArray();

            int distance = 0;
            int currentIndex = 0;

            for (int i = 0; i < input.Length; i++)
            {
                int nextIndex = Array.IndexOf(colors, input[i]);

                int steps = (nextIndex - currentIndex + colors.Length) % colors.Length;

                if (steps == 0)
                    steps = colors.Length;

                distance += steps;

                currentIndex = nextIndex;

            }
        }
    }
}

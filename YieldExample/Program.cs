namespace YieldExample;

internal class Program
{
    static void Main(string[] args)
    {
        // Example: Check if a value exists
        int valueToCheck = 2;
        bool exists = Color.GetAll()
            .Any(c => c.Value == valueToCheck); // Only one color instance is in memory at a time during this loop
        Console.WriteLine($"Color with value {valueToCheck} exists: {exists}");

        // Example: Parse from name
        string nameToFind = "Green";
        var color = Color.FromName(nameToFind);
        if (color != null)
            Console.WriteLine($"Found color: {color.Name} = {color.Value}");
        else
            Console.WriteLine($"Color '{nameToFind}' not found.");
    }

    // Smart enum pattern
    public class Color
    {
        public static readonly Color Red = new Color(1, "Red");
        public static readonly Color Green = new Color(2, "Green");
        public static readonly Color Blue = new Color(3, "Blue");

        public int Value { get; }
        public string Name { get; }

        private Color(int value, string name)
        {
            Value = value;
            Name = name;
        }

        public static IEnumerable<Color> GetAll()
        {
            // Benefit: Using yield return here allows deferred, memory-efficient enumeration of all Color instances.
            // No list is created or stored in memory; values are generated one at a time as needed by the caller.
            // This enables efficient use with LINQ methods like Any, FirstOrDefault, etc., without materializing the whole collection.
            yield return Red;
            yield return Green;
            yield return Blue;
        }

        public static Color? FromName(string name) =>
            GetAll().FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
// Advent of Code 2026:
// Day 1, Problem 1:

// Read input
string[] input = File.ReadAllLines("../../../input.txt");

// Track each ID using a dictionnary:
Dictionary<string, int> map = new Dictionary<string, int>();

foreach (string line in input)
{
    if(map.ContainsKey(line))
        map[line]++;

    else 
        map.Add(line, 1);
}

long output = 1;

for (int i = 0; i < 3; i++)
{
    // Get the key of the maximum value:
    output *= Convert.ToInt64(map.MaxBy(x => x.Value).Key);
    
    // Remove the key of the maximum value:
    map.Remove(map.MaxBy(x => x.Value).Key);
}

Console.WriteLine(output);

// Answer: 36376469

// Problem 2:

// Init output:
output = 1;

// We can use the same map since we only deleted the highest values:
for (int i = 0; i < 3; i++)
{
    // Get the key of the maximum value:
    output *= Convert.ToInt64(map.MinBy(x => x.Value).Key);
    
    // Remove the key of the maximum value:
    map.Remove(map.MinBy(x => x.Value).Key);
}

Console.WriteLine(output);

// Answer: 284762202

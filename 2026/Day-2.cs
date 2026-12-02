// Advent of Code 2026
// Day 2, Problem 1:

string input = File.ReadAllText("../../../input.txt");

// List of the colors:
Dictionary<char, int> dict = new Dictionary<char, int>()
{
    { 'r', 0 },
    { 'o', 1 },
    { 'y', 2 },
    { 'g', 3 },
    { 'b', 4 },
    { 'v', 5 },
};

// Store distance:
long distance = 0;

// Iterate over characters in the input
foreach (char c in input)
{
    if (!dict.ContainsKey(c)) continue;
    
    // Get the current char where the robot is standing
    char currentChar = dict.Keys.First(k => dict[k] == distance % 6);
    
    if (dict[currentChar] < dict[c])
    {
        distance += dict[c] -  dict[currentChar];
    }

    else
    {
        distance += (6 - dict[currentChar]) + dict[c];
    }
}

Console.WriteLine(distance);

// Answer : 3337

// Problem 2:
// Instead of rearranging, we can only count the number of colors:
/*
 * Start by counting the red, and multiple their numbers by 6.
 * Then the furthest, (v, then b, then g, ...)
 * At each transition, remove the distance between the previous and the next colour.
 */


distance = 0;

int[] colourCounts = new int[6];

int index = 0;

foreach (char c in dict.Keys)
    colourCounts[index++] = input.Count(chr => chr == c);

distance += colourCounts[0] * 6;

for(int i = 5; i > 0; i--)
{
    distance--;
    distance += colourCounts[i] * 6;
}

Console.WriteLine(distance);

// Answer: 5539

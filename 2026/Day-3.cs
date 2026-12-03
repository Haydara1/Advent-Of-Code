// Advent of Code 2026
// Day 3, Problem 1:

string[] input = File.ReadAllLines("../../../input.txt");

// Convert trees to positions:
bool[,] squareHasTree = new bool[input.Length, input[0].Length];

long squareNum = 0;

// Fill the array
for (int i = 0; i < squareHasTree.GetLength(0); i++)
{
    for (int j = 0; j < squareHasTree.GetLength(1); j++)
    {
        if(input[i][j] == '#') 
        {
            squareHasTree[i, j] = true;
        }
        else
        {
            squareHasTree[i, j] = false;
        }
    }
    
}

// Iterate over trees and check the distance with each one to its right
for (int i = 0; i < squareHasTree.GetLength(0); i++)
{
    for (int j = 0; j < squareHasTree.GetLength(1) - 1; j++)
    {
        if (!squareHasTree[i, j]) continue;

        for (int k = j + 1; k < squareHasTree.GetLength(1); k++)
        {
            if (!squareHasTree[i, k]) continue;
            
            // Check if the other sides make squares as well:
            int distance = k - j;

            if (i + distance >= squareHasTree.GetLength(0)) continue;
            
            if(squareHasTree[i + distance, j] && squareHasTree[i + distance, k])
                squareNum++;
        }
    }
}

Console.WriteLine(squareNum);

// Answer: 384

// Problem 2:


squareNum = 0;

HashSet<string> foundSquares = new HashSet<string>();

for (int i = 0; i < squareHasTree.GetLength(0); i++)
{
    for (int j = 0; j < squareHasTree.GetLength(1); j++)
    {
        if (!squareHasTree[i, j]) continue;

        for (int k = i; k < squareHasTree.GetLength(0); k++)
        {
            for (int l = 0; l < squareHasTree.GetLength(1); l++)
            {
                if (!squareHasTree[k, l]) continue;

                int dx = k - i;
                int dy = l - j;

                // Avoid selecting the same vertex twice
                if (dx == 0 && dy == 0) continue;

                // Rotate the vector by 90 degrees
                int cx = i + dy;
                int cy = j - dx;

                int dx2 = k + dy;
                int dy2 = l - dx;

                // Check boundaries
                if (cx < 0 || cx >= squareHasTree.GetLength(0) ||
                    cy < 0 || cy >= squareHasTree.GetLength(1) ||
                    dx2 < 0 || dx2 >= squareHasTree.GetLength(0) ||
                    dy2 < 0 || dy2 >= squareHasTree.GetLength(1))
                    continue;

                // Check whether the other two vertices contain trees
                if (!squareHasTree[cx, cy] ||
                    !squareHasTree[dx2, dy2])
                    continue;

                // Canonical representation of the square
                var vertices = new[]
                {
                    (i, j), (k, l), (cx, cy), (dx2, dy2)
                };

                Array.Sort(vertices, (a, b) =>
                {
                    int cmp = a.Item1.CompareTo(b.Item1);
                    return cmp != 0 ? cmp : a.Item2.CompareTo(b.Item2);
                });

                string key = string.Join("|",
                    vertices.Select(v => $"{v.Item1},{v.Item2}"));

                if (foundSquares.Add(key))
                {
                    squareNum++;
                }
            }
        }
    }
}

Console.WriteLine(squareNum);

// Answer: 1785

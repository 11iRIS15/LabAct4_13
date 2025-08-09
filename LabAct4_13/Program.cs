/using System;
using System.Collections.Generic;

class Activity13
{
    static void Main()
    {
        List<string> names = new List<string>();
        List<int> scores = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter student name #{i + 1}: ");
            names.Add(Console.ReadLine());

            Console.Write($"Enter score for {names[i]}: ");
            scores.Add(int.Parse(Console.ReadLine()));
        }

        for (int i = 0; i < scores.Count - 1; i++)
        {
            for (int j = i + 1; j < scores.Count; j++)
            {
                if (scores[j] > scores[i])
                {
                    int tempScore = scores[i];
                    scores[i] = scores[j];
                    scores[j] = tempScore;

                    string tempName = names[i];
                    names[i] = names[j];
                    names[j] = tempName;
                }
            }
        }

        Console.WriteLine("\nTop 3 Performers:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"{i + 1}. {names[i]} - {scores[i]}");
        }
    }
}

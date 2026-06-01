using System;
using System.Collections.Generic;

List<string> tasks = new List<string>();
string input = "";

while (input != "quit")
{
    Console.WriteLine("\n1. Add task  2. View tasks  3. Quit");
    Console.Write("Choose: ");
    input = Console.ReadLine() ?? "";

    if (input == "1")
    {
        Console.Write("Enter task: ");
        string task = Console.ReadLine() ?? "";
        tasks.Add(task);
        Console.WriteLine("Task added.");
    }
    else if (input == "2")
    {
        if (tasks.Count == 0)
            Console.WriteLine("No tasks yet.");
        else
            for (int i = 0; i < tasks.Count; i++)
                Console.WriteLine($"{i + 1}. {tasks[i]}");
    }
    else if (input == "3")
        input = "quit";
}

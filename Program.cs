using System;
using System.Collections.Generic;

List<(string task, bool done)> tasks = new List<(string task, bool done)>();
string input = "";

while (input != "quit")
{
    Console.WriteLine("\n1. Add task  2. View tasks 3. Delete tasks 4. Mark task 5. Quit");
    Console.Write("Choose: ");
    input = Console.ReadLine() ?? "";

    if (input == "1")
    {
        Console.Write("Enter task: ");
        string task = Console.ReadLine() ?? "";
        tasks.Add((task, false));
        Console.WriteLine("Task added.");
    }
    else if (input == "2")
    {
        if (tasks.Count == 0)
            Console.WriteLine("No tasks yet.");
        else
            for (int i = 0; i < tasks.Count; i++)
                Console.WriteLine($"{i + 1}. [{(tasks[i].done ? "X" : " ")}] {tasks[i].task}");
    }
    else if (input == "3")
    {
        Console.Write("Enter task number to delete: ");
        string num = Console.ReadLine() ?? "";
        int index = int.Parse(num) - 1;
        if (index >= 0 && index < tasks.Count)
        {
            tasks.RemoveAt(index);
            Console.WriteLine("Task deleted.");
        }
    }
    else if (input == "4")
    {
        Console.Write("Enter task number to complete: ");
        string num = Console.ReadLine() ?? "";
        int index = int.Parse(num) - 1;
        if (index >= 0 && index < tasks.Count)
        {
            tasks[index] = (tasks[index].task, true);
            Console.WriteLine("Task marked complete.");
        }
    }
    else if (input == "5")
        input = "quit";
}

/*
================================================================================================================
Programmer: Daniel Rae Tiangco & Rohil Gugunta
Student ID: 0804165 & 0766976
Project: 3020 Assignment 1 Program.cs
Date: 10/10/2025
Description: This program loads a graph from a JSON file and prints all nodes and connections. Secondly, finds
the shortest path between two locations, providing step-by-step instructions and travel times. Finally, the
program validates user input, gracefully handles missing or invalid files, and includes a menu for navigation.
================================================================================================================
*/

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // Creating a new graph instance
        var graph = new Graph();

        // Finding the JSON file containing the graph data
        var jsonPath = graph.FindJsonFile();

        // If the JSON file is not found, inform the user then exit
        if (jsonPath == null)
        {
            Console.WriteLine("JSON file 'graphdata.json' not found.");
            return;
        }

        // If the JSON file fails to load, then exit
        if (!graph.LoadFromJson(jsonPath))
        {
            Console.WriteLine("Failed to load graph data.");
            return;
        }

        // Print all the nodes and edges
        graph.PrintAllNodes();

        // User input and prompts
        while (true)
        {
            Console.WriteLine("Options:\n 1) Find shortest path\n 2) Print graph\n 3) Exit");
            Console.Write("Choose (1-3): ");
            var choice = Console.ReadLine()?.Trim();

            if (choice == "3") break;

            switch (choice)
            {
                case "1":
                    RunShortestPath(graph);
                    break;
                case "2":
                    graph.PrintAllNodes();
                    break;
                default:
                    Console.WriteLine("Invalid choice.\n");
                    break;
            }
        }
        Console.WriteLine("Goodbye!");
    }

    // Handles the shortest path interaction
    static void RunShortestPath(Graph graph)
    {
        Console.WriteLine("\n--- Shortest Path Finder ---");
        string? GetNode(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine()?.Trim();

                // Return null if the input is empty or the user cancels
                if (string.IsNullOrEmpty(input) || input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
                    return null;

                // Return input if the node exists
                if (graph.NodeExists(input))
                    return input;

                // Otherwise, print an error and show available nodes
                Console.WriteLine($"Location '{input}' not found. Try again.\nAvailable locations:");
                foreach (var n in graph.GetAllNodes())
                    Console.WriteLine($" - {n}");
                Console.WriteLine();
            }
        }

        // Asks the user for the source node
        string? source = GetNode("Enter source location (or 'cancel'): ");
        if (source == null) return;

        // Asks the user for the target node
        string? target = GetNode("Enter target location (or 'cancel'): ");
        if (target == null) return;

        // Find the shortest path using Graph's method
        Console.WriteLine($"\nFinding the shortest path from '{source}' to '{target}'...\n");
        var result = graph.FindShortestPath(source, target);

        if (!result.PathFound)
            Console.WriteLine("No path found.");
        else
        {
            // Print each step of the path with edge weights
            Console.WriteLine("Step-by-step:");
            for (int i = 0; i < result.Path.Count - 1; i++)
            {
                var from = result.Path[i];
                var to = result.Path[i + 1];
                var edge = graph.AdjacencyList[from].FirstOrDefault(e => e.Target == to);
                int w = edge != null ? edge.Weight : -1;
                Console.WriteLine($" {i + 1}. {from} -> {to} ({w} minutes)");
            }
            // Print the entire path and total time
            Console.WriteLine("Path: " + string.Join(" -> ", result.Path));
            Console.WriteLine($"Total time: {result.TotalTime} minutes");
        }
        Console.WriteLine();
    }
}
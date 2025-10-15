/*

================================================================================================================
Programmer: Daniel Rae Tiangco & Rohil Gugunta
Student ID: 0804165 & 0766976
Project: 3020 Assignment 1 Graph.cs
Date: 10/10/2025
Description: This class represents a network with nodes, edges, and weights. It reads graphdata.json and creates
a graph structure. The algorithm uses Dijkstra's algorithm to determine the shortest path between two nodes and
calculates its total weight.
================================================================================================================
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class Graph
{
    // Adjacency list storing each node and its edges
    private Dictionary<string, List<Edge>> adjacencyList;

    // Constructor initializing the adjacency list
    public Graph()
    {
        adjacencyList = new Dictionary<string, List<Edge>>();
    }

    // Adds a node to the graph if it doesn't already exist
    public void AddNode(string name)
    {
        if (!adjacencyList.ContainsKey(name))
            adjacencyList[name] = new List<Edge>();
    }

    // Checks if a node exists in the graph
    public bool NodeExists(string name) => adjacencyList.ContainsKey(name);

    // Returns a lsit of all node names in the graph
    public List<string> GetAllNodes() => adjacencyList.Keys.ToList();

    // Adds a directed edge from source to target with an optimal weight with being the default = 1
    public void AddEdge(string source, string target, int weight = 1)
    {
        if (!NodeExists(source) || !NodeExists(target))
            throw new ArgumentException("Source or target node does not exist.");

        adjacencyList[source].Add(new Edge(target, weight));
    }

    public IReadOnlyDictionary<string, List<Edge>> AdjacencyList => adjacencyList;

    // Prints all nodes and their outgoing edges
    public void PrintAllNodes()
    {
        Console.WriteLine("\n----Graph (Adjacency List)----");
        foreach (var kv in adjacencyList.OrderBy(k => k.Key))
        {
            var edges = kv.Value.Count == 0
                ? "(no outgoing edges)"
                : string.Join(", ", kv.Value.Select(e => $"{e.Target}({e.Weight}m)"));
            Console.WriteLine($"{kv.Key} -> {edges}");
        }
        Console.WriteLine("-------------------------------\n");
    }

    // Finding the JSON file
    public string? FindJsonFile(string fileName = "graphdata.json")
    {
        var possible = new[]
        {
            fileName,
            Path.Combine(Directory.GetCurrentDirectory(), fileName),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", fileName)
        };

        foreach (var p in possible)
            if (File.Exists(p)) return p;

        return null;
    }

    // Loading the graph from the JSON file
    public bool LoadFromJson(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return false;

            string json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<GraphData>(json);
            if (data == null || data.nodes == null || data.edges == null) return false;

            // Add all nodes from JSON
            foreach (var n in data.nodes)
                AddNode(n);

            // Add all edges from JSON
            foreach (var e in data.edges)
                AddEdge(e.source, e.target, e.time_min);

            return true;
        }
        catch
        {
            return false;
        }
    }

    // Finds the shortest path between two nodes using Dijkstra's algorithm
    public ShortestPathResult FindShortestPath(string source, string target)
    {
        var result = new ShortestPathResult();

        // If either the source or target node does not exist in the graph, return an empty result
        if (!NodeExists(source) || !NodeExists(target))
            return result;

        // If source and target are the same, the path is trivial
        if (source == target)
        {
            result.Path.Add(source);
            result.TotalTime = 0;
            result.PathFound = true;
            return result;
        }

        // Dictionary to store the shortest distance from source to each node
        var dist = adjacencyList.Keys.ToDictionary(k => k, _ => int.MaxValue);

        // Dictionary to store the previous node on the shortest path to reconstruct the path later
        var prev = new Dictionary<string, string?>();

        // Priority queue (sorted set) to always process the node with the smallest known distance
        var pq = new SortedSet<(int, string)>(Comparer<(int, string)>.Create((a, b) =>
        {
            int cmp = a.Item1.CompareTo(b.Item1);
            return cmp != 0 ? cmp : string.Compare(a.Item2, b.Item2, StringComparison.Ordinal);
        }));

        // Distance from source to itself is 0
        dist[source] = 0;
        pq.Add((0, source));

        // Process nodes until the queue is empty
        while (pq.Count > 0)
        {
            var current = pq.Min; pq.Remove(current); // Get the node with the smallest disrance
            int currentDist = current.Item1; // Distance to the node
            string u = current.Item2;

            if (u == target) break; // Stop if the target is reached
            if (currentDist > dist[u]) continue; // Continue if we already found a shorter path

            // Examine the neighbours of u
            foreach (var e in adjacencyList[u])
            {
                int alt = currentDist + e.Weight; // Distance to the neighbour through u
                
                // If the path is shorter than the previous path, remove the old distance and update to the shorter distance
                if (alt < dist[e.Target])
                {
                    pq.Remove((dist[e.Target], e.Target));
                    dist[e.Target] = alt;
                    prev[e.Target] = u;
                    pq.Add((alt, e.Target));
                }
            }
        }

        // If the target is unreachable, return empty result
        if (dist[target] == int.MaxValue)
            return result;

        // Reconstruct shortest path from target to source
        var path = new List<string>();
        string? cur = target;
        while (cur != null)
        {
            path.Insert(0, cur);
            prev.TryGetValue(cur, out cur);
        }

        // Result
        result.Path = path;
        result.TotalTime = dist[target];
        result.PathFound = true;
        return result;
    }

    // Helper Methods
    internal class GraphData
    {
        public List<string> nodes { get; set; } = new();
        public List<EdgeData> edges { get; set; } = new();
    }

    internal class EdgeData
    {
        public string source { get; set; } = string.Empty;
        public string target { get; set; } = string.Empty;
        public int time_min { get; set; }
    }
}
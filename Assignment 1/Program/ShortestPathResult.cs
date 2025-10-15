/*
================================================================================================================
Programmer: Daniel Rae Tiangco & Rohil Gugunta
Student ID: 0804165 & 0766976
Project: 3020 Assignment 1 ShortestPathResult.cs
Date: 10/10/2025
Description: This class stores the result of finding the shortest path. It keeps the path as a list of nodes,
the total distance or time, and a flag to show if a path exists.
================================================================================================================
*/

// Represents the result of a shortest path calculation in a graph
public class ShortestPathResult
{
    // The list of node names representing the shortest path from source to target
    public List<string> Path { get; set; } = new();

    // The total weight or time of the path; initialized to int.MaxValue to indicate "infinity" before calculation
    public int TotalTime { get; set; } = int.MaxValue;

    // Indicates whether a valid path from source to target was found
    public bool PathFound { get; set; } = false;
}
/*
================================================================================================================
Programmer: Daniel Rae Tiangco & Rohil Gugunta
Student ID: 0804165 & 0766976
Project: 3020 Assignment 1 Edge.cs
Date: 10/10/2025
Description: This class defines a connection from one node to another (Target) and the cost or distance of that
connection (Weight). It is used to represent edges in the graph.
================================================================================================================
*/

// Represents a directed edge in a graph with a target node and a weight
public class Edge
{
    // The name of the node this edge points to
    public string Target { get; }

    // The weight or cost of traversing this edge
    public int Weight { get; }

    // Constructor to create an edge with a target node and weight
    public Edge(string target, int weight)
    {
        Target = target;
        Weight = weight;
    }
}
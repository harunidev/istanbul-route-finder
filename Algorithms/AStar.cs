using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MetroRouteSim.Visual.Models;

namespace MetroRouteSim.Visual.Algorithms
{
    public class AStar
    {
        public async Task<List<Node>> FindPathAsync(
            Node start, 
            Node end, 
            Node[,] grid, 
            int rows, 
            int cols, 
            Action<Node>? onVisitCallback = null,
            int delayMs = 20)
        {
            var priorityQueue = new PriorityQueue<Node, double>();
            
            // Set initial distances
            start.Distance = 0;
            // f_score = g_score + h_score
            double startH = GetHeuristic(start, end);
            priorityQueue.Enqueue(start, startH);

            while (priorityQueue.Count > 0)
            {
                var currentNode = priorityQueue.Dequeue();

                // If already visited, skip
                if (currentNode.IsVisited) continue;

                // Mark visited
                currentNode.IsVisited = true;
                if (currentNode != start && currentNode != end)
                {
                    currentNode.Type = NodeType.Visited;
                }
                
                // Visualization callback
                onVisitCallback?.Invoke(currentNode);
                
                // Target reached?
                if (currentNode == end)
                {
                    return ReconstructPath(end);
                }
                
                // Add delay for visualization
                if (delayMs > 0)
                    await Task.Delay(delayMs);

                // Check neighbors
                foreach (var neighbor in GetNeighbors(currentNode, grid, rows, cols))
                {
                    if (neighbor.IsVisited || neighbor.Type == NodeType.Wall) continue;

                    var newDist = currentNode.Distance + 1; // g_score

                    if (newDist < neighbor.Distance)
                    {
                        neighbor.Distance = newDist;
                        neighbor.Parent = currentNode;
                        
                        double h = GetHeuristic(neighbor, end);
                        double f = newDist + h;
                        
                        priorityQueue.Enqueue(neighbor, f);
                    }
                }
            }

            // No path found
            return new List<Node>(); 
        }

        private double GetHeuristic(Node a, Node b)
        {
            // Euclidean distance for smooth movement
            return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
            
            // Chebyshev distance (better for 8-way if uniform cost?)
            // return Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
        }

        private List<Node> ReconstructPath(Node end)
        {
            var path = new List<Node>();
            var current = end;
            
            while (current != null)
            {
                path.Add(current);
                current = current.Parent;
            }
            
            path.Reverse();
            return path;
        }

        private IEnumerable<Node> GetNeighbors(Node center, Node[,] grid, int rows, int cols)
        {
            // 8-directional movement
            var directions = new (int dx, int dy)[] 
            {
                (0, 1), (0, -1), (1, 0), (-1, 0),
                (1, 1), (1, -1), (-1, 1), (-1, -1)
            };

            foreach (var (dx, dy) in directions)
            {
                int nx = center.X + dx;
                int ny = center.Y + dy;

                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols)
                {
                    yield return grid[nx, ny];
                }
            }
        }
    }
}

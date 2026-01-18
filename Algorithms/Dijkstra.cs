using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MetroRouteSim.Visual.Models;

namespace MetroRouteSim.Visual.Algorithms
{
    public class Dijkstra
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
            var priorityQueue = new PriorityQueue<Node, int>();
            
            // Set initial distances
            start.Distance = 0;
            priorityQueue.Enqueue(start, 0);

            while (priorityQueue.Count > 0)
            {
                var currentNode = priorityQueue.Dequeue();

                // If already visited, skip (lazy deletion handling)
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

                    var newDist = currentNode.Distance + 1; // Unweighted grid, distance is always 1

                    if (newDist < neighbor.Distance)
                    {
                        neighbor.Distance = newDist;
                        neighbor.Parent = currentNode;
                        priorityQueue.Enqueue(neighbor, newDist);
                        
                        // Optional: Visualize as Queued if not start/end
                        // if (neighbor != end) neighbor.Type = NodeType.Queued; 
                    }
                }
            }

            // No path found
            return new List<Node>(); 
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
            // 8-directional movement for smooth curved paths
            var directions = new (int dx, int dy)[] 
            {
                (0, 1),   // Right
                (0, -1),  // Left
                (1, 0),   // Down
                (-1, 0),  // Up
                (1, 1),   // Down-Right (Diagonal)
                (1, -1),  // Down-Left (Diagonal)
                (-1, 1),  // Up-Right (Diagonal)
                (-1, -1)  // Up-Left (Diagonal)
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

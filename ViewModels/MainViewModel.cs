using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using MetroRouteSim.Visual.Algorithms;
using MetroRouteSim.Visual.Models;
using Avalonia.Threading;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MetroRouteSim.Visual.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly Dijkstra _dijkstra;
        private readonly AStar _aStar;
        private Node? _startNode;
        private Node? _endNode;
        private bool _isRunning;
        private int _rows = 20;
        private int _cols = 20;
        private Node[,]? _grid; // Store grid reference

        public ObservableCollection<Node> GridNodes { get; } = new();
        
        // Path points for smooth polyline rendering (relative 0-1 coordinates)
        public ObservableCollection<Avalonia.Point> PathPoints { get; } = new();

        public bool IsRunning
        {
            get => _isRunning;
            set => SetProperty(ref _isRunning, value);
        }

        public List<string> Algorithms { get; } = new() { "Dijkstra", "A* (Euclidean)" };
        
        private string _selectedAlgorithm = "Dijkstra";
        public string SelectedAlgorithm
        {
            get => _selectedAlgorithm;
            set => SetProperty(ref _selectedAlgorithm, value);
        }

        private int _visualizationSpeed = 20;
        public int VisualizationSpeed
        {
            get => _visualizationSpeed;
            set => SetProperty(ref _visualizationSpeed, value);
        }

        public MainViewModel()
        {
            _dijkstra = new Dijkstra();
            _aStar = new AStar();
            Task.Run(InitializeGridFromMap);
        }

        private async Task InitializeGridFromMap()
        {
            GridNodes.Clear();
            
            // Map dimensions - higher resolution for street details
            // Istanbul shape is roughly rectangular-ish wide. 
            // Increasing resolution significantly for better visual fidelity.
            // Using 240x200 to match View update
            _cols = 240; 
            _rows = 200;

            // Initialize 2D array
            _grid = new Node[_rows, _cols];
            var dGrid = _grid;

            try 
            {
                // Load image using AssetLoader (embedded resource)
                var uri = new Uri("avares://MetroRouteSim.Visual/Assets/istanbul_roads.png");
                using (var stream = Avalonia.Platform.AssetLoader.Open(uri))
                using (var image = await SixLabors.ImageSharp.Image.LoadAsync<SixLabors.ImageSharp.PixelFormats.Rgba32>(stream))
                {
                    // Resize image to grid dimensions to sample pixels
                    // We use NearestNeighbor to preserve sharp road lines if possible, but bicubic is fine for downsampling high-res source
                    image.Mutate(x => x.Resize(_cols, _rows));

                    await Dispatcher.UIThread.InvokeAsync(() => 
                    {
                        GridNodes.Clear();
                        for (int x = 0; x < _rows; x++) // Visual Y is row index
                        {
                            for (int y = 0; y < _cols; y++) // Visual X is col index
                            {
                                var pixel = image[y, x]; // Image sharp indexer is [x, y] (col, row)
                                
                                // Logic Inverted/Specific:
                                // Istanbul Map: Black background, White roads.
                                // We want to walk on ROADS (White).
                                // So if pixel is Bright (White) -> Empty (Walkable).
                                // If pixel is Dark (Black) -> Wall (Obstacle).
                                
                                bool isRoad = pixel.R > 100; // Threshold for road

                                var node = new Node(x, y);
                                node.Type = isRoad ? NodeType.Empty : NodeType.Wall;
                                
                                dGrid[x, y] = node;
                                GridNodes.Add(node);
                            }
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading map: {ex.Message}");
                 await Dispatcher.UIThread.InvokeAsync(() => InitializeGridRandom(dGrid));
            }

            // Pick smart connected endpoints - ONLY if we don't have them set manually effectively?
            // Actually, for "New Route" we might want random.
            // But if user clicks, we overwrite.
            await Dispatcher.UIThread.InvokeAsync(() => GenerateConnectedEndpoints(dGrid));
        }

        public void HandleMapClick(double relativeX, double relativeY, bool isRightClick)
        {
            if (IsRunning || _grid == null) return;

            // relativeX is Horizontal (Col/Y), relativeY is Vertical (Row/X)
            int col = (int)(relativeX * _cols);
            int row = (int)(relativeY * _rows);

            // Clamp
            col = Math.Clamp(col, 0, _cols - 1);
            row = Math.Clamp(row, 0, _rows - 1);

            var node = _grid[row, col];
            
            if (node.Type == NodeType.Wall) return; // Don't click on walls

            if (!isRightClick)
            {
                // Left Click = Set Start
                SetStartNode(node);
            }
            else
            {
                // Right Click = Set End
                SetEndNode(node);
            }
        }

        private void SetStartNode(Node node)
        {
            if (_startNode != null)
            {
                _startNode.Type = NodeType.Empty; // Reset old start
            }
            
            _startNode = node;
            _startNode.Type = NodeType.Start;
            
            // If we overwrite End, clear End
            if (_endNode == _startNode) _endNode = null;
        }

        private void SetEndNode(Node node)
        {
            if (_endNode != null)
            {
                _endNode.Type = NodeType.Empty; // Reset old end
            }

            _endNode = node;
            _endNode.Type = NodeType.End;

            // If we overwrite Start, clear Start
            if (_startNode == _endNode) _startNode = null;
        }

        private void GenerateConnectedEndpoints(Node[,] grid)
        {
             var rnd = new Random();
             var allTraversable = GridNodes.Where(n => n.Type == NodeType.Empty).ToList();

             if (allTraversable.Count < 2) return;

             // Try to find a good start/end pair
             // Attempt up to 10 times to find a start node with enough reach
             for (int i = 0; i < 10; i++) 
             {
                 _startNode = allTraversable[rnd.Next(allTraversable.Count)];
                 
                 // Run BFS to find all reachable nodes from this start
                 var reachable = GetReachableNodes(_startNode, grid);

                 // If we have enough nodes for a meaningful path
                 if (reachable.Count > 50) 
                 {
                     _startNode.Type = NodeType.Start;

                     // Pick an end node that is "local" but not too close
                     // Filter reachable nodes by distance
                     var candidateEnds = reachable.Where(n => 
                     {
                         var dist = Math.Abs(n.X - _startNode.X) + Math.Abs(n.Y - _startNode.Y);
                         return dist > 15 && dist < 60; // Local search radius
                     }).ToList();

                     if (candidateEnds.Count > 0)
                     {
                         _endNode = candidateEnds[rnd.Next(candidateEnds.Count)];
                     }
                     else
                     {
                         // Fallback to any reachable if local constraints fail
                         _endNode = reachable[rnd.Next(reachable.Count)];
                     }
                     
                     
                     _endNode.Type = NodeType.End;
                     
                     // DISABLED ZOOM as per user request
                     // CalculateAutoZoom();
                     ZoomScale = 1.0; // Reset to default
                     return;
                 }
             }
        }

        private List<Node> GetReachableNodes(Node start, Node[,] grid)
        {
            var reachable = new List<Node>();
            var q = new Queue<Node>();
            var visited = new HashSet<Node>();
            
            q.Enqueue(start);
            visited.Add(start);

            while (q.Count > 0)
            {
                var current = q.Dequeue();
                if (current != start) reachable.Add(current);

                foreach (var neighbor in GetNeighbors(current, grid))
                {
                    if (!visited.Contains(neighbor) && neighbor.Type == NodeType.Empty)
                    {
                        visited.Add(neighbor);
                        q.Enqueue(neighbor);
                    }
                }
            }
            return reachable;
        }

        private IEnumerable<Node> GetNeighbors(Node center, Node[,] grid)
        {
            // 8-directional movement for smooth curves
            var directions = new (int dx, int dy)[] 
            { 
                (0, 1), (0, -1), (1, 0), (-1, 0),  // Cardinal
                (1, 1), (1, -1), (-1, 1), (-1, -1) // Diagonal
            };
            foreach (var (dx, dy) in directions)
            {
                int nx = center.X + dx;
                int ny = center.Y + dy;
                if (nx >= 0 && nx < _rows && ny >= 0 && ny < _cols)
                {
                    yield return grid[nx, ny];
                }
            }
        }

        // Zooom Properties
        private double _zoomScale = 1.0;
        private double _transX = 0;
        private double _transY = 0;

        public double ZoomScale 
        { 
            get => _zoomScale; 
            set => SetProperty(ref _zoomScale, value); 
        }

        public double TransX 
        { 
            get => _transX; 
            set => SetProperty(ref _transX, value); 
        }

        public double TransY 
        { 
            get => _transY; 
            set => SetProperty(ref _transY, value); 
        }

        public void CalculateAutoZoom()
        {
            // Zoom Disabled by User Request
            ZoomScale = 1.0;
        }

        private Avalonia.Point _zoomOrigin = new(0.5, 0.5);
        public Avalonia.Point ZoomOrigin
        { 
            get => _zoomOrigin; 
            set => SetProperty(ref _zoomOrigin, value); 
        }

        private void InitializeGridRandom(Node[,] grid)
        {
             GridNodes.Clear();
             // Default small grid fallback
             _rows = 20; _cols = 20;
             grid = new Node[_rows, _cols]; 
             
             // Simplification: Reuse old logic but adapted
            for (int x = 0; x < _rows; x++)
            {
                for (int y = 0; y < _cols; y++)
                {
                    var node = new Node(x, y);
                    GridNodes.Add(node);
                }
            }
        }

        [RelayCommand]
        private async Task Start()
        {
            if (IsRunning || _startNode == null || _endNode == null) return;

            IsRunning = true;
            
            // Re-build 2D array from flat list for algorithm
            // (Assuming fixed size, we can index directly or reconstruction)
            // Use existing _grid if available 
            var grid = _grid ?? new Node[_rows, _cols];
            if (_grid == null) 
            {
                // Fallback reconstruction if _grid was lost (shouldn't happen)
                 foreach (var node in GridNodes) grid[node.X, node.Y] = node;
            }

            foreach (var node in GridNodes)
            {
                grid[node.X, node.Y] = node;
                // Reset visited/distance but keep walls if we had them (not implemented yet)
                if (node.Type != NodeType.Start && node.Type != NodeType.End && node.Type != NodeType.Wall)
                {
                    node.Type = NodeType.Empty;
                }
                node.IsVisited = false;
                node.Distance = int.MaxValue;
                node.Parent = null;
            }
            // Ensure start distance is reset in algo
            
            await Task.Run(async () =>
            {
                List<Node> path;
                
                var callback = new Action<Node>((n) => 
                {
                   Dispatcher.UIThread.InvokeAsync(() => { });
                });

                int delay = VisualizationSpeed;

                if (SelectedAlgorithm.StartsWith("A*"))
                {
                    path = await _aStar.FindPathAsync(
                        _startNode, _endNode, grid, _rows, _cols, callback, delayMs: delay);
                }
                else
                {
                    path = await _dijkstra.FindPathAsync(
                         _startNode, _endNode, grid, _rows, _cols, callback, delayMs: delay);
                }

                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    PathPoints.Clear();
                    if (path.Count > 0)
                    {
                        foreach (var node in path)
                        {
                            double relX = (double)node.Y / _cols; // Y is column = horizontal
                            double relY = (double)node.X / _rows; // X is row = vertical
                            PathPoints.Add(new Avalonia.Point(relX, relY));
                        }
                    }
                    IsRunning = false;
                });
            });
        }

        [RelayCommand]
        private void Reset()
        {
            if (IsRunning) return;
            GridNodes.Clear();
            PathPoints.Clear();
            Task.Run(InitializeGridFromMap);
        }
    }
}

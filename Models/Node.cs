using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MetroRouteSim.Visual.Models
{
    public enum NodeType
    {
        Empty,
        Start,
        End,
        Wall,
        Path,
        Visited,
        Queued // Optional: for showing nodes in queue
    }

    public class Node : INotifyPropertyChanged
    {
        private NodeType _type;
        private int _distance;
        private bool _isVisited;

        public int X { get; }
        public int Y { get; }

        public NodeType Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Distance
        {
            get => _distance;
            set
            {
                if (_distance != value)
                {
                    _distance = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsVisited
        {
            get => _isVisited;
            set
            {
                if (_isVisited != value)
                {
                    _isVisited = value;
                    OnPropertyChanged();
                }
            }
        }

        public Node? Parent { get; set; }

        public Node(int x, int y)
        {
            X = x;
            Y = y;
            Type = NodeType.Empty;
            Distance = int.MaxValue;
            IsVisited = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

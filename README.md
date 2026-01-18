# 🗺️ MetroRouteSim.Visual

A premium **Dijkstra pathfinding visualization** application built with **Avalonia UI** and **.NET 8**. Watch the algorithm explore Istanbul's road network in real-time with stunning neon visuals and smooth animations.

![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![Avalonia UI](https://img.shields.io/badge/Avalonia-11.3-blue)
![License](https://img.shields.io/badge/License-MIT-green)

---

## ✨ Features

### 🎯 Smart Pathfinding
- **Dijkstra's Algorithm** with real-time visualization
- **8-directional movement** (cardinal + diagonal) for smooth curved paths
- **Guaranteed connectivity** - Start/End points are always reachable (BFS pre-check)
- **Local search** - End points within realistic distance range (15-60 units)

### 🎨 Premium Visual Design
- **Neon Cyberpunk palette** with vibrant colors
- **Smooth polyline paths** drawn on Canvas overlay (not blocky grid cells)
- **Fluid animations** with color transitions
- **Cinematic vignette** for depth
- **Modern UI** with gradient buttons and hover effects

### 🗺️ Istanbul Road Network
- Based on real Istanbul street map data
- 240x200 grid resolution for detailed road following
- Dark theme with semi-transparent map overlay

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Installation

```bash
# Clone the repository
git clone https://github.com/YOUR_USERNAME/MetroRouteSim.Visual.git

# Navigate to project directory
cd MetroRouteSim.Visual

# Run the application
dotnet run
```

---

## 🎮 Usage

1. **Launch the app** - The map loads automatically with random Start (🟢) and End (🟣) points
2. **Click "START"** - Watch the Dijkstra algorithm explore the road network
3. **Observe the visualization:**
   - 🔵 **Cyan cells** = Algorithm exploration (visited nodes)
   - 🟡 **Yellow line** = Final shortest path
4. **Click "NEW ROUTE"** - Generate new random endpoints

---

## 🏗️ Architecture

```
MetroRouteSim.Visual/
├── 📁 Algorithms/
│   └── Dijkstra.cs          # Core pathfinding algorithm
├── 📁 Assets/
│   └── istanbul_roads.png   # Road network map
├── 📁 Converters/
│   └── NodeTypeToBrushConverter.cs  # Color mapping
├── 📁 Models/
│   └── Node.cs              # Grid node representation
├── 📁 ViewModels/
│   ├── MainViewModel.cs     # Application logic & state
│   └── ViewModelBase.cs     # MVVM base class
├── 📁 Views/
│   ├── MainView.axaml       # Main UI layout
│   └── MainView.axaml.cs    # Polyline drawing logic
├── App.axaml                # Theme & global styles
├── App.axaml.cs             # Application entry
└── MainWindow.axaml         # Window container
```

### Design Patterns
- **MVVM** (Model-View-ViewModel) architecture
- **ObservableCollection** for reactive UI updates
- **INotifyPropertyChanged** for property bindings
- **RelayCommand** for button actions

---

## 🎨 Color Scheme

| Element | Color | Hex |
|---------|-------|-----|
| Start Node | Neon Green | `#39FF14` |
| End Node | Neon Magenta | `#FF00FF` |
| Visited Nodes | Neon Cyan | `#00F0FF` |
| Final Path | Cyber Yellow | `#FFE600` |
| Background | Space Dark | `#0A0A12` |

---

## ⚙️ Technical Details

### Algorithm
- **Dijkstra's Shortest Path** with priority queue
- **8-directional movement** for curved road following
- **BFS pre-check** ensures endpoint connectivity
- **Visualization delay**: 20ms per step

### Grid System
- **Resolution**: 240 columns × 200 rows
- **Cell mapping**: White pixels (road) → Walkable, Black pixels → Wall
- **Path rendering**: Canvas with Polyline (4px stroke)

### Dependencies
- `Avalonia` 11.3.11
- `Avalonia.Desktop` 11.3.11
- `Avalonia.Themes.Fluent` 11.3.11
- `CommunityToolkit.Mvvm` 8.4.0
- `SixLabors.ImageSharp` 3.1.12

---

## 📸 Screenshots

*Run the application to see the visualization in action!*

---

## 🛠️ Development

### Build
```bash
dotnet build
```

### Run in Debug Mode
```bash
dotnet run
```

### Publish (Release)
```bash
dotnet publish -c Release
```

---

## 📄 License

This project is licensed under the MIT License.

---

## 🙏 Acknowledgments

- Map data inspired by Istanbul road network
- Built with [Avalonia UI](https://avaloniaui.net/)
- Icons and visual design inspired by modern Cyberpunk aesthetics

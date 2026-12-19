**Quadcopter Waypoint Navigation System**

A Unity-based autonomous quadcopter simulation that demonstrates waypoint-based navigation, controlled flight movement, hovering, and automated landing.

**Project Overview**

This project was developed as a technical assessment for a Unity Developer Intern position. The objective is to simulate a quadcopter that takes off, navigates through four user-placed waypoints in sequence, hovers at each waypoint for exactly 2 seconds, and safely returns to its starting position to land.

The project focuses on flight behaviour, modular C# architecture, waypoint interaction, and visual feedback.

**Key Features**

- **Autonomous Flight:** Automatic takeoff, waypoint navigation, return, and landing.
- **Four-Waypoint Navigation:** Users can place and arrange exactly four waypoints.
- **Sequential Navigation:** The drone visits all four waypoints in the correct order.
- **Precision Hovering:** Maintains a 2-second hover at every waypoint.
- **Smooth Movement:** Acceleration and deceleration for controlled flight.
- **Dynamic Rotation:** Drone faces its movement direction.
- **Flight Tilt:** Visual pitch and banking during movement and turns.
- **Propeller Animation:** Propellers rotate during flight and stop after landing.
- **Flight Path Visualization:** Displays the planned route and actual flight trajectory.
- **Mission HUD:** Displays waypoint progress, mission status, current target, and flight status.
- **Mission Reset:** Allows the user to reset the completed mission and place waypoints again.
- **Cinematic Camera:** Smooth camera following using Cinemachine.

**Mission Workflow**

1. Place four waypoints.
2. Start the mission automatically after all four waypoints are placed.
3. Drone propellers start rotating.
4. Drone takes off to the configured flight altitude.
5. Drone navigates through waypoints sequentially.
6. Drone hovers for 2 seconds at each waypoint.
7. Drone returns to its starting X/Z position.
8. Drone lands at its original altitude.
9. Propellers stop and the mission is marked complete.

**Technical Implementation**

| Component | Responsibility |
|---|---|
| `DroneController` | Movement, acceleration, deceleration, rotation, takeoff, and landing |
| `MissionManager` | Mission sequence and state management |
| `WaypointManager` | Waypoint placement, selection, and management |
| `WaypointVisualController` | Waypoint visual states |
| `WaypointLabelBillboard` | Keeps waypoint labels facing the camera |
| `DroneTiltController` | Visual pitch and banking |
| `PropellerController` | Propeller rotation |
| `FlightPathVisualizer` | Planned route and actual flight trail |
| `MissionHUDController` | Mission status and progress UI |

**Mathematics Used**

The project uses fundamental mathematics and Unity's vector and quaternion operations to produce controlled drone movement.

**1. Distance and Direction**

The direction towards a target is calculated using:

`Direction = Target Position - Current Position`

**2. Acceleration and Deceleration**

`Mathf.MoveTowards()` gradually adjusts the drone's current movement speed towards its target speed.

**3. Stopping Distance**

The stopping speed is calculated using the kinematic relationship:

`v = √(2 × a × d)`

Where:

- `v` = allowable speed
- `a` = deceleration
- `d` = remaining distance

**4. Smooth Rotation**

`Quaternion.RotateTowards()` smoothly rotates the drone towards its movement direction.

**5. Smooth Visual Tilt**

`Quaternion.Slerp()` interpolates between rotations to create smooth visual transitions.

**Technology Stack**

- **Game Engine:** Unity 6.3
- **Programming Language:** C#
- **Rendering:** Universal Render Pipeline (URP)
- **Camera System:** Cinemachine 3
- **3D Modelling:** Autodesk Maya
- **Version Control:** Git and GitHub

**Project Structure**

```text
Quadcopter-Waypoint-Mission/
│
├── Assets/
│   ├── _Project/
│   │   ├── Art/
│   │   ├── materials/
│   │   ├── prefabs/
│   │   ├── scene/
│   │   └── scripts/
│   │
│   ├── Settings/
│   └── TextMesh Pro/
│
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

**Getting Started**

**Requirements**

- Unity 6.3 or compatible later version.
- Git (optional, for cloning the repository).

**Installation**

1. Clone the repository:

```bash
git clone https://github.com/bhanuprasad620/Quadcopter-Waypoint-Mission.git
```

2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Select the cloned project folder.
5. Open the project using Unity 6.3.
6. Open the `Quadcopter` scene located in `Assets/_Project/scene/`.
7. Enter Play Mode and place four waypoints to begin the mission.

**Testing and Validation**

The following behaviours were tested in Unity Play Mode:

- Smooth takeoff.
- Correct waypoint sequence (1 → 4).
- 2-second hover at every waypoint.
- Drone orientation towards its travel direction.
- Return to original X/Z position.
- Landing at original altitude.
- Propellers stop after landing.

**Demo**

**Screen Recording:** [Watch Quadcopter Waypoint Navigation Demo](https://drive.google.com/file/d/1lQc-UhzTDpBrqAu9Sj-IGsmnATXUDr0l/view?usp=sharing)

## Screenshots

### Waypoint Setup
![Waypoint Setup](Screenshot%202026-12-19%20171321.png)

### Mission Completed
![Mission Completed](Screenshot%202026-12-19%20171428.png)

### Mission Reset
![Mission Reset](Screenshot%202026-12-19%20171441.png)

### Waypoint Navigation
![Waypoint Navigation](Screenshot%202026-12-19%20171506.png)


**Developer**

**Bhanu Prasad Golla**

Unity Developer | Game Development

GitHub: https://github.com/bhanuprasad620

---

*Developed as a Unity Developer Intern technical assessment project.*

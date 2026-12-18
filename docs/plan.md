# Plan

## Flow

1. Create a robot with position and direction.
2. Read commands from a text file.
3. Move/turn the robot based on valid commands.
4. Ignore invalid commands and save a report to a file.

## Classes

- **Program** – starts the app and runs missions
- **Robot** – stores position, direction, and info
- **RobotCommand** – holds a parsed command and whether it's valid
- **RobotService** – handles file reading, movement, and report writing

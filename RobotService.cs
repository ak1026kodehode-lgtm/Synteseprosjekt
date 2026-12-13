class RobotService
{
    private int x_position = 0;
    private int y_position = 0;
    private string direction = "NORTH";

    private int commandCount = 0;
    private int validCount = 0;
    private int invalidCount = 0;
    private int moveCount = 0;
    private bool invalidCommands;

    public void InstructRobot(Robot robot)  // TODO: error control should happen here
    {
        string missionFile = "./mission.txt";

        if (File.Exists(missionFile))
        {
            string[] lines = File.ReadAllLines(missionFile);

            var commands = new List<string>();

            foreach (string line in lines)
            {
                commands.Add(line);
            }

            foreach (string command in commands)
            {
                MoveRobot(robot, command);
                commandCount++;
            }

            EndReport(robot);
        }
        else
        {
            // TODO: create new file if not exist
            Console.WriteLine($"Error: {missionFile} don't exist. Abort!");
        }
    }

    public void MoveRobot(Robot robot, string movement)
    {
        string[] parts = movement.Split(' ');

        string movementKey = "";
        int movementValue = 0;

        if (parts[0] == "MOVE")
        {
            movementKey = parts[0];

            if (int.TryParse(parts[1], out int number))
            {
                movementValue = number;
                validCount++;
            }
            else
            {
                Console.WriteLine("Error: MOVE require an INT value");
                invalidCount++;
                invalidCommands = true;
            }
        }

        if (movementKey == "MOVE")
        {
            if (string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine($"Error: MOVE has invalid value");
                invalidCount++;
                invalidCommands = true;
            }
            
            switch (direction)
            {
                case "NORTH":
                {
                    y_position += movementValue;
                    break;
                }
                case "EAST":
                {
                    x_position += movementValue;
                    break;
                }
                case "SOUTH":
                {
                    y_position -= movementValue;
                    break;
                }
                case "WEST":
                {
                    y_position -= movementValue;
                    break;
                }
            }

            validCount++;
            moveCount++;
        }

        if (movement == "TURN LEFT")
        {
            switch (direction)
            {
                case "NORTH":
                {
                    direction = "EAST";
                    break;
                }
                case "EAST":
                {
                    direction = "SOUTH";
                    break;
                }
                case "SOUTH":
                {
                    direction = "WEST";
                    break;
                }
                case "WEST":
                {
                    direction = "NORTH";
                    break;
                }
            }
            
            validCount++;
        }
        else if (movement == "TURN RIGHT")
        {
            switch (direction)
            {
                case "NORTH":
                {
                    direction = "WEST";
                    break;
                }
                case "WEST":
                {
                    direction = "SOUTH";
                    break;
                }
                case "SOUTH":
                {
                    direction = "EAST";
                    break;
                }
                case "EAST":
                {
                    direction = "NORTH";
                    break;
                }
            }

            validCount++;
        }
        else if (movement == "REPORT")
        {
            Console.WriteLine($"{robot.Name} is at map coordinates - X: {x_position}, Y: {y_position} ");
            Console.WriteLine($"Robot is facing {direction}");
            validCount++;
        }
        else
        {
            if (movement != "MOVE 1" && movement != "MOVE 2" && movement != "MOVE 3")   // TODO: should be done in cleaner way
            {
                Console.WriteLine($"Unknown command: {movement}");
                invalidCount++;
            }
        }
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }

    public void EndReport(Robot robot)
    {
        Console.WriteLine($"Report:\nCommands used: {commandCount}\nValid Commands: {validCount}\nInvalid Commands: {invalidCount}\nMove Commands: {moveCount}\nHas Invalid Commands: {(invalidCommands ? "Yes" : "No")}");

        string reportFile = "./mission-report.txt";

        if (File.Exists(reportFile))
        {
            string[] lines = File.ReadAllLines(reportFile);

            File.WriteAllText(reportFile, $"Robot:\n \nLast Position:\nX: {x_position}\nY: {y_position}\n \nCommands Stastics:\nCommands used: {commandCount}\nValid Commands: {validCount}\nInvalid Commands: {invalidCount}\nMove Commands: {moveCount}\nHas Invalid Commands: {(invalidCommands ? "Yes" : "No")}\n");
        }
    }
}
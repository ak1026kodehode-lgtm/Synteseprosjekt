class RobotService
{
    private int x_position = 0;
    private int y_position = 0;
    private string direction = "NORTH";
    private int commandCount = 0;
    private int validCommands = 0;
    private int invalidCommands = 0;

    public void InstructRobot(Robot robot)
    {
        string MissionFile = "./mission.txt";

        if (File.Exists(MissionFile))
        {
            Console.WriteLine();

            string[] lines = File.ReadAllLines(MissionFile);

            var commands = new List<string>();

            foreach (string line in lines)
            {
                commands.Add(line);
            }

            foreach (string command in commands)
            {
                MoveRobot(robot, command);
            }
        }
        else
        {
            // TODO: create new file if not exist
            Console.WriteLine($"Error: {MissionFile} don't exist. Abort!");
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
            }
            else
            {
                Console.WriteLine("Error: MOVE require an INT value");
            }
        }

        if (movementKey == "MOVE")
        {
            if (string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine($"Error: MOVE has invalid value");
                return;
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
        }
        else if (movement == "REPORT")
        {
            Console.WriteLine($"{robot.Name} is at map coordinates - X: {x_position}, Y: {y_position} ");
            Console.WriteLine($"Robot is facing {direction}");
        }
        else
        {
            if (movement != "MOVE 1" && movement != "MOVE 2" && movement != "MOVE 3")   // TODO: should be done in cleaner way
            {
                Console.WriteLine($"Unknown command: {movement}");
            }
        }
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }

    public void EndReport(Robot robot)
    {
        Console.WriteLine($"Commands used: 0, Valid Commands: 0, Invalid Commands: 9000");
    }
}
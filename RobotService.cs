class RobotService
{
    private int x_position = 0;
    private int y_position = 0;
    private string direction = "NORTH";

    public void InstructRobot(Robot robot)
    {
        string MissionFile = "./mission.txt";

        if (File.Exists(MissionFile))
        {
            Console.WriteLine();

            string[] lines = File.ReadAllLines(MissionFile);

            foreach (string line in lines)
            {
                MoveRobot(robot, line);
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
            movementValue = int.Parse(parts[1]);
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

            Console.WriteLine($"{robot.Name} has moved {parts[1]} units");
            Console.WriteLine($"{robot.Name} is at map coordinates - X: {x_position}, Y: {y_position}");
        }

        if (movement == "TURN LEFT")
        {
            Console.WriteLine("Moved Left");
            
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

            Console.WriteLine($"Robot is facing {direction}");
        }
        else if (movement == "TURN RIGHT")
        {
            Console.WriteLine("Moved Right");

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

            Console.WriteLine($"Robot is facing {direction}");
        }
        else if (movement == "REPORT")
        {
            Console.WriteLine($"Report");
        }
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }
}
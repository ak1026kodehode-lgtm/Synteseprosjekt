class RobotService
{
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

        if (parts[0] == $"MOVE")
        {
            if (string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine($"Error: MOVE has invalid value");
                return;
            }

            Console.WriteLine($"{robot.Name} has moved {parts[1]} units");
        }
        else if (movement == "TURN LEFT")
        {
            Console.WriteLine("Moved left");
        }
        else if (movement == "TURN RIGHT")
        {
            Console.WriteLine("Moved right");
        }
        else if (movement == "REPORT")
        {
            Console.WriteLine($"Report");
        }
        else
        {
            Console.WriteLine($"Error: No such move as {movement}");
        }
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }
}
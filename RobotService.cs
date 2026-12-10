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
                Console.WriteLine(line);
            }
        }
        else
        {
            // TODO: create new file if not exist
            Console.WriteLine($"Error: {MissionFile} don't exist.");
        }
    }

    public void MoveRobot(Robot robot, string movements)
    {
        
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }
}
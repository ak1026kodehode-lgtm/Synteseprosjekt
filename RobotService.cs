class RobotService
{
    public void InstructRobot(Robot robot)
    {
        string MissionFile = "mission.txt";

        if (File.Exists(MissionFile))
        {
            Console.WriteLine();

            /*foreach (string line in actions)
            {
                
            }*/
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

    public string InfoRobot(Robot robot)
    {
        return "";
    }
}
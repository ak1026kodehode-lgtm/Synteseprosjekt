namespace Synteseprojekt;

class Program
{
    static void Main(string[] args)
    {
        Robot robot1 = new Robot
        {
            Name = "UNIT-01",
            Model = "Atlas",
            Color = "Black"
        };

        Robot robot2 = new Robot
        {
            Name = "UNIT-02",
            Model = "Scout",
            Color = "White"
        };

        RobotService robotService = new RobotService();

        robotService.InfoRobot(robot1);
        robotService.InstructRobot(robot1, "missions/unit01-mission.txt");

        robotService.InfoRobot(robot2);
        robotService.InstructRobot(robot1, "missions/unit02-mission.txt");
    }
}
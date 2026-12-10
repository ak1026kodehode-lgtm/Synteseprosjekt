namespace Synteseprojekt;

class Program
{
    static void Main(string[] args)
    {
        Robot robot = new Robot();
        robot.Name = "UNIT-01";
        robot.Model = "Atlas";
        robot.Color = "Black";

        RobotService robotService = new RobotService();

        robotService.InstructRobot(robot);

        robotService.InfoRobot(robot);
    }
}
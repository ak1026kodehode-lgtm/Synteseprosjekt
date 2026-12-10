namespace Synteseprojekt;

class Program
{
    static string MissionFile = "mission.txt";

    static int x_position = 0;
    static int y_position = 0;
    static string direction = "NORTH";

    static void Main(string[] args)
    {
        Robot robot = new Robot() ;
        robot.Name = "UNIT-01";
        robot.Model = "Atlas";
        robot.Color = "Black";

        Console.WriteLine($"File: {MissionFile}");
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
        Console.WriteLine($"Robot | X: {x_position}, Y: {y_position}, Dir: {direction}");
    }
}
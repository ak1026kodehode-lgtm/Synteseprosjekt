class RobotService
{
    public void InstructRobot(Robot robot, string missionFile = "missions/mission.txt", string? reportFile = null)
    {
        reportFile ??= Path.ChangeExtension(missionFile, null) + "-report.txt";

        try
        {
            if (!File.Exists(missionFile))
            {
                File.WriteAllText(missionFile, string.Empty);
                Console.WriteLine($"Created missing {missionFile}.");
            }
            string[] lines = File.ReadAllLines(missionFile);
            var commands = new List<RobotCommand>();

            foreach (string line in lines)
            {
                commands.Add(ParseCommand(line));
            }

            foreach (RobotCommand command in commands)
            {
                if (command.IsValid)
                {
                    MoveRobot(robot, command);
                }
            }

            var invalidCommandLines = commands
                .Where(c => !c.IsValid)
                .Select(c => c.RawLine)
                .ToList();

            int totalCommands = commands.Count;
            int validCommands = commands.Count(c => c.IsValid);
            int invalidCommandCount = invalidCommandLines.Count;
            int moveCommands = commands.Count(c => c.IsValid && c.Type == "MOVE");
            bool hasInvalidCommands = invalidCommandLines.Any();

            EndReport(robot, reportFile, totalCommands, validCommands, invalidCommandCount, moveCommands, hasInvalidCommands, invalidCommandLines);
        }
        catch (Exception ex) 
        {
            Console.WriteLine($"Error handling mission: {ex.Message}");
        }
    }

    public void MoveRobot(Robot robot, RobotCommand command)
    {
        int steps = command.Steps ?? 0;

    switch (command.Type)
    {
        case "MOVE":
            switch (robot.Direction)
            {
                case "NORTH":
                    robot.Y += steps;
                    break;
                case "EAST":
                    robot.X += steps;
                    break;
                case "SOUTH":
                    robot.Y -= steps;
                    break;
                case "WEST":
                    robot.X -= steps;
                    break;
            }
            break;

        case "TURN LEFT":
            robot.Direction = robot.Direction switch
            {
                "NORTH" => "WEST",
                "WEST" => "SOUTH",
                "SOUTH" => "EAST",
                "EAST" => "NORTH",
                _ => robot.Direction
            };
            break;

        case "TURN RIGHT":
            robot.Direction = robot.Direction switch
            {
                "NORTH" => "EAST",
                "EAST" => "SOUTH",
                "SOUTH" => "WEST",
                "WEST" => "NORTH",
                _ => robot.Direction
            };
            break;

        case "REPORT":
            Console.WriteLine($"{robot.Name} is at map coordinates - X: {robot.X}, Y: {robot.Y}");
            Console.WriteLine($"Robot is facing {robot.Direction}");
            break;

        case "RESET":
            robot.X = 0;
            robot.Y = 0;
            robot.Direction = "NORTH";
            break;
        }
    }

    private RobotCommand ParseCommand(string line)
    {
        string trimmed = line.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return new RobotCommand { IsValid = false, RawLine = line };
        }

        string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts[0] == "MOVE")
        {
            if (parts.Length == 2 && int.TryParse(parts[1], out int steps))
            {
                return new RobotCommand { Type = "MOVE", Steps = steps, IsValid = true, RawLine = line };
            }

            return new RobotCommand { Type = "MOVE", IsValid = false, RawLine = line };
        }

        if (trimmed == "TURN LEFT" || trimmed == "TURN RIGHT" || trimmed == "REPORT" || trimmed == "RESET")
        {
            return new RobotCommand { Type = trimmed, IsValid = true, RawLine = line };
        }

        return new RobotCommand { Type = parts[0], IsValid = false, RawLine = line };
    }

    public void InfoRobot(Robot robot)
    {
        Console.WriteLine($"Robot | Name: {robot.Name}, Model: {robot.Model}, Color: {robot.Color}");
    }

    public void EndReport(Robot robot, string reportFile, int totalCommands, int validCommands, int invalidCommandCount, int moveCommands, bool hasInvalidCommands, List<string> invalidCommandLines)
    {
        string invalidListText = invalidCommandLines.Count > 0
            ? string.Join(Environment.NewLine, invalidCommandLines)
            : "None";

        string reportText =
            $"Robot: {robot.Name}\n\n" +
            $"Last Position:\nX: {robot.X}\nY: {robot.Y}\nDirection: {robot.Direction}\n\n" +
            $"Commands Statistics:\nCommands used: {totalCommands}\nValid Commands: {validCommands}\nInvalid Commands: {invalidCommandCount}\nMove Commands: {moveCommands}\nHas Invalid Commands: {(hasInvalidCommands ? "Yes" : "No")}\n\n" +
            $"Invalid Commands:\n{invalidListText}\n";

        Console.WriteLine(reportText);
        File.WriteAllText(reportFile, reportText);
    }
}
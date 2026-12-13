class RobotService
{
    private int x_position = 0;
    private int y_position = 0;
    private string direction = "NORTH";

    public void InstructRobot(Robot robot)  // TODO: error control should happen here
    {
        string missionFile = "./mission.txt";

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

            EndReport(robot, totalCommands, validCommands, invalidCommandCount, moveCommands, hasInvalidCommands, invalidCommandLines);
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
            switch (direction)
            {
                case "NORTH":
                    y_position += steps;
                    break;
                case "EAST":
                    x_position += steps;
                    break;
                case "SOUTH":
                    y_position -= steps;
                    break;
                case "WEST":
                    x_position -= steps;
                    break;
            }
            break;

        case "TURN LEFT":
            direction = direction switch
            {
                "NORTH" => "WEST",
                "WEST" => "SOUTH",
                "SOUTH" => "EAST",
                "EAST" => "NORTH",
                _ => direction
            };
            break;

        case "TURN RIGHT":
            direction = direction switch
            {
                "NORTH" => "EAST",
                "EAST" => "SOUTH",
                "SOUTH" => "WEST",
                "WEST" => "NORTH",
                _ => direction
            };
            break;

        case "REPORT":
            Console.WriteLine($"{robot.Name} is at map coordinates - X: {x_position}, Y: {y_position}");
            Console.WriteLine($"Robot is facing {direction}");
            break;

        case "RESET":
            x_position = 0;
            y_position = 0;
            direction = "NORTH";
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

    public void EndReport(Robot robot, int totalCommands, int validCommands, int invalidCommandCount, int moveCommands, bool hasInvalidCommands, List<string> invalidCommandLines)
    {
        string invalidListText = invalidCommandLines.Count > 0
            ? string.Join(Environment.NewLine, invalidCommandLines)
            : "None";

        string reportText =
            $"Robot: {robot.Name}\n\n" +
            $"Last Position:\nX: {x_position}\nY: {y_position}\nDirection: {direction}\n\n" +
            $"Commands Statistics:\nCommands used: {totalCommands}\nValid Commands: {validCommands}\nInvalid Commands: {invalidCommandCount}\nMove Commands: {moveCommands}\nHas Invalid Commands: {(hasInvalidCommands ? "Yes" : "No")}\n\n" +
            $"Invalid Commands:\n{invalidListText}\n";

        Console.WriteLine(reportText);
        File.WriteAllText("./mission-report.txt", reportText);
    }
}
class RobotCommand
{
    public string Type { get; init; } = "";
    public int? Steps { get; init; }
    public bool IsValid { get; init; }
    public string RawLine { get; init; } = "";
}
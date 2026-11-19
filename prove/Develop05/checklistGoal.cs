public class ChecklistGoal : Goal
{
    private int _target;
    private int _count;
    private int _bonus;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int target,
        int bonus,
        int count = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _count = count;
    }

    public override int RecordEvent()
    {
        if (_count >= _target)
        {
            return 0;
        }

        _count++;

        if (_count == _target)
        {
            return _points + _bonus;
        }

        return _points;
    }

    public override bool IsComplete()
    {
        return _count >= _target;
    }

    public override string GetStatus()
    {
        string mark = IsComplete() ? "[X]" : "[ ]";

        return $"{mark} {_name} ({_description}) -- Completed {_count}/{_target}";
    }

    public override string SaveString()
    {
        return $"ChecklistGoal|{_name}|{_description}|{_points}|{_target}|{_bonus}|{_count}";
    }
}
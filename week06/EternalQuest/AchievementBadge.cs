
public class AchievementBadge
{
    private string _name;
    private string _description;
    private bool _isUnlocked;

    public AchievementBadge(string name, string description)
    {
        _name = name;
        _description = description;
        _isUnlocked = false;
    }

    public void Unlock()
    {
        _isUnlocked = true;
    }

    public bool IsUnlocked()
    {
        return _isUnlocked;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public string GetDetailsString()
    {
        string status = _isUnlocked ? "[UNLOCKED]" : "[LOCKED]";

        return $"{status} {_name} - {_description}";
    }

    public string GetStringRepresentation()
    {
        return $"{_name}|{_description}|{_isUnlocked}";
    }
}

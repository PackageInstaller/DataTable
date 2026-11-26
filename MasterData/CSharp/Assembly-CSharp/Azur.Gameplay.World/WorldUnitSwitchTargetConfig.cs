namespace Azur.Gameplay.World;

public readonly struct WorldUnitSwitchTargetConfig(string switchGroupName, bool isAnd, bool lockAllSwitchAfterOn, string controllerName, string onStateName, string offStateName)
{
	public readonly string SwitchGroupName = switchGroupName;

	public readonly bool IsAnd = isAnd;

	public readonly bool LockAllSwitchAfterOn = lockAllSwitchAfterOn;

	public readonly string ControllerName = GetValueOrDefault(controllerName, "1");

	public readonly string OnStateName = GetValueOrDefault(onStateName, "On");

	public readonly string OffStateName = GetValueOrDefault(offStateName, "Off");

	public static bool TryParse(string value, out WorldUnitSwitchTargetConfig config)
	{
		config = default;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string[] array = value.Split(':');
		if (array.Length == 0 || string.IsNullOrWhiteSpace(array[0]))
		{
			return false;
		}
		config = new WorldUnitSwitchTargetConfig(array[0], array.Length <= 1 || array[1] == "1", array.Length > 2 && array[2] == "1", (array.Length > 3) ? array[3] : null, (array.Length > 4) ? array[4] : null, (array.Length > 5) ? array[5] : null);
		return true;
	}

	private static string GetValueOrDefault(string value, string defaultValue)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return defaultValue;
	}
}

namespace LunarConsolePlugin;

public struct CVarValueRange(float min, float max)
{
	public static readonly CVarValueRange Undefined = new CVarValueRange(float.NaN, float.NaN);

	public readonly float min = min;

	public readonly float max = max;

	public bool IsValid
	{
		get
		{
			if (!float.IsNaN(min))
			{
				return !float.IsNaN(max);
			}
			return false;
		}
	}
}

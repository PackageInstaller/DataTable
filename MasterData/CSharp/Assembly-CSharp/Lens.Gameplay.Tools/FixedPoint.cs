namespace Lens.Gameplay.Tools;

public static class FixedPoint
{
	public const float SCALE = 1024f;

	public static int FloatToFixed(float value)
	{
		return (int)(value * 1024f);
	}

	public static float FixedToFloat(int value)
	{
		return (float)value / 1024f;
	}
}

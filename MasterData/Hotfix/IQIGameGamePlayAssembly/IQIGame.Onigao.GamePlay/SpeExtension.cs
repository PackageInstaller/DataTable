namespace IQIGame.Onigao.GamePlay;

public static class SpeExtension
{
	public const float TimeScale = 1000f;

	public const long TimeScale_long = 1000L;

	public static float MillisecToSec(this int time)
	{
		return (float)time / 1000f;
	}

	public static int SecToMillisec(this float time)
	{
		return (int)(time * 1000f);
	}

	public static float CentimetreToMetre(this int value)
	{
		return (float)value / 100f;
	}

	public static int MillisecToSecTimestamp(this long time)
	{
		return (int)(time / 1000);
	}

	public static long SecToMilliTimestamp(this int time)
	{
		return (long)time * 1000L;
	}
}

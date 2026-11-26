namespace Lens.Gameplay.Story;

public static class BattleTimelineSpeedManager
{
	private static float s_speed = 1f;

	public static void SetSpeed(float speed)
	{
		s_speed = speed;
	}

	public static float GetSpeed()
	{
		return s_speed;
	}

	public static void Reset()
	{
		s_speed = 1f;
	}
}

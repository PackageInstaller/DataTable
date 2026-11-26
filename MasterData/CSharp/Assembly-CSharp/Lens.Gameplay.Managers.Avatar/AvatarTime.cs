using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class AvatarTime
{
	private static int frame = -10;

	private static float frameTime;

	public static float deltaTime;

	public static void ReportTimeSpendtThisFrameTicks(long ticks)
	{
		ReportTimeSpendtThisFrame((float)ticks / 10000000f);
	}

	public static void ReportTimeSpendtThisFrame(float seconds)
	{
		int frameCount = Time.frameCount;
		if (frame != frameCount)
		{
			frame++;
			deltaTime = Time.deltaTime + seconds;
			if (frame == frameCount)
			{
				deltaTime -= frameTime;
			}
			frame = Time.frameCount;
			frameTime = seconds;
		}
		else
		{
			frameTime += seconds;
			deltaTime += seconds;
		}
	}

	public static void ReportTimeSpendtThisFrameMS(int ms)
	{
		ReportTimeSpendtThisFrame((float)ms / 1000f);
	}
}

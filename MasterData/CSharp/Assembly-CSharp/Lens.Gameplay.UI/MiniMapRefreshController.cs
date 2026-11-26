using UnityEngine;

namespace Lens.Gameplay.UI;

public static class MiniMapRefreshController
{
	private static int s_refreshInterval = 1;

	private static int s_frameCountDown = 0;

	public static bool isThrottled => s_refreshInterval > 1;

	public static int refreshInterval => s_refreshInterval;

	public static void SetDegradeParam(int param)
	{
		int num = ((param > 0) ? Mathf.Max(1, 100 / param) : 0);
		if (s_refreshInterval != num)
		{
			s_refreshInterval = num;
			s_frameCountDown = 0;
		}
	}

	public static void RestoreFullFrame()
	{
		s_refreshInterval = 1;
		s_frameCountDown = 0;
	}

	public static bool ShouldSkipThisFrame()
	{
		if (s_refreshInterval == 0)
		{
			return true;
		}
		if (s_refreshInterval <= 1)
		{
			return false;
		}
		if (s_frameCountDown <= 0)
		{
			s_frameCountDown = s_refreshInterval;
			return false;
		}
		s_frameCountDown--;
		return true;
	}
}

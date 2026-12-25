using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public static class FpsHelper
{
	private static float m_averageFps = 30f;

	private static int m_averageTickCount = 0;

	private static float m_lastAverageTime;

	public static void Tick()
	{
		CalcAverageFps();
	}

	public static float GetAverageFps()
	{
		return m_averageFps;
	}

	private static void CalcAverageFps()
	{
		m_averageTickCount++;
		float num = Time.realtimeSinceStartup - m_lastAverageTime;
		if (num > 1f)
		{
			m_averageFps = (float)m_averageTickCount / num;
			m_lastAverageTime = Time.realtimeSinceStartup;
			m_averageTickCount = 0;
		}
	}
}

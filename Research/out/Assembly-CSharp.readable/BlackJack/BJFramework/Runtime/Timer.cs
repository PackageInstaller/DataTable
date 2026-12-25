using System;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public static class Timer
{
	public static DateTime m_currTime;

	public static ulong m_currTick;

	public static DateTime m_lastTickTime = DateTime.MaxValue;

	public static uint GetLastFrameDeltaTimeMs()
	{
		return (uint)(m_currTime - m_lastTickTime).TotalMilliseconds;
	}

	public static int GetCurrFrameCount()
	{
		return Time.frameCount;
	}

	public static void Tick()
	{
		m_lastTickTime = m_currTime;
		m_currTime = DateTime.Now;
		m_currTick++;
	}
}

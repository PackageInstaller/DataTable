using System;
using System.Collections.Generic;
using System.Globalization;

namespace BlackJack.BJFramework.Runtime;

public class TimerHelper
{
	protected static Stack<DateTime> m_timeStack = new Stack<DateTime>();

	public static void Start(string p1 = "", bool p2 = false)
	{
		DateTime now = DateTime.Now;
		m_timeStack.Push(now);
		if (p2)
		{
			Debug.Log(p1 + now.ToString("yyyy/MM/dd/HH/mm/ss/fff", DateTimeFormatInfo.InvariantInfo));
		}
	}

	public static void Stop(string p1 = "", bool p2 = false, double p3 = 300.0)
	{
		DateTime dateTime = m_timeStack.Pop();
		double totalMilliseconds = (DateTime.Now - dateTime).TotalMilliseconds;
		if (!p2)
		{
		}
	}
}

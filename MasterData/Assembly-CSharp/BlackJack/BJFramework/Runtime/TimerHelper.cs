using System;
using System.Collections.Generic;
using System.Globalization;

namespace BlackJack.BJFramework.Runtime;

public class TimerHelper
{
	protected static Stack<DateTime> m_timeStack = new Stack<DateTime>();

	public static void Start(string _1 = "", bool _1 = false)
	{
		DateTime now = DateTime.Now;
		m_timeStack.Push(now);
		if (_1)
		{
			Debug.Log(_1 + now.ToString("yyyy/MM/dd/HH/mm/ss/fff", DateTimeFormatInfo.InvariantInfo));
		}
	}

	public static void Stop(string _1 = "", bool _1 = false, double _1 = 300.0)
	{
		DateTime dateTime = m_timeStack.Pop();
		double totalMilliseconds = (DateTime.Now - dateTime).TotalMilliseconds;
		if (!_1)
		{
		}
	}
}

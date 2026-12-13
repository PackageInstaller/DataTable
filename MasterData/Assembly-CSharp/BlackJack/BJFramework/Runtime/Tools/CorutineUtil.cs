using System;
using System.Collections;

namespace BlackJack.BJFramework.Runtime.Tools;

public class CorutineUtil
{
	public static IEnumerator WaitUntil(Func<bool> _1)
	{
		while (!_1())
		{
			yield return null;
		}
	}

	public static IEnumerator WaitForSeconds(float _1)
	{
		DateTime outTime = Timer.m_currTime.AddSeconds(_1);
		while (outTime > Timer.m_currTime)
		{
			yield return null;
		}
	}
}

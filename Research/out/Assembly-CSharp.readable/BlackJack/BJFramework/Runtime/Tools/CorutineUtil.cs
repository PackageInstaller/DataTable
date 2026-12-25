using System;
using System.Collections;

namespace BlackJack.BJFramework.Runtime.Tools;

public class CorutineUtil
{
	public static IEnumerator WaitUntil(Func<bool> p1)
	{
		while (!p1())
		{
			yield return null;
		}
	}

	public static IEnumerator WaitForSeconds(float p1)
	{
		DateTime outTime = Timer.m_currTime.AddSeconds(p1);
		while (outTime > Timer.m_currTime)
		{
			yield return null;
		}
	}
}

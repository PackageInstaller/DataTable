using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Core.GameCoroutine;

public class Yielder
{
	public static WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();

	public static WaitForFixedUpdate fixedUpdate = new WaitForFixedUpdate();

	private static Dictionary<float, WaitForSeconds> s_WaitSecondsDict = new Dictionary<float, WaitForSeconds>();

	public static WaitForSeconds GetWaitSeconds(float time)
	{
		if (!s_WaitSecondsDict.TryGetValue(time, out var value))
		{
			value = new WaitForSeconds(time);
			s_WaitSecondsDict.Add(time, value);
		}
		return value;
	}
}

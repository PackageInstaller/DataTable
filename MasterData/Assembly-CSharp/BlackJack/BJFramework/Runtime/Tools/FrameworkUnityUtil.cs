using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Tools;

public class FrameworkUnityUtil
{
	public static void SetGameObjectActive(GameObject p1, bool p2)
	{
		if (p1.activeSelf != p2)
		{
			p1.SetActive(p2);
		}
	}
}

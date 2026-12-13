using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Tools;

public class FrameworkUnityUtil
{
	public static void SetGameObjectActive(GameObject _1, bool _1)
	{
		if (_1.activeSelf != _1)
		{
			_1.SetActive(_1);
		}
	}
}

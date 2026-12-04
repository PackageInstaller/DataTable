using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class GamePlayUnityExtension
{
	public static void SetRendererEnabled(this GameObject go, bool value)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = value;
		}
	}

	public static float GetKeysDuration(this AnimationCurve animationCurve)
	{
		if (animationCurve == null || animationCurve.length == 0)
		{
			return 0f;
		}
		return animationCurve.keys[animationCurve.length - 1].time;
	}
}

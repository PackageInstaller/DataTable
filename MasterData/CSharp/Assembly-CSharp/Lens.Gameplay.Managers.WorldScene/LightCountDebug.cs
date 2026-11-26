using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightCountDebug
{
	public static bool show;

	public static void SetUI(bool visible)
	{
		GameObject gameObject = GameObject.Find("[PunctualLightCount-Temp]");
		if (gameObject == null)
		{
			gameObject = new GameObject("[PunctualLightCount-Temp]");
			gameObject.AddComponent<LightCountDebugOnGUI>();
		}
		show = visible;
		LightCountDebugOnGUI component = gameObject.GetComponent<LightCountDebugOnGUI>();
		if (component != null)
		{
			component.enabled = show;
		}
	}
}

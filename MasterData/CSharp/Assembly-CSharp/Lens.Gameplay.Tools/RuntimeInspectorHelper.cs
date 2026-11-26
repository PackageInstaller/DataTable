using UnityEngine;

namespace Lens.Gameplay.Tools;

public class RuntimeInspectorHelper
{
	private static GameObject inspector;

	private static GameObject uiCamera;

	public static void Show(bool isShow)
	{
		GameObject uICamera = GetUICamera();
		if (isShow && inspector == null)
		{
			inspector = Object.Instantiate(Resources.Load<GameObject>("Inspector.prefab"));
			inspector.transform.SetParent(uICamera.transform);
		}
		else if ((bool)inspector)
		{
			Object.Destroy(inspector);
		}
	}

	private static GameObject GetUICamera()
	{
		if (uiCamera == null)
		{
			uiCamera = GameObject.Find("[UI Camera]");
		}
		return uiCamera;
	}
}

using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class UICoreHelper
{
	public static readonly string UIClipRect = "_UIClipRect";

	public static readonly string UIClipSoftnessRect = "_UIClipSoftnessRect";

	public static GetAutoI18NText getAutoI18NText;

	public static void ResetRectTransform(this RectTransform t)
	{
		t.localScale = Vector3.one;
		t.offsetMin = Vector2.zero;
		t.offsetMax = Vector2.zero;
		t.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
	}

	public static void ResetRectTransform(this GameObject uguiGo)
	{
		RectTransform obj = uguiGo?.transform as RectTransform;
		if ((object)obj != null)
		{
			obj.ResetRectTransform();
		}
	}
}

using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIFunctionOn
{
	public static readonly float CD_AutoCloseUISec = 3f;

	public static string GetAutoCloseCDStr(float cd)
	{
		int num = Mathf.CeilToInt(cd);
		return string.Format(UIAPI.GetText(1000084), num);
	}
}

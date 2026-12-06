using System.Collections.Generic;
using UnityEngine;

public class SelectScene : WMBaseDialog
{
	public GameObject SelectButtonParent;

	private string _areaId;

	public static SelectScene GetDialog(Transform parent)
	{
		SelectScene selectScene = LogicUtils.AddChild<SelectScene>(parent, "UIPrefabsScenes/LoginScene/SelectScene.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(selectScene.transform);
		return selectScene;
	}

	public void Show(Dictionary<string, object> dic, CallBackString callBackString)
	{
		foreach (KeyValuePair<string, object> item in dic)
		{
			SelectButton.GetItem(SelectButtonParent.transform).Init(item.Key, item.Value.ToString(), (string areaId) =>
			{
				callBackString(areaId);
				HideDialog();
			});
		}
	}

	public void OnHide()
	{
		HideDialog();
	}
}

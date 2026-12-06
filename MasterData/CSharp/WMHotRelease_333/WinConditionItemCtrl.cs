using UnityEngine;
using UnityEngine.UI;

public class WinConditionItemCtrl : HotBehaviour
{
	public Text Desc;

	public static WinConditionItemCtrl Show(Transform parent, string content)
	{
		WinConditionItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/WinCondition/WinConditionItem", -1, string.Empty).GetHotComponent<WinConditionItemCtrl>();
		hotComponent.init(content);
		return hotComponent;
	}

	private void init(string content)
	{
		Desc.text = content;
	}
}

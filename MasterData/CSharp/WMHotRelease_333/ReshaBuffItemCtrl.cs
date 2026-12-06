using UnityEngine;
using UnityEngine.UI;

public class ReshaBuffItemCtrl : HotBehaviour
{
	public Text Dot;

	public Text Desc;

	public static ReshaBuffItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/ReshaBuffItem", -1, string.Empty).GetHotComponent<ReshaBuffItemCtrl>();
	}

	public static ReshaBuffItemCtrl ShowBattleUI(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/BattleUI/BattleUIReshaBuffItem", -1, string.Empty).GetHotComponent<ReshaBuffItemCtrl>();
	}

	public float Init(string descStr, bool isNative)
	{
		string htmlString = ((!isNative) ? "#da6329" : "#55c44d");
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		Dot.color = color;
		Desc.text = descStr;
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight);
		return Desc.rectTransform.sizeDelta.y;
	}
}

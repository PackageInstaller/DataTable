using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardSkillBuffItemCtrl : HotBehaviour
{
	public TextMeshProUGUI BuffDesc;

	public static CardSkillBuffItemCtrl Show(Transform parent, string path = "ScenePrefabs/CardSkillUp/CardSkillBuffItem")
	{
		return LogicUtils.AddGameObjectChild(parent, path, -1, string.Empty).GetHotComponent<CardSkillBuffItemCtrl>();
	}

	public void Init(string buffId, string desc, bool needNextLine = true)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSkillStatus.get_Item(buffId);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (needNextLine)
		{
			BuffDesc.text = "<color=#0080ff>" + readOnlyDictionary.get_Item("name") + "</color>\n" + desc;
		}
		else
		{
			BuffDesc.text = "<color=#0080ff>" + readOnlyDictionary.get_Item("name") + "</color>" + desc;
		}
		BuffDesc.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, BuffDesc.preferredHeight + 10f);
	}
}

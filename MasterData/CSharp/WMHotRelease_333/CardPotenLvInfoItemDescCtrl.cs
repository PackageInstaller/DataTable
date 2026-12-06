using UnityEngine;
using UnityEngine.UI;

public class CardPotenLvInfoItemDescCtrl : HotBehaviour
{
	public Text DescText;

	public static CardPotenLvInfoItemDescCtrl Show(Transform parent, string desc)
	{
		CardPotenLvInfoItemDescCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardPotential/CardPotenLvInfoItemDesc", -1, string.Empty).GetHotComponent<CardPotenLvInfoItemDescCtrl>();
		hotComponent.RefreshUI(desc);
		return hotComponent;
	}

	private void RefreshUI(string desc)
	{
		DescText.text = desc;
		DescText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, DescText.preferredHeight);
	}
}

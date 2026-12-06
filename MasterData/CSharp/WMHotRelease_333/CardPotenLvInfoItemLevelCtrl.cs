using UnityEngine;
using UnityEngine.UI;

public class CardPotenLvInfoItemLevelCtrl : HotBehaviour
{
	public Image BgImg;

	public Text LevelTxt;

	public static CardPotenLvInfoItemLevelCtrl Show(Transform parent, string levelStr, bool isCurLevel)
	{
		CardPotenLvInfoItemLevelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardPotential/CardPotenLvInfoItemLevel", -1, string.Empty).GetHotComponent<CardPotenLvInfoItemLevelCtrl>();
		hotComponent.RefreshUI(levelStr, isCurLevel);
		return hotComponent;
	}

	private void RefreshUI(string level, bool isCurLevel)
	{
		WMResourcesHelper.LoadSpriteToImage(BgImg, "CardPoten", (!isCurLevel) ? "ui-rwsx-qn-dj1" : "ui-rwsx-qn-dj2");
		LevelTxt.text = level;
	}
}

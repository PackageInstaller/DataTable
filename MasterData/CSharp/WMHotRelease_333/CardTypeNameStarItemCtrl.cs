using UnityEngine;
using UnityEngine.UI;

public class CardTypeNameStarItemCtrl : HotBehaviour
{
	public Image CardType;

	public Image CardName;

	public GameObject[] StarGroup;

	public static CardTypeNameStarItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/CardTypeNameStarItem.prefab", -1, string.Empty).GetHotComponent<CardTypeNameStarItemCtrl>();
	}

	public void Init(int cardId, bool haveJpName = true)
	{
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(cardId, 1, 1);
		WMResourcesHelper.LoadSpriteToImage(CardType, "DrawCard", "draw_card_type_" + (int)cardBaseModel.ArmySoldier);
		CardType.SetNativeSize();
		if (haveJpName)
		{
			WMClientLanguage.SetLanguageSprite(CardName, "DrawCard", "draw_card_" + cardId);
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(CardName, "DrawCard", "draw_card_" + cardId);
			CardName.SetNativeSize();
		}
		for (int i = 0; i < StarGroup.Length; i++)
		{
			if (i < cardBaseModel.Stars)
			{
				StarGroup[i].SetActive(value: true);
			}
			else
			{
				StarGroup[i].SetActive(value: false);
			}
		}
	}
}

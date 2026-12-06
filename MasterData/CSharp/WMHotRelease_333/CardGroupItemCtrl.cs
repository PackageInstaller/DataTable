using UnityEngine;
using UnityEngine.UI;

public class CardGroupItemCtrl : HotBehaviour
{
	public RawImage Face;

	public Text Lv;

	public Image EliteImage;

	public GameObject FitLvUp;

	private CardBaseModel _card;

	public static CardGroupItemCtrl Show(Transform parent, CardBaseModel card)
	{
		CardGroupItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FinallyDialog/CardGroupItem", -1, string.Empty).GetHotComponent<CardGroupItemCtrl>();
		hotComponent.Init(card);
		return hotComponent;
	}

	private void Init(CardBaseModel card)
	{
		_card = card;
		FitLvUp.SetActive(value: false);
		RefreshUI();
	}

	private void RefreshUI()
	{
		WMResourcesHelper.LoadTextureToRawImage(Face, _card.SkinInfo.BattleSmallHeadPath);
		Lv.text = "LV" + _card.Level;
		if (_card.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardAttribute", StringConcatCache.GetEliteImgName(_card.Elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
	}

	public void ShowFitLvUp(bool isShow)
	{
		FitLvUp.SetActive(isShow);
	}
}

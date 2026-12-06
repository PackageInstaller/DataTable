using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectItemCtrl : HotBehaviour
{
	public RawImage CardFace;

	public Image EliteImage;

	public Image Solider;

	public Text CodeNameText;

	public Image RarityLine;

	private CardBaseModel _cardModel;

	private CallBackobject _onClickCb;

	private List<GameObject> _starList = new List<GameObject>();

	public static CardSelectItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Storage/CardSelectItem", -1, string.Empty).GetHotComponent<CardSelectItemCtrl>();
	}

	public void Init(CardBaseModel cardModel, CallBackobject onClickCb)
	{
		_cardModel = cardModel;
		_onClickCb = onClickCb;
		RefreshUI();
	}

	private void RefreshUI()
	{
		Button component = GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(OnClick);
		WMResourcesHelper.LoadTextureToRawImage(CardFace, _cardModel.SkinInfo.BattleSmallHeadPath, (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
		if (_cardModel.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardAttribute", StringConcatCache.GetEliteImgName(_cardModel.Elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
		WMResourcesHelper.LoadSpriteToImage(Solider, "SoldierType", "trial_card_type_" + (int)_cardModel.ArmySoldier);
		Solider.SetNativeSize();
		CodeNameText.text = _cardModel.EliteStaticInfo.NumberBasic;
		LogicUtils.RefreshCardImageLineColor(RarityLine, _cardModel.Stars);
	}

	private void OnClick()
	{
		if (_onClickCb != null)
		{
			_onClickCb(_cardModel);
		}
	}
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinShopItemCtrl : HotBehaviour
{
	public Text RemainTime;

	public RawImage SkinImage;

	public Text CardName;

	public Text SkinName;

	public GameObject Mask;

	public GameObject RealMoneyBase;

	public TextMeshProUGUI RealMoneyText;

	public GameObject TokenBase;

	public Image TokenIcon;

	public TextMeshProUGUI TokenPriceText;

	public GameObject Line;

	public Image SaleImage;

	public GameObject Lv2d;

	private ShopSkinInfo _shopSkinInfo;

	private int _cardId;

	private int _skinId;

	private int _index;

	private CallBackInt _callback;

	public static SkinShopItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/SkinShop/SkinShopItem", -1, string.Empty).GetHotComponent<SkinShopItemCtrl>();
	}

	public void Show(ShopSkinInfo skinInfo, int index, CallBackInt callback)
	{
		_callback = callback;
		_index = index;
		_shopSkinInfo = skinInfo;
		_cardId = skinInfo.CardId;
		_skinId = skinInfo.SkinId;
		WMClientLanguage.SetLanguageSprite(SaleImage, "ShopScene", "ui-cg-cx");
		SaleImage.gameObject.SetActive(_shopSkinInfo.TokenType == "4003");
		SkinInfo skinInfo2 = CardBaseModel.ChangeSkinInfo(_cardId.ToString(), _skinId.ToString());
		Lv2d.SetActive(skinInfo2.IsUseLv2D);
		GetComponent<WmCommonButton>().onClick.RemoveListener(OnClickBuyDialog);
		GetComponent<WmCommonButton>().onClick.AddListener(OnClickBuyDialog);
		ShowCardInfo();
	}

	private void ShowCardInfo()
	{
		if (_shopSkinInfo.LastTime == -1f)
		{
			RemainTime.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			RemainTime.transform.parent.gameObject.SetActive(value: true);
			RemainTime.text = string.Format(HotBehaviour.LANG("1215"), (int)_shopSkinInfo.LastTime / 86400);
		}
		string text = _cardId + "_" + _skinId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(text);
		SkinName.text = readOnlyDictionary.get_Item("aide_picture_name");
		SkinName.transform.parent.gameObject.SetActive(value: true);
		CardName.text = CardManager.Inst.GetCardByCardId(_cardId).EliteStaticInfo.NumberBasic;
		WMResourcesHelper.LoadTextureToRawImage(SkinImage, "Textures/CardBoardScene/ShopFirstLayerSkin/ui-gmpf_" + text + ".png", (Texture texture) =>
		{
			SkinImage.SetNativeSize();
		});
		Mask.gameObject.SetActive(_shopSkinInfo.IsHave);
		string text2 = ShopMainSceneCtrl.CheckNeedTokenImagePath(_shopSkinInfo.TokenType);
		if (!string.IsNullOrEmpty(text2))
		{
			TokenBase.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(TokenIcon, "ShopScene", text2);
			TokenIcon.SetNativeSize();
			TokenPriceText.text = _shopSkinInfo.TokenPrice;
		}
		else
		{
			TokenBase.SetActive(value: false);
		}
		if (!string.IsNullOrEmpty(_shopSkinInfo.RealMoneyPrice))
		{
			RealMoneyBase.SetActive(value: true);
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicGoodsConfig.get_Item(_shopSkinInfo.goodsId);
			float num = float.Parse(_shopSkinInfo.RealMoneyPrice);
			string text3 = string.Format("{0}\u00a0{1}\u00a0<size=25><color=#757574><s>\u00a0{2}</s></color></size>", _shopSkinInfo.RealMoneySymbol, _shopSkinInfo.RealMoneyPrice, ((int)(num / float.Parse(readOnlyDictionary2.get_Item("real_money_discount_price")) * float.Parse(readOnlyDictionary2.get_Item("real_money_original_price")))/*cast due to constrained. prefix*/).ToString());
			RealMoneyText.text = text3;
		}
		else
		{
			RealMoneyBase.SetActive(value: false);
		}
		Line.SetActive(TokenBase.activeSelf && RealMoneyBase.activeSelf);
	}

	public void OnClickBuyDialog()
	{
		if (_callback != null && _callback != null)
		{
			_callback(_index);
		}
	}
}

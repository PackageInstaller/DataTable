using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinBuyItemCtrl : HotBehaviour
{
	public Text RemainTime;

	public RawImage SkinImage;

	public Text CardName;

	public GameObject Mask;

	public RawImage Bg1;

	public RawImage Bg2;

	private ShopSkinInfo _shopSkinInfo;

	private int _cardId;

	private int _skinId;

	private int _index;

	private CallBackInt _callBack;

	public int _indexIsNull { get; set; }

	public static SkinBuyItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/SkinShop/SkinBuyItem", -1, string.Empty).GetHotComponent<SkinBuyItemCtrl>();
	}

	public void Show(ShopSkinInfo skinInfo, int index, CallBackInt callBack)
	{
		_index = index;
		_callBack = callBack;
		_shopSkinInfo = skinInfo;
		_cardId = skinInfo.CardId;
		_skinId = skinInfo.SkinId;
		GetComponent<Toggle>().onValueChanged.AddListener(OnClickSkin);
		ShowCardInfo();
	}

	private void ShowCardInfo()
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(_cardId);
		string text = ((cardByCardId.Stars != 5) ? "skinbase1-4" : "skinbase1-5");
		string text2 = ((cardByCardId.Stars != 5) ? "skinbase2-4" : "skinbase2-5");
		WMResourcesHelper.LoadTextureToRawImage(Bg1, "Textures/ShopScene/" + text + ".png", (Texture texture) =>
		{
			Bg1.SetNativeSize();
		});
		WMResourcesHelper.LoadTextureToRawImage(Bg2, "Textures/ShopScene/" + text2 + ".png", (Texture texture) =>
		{
			Bg2.SetNativeSize();
		});
		if (_shopSkinInfo.LastTime == -1f)
		{
			RemainTime.gameObject.SetActive(value: false);
		}
		else
		{
			RemainTime.text = string.Format(HotBehaviour.LANG("1215"), (int)_shopSkinInfo.LastTime / 86400);
		}
		string text3 = _cardId + "_" + _skinId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(text3);
		CardName.text = cardByCardId.EliteStaticInfo.NumberBasic;
		WMResourcesHelper.LoadTextureToRawImage(SkinImage, "Textures/CardBoardScene/CardSkinItem/pfzst_" + text3 + ".png", (Texture texture) =>
		{
			SkinImage.SetNativeSize();
		});
		ShowBuyMask();
	}

	public void ShowBuyMask()
	{
		if (_shopSkinInfo.IsHave)
		{
			Mask.SetActive(value: true);
		}
		else
		{
			Mask.SetActive(value: false);
		}
	}

	public void OnClickSkin(bool isClick)
	{
		if (isClick && _callBack != null && _callBack != null)
		{
			_callBack(_index);
		}
	}

	public ShopSkinInfo GetShopSkinInfo()
	{
		return _shopSkinInfo;
	}

	public void ChangeShopSkinInfo()
	{
		_shopSkinInfo.IsHave = true;
	}

	public int GetSkinId()
	{
		return _skinId;
	}
}

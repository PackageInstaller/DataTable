using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AntimatterExchangeItemCtrl : HotBehaviour
{
	public RawImage IconImg;

	public Text NameText;

	public Text PriceText;

	public GameObject BonusGo;

	public Text BonusTipsText;

	public GameObject[] DoubleGos;

	public Text DoubleTipsText;

	public Text DoubleTips2Text;

	public Text DoubleCountText;

	private bool _neverBuy;

	private IReadOnlyDictionary<string, string> _goodsInfoDic;

	public static AntimatterExchangeItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Shop/AntimatterExchange/AntimatterExchangeItem", -1, string.Empty).GetHotComponent<AntimatterExchangeItemCtrl>();
	}

	public void InitAndRefresh(IReadOnlyDictionary<string, string> goodsInfoDic, bool neverBuy)
	{
		_goodsInfoDic = goodsInfoDic;
		gameObject.GetComponent<WmCommonButton>().onClick.RemoveListener(OnClick);
		gameObject.GetComponent<WmCommonButton>().onClick.AddListener(OnClick);
		RefreshUI(neverBuy);
	}

	public void Refresh(IReadOnlyDictionary<string, string> goodsInfoDic, bool neverBuy)
	{
		_goodsInfoDic = goodsInfoDic;
		RefreshUI(neverBuy);
	}

	private void RefreshUI(bool neverBuy)
	{
		_neverBuy = neverBuy;
		WMResourcesHelper.LoadTextureToRawImage(IconImg, "ShopScene/" + _goodsInfoDic.get_Item("goods_tex") + ".png", (Texture r) =>
		{
			IconImg.SetNativeSize();
		});
		NameText.text = _goodsInfoDic.get_Item("name");
		string text = _goodsInfoDic.get_Item("goods_id");
		if (IAPHelper.HasGoodsLocalPrice(text))
		{
			ProductDetails productDetails = IAPHelper.ProductDetailsDic.get_Item(text);
			LogicUtils.ShowGoodsPrice(productDetails);
			PriceText.text = productDetails.realMoneySymbol + productDetails.realMoneyPrice;
		}
		else
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(text);
			PriceText.text = LogicCache.DicGoodsCurrencyConfig.get_Item(readOnlyDictionary.get_Item("real_money_type")).get_Item("symbol") + _goodsInfoDic.get_Item("real_money_discount_price");
		}
		if (neverBuy && !string.IsNullOrEmpty(_goodsInfoDic.get_Item("first_charge_double")) && _goodsInfoDic.get_Item("first_charge_double") == "1")
		{
			DoubleTipsText.text = HotBehaviour.LANG("1219");
			DoubleTips2Text.text = HotBehaviour.LANG("1598");
			DoubleCountText.text = string.Format(HotBehaviour.LANG("1214"), _goodsInfoDic.get_Item("resInfo").Split('-')[2]);
			GameObject[] doubleGos = DoubleGos;
			foreach (GameObject gameObject in doubleGos)
			{
				gameObject.SetActive(value: true);
			}
			BonusGo.SetActive(value: false);
		}
		else
		{
			GameObject[] doubleGos2 = DoubleGos;
			foreach (GameObject gameObject2 in doubleGos2)
			{
				gameObject2.SetActive(value: false);
			}
			if (string.IsNullOrEmpty(_goodsInfoDic.get_Item("bonus_number")) || int.Parse(_goodsInfoDic.get_Item("bonus_number")) == 0)
			{
				BonusGo.SetActive(value: false);
				return;
			}
			BonusTipsText.text = string.Format(HotBehaviour.LANG("598"), _goodsInfoDic.get_Item("bonus_number"));
			BonusGo.SetActive(value: true);
		}
	}

	private void OnClick()
	{
		GiftBagGoodsItemData giftBagGoodsItemData = new GiftBagGoodsItemData();
		giftBagGoodsItemData.Record(_goodsInfoDic.get_Item("goods_id"), 0, 0, isSoldOut: false, _neverBuy);
		GiftBagBuyInfoPanelCtrl dialog = GiftBagBuyInfoPanelCtrl.GetDialog();
		dialog.Show(giftBagGoodsItemData, null);
	}
}

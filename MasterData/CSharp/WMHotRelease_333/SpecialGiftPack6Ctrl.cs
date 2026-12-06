using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpecialGiftPack6Ctrl : RecommendGoodsContentBase
{
	public Text Price;

	public GameObject AwardsAnchor;

	public RawImage BgImg;

	public Text LimitBuyTimeTips;

	public RectTransform[] GetCardDetailBtn;

	private int _cardId1;

	private int _cardId2;

	private void Start()
	{
	}

	public override void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig)
	{
		base.Init(tabId, tabConfig);
		Show();
	}

	private void Show()
	{
		string[] array = _tabConfig.get_Item("custom_param").Split(';');
		_cardId1 = int.Parse(array[2]);
		if (_cardId1 == -1)
		{
			GetCardDetailBtn[0].gameObject.SetActive(value: false);
		}
		else
		{
			string[] array2 = array[3].Split(':');
			GetCardDetailBtn[0].localPosition = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
		}
		_cardId2 = int.Parse(array[4]);
		if (_cardId2 == -1)
		{
			GetCardDetailBtn[1].gameObject.SetActive(value: false);
		}
		else
		{
			string[] array3 = array[5].Split(':');
			GetCardDetailBtn[1].localPosition = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), 0f);
		}
		WMClientLanguage.SetLanguageTexture(BgImg, "Textures/ShopScene/" + array[1]);
		string text = _goodsConfig.get_Item("goods_id");
		if (IAPHelper.HasGoodsLocalPrice(text))
		{
			ProductDetails productDetails = IAPHelper.ProductDetailsDic.get_Item(text);
			LogicUtils.ShowGoodsPrice(productDetails);
			Price.text = productDetails.realMoneySymbol + productDetails.realMoneyPrice + "  <size=50%>" + HotBehaviour.LANG("1225") + "</size>";
		}
		else
		{
			Price.text = LogicCache.DicGoodsCurrencyConfig.get_Item(_goodsConfig.get_Item("real_money_type")).get_Item("symbol") + _goodsConfig.get_Item("real_money_discount_price") + "  <size=50%>" + HotBehaviour.LANG("1225") + "</size>";
		}
		int num = int.Parse(LogicCache.DictGiftBagShopConfig.get_Item(text).get_Item("limit_buy_times"));
		LimitBuyTimeTips.text = string.Format(HotBehaviour.LANG("1593"), num);
		string text2 = _goodsConfig.get_Item("resInfo");
		string[] array4 = text2.Split(';');
		if (array4.Length > 6)
		{
			RectTransform component = AwardsAnchor.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(component.sizeDelta.x + 148f, component.sizeDelta.y);
		}
		for (int i = 0; i < array4.Length; i++)
		{
			if (array4[i].Split('-')[0] == "1")
			{
				SpecialGiftPackCardResItemCtrl item = SpecialGiftPackCardResItemCtrl.GetItem(AwardsAnchor);
				item.Show(array4[i].Split('-')[1]);
			}
			else
			{
				CommonResItemCtrl item2 = CommonResItemCtrl.GetItem(AwardsAnchor, null);
				item2.ShowResUI(array4[i], useNew: true);
			}
		}
	}

	private void OnClickGetCardDetailInfo1()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardId1);
	}

	private void OnClickGetCardDetailInfo2()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardId2);
	}

	private void OnClickPay()
	{
		OrderData order = new OrderData();
		order.serverId = LoginBase.inst.lastLoginRst.areaId.ToString();
		order.userId = LoginBase.inst.lastLoginRst.uid;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("goodsId", (object)_goodsConfig.get_Item("goods_id"));
		dictionary.set_Item("goodstype", (object)_goodsConfig.get_Item("goods_type"));
		dictionary.set_Item("number", (object)1);
		RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			order.gameOrderId = dictionary2.get_Item("orderId").ToString();
			order.purchaseId = _goodsConfig.get_Item("goods_id");
			order.title = _goodsConfig.get_Item("name");
			order.price = _goodsConfig.get_Item("real_money_discount_price");
			LoginBase.inst.OrderGoods(order);
		}, (string err) =>
		{
			Debug.LogError(err);
			if (err.StartsWith("ANTIADDICTION"))
			{
				AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
			}
			else
			{
				AlertManager.ShowMini(err);
			}
		});
	}
}

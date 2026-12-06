using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonthCardCtrl : RecommendGoodsContentBase
{
	public RawImage Bg;

	public GameObject ImmediatelyAwardsAnchor;

	public GameObject SignAwardsAnchor;

	public Text Price;

	public Text RemainingDays;

	public override void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig)
	{
		base.Init(tabId, tabConfig);
		Show();
	}

	private void Show()
	{
		WMClientLanguage.SetLanguageTexture(Bg, "Textures/ShopScene/ui-cg-tjsp-yknrzw.png");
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
		string text2 = _goodsConfig.get_Item("resInfo");
		string[] array = text2.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ImmediatelyAwardsAnchor, null);
			item.ShowResUIOfMonthCard(array[i]);
		}
		string text3 = _goodsConfig.get_Item("month_sign_res");
		string[] array2 = text3.Split(';');
		for (int j = 0; j < array2.Length; j++)
		{
			CommonResItemCtrl item2 = CommonResItemCtrl.GetItem(SignAwardsAnchor, null);
			item2.ShowResUIOfMonthCard(array2[j]);
		}
	}

	private void RefreshRemainingDays()
	{
		long serverTime = RpcClient.inst.ServerTime;
		if (LocalPlayer.inst.model.month_end_time - serverTime > 0)
		{
			long num = (LocalPlayer.inst.model.month_end_time - serverTime) / 86400;
			RemainingDays.text = string.Format(HotBehaviour.LANG("1215"), num);
			RemainingDays.gameObject.SetActive(value: true);
		}
		else
		{
			RemainingDays.gameObject.SetActive(value: false);
		}
	}

	private void OnClickPay()
	{
		OrderData order = new OrderData();
		order.serverId = LoginBase.inst.lastLoginRst.areaId.ToString();
		order.userId = LoginBase.inst.lastLoginRst.uid;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("goodsId", (object)_goodsConfig.get_Item("goods_id"));
		dictionary.set_Item("goodstype", (object)_goodsConfig.get_Item("goods_type"));
		RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst2) =>
		{
			Dictionary<string, object> dictionary2 = rst2 as Dictionary<string, object>;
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

	private void GetExplain()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		string[] array = LogicCache.DicShopsTabsConfig.get_Item(_tabId.ToString()).get_Item("operation").Split(';');
		dialog.Init(array[0], array[1]);
	}

	private void OnEnable()
	{
		RefreshRemainingDays();
		ClientCache.GetPlayerDataContainer().OnMonthInfoChanged += RefreshRemainingDays;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnMonthInfoChanged -= RefreshRemainingDays;
	}
}

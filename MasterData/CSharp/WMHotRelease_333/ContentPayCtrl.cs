using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentPayCtrl : HotBehaviour
{
	public Text Name;

	public Text Price;

	private static WMCallBackInt _callBackPay;

	public GameObject GooglePay;

	public GameObject QooAppPay;

	public GameObject WXPayBtn;

	public GameObject AliPayBtn;

	public static void Init(OrderData order, WMCallBackInt callBackPay)
	{
		TraditionalChineseLoginSceneCtrl.inst.ContentPay.GetHotComponent<ContentPayCtrl>().Show(order);
		_callBackPay = callBackPay;
	}

	public void Show(OrderData order)
	{
		Text component = transform.Find("Buttons/GOOGLE/Text").GetComponent<Text>();
		Text component2 = transform.Find("Buttons/QOO APP/Text").GetComponent<Text>();
		component.text = "Google";
		component2.text = "QooApp";
		TraditionalChineseLoginSceneCtrl.inst.ShowBlackBg();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(order.purchaseId);
		Name.text = string.Format(HotBehaviour.LANG("2084"), order.title);
		Price.text = LogicCache.DicGoodsCurrencyConfig.get_Item(readOnlyDictionary.get_Item("real_money_type")).get_Item("symbol") + order.price;
		HideAllButtons();
		if (LoginHelper.IsCN())
		{
			WXPayBtn.SetActive(value: true);
			AliPayBtn.SetActive(value: true);
		}
		else
		{
			GooglePay.SetActive(value: true);
			QooAppPay.SetActive(value: true);
		}
	}

	private void HideAllButtons()
	{
		GooglePay.SetActive(value: false);
		QooAppPay.SetActive(value: false);
		WXPayBtn.SetActive(value: false);
		AliPayBtn.SetActive(value: false);
	}

	public void GOOGLE()
	{
		if (_callBackPay != null)
		{
			_callBackPay(0);
		}
	}

	public void QOOAPP()
	{
		if (_callBackPay != null)
		{
			_callBackPay(1);
		}
	}

	public void WXPay()
	{
		if (_callBackPay != null)
		{
			_callBackPay(2);
		}
	}

	public void AliPay()
	{
		if (_callBackPay != null)
		{
			_callBackPay(3);
		}
	}
}

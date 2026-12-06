using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GiftBagBuyInfoPanelCtrl : WMBaseDialog
{
	public RawImage Mask;

	public GameObject Group;

	public Text HaveBuy;

	public GameObject BuyBtn;

	public Text JpTipsText;

	public Text Name;

	public GameObject DiscountGo;

	public Text DiscountText;

	public RawImage IconImg;

	public Text IsBuy;

	public Text BuyTimes;

	public Text LastTime;

	public RectTransform LastTimeBg;

	public Text Price;

	public Image PriceIcon;

	private GiftBagGoodsItemData _itemData;

	private CallBackVoid _callbackBuy;

	private Coroutine _countDownCoroutine;

	public static GiftBagBuyInfoPanelCtrl GetDialog()
	{
		return LogicUtils.AddChild<GiftBagBuyInfoPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Shop/GiftBag/GiftBagBuyInfoPanel", -1, string.Empty);
	}

	public void Show(GiftBagGoodsItemData itemData, CallBackVoid callbackBuy)
	{
		_callbackBuy = callbackBuy;
		_itemData = itemData;
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			RefreshItem();
			LoadCanGetRes();
			CheckBuyBtnState();
			CheckDiscount();
			DifferentVersionShow();
			try
			{
				NeteaseLog.SendPlayerActionLog("35_" + itemData.goodsId);
			}
			catch (Exception)
			{
			}
		});
	}

	private void CheckDiscount()
	{
		bool flag = !string.IsNullOrEmpty(_itemData.discount) && !_itemData.isSoldOut;
		DiscountGo.SetActive(flag);
		if (flag)
		{
			float num = float.Parse(_itemData.discount);
			if (WMClientLanguage.CurrentLanguage == Language.en)
			{
				DiscountText.text = string.Format(HotBehaviour.LANG("1822"), ((1f - num) * 100f).ToString());
			}
			else if (LoginNeteaseNoHot.Oversea == "0" || LoginNeteaseNoHot.Oversea == "2")
			{
				DiscountText.text = string.Format(HotBehaviour.LANG("1822"), (num * 10f).ToString());
			}
			else
			{
				DiscountText.text = string.Format(HotBehaviour.LANG("1823"), ((1f - num) * 100f).ToString());
			}
		}
	}

	private void DifferentVersionShow()
	{
		bool flag = WMClientLanguage.CurrentLanguage == Language.jp;
		JpTipsText.gameObject.SetActive(flag);
		if (flag)
		{
			JpTipsText.text = LogicCache.DicCommonConfig.get_Item("pay_tips1").get_Item("value");
			JpTipsText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, JpTipsText.preferredWidth);
		}
	}

	private void CheckBuyBtnState()
	{
		if (_itemData.limitLv != 0)
		{
			bool flag = LocalPlayer.inst.model.level >= _itemData.limitLv;
			HaveBuy.gameObject.SetActive(_itemData.isSoldOut || !flag);
			BuyBtn.SetActive(!_itemData.isSoldOut && flag);
			if (!flag)
			{
				HaveBuy.text = string.Format(HotBehaviour.LANG("1582"), _itemData.limitLv);
			}
		}
		else
		{
			HaveBuy.gameObject.SetActive(_itemData.isSoldOut);
			BuyBtn.SetActive(!_itemData.isSoldOut);
		}
	}

	private void LoadCanGetRes()
	{
		foreach (ResourceModel resourceGet in _itemData.resourceGetList)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(resourceGet.r_id);
			GiftCommonResItemCtrl item = GiftCommonResItemCtrl.GetItem(Group);
			item.Init(resName: (resourceGet.r_id != 4003) ? ((resourceGet.r_id != 4008) ? readOnlyDictionary.get_Item("name").ToString() : HotBehaviour.LANG("1571")) : HotBehaviour.LANG("1570"), resStr: resourceGet.r_type + "-" + resourceGet.r_id + "-" + resourceGet.r_num, resNumber: resourceGet.r_num.ToString());
		}
	}

	private void CheckGoodPrice()
	{
		if (_itemData.isFree)
		{
			Price.text = HotBehaviour.LANG("441");
		}
		else if (_itemData.isTokenBuy)
		{
			string[] array = _itemData.commonResPrice.Split('-');
			if (array.Length != 3)
			{
				Debug.LogError("检查商品价格格式：" + _itemData.goodsId);
				return;
			}
			Price.text = array[2];
			PriceIcon.gameObject.SetActive(value: true);
			string spriteName = ShopMainSceneCtrl.CheckNeedTokenImagePath(array[1]);
			WMResourcesHelper.LoadSpriteToImage(PriceIcon, "ShopScene", spriteName);
			PriceIcon.SetNativeSize();
			Price.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Price.preferredWidth);
		}
		else if (_itemData.isOrderBuy)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId);
			Price.text = _itemData.realMoneySymbol + _itemData.realMoneyPrice;
		}
	}

	private void CheckGoodLastTime()
	{
		if (_itemData.resetType != SpecifiedGoodsResetTimesType.Never)
		{
			if (_countDownCoroutine != null)
			{
				StopCoroutine(_countDownCoroutine);
			}
			_countDownCoroutine = StartCoroutine(CountDown());
		}
		else
		{
			LastTime.text = HotBehaviour.LANG("1558");
			LastTime.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LastTime.preferredWidth);
			AutoSetLastTimeBgWidth();
		}
	}

	private void RefreshItem()
	{
		Name.text = _itemData.goodsName;
		if (_itemData.goodsType == 0.ToString())
		{
			string text = _itemData.goodsTex.Replace("icon", "ejtc");
			WMResourcesHelper.LoadTextureToRawImage(IconImg, "ShopScene/" + text + ".png", (Texture tex) =>
			{
				IconImg.SetNativeSize();
				IconImg.rectTransform.localScale = new Vector2(0.6f, 0.6f);
			});
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId);
			List<string> list = new List<string>();
			foreach (object item in LocalPlayer.inst.model.fwz_has_recharge_list)
			{
				list.Add(item.ToString());
			}
			if (!list.Contains(_itemData.goodsId) && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("first_charge_double")) && readOnlyDictionary.get_Item("first_charge_double") == "1")
			{
				BuyTimes.text = HotBehaviour.LANG("1598");
				IsBuy.text = HotBehaviour.LANG("1221");
				BuyTimes.transform.parent.gameObject.SetActive(value: true);
				IsBuy.transform.parent.gameObject.SetActive(value: true);
			}
			else
			{
				BuyTimes.transform.parent.gameObject.SetActive(value: false);
				IsBuy.transform.parent.gameObject.SetActive(value: false);
			}
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(IconImg, "ShopScene/" + _itemData.goodsTex + ".png", (Texture tex) =>
			{
				IconImg.SetNativeSize();
			});
			int num = _itemData.maxTimes - _itemData.soldTimes;
			if (num > 0)
			{
				BuyTimes.text = string.Format(HotBehaviour.LANG("1224"), num);
			}
			BuyTimes.transform.parent.gameObject.SetActive(num > 0);
			if (_itemData.isFree)
			{
				IsBuy.transform.parent.gameObject.SetActive(value: true);
				IsBuy.text = HotBehaviour.LANG("822");
			}
			else if (_itemData.soldTimes == 0)
			{
				IsBuy.transform.parent.gameObject.SetActive(value: true);
				IsBuy.text = HotBehaviour.LANG("1221");
			}
			else
			{
				IsBuy.transform.parent.gameObject.SetActive(value: false);
			}
		}
		CheckGoodPrice();
		CheckGoodLastTime();
	}

	private void AutoSetLastTimeBgWidth()
	{
		LastTimeBg.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LastTime.preferredWidth + 20f);
	}

	private IEnumerator CountDown()
	{
		long netRefreshTime = 0L;
		switch (_itemData.resetType)
		{
		case SpecifiedGoodsResetTimesType.Daily:
			netRefreshTime = LogicUtils.GetNextDayTime(0);
			break;
		case SpecifiedGoodsResetTimesType.Weekly:
			netRefreshTime = LogicUtils.GetNextMondayTime(0);
			break;
		case SpecifiedGoodsResetTimesType.Monthly:
			netRefreshTime = LogicUtils.GetNextMonthFirstDayTime(0);
			break;
		case SpecifiedGoodsResetTimesType.Activity:
		{
			string dateStr = LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId).get_Item("sell_time");
			long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
			netRefreshTime = num + int.Parse(LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId).get_Item("limited_time")) * 3600;
			break;
		}
		case SpecifiedGoodsResetTimesType.ActivityDailyOfClock:
		{
			int hour = int.Parse(LogicCache.DictGiftBagShopConfig.get_Item(_itemData.goodsId).get_Item("reset_clock"));
			long nextDayTime = LogicUtils.GetNextDayTime(hour);
			string dateStr = LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId).get_Item("sell_time");
			long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
			long num2 = num + int.Parse(LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId).get_Item("limited_time")) * 3600;
			netRefreshTime = ((nextDayTime >= num2) ? num2 : nextDayTime);
			break;
		}
		}
		for (int lastTime = (int)(netRefreshTime - RpcClient.inst.ServerTime); lastTime > 0; lastTime--)
		{
			ShowCdText(lastTime);
			yield return new WaitForSecondsRealtime(1f);
		}
		StopCoroutine(_countDownCoroutine);
		Hide();
	}

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 3600;
		int num2 = (lastTime - num * 3600) / 60;
		if (lastTime > 86400)
		{
			LastTime.text = string.Format(HotBehaviour.LANG("1215"), lastTime / 86400);
		}
		else
		{
			LastTime.text = string.Format(HotBehaviour.LANG("1532"), num, num2);
		}
		LastTime.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LastTime.preferredWidth);
		AutoSetLastTimeBgWidth();
	}

	public void OnClickBuyBtn()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("goodsId", (object)_itemData.goodsId);
		dictionary.set_Item("goodstype", (object)_itemData.goodsType);
		dictionary.set_Item("number", (object)1);
		if (_itemData.isOrderBuy)
		{
			RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				if (dictionary2.ContainsKey("orderId"))
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_itemData.goodsId);
					OrderData order = new OrderData
					{
						serverId = LoginBase.inst.lastLoginRst.areaId.ToString(),
						userId = LoginBase.inst.lastLoginRst.uid,
						gameOrderId = dictionary2.get_Item("orderId").ToString(),
						purchaseId = readOnlyDictionary.get_Item("goods_id"),
						title = readOnlyDictionary.get_Item("name"),
						price = readOnlyDictionary.get_Item("real_money_discount_price")
					};
					LoginBase.inst.OrderGoods(order);
				}
				Hide();
			}, (string err) =>
			{
				Debug.LogError("AntimatterExchangeItemCtrl.OnClick error: " + err.ToString());
				if (err.StartsWith("ANTIADDICTION"))
				{
					AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
				}
				else
				{
					AlertManager.ShowMini(err);
				}
			});
			return;
		}
		ResFinalData data = new ResFinalData();
		RpcClient.inst.RpcWait("main.logic_shop.on_buyGoods", dictionary, (object rst2) =>
		{
			Dictionary<string, object> dictionary2 = rst2 as Dictionary<string, object>;
			data.ResList = dictionary2.get_Item("resList") as List<object>;
			CommonResSceneCtrl.inst.ShowRechargeDeliveryRes(data, (bool bol) =>
			{
				if (_callbackBuy != null)
				{
					_callbackBuy();
				}
			}, HotBehaviour.LANG("2050"));
			Hide();
		}, (string err) =>
		{
			Debug.LogError(err);
			AlertManager.ShowMini(err);
		});
	}

	public void ShowCommercialLawPannel()
	{
		CommercialLawPannelCtrl dialog = CommercialLawPannelCtrl.GetDialog();
		dialog.Show(1);
	}

	public void Hide()
	{
		HideDialog();
	}
}

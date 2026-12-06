using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GiftBagItemCtrl : HotBehaviour
{
	public RawImage IconImg;

	public Text LastTime;

	public GameObject LastTimeIcon;

	public RectTransform LastTimeBg;

	public HorizontalLayoutGroup LastTimeLayoutGroup;

	public Text Name;

	public Text Price;

	public Text BuyTimes;

	public GameObject DiscountGo;

	public Text DiscountText;

	public GameObject Mask;

	public GameObject SoldOut;

	public GameObject Locked;

	public Text LvLimitText;

	public Text IsBuy;

	public GameObject PrizeIcon;

	public GameObject FreeBase;

	public GameObject GiftRedPointAnchor;

	private CallbackVoid _callbackBuy;

	private GameObject _redPointObj;

	private GiftBagGoodsItemData _specificGoodsItemData;

	private Coroutine _countDownCoroutine;

	private float _maxWidth = 230f;

	private void OnEnable()
	{
		if (_specificGoodsItemData != null)
		{
			CheckLastTime();
		}
	}

	public static GiftBagItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/GiftBag/GiftBagItem", -1, string.Empty).GetHotComponent<GiftBagItemCtrl>();
	}

	public void Show(GiftBagGoodsItemData specificGoodsItemData, CallbackVoid callbackBuy)
	{
		_callbackBuy = callbackBuy;
		_specificGoodsItemData = specificGoodsItemData;
		Name.text = specificGoodsItemData.goodsName;
		WMResourcesHelper.LoadTextureToRawImage(IconImg, "ShopScene/" + specificGoodsItemData.goodsTex + ".png");
		CheckLastTime();
		CheckLeftBuyTime();
		CheckIsBuy();
		CheckDiscountShow();
		RefrePrizeAndMask();
		CheckRedPointShow();
		GetComponent<WmCommonButton>().onClick.RemoveListener(OnClickItem);
		if (callbackBuy != null)
		{
			GetComponent<WmCommonButton>().onClick.AddListener(OnClickItem);
		}
	}

	private void CheckLastTime()
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (_countDownCoroutine != null)
		{
			StopCoroutine(_countDownCoroutine);
			_countDownCoroutine = null;
		}
		if (_specificGoodsItemData.isSoldOut)
		{
			LastTime.transform.parent.gameObject.SetActive(value: false);
			return;
		}
		if (_specificGoodsItemData.resetType != SpecifiedGoodsResetTimesType.Never)
		{
			LastTime.transform.parent.gameObject.SetActive(value: true);
			LastTimeIcon.SetActive(value: true);
			_countDownCoroutine = StartCoroutine(CountDown());
			return;
		}
		LastTime.text = HotBehaviour.LANG("1558");
		float size = LastTime.preferredWidth;
		if (LastTime.preferredWidth > _maxWidth)
		{
			size = _maxWidth;
		}
		LastTime.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		AutoSetLastTimeBgWidth();
		LastTime.transform.parent.gameObject.SetActive(value: true);
		LastTimeIcon.SetActive(value: false);
	}

	private void CheckLeftBuyTime()
	{
		int num = _specificGoodsItemData.maxTimes - _specificGoodsItemData.soldTimes;
		if (num > 0)
		{
			BuyTimes.text = string.Format(HotBehaviour.LANG("1224"), num);
		}
		BuyTimes.transform.parent.gameObject.SetActive(num > 0);
	}

	private void CheckIsBuy()
	{
		if (_specificGoodsItemData.isFree)
		{
			IsBuy.transform.parent.gameObject.SetActive(value: true);
			IsBuy.text = HotBehaviour.LANG("822");
		}
		else if (_specificGoodsItemData.soldTimes == 0)
		{
			IsBuy.transform.parent.gameObject.SetActive(value: true);
			IsBuy.text = HotBehaviour.LANG("1221");
		}
		else
		{
			IsBuy.transform.parent.gameObject.SetActive(value: false);
		}
	}

	private void CheckDiscountShow()
	{
		bool flag = !string.IsNullOrEmpty(_specificGoodsItemData.discount) && !_specificGoodsItemData.isSoldOut;
		DiscountGo.SetActive(flag);
		if (flag)
		{
			float num = float.Parse(_specificGoodsItemData.discount);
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

	private void CheckRedPointShow()
	{
		if (_specificGoodsItemData.isFree && !_specificGoodsItemData.isSoldOut)
		{
			if (_specificGoodsItemData.resetType != SpecifiedGoodsResetTimesType.ActivityDailyOfClock)
			{
				if (bool.Parse(Cookie.GetPrivate(_specificGoodsItemData.goodsId, "false")))
				{
					if (_redPointObj == null)
					{
						_redPointObj = RedPoint.Show(GiftRedPointAnchor.transform);
					}
					_redPointObj.SetActive(value: true);
				}
			}
			else
			{
				if (_redPointObj == null)
				{
					_redPointObj = RedPoint.Show(GiftRedPointAnchor.transform);
				}
				_redPointObj.SetActive(value: true);
			}
		}
		else if (_redPointObj != null)
		{
			_redPointObj.SetActive(value: false);
		}
	}

	public void OnClickItem()
	{
		if (_redPointObj != null)
		{
			_redPointObj.SetActive(value: false);
			if (_specificGoodsItemData.resetType != SpecifiedGoodsResetTimesType.ActivityDailyOfClock)
			{
				Cookie.SetPrivate(_specificGoodsItemData.goodsId, "false");
			}
		}
		GiftBagBuyInfoPanelCtrl dialog = GiftBagBuyInfoPanelCtrl.GetDialog();
		dialog.Show(_specificGoodsItemData, () =>
		{
			if (_callbackBuy != null)
			{
				_callbackBuy();
			}
		});
	}

	private IEnumerator CountDown()
	{
		long netRefreshTime = 0L;
		switch (_specificGoodsItemData.resetType)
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
			string dateStr = LogicCache.DicGoodsConfig.get_Item(_specificGoodsItemData.goodsId).get_Item("sell_time");
			long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
			netRefreshTime = num + int.Parse(LogicCache.DicGoodsConfig.get_Item(_specificGoodsItemData.goodsId).get_Item("limited_time")) * 3600;
			break;
		}
		case SpecifiedGoodsResetTimesType.ActivityDailyOfClock:
		{
			int hour = int.Parse(LogicCache.DictGiftBagShopConfig.get_Item(_specificGoodsItemData.goodsId).get_Item("reset_clock"));
			long nextDayTime = LogicUtils.GetNextDayTime(hour);
			string dateStr = LogicCache.DicGoodsConfig.get_Item(_specificGoodsItemData.goodsId).get_Item("sell_time");
			long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
			long num2 = num + int.Parse(LogicCache.DicGoodsConfig.get_Item(_specificGoodsItemData.goodsId).get_Item("limited_time")) * 3600;
			netRefreshTime = ((nextDayTime >= num2) ? num2 : nextDayTime);
			break;
		}
		}
		int lastTime = (int)(netRefreshTime - RpcClient.inst.ServerTime);
		if (lastTime > 0)
		{
			while (lastTime > 0)
			{
				ShowCdText(lastTime);
				yield return new WaitForSecondsRealtime(1f);
				lastTime--;
			}
			StopCoroutine(_countDownCoroutine);
			_countDownCoroutine = StartCoroutine(CountDown());
		}
		else
		{
			ShowCdText(0);
		}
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
		float size = LastTime.preferredWidth;
		if (LastTime.preferredWidth > _maxWidth)
		{
			size = _maxWidth;
		}
		LastTime.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		AutoSetLastTimeBgWidth();
	}

	private void AutoSetLastTimeBgWidth()
	{
		float num = LastTime.preferredWidth;
		if (LastTime.preferredWidth > _maxWidth)
		{
			num = _maxWidth;
		}
		LastTimeBg.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LastTimeIcon.GetComponent<RectTransform>().sizeDelta.x + LastTimeLayoutGroup.spacing + num + 20f);
	}

	private void RefrePrizeAndMask()
	{
		PrizeIcon.SetActive(value: false);
		FreeBase.SetActive(_specificGoodsItemData.isFree);
		if (_specificGoodsItemData.isFree)
		{
			Price.text = HotBehaviour.LANG("441");
		}
		else if (_specificGoodsItemData.isTokenBuy)
		{
			string[] array = _specificGoodsItemData.commonResPrice.Split('-');
			if (array.Length != 3)
			{
				Debug.LogError("检查商品价格格式：" + _specificGoodsItemData.goodsId);
			}
			else
			{
				string text = ShopMainSceneCtrl.CheckNeedTokenImagePath(array[1]);
				if (!string.IsNullOrEmpty(text))
				{
					Price.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Price.preferredWidth);
					PrizeIcon.SetActive(value: true);
					WMResourcesHelper.LoadSpriteToImage(PrizeIcon.GetComponent<Image>(), "ShopScene", text);
					PrizeIcon.GetComponent<Image>().SetNativeSize();
				}
				Price.text = array[2];
			}
		}
		else if (_specificGoodsItemData.isOrderBuy)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(_specificGoodsItemData.goodsId);
			Price.text = _specificGoodsItemData.realMoneySymbol + _specificGoodsItemData.realMoneyPrice;
		}
		CheckLVGiftShow();
		if (_callbackBuy != null && _specificGoodsItemData.isSoldOut)
		{
			LastTime.transform.parent.gameObject.SetActive(value: false);
			BuyTimes.transform.parent.gameObject.SetActive(value: false);
		}
	}

	private void CheckLVGiftShow()
	{
		if (_specificGoodsItemData.limitLv != 0)
		{
			if (LocalPlayer.inst.model.level < _specificGoodsItemData.limitLv)
			{
				LvLimitText.text = string.Format(HotBehaviour.LANG("1582"), _specificGoodsItemData.limitLv);
				Mask.SetActive(value: true);
				Locked.SetActive(value: true);
				SoldOut.SetActive(value: false);
			}
			else
			{
				Mask.SetActive(value: false);
			}
		}
		else if (_specificGoodsItemData.isSoldOut)
		{
			Mask.SetActive(value: true);
			Locked.SetActive(value: false);
			SoldOut.SetActive(value: true);
		}
		else
		{
			Mask.SetActive(value: false);
		}
	}
}

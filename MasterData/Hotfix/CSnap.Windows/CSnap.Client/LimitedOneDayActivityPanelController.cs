using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Setting;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LimitedOneDayActivityPanelController : APanelController
{
	private MonoLimitedOneDayActivityPanelController monoData;

	private ModelActivitySign modelActivitySign;

	private ModelActivity _modelActivity;

	private ModelShop _modelShop;

	private ModelItem _modelItem;

	private int _activityId;

	private int _shopId;

	private int _productId;

	private long endTime;

	private uint _timerCountDownId;

	private uint _timerRefreshStatusId;

	private bool hasBuyRequest;

	private ACTIVITY_STATE _state;

	protected override void OnOpen()
	{
		modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		_modelItem = ModelFacade4All.GetModel<ModelItem>();
		_activityId = 1013;
		_shopId = 1002;
		_productId = 92;
		hasBuyRequest = false;
		_timerCountDownId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		_timerRefreshStatusId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshGiftBoxStatus, 0f, -1, 1f);
		int[][] priceCount = PbConfigManager.GetTables().TbProductList.Get(_productId).PriceCount;
		if (priceCount.Length != 0)
		{
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(priceCount[0][0]).Icon, monoData.imgIconCoin);
		}
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnBuySuccessSignal);
		InitLanguageText();
		InitComItem();
		RefreshGiftBoxStatus();
	}

	protected override void OnClose()
	{
		MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerCountDownId);
		MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerRefreshStatusId);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnBuySuccessSignal);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshGiftBoxStatus()
	{
		endTime = _modelShop.GetEndTime(_shopId);
		_state = _modelActivity.GetActState(_activityId);
		switch (_state)
		{
		case ACTIVITY_STATE.NotStart:
		case ACTIVITY_STATE.Closed:
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			if (endTime - serverTimeStampMs < 0)
			{
				monoData.goBuy.SetActive(value: false);
				break;
			}
			monoData.goBuy.SetActive(value: true);
			RefreshDiscount();
			break;
		}
		case ACTIVITY_STATE.Running:
			monoData.goBuy.SetActive(value: false);
			monoData.btnBought.gameObject.SetActive(value: true);
			break;
		}
		RefreshSignInReward();
	}

	private void RefreshDiscount()
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList.Discount.Length != 0)
		{
			monoData.goBoxDiscount.SetActive(value: true);
			int[] array = productList.Discount[0];
			if (array.Length == 3)
			{
				string text = "-" + ((float)array[0] / 100f).ToString("0") + "%";
				monoData.txtBoxDiscountRate.text = text;
				int num = array[0];
				int num2 = array[2];
				float num3 = (float)num / 100f;
				float num4 = 1f - num3 / 100f;
				int num5 = (int)((float)num2 / num4);
				monoData.txtOriginalPrice.text = num5.ToString();
				_modelShop.GetProductDiscountItemCoust(_productId, 0, out var itemId, out var num6);
				if (_modelItem.CheckIsEnough(itemId, num6))
				{
					monoData.txtDiscountPrice.text = num2.ToString();
				}
				else
				{
					monoData.txtDiscountPrice.text = "<color=#FF0000>" + num2 + "</color>";
				}
			}
		}
		else
		{
			monoData.goBoxDiscount.SetActive(value: false);
		}
	}

	private void InitLanguageText()
	{
		switch (RuntimeSetting<LocalizationSetting>.inst.languageSelectType)
		{
		case "zh_cn":
			UIUtils.SetActive(monoData.imgTitleCN.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTitleCN.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgTitleEN.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTitleEN.gameObject, flag: false);
			break;
		case "en":
		case "ru":
			UIUtils.SetActive(monoData.imgTitleCN.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTitleCN.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgTitleEN.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTitleEN.gameObject, flag: true);
			break;
		}
	}

	private void OnRefreshTime()
	{
		_state = _modelActivity.GetActState(_activityId);
		switch (_state)
		{
		case ACTIVITY_STATE.NotStart:
		case ACTIVITY_STATE.End:
		case ACTIVITY_STATE.Closed:
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			if (serverTimeStampMs < endTime || _modelItem.GetItemCount(6005) == 0L)
			{
				long num = endTime - serverTimeStampMs;
				monoData.txtTime.SetText(string.Format(UIUtils.GetLanguageText(8175), UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num))) ?? "");
			}
			else
			{
				monoData.txtTime.SetText(UIUtils.GetLanguageText(468));
			}
			break;
		}
		case ACTIVITY_STATE.Running:
			monoData.txtTime.SetText(UIUtils.GetLanguageText(8173));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void InitComItem()
	{
		modelActivitySign.TryGetSignInfo(_activityId, out var _);
		modelActivitySign.TryGetSignTBInfo(_activityId, out var _);
		Dictionary<int, int> rewards = PbConfigManager.GetTables().TbSignIn.Get(15).Rewards;
		Dictionary<int, int> rewards2 = PbConfigManager.GetTables().TbSignIn.Get(16).Rewards;
		Dictionary<int, int> rewards3 = PbConfigManager.GetTables().TbSignIn.Get(17).Rewards;
		ThreeDaysRewardItem component = monoData.goRewardItemDay1.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component2 = monoData.goRewardItemDay2.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component3 = monoData.goRewardItemDay31.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component4 = monoData.goRewardItemDay32.gameObject.GetComponent<ThreeDaysRewardItem>();
		foreach (KeyValuePair<int, int> item in rewards)
		{
			component.InitItem(item.Key, item.Value, 15);
		}
		foreach (KeyValuePair<int, int> item2 in rewards2)
		{
			component2.InitItem(item2.Key, item2.Value, 16);
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item3 in rewards3)
		{
			if (num == 0)
			{
				component3.InitItem(item3.Key, item3.Value, 17);
				num++;
			}
			else
			{
				component4.InitItem(item3.Key, item3.Value, 17);
			}
		}
	}

	private void RefreshSignInReward()
	{
		ThreeDaysRewardItem component = monoData.goRewardItemDay1.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component2 = monoData.goRewardItemDay2.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component3 = monoData.goRewardItemDay31.gameObject.GetComponent<ThreeDaysRewardItem>();
		ThreeDaysRewardItem component4 = monoData.goRewardItemDay32.gameObject.GetComponent<ThreeDaysRewardItem>();
		switch (_state)
		{
		case ACTIVITY_STATE.NotStart:
		case ACTIVITY_STATE.Closed:
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long num = _modelShop.GetEndTime(1002);
			if (serverTimeStampMs < num)
			{
				component.UpdateRewardStatus(ThreeDaysRewardItemStatus.NotRecharge);
				component2.UpdateRewardStatus(ThreeDaysRewardItemStatus.NotRecharge);
				component3.UpdateRewardStatus(ThreeDaysRewardItemStatus.NotRecharge);
				component4.UpdateRewardStatus(ThreeDaysRewardItemStatus.NotRecharge);
			}
			break;
		}
		case ACTIVITY_STATE.Running:
		{
			for (int i = 15; i <= 17; i++)
			{
				SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(i);
				if (signIn == null || !modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
				{
					break;
				}
				int todayDayNum = modelActivitySign.GetTodayDayNum(_activityId);
				bool flag = signIn.Days <= todayDayNum;
				bool flag2 = info.RewardSignDays.Contains(signIn.Days);
				switch (i)
				{
				case 15:
					if (flag2)
					{
						component.UpdateRewardStatus(ThreeDaysRewardItemStatus.Received);
					}
					if (flag && !flag2)
					{
						component.UpdateRewardStatus(ThreeDaysRewardItemStatus.CanReceive);
					}
					if (todayDayNum + 1 == signIn.Days)
					{
						component.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitTomorrowReceive);
					}
					break;
				case 16:
					if (flag2)
					{
						component2.UpdateRewardStatus(ThreeDaysRewardItemStatus.Received);
					}
					if (flag && !flag2)
					{
						component2.UpdateRewardStatus(ThreeDaysRewardItemStatus.CanReceive);
					}
					if (todayDayNum + 1 == signIn.Days)
					{
						component2.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitTomorrowReceive);
					}
					break;
				case 17:
					if (flag2)
					{
						component3.UpdateRewardStatus(ThreeDaysRewardItemStatus.Received);
						component4.UpdateRewardStatus(ThreeDaysRewardItemStatus.Received);
					}
					if (flag && !flag2)
					{
						component3.UpdateRewardStatus(ThreeDaysRewardItemStatus.CanReceive);
						component4.UpdateRewardStatus(ThreeDaysRewardItemStatus.CanReceive);
					}
					if (todayDayNum + 1 == signIn.Days)
					{
						component3.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitTomorrowReceive);
						component4.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitTomorrowReceive);
					}
					if (todayDayNum + 2 == signIn.Days)
					{
						component3.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitReceive);
						component4.UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitReceive);
					}
					break;
				}
			}
			break;
		}
		case ACTIVITY_STATE.End:
			break;
		}
	}

	private void OnBuySuccessSignal(int productId)
	{
		if (_productId == productId)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(604uL);
		}
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnCloseClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LimitedOneDayActivityPanelController");
	}

	private void OnBtnGoBuyClick()
	{
		if (!hasBuyRequest)
		{
			_modelShop.GetProductDiscountItemCoust(_productId, 0, out var itemId, out var num);
			if (!_modelItem.CheckIsEnough(itemId, num))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(249uL);
				return;
			}
			ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(92, 1);
			hasBuyRequest = true;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLimitedOneDayActivityPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnGoBuy.onClick.AddListener(OnBtnGoBuyClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnGoBuy.onClick.RemoveListener(OnBtnGoBuyClick);
	}
}

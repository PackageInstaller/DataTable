#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class Store2ViewView : StoreViewBase
{
	private enum LanguageID
	{
		FreeRefreshTips = 613,
		RefreshTips = 612,
		FreeRefresh = 614,
		Refresh = 625,
		RefresEnd = 626,
		Tips = 711,
		EndTimeDesc = 892,
		RefresbTimeDesc = 898
	}

	private MonoStore2View _monoData;

	private ShopList _shopTbData;

	protected long _storeEndTime;

	private long _nextRefTime;

	private uint timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			timerId = 0u;
		}
		timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimerUpdate, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			timerId = 0u;
		}
	}

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStore2View>();
		}
		_monoData.btnFree.onClick.AddListener(OnClickRefresh);
		_monoData.btnRefresh.onClick.AddListener(OnClickRefresh);
		_monoData.btnRefreshEnd.interactable = false;
		Signals.Get<ResetStoreWindowBgSignal>().Dispatch();
	}

	protected override void OnViewDispose()
	{
		_monoData.scrollList.Clear();
		_monoData.btnFree.onClick.RemoveListener(OnClickRefresh);
		_monoData.btnRefresh.onClick.RemoveListener(OnClickRefresh);
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		_shopTbData = PbConfigManager.GetTables().TbShopList.Get(ShopId);
		RefreshShop();
	}

	private void RefreshShop()
	{
		GetProductList();
		if (_productList.Count <= 0)
		{
			UIUtils.SetActive(_monoData.goEmpty, flag: true);
			UIUtils.SetActive(_monoData.goMain, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.goEmpty, flag: false);
		UIUtils.SetActive(_monoData.goMain, flag: true);
		RefreshBtnRefStat();
		_monoData.scrollList.Clear();
		_monoData.scrollList.InitScrollView();
		_monoData.scrollList.UpdateScrollView(_productList);
	}

	private void OnTimerUpdate()
	{
		RefreshShopTime();
	}

	private void RefreshShopTime()
	{
		if (_nextRefTime <= 0 && _storeEndTime <= 0)
		{
			UIUtils.SetActive(_monoData.txtTime.gameObject, flag: false);
			return;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = _storeEndTime - serverTimeStampMs;
		long num2 = _nextRefTime - serverTimeStampMs;
		long num3 = -1L;
		LanguageID enumValue = LanguageID.EndTimeDesc;
		if (num2 > 0)
		{
			num3 = num2;
			enumValue = LanguageID.RefresbTimeDesc;
		}
		else if (num > 0)
		{
			num3 = num;
			enumValue = LanguageID.EndTimeDesc;
		}
		if (num3 > 0)
		{
			string arg = UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num3));
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(enumValue), out var value);
			string text = string.Format(value, arg);
			UIUtils.SetActive(_monoData.txtTime.gameObject, flag: true);
			_monoData.txtTime.SetText(text);
		}
		else
		{
			UIUtils.SetActive(_monoData.txtTime.gameObject, flag: false);
			Signals.Get<UpdateStoreWindowSignal>().Dispatch();
		}
	}

	private void RefreshBtnRefStat()
	{
		_nextRefTime = _modelShop.GetProductRrefresh((ShopRefreshType)_shopTbData.Refresh);
		_storeEndTime = _modelShop.GetEndTime(ShopId);
		_ = _storeEndTime;
		UIUtils.SetActive(_monoData.goAutoRefreshDesc.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnRefresh.gameObject, flag: true);
		UIUtils.SetActive(_monoData.goRefresh, flag: true);
		bool flag = _shopTbData.FreeRefresh > 0 && _shopInfo.freeRefreshCount < _shopTbData.FreeRefresh;
		bool flag2 = false;
		if (!flag)
		{
			flag2 = _shopTbData.PayRefreshCount > 0 && _shopInfo.refreshCount < _shopTbData.PayRefreshCount && _shopTbData.RefreshCostItem.Count >= 2;
		}
		UIUtils.SetActive(_monoData.btnFree.gameObject, flag);
		UIUtils.SetActive(_monoData.btnRefresh.gameObject, flag2);
		UIUtils.SetActive(_monoData.btnRefreshEnd.gameObject, (_shopTbData.FreeRefresh > 0 || _shopTbData.PayRefreshCount > 0) && !flag2 && !flag);
		if (flag)
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.FreeRefresh), out var value);
			string text = string.Format(value, _shopTbData.FreeRefresh - _shopInfo.freeRefreshCount, _shopTbData.FreeRefresh);
			_monoData.txtFreeRefreshDesc.SetText(text);
		}
		else if (flag2)
		{
			int num = _shopTbData.RefreshCostItem.get_Item(0);
			int costNum = _shopTbData.RefreshCostItem.get_Item(1);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("消耗道具信息找不到" + num);
				UIUtils.SetActive(_monoData.btnRefresh.gameObject, flag: false);
			}
			else
			{
				UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgRefreshIcon);
				_monoData.txtRefreshNum1.SetText(UIUtils.GetTextCost(num, costNum));
			}
		}
	}

	private void OnClickRefresh()
	{
		if (_shopTbData.FreeRefresh > 0 && _shopInfo.freeRefreshCount < _shopTbData.FreeRefresh)
		{
			if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_StoreSecConfirm"))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(Util.EnumValue(LanguageID.FreeRefreshTips), Util.EnumValue(LanguageID.Tips), 4, () =>
				{
					_modelShop.Req_RefreshShop((uint)ShopId);
				}, null, null, (bool isOn) =>
				{
					if (isOn)
					{
						PlayerPrefsManager.SetTodayNoTips("TodayNoTips_StoreSecConfirm");
					}
				}, 0uL);
			}
			else
			{
				_modelShop.Req_RefreshShop((uint)ShopId);
			}
		}
		else
		{
			if (_shopTbData.PayRefreshCount <= 0 || _shopInfo.refreshCount >= _shopTbData.PayRefreshCount || _shopTbData.RefreshCostItem.Count < 2)
			{
				return;
			}
			int num = _shopTbData.RefreshCostItem.get_Item(0);
			int num2 = _shopTbData.RefreshCostItem.get_Item(1);
			if (!ModelFacade4All.GetModel<ModelItem>().CheckIsEnoughTryExChange(num, num2))
			{
				return;
			}
			if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_StoreSecConfirm"))
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
				LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.RefreshTips), out var value2);
				string message = string.Format(value2, value, "×" + IntToStringCache.ToStringCached(num2));
				LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.Tips), out var value3);
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, value3, 4, () =>
				{
					_modelShop.Req_RefreshShop((uint)ShopId);
				}, null, null, (bool isOn) =>
				{
					if (isOn)
					{
						PlayerPrefsManager.SetTodayNoTips("TodayNoTips_StoreSecConfirm");
					}
				});
			}
			else
			{
				_modelShop.Req_RefreshShop((uint)ShopId);
			}
		}
	}
}

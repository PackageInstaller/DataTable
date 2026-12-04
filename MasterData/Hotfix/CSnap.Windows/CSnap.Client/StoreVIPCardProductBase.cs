#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class StoreVIPCardProductBase : AUIItemView
{
	protected enum LanguageID
	{
		Obtain = 357,
		DailyObtain = 8200,
		UpperLimit = 8202,
		TodayObtain = 43002
	}

	protected ModelVIP _modelVIP;

	protected MonthlyWeeklyCard _tbData;

	protected VIPCardIds _vipId;

	private uint _timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		Signals.Get<UpdateVipCardSignal>().AddListener(OnUpdateVipCardSignal);
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<UpdateVipCardSignal>().RemoveListener(OnUpdateVipCardSignal);
	}

	protected virtual void BindUI()
	{
		if (_modelVIP == null)
		{
			_modelVIP = ModelFacade4All.GetModel<ModelVIP>();
		}
	}

	public void SetData(VIPCardIds id)
	{
		_vipId = id;
		_tbData = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get((int)_vipId);
		if (_tbData == null)
		{
			CSnapLogInstance.Error("!!!致命异常 月卡id查询不到 id:" + _vipId);
		}
		else
		{
			RefreshUI();
		}
	}

	protected virtual void RefreshUI()
	{
		BindUI();
		RefreshSubscribeState();
	}

	protected virtual void OnRefreshTime()
	{
	}

	protected void OnBtnBuyClick()
	{
		long num = _modelVIP.GetVIPEndTime(_vipId) + (long)(_tbData.Days * 24 * 60 * 60) * 1000L;
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num2 = num - serverTimeStampMs;
		long num3 = (long)(_tbData.MaximumDays * 24 * 60 * 60) * 1000L;
		if (num2 > num3)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(Util.EnumValue(LanguageID.UpperLimit));
		}
		else
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(_tbData.Rechargeid);
		}
	}

	protected void OnBtnHintClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreVIPCardRulePanelController");
	}

	protected void OnBtnPrivilegeHintClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreVIPCardPrivilegePanelController");
	}

	private void OnUpdateVipCardSignal()
	{
		RefreshUI();
	}

	protected virtual bool GetToggleOn()
	{
		return false;
	}

	protected virtual void SetToggleVisible(bool show)
	{
	}

	private void RefreshSubscribeState()
	{
		bool subscribed = _modelVIP.GetSubscribed(_vipId);
		SetToggleVisible(!subscribed);
	}

	private void OnPopSubscribeConfirmWindow()
	{
		ModelVIP.PopSubscribeWindow(_vipId);
	}

	protected void OnBuyClick()
	{
		OnBtnBuyClick();
	}
}

using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityWindowController : ActivityWindowBase
{
	private MonoLaunchActivityWindowController monoData;

	private ActivityTable _activityTable;

	private int _actId;

	private uint _timerId;

	private LaunchActivityTabItem _signTabItem;

	private LaunchActivityTabItem _exclusivePropsTabItem;

	private LaunchActivityTabItem _taskTabItem;

	private LaunchActivityTabItem _shopTabItem;

	private LaunchActivityTabItem _cardCollectTabItem;

	private float lockTime = 2.2f;

	private uint _animClickTimer;

	protected override void OnOpen()
	{
		base.OnOpen();
		DestoryTimer();
		if (_signTabItem == null)
		{
			_signTabItem = monoData.LaunchActivityTabItem01.GetComponent<LaunchActivityTabItem>();
			_exclusivePropsTabItem = monoData.LaunchActivityTabItem02.GetComponent<LaunchActivityTabItem>();
			_taskTabItem = monoData.LaunchActivityTabItem03.GetComponent<LaunchActivityTabItem>();
			_shopTabItem = monoData.LaunchActivityTabItem04.GetComponent<LaunchActivityTabItem>();
			_cardCollectTabItem = monoData.LaunchActivityTabItem05.GetComponent<LaunchActivityTabItem>();
		}
		if (Data != null)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_open");
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			MonoSingleton<UIViewManager>.Instance.LockUITouch();
			_animClickTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnClickAvailable, lockTime);
		}
		RefreshUI();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		DestoryTimer();
	}

	protected override void OnReset()
	{
	}

	private void RefreshUI()
	{
		_activityTable = _modelActivity.GetActTableInfo(_actId);
		if (_activityTable != null)
		{
			RefreshTitleBar();
			_modelActivity.GetActivityNewDot(_actId);
			monoData.txtLaunchActivityTitle.SetTBText(_activityTable.TitleId);
			_signTabItem.SetData(_actId, ActivityPlay.Sign);
			_exclusivePropsTabItem.SetData(_actId, ActivityPlay.ExclusiveProps);
			_taskTabItem.SetData(_actId, ActivityPlay.Task);
			_shopTabItem.SetData(_actId, ActivityPlay.Shop);
			_cardCollectTabItem.SetData(_actId, ActivityPlay.CardCollect);
		}
	}

	private void OnRefreshTime()
	{
		ACTIVITY_STATE actState = _modelActivity.GetActState(_actId);
		if (actState == ACTIVITY_STATE.End || actState == ACTIVITY_STATE.Closed)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			CloseRequest(this);
		}
		else
		{
			monoData.txtLaunchActivityTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
		}
	}

	protected override void __RefreshId(int id, int param)
	{
		RefreshUI();
	}

	private void RefreshTitleBar()
	{
		List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop);
		if (fatherAndChildByPlay.Count > 0)
		{
			int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(fatherAndChildByPlay.get_Item(0), ShopUIStyle.Normal);
			if (activityShopId > 0)
			{
				ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(activityShopId);
				if (shopList != null)
				{
					monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
				}
			}
		}
		monoData.ComTitleBar.SetFuncDesId(95);
		monoData.ComTitleBar.SetTitle(8509);
	}

	private void OnClickAvailable()
	{
		MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
	}

	private void DestoryTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (_animClickTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_animClickTimer);
			MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
			_animClickTimer = 0u;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

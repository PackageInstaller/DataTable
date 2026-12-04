#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityLimitedDropPanelController : ActivityPanelBase
{
	private enum UIStyle
	{
		None,
		Cur,
		Next
	}

	private enum LanguageID
	{
		CurTimeDesc = 190012,
		NextTimeDesc = 190011,
		TaskModeTitleDesc = 190032,
		TaskTitleDesc = 190008
	}

	private MonoActivityLimitedDropPanelController monoData;

	private ModelLimitedTimeEvent _modelLimitedTimeEvent;

	private LimitedTimeEventInfo _eventInfo;

	private new int _actId;

	private uint _timerId;

	private const int ModeConfig = 10038;

	private UIStyle _uiStyle;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelLimitedTimeEvent == null)
		{
			_modelLimitedTimeEvent = ModelFacade4All.GetModel<ModelLimitedTimeEvent>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		RefreshUI();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshActivityUI();
	}

	private void RefreshUI()
	{
		RefreshActivityUI();
		RefreshLimitedTimeEventUI();
	}

	private void RefreshActivityUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			monoData.txtDesc.SetTBText(actTableInfo.SubTitleId);
		}
	}

	private void RefreshLimitedTimeEventUI()
	{
		_eventInfo = GetCurrentOrNextEventData();
		if (_eventInfo == null)
		{
			HandleNoEventData();
			return;
		}
		RefreshLimitedTimeEventInfo(_eventInfo);
		UpdateRewardScrollView(_eventInfo);
		switch (_uiStyle)
		{
		case UIStyle.Cur:
			RefreshCurLimitedTimeEvent(_eventInfo);
			break;
		case UIStyle.Next:
			RefreshNextLimitedTimeEvent(_eventInfo);
			break;
		case UIStyle.None:
			break;
		}
	}

	private void RefreshLimitedTimeEventInfo(LimitedTimeEventInfo eventData)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10038);
		if (gameConst != null && eventData.Index < gameConst.IntArray.Count)
		{
			int num = gameConst.IntArray.get_Item(eventData.Index);
			if (num <= 0)
			{
				monoData.txtTaskDesc.SetText(Util.EnumValue(LanguageID.TaskTitleDesc));
			}
			else
			{
				GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(num);
				if (gameModeLobby != null)
				{
					LocalizationManager.Instance.TryGetLanguage((ulong)gameModeLobby.GameModeName.Value, out var value);
					monoData.txtTaskDesc.SetText(Util.EnumValue(LanguageID.TaskModeTitleDesc), value);
				}
			}
		}
		monoData.txtProgress.SetText($"{eventData.TodayCount}/{eventData.DailyMaxCount}");
		switch (_uiStyle)
		{
		case UIStyle.None:
			UIUtils.SetActive(monoData.goComplete, flag: false);
			UIUtils.SetActive(monoData.btnGoto.gameObject, flag: false);
			break;
		case UIStyle.Cur:
			if (eventData.TodayCount >= eventData.DailyMaxCount)
			{
				UIUtils.SetActive(monoData.goComplete, flag: true);
				UIUtils.SetActive(monoData.btnGoto.gameObject, flag: false);
			}
			else
			{
				UIUtils.SetActive(monoData.goComplete, flag: false);
				UIUtils.SetActive(monoData.btnGoto.gameObject, flag: true);
			}
			break;
		case UIStyle.Next:
			UIUtils.SetActive(monoData.goComplete, flag: false);
			UIUtils.SetActive(monoData.btnGoto.gameObject, flag: false);
			break;
		}
	}

	private LimitedTimeEventInfo GetCurrentOrNextEventData()
	{
		LimitedTimeEventInfo curOpenInfo = _modelLimitedTimeEvent.GetCurOpenInfo();
		if (curOpenInfo != null)
		{
			RefreshCurLimitedTimeEvent(curOpenInfo);
			_uiStyle = UIStyle.Cur;
			return curOpenInfo;
		}
		LimitedTimeEventInfo nextOpenInfo = _modelLimitedTimeEvent.GetNextOpenInfo();
		if (nextOpenInfo != null)
		{
			RefreshNextLimitedTimeEvent(nextOpenInfo);
			_uiStyle = UIStyle.Next;
			return nextOpenInfo;
		}
		return null;
	}

	private void HandleNoEventData()
	{
		CSnapLogInstance.Error("数据为空无法刷新界面");
		_uiStyle = UIStyle.None;
	}

	private void UpdateRewardScrollView(LimitedTimeEventInfo eventData)
	{
		List<RewardData> dataList = (from item in eventData.Reward
			where int.TryParse(item.Key, out var _)
			select new RewardData((uint)int.Parse(item.Key), item.Value)).ToList();
		monoData.scrollReward.UpdateScrollView(dataList);
	}

	private void RefreshCurLimitedTimeEvent(LimitedTimeEventInfo data)
	{
	}

	private void RefreshNextLimitedTimeEvent(LimitedTimeEventInfo data)
	{
	}

	private void OnRefreshTime()
	{
		RefreshTime();
	}

	private void RefreshTime()
	{
		if (_eventInfo != null && _uiStyle != UIStyle.None)
		{
			switch (_uiStyle)
			{
			case UIStyle.Cur:
			{
				long serverTimeStampMs2 = Util.GetServerTimeStampMs();
				long num2 = Util.GetNextServerRefreshUtc(-1L) * 1000 - serverTimeStampMs2;
				monoData.txtTime.SetText(Util.EnumValue(LanguageID.CurTimeDesc), UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num2)));
				break;
			}
			case UIStyle.Next:
			{
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				long num = _eventInfo.StartTime - serverTimeStampMs;
				monoData.txtTime.SetText(Util.EnumValue(LanguageID.NextTimeDesc), UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num)));
				break;
			}
			}
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnGotoClick()
	{
		if (_eventInfo == null)
		{
			return;
		}
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10038);
		if (gameConst != null && _eventInfo.Index < gameConst.IntArray.Count)
		{
			int num = gameConst.IntArray.get_Item(_eventInfo.Index);
			if (num <= 0)
			{
				NavigateController.Instance.DoNavigateByCustom(ENavigate.GoToLobby, 0, 0);
			}
			else
			{
				NavigateController.Instance.DoNavigateByCustom(ENavigate.GameModeLobby, num, 0);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityLimitedDropPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnGoto.onClick.AddListener(OnBtnGotoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnGoto.onClick.RemoveListener(OnBtnGotoClick);
	}
}

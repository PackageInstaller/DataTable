using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityLimitedDropPanelTemplateController : ActivityMouldBase
{
	private enum UIStyle
	{
		None,
		Battle,
		Preview
	}

	private MonoActivityLimitedDropPanelTemplateController monoData;

	private uint _timerId;

	private ModelLimitedTimeEvent _modelLimitedTimeEvent;

	private LimitedTimeEventInfo _eventInfo;

	private UIStyle _style;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityLimitedDropPanelTemplateController>();
		}
		if (_modelLimitedTimeEvent == null)
		{
			_modelLimitedTimeEvent = ModelFacade4All.GetModel<ModelLimitedTimeEvent>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		monoData.btnGoto.onClick.AddListener(OnBtnGotoClick);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		monoData.btnGoto.onClick.RemoveListener(OnBtnGotoClick);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		if (_modelLimitedTimeEvent.GetIsBattleStage(_actId) > 0)
		{
			_style = UIStyle.Battle;
		}
		else
		{
			_style = UIStyle.Preview;
		}
		RefreshStyleUI();
	}

	private void RefreshUI()
	{
		Refresh();
		RefreshBaseUI();
	}

	private void RefreshBaseUI()
	{
		_eventInfo = GetCurrentOrNextEventData();
	}

	private void RefreshStyleUI()
	{
		switch (_style)
		{
		case UIStyle.Preview:
		{
			int previewRewardItemId = _modelLimitedTimeEvent.GetPreviewRewardItemId(_actId);
			if (previewRewardItemId <= 0)
			{
				break;
			}
			ActivityBattleLimitExtraDrop activityBattleLimitExtraDrop2 = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.Get(previewRewardItemId);
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(activityBattleLimitExtraDrop2.Reward.First().Key);
			if (itemsBase2.ItemsShow.Length != 0)
			{
				List<RewardData> dataList2 = UIUtils.ItemsShow2RewardDataList(itemsBase2.ItemsShow, itemsBase2.Type);
				monoData.scrollReward.UpdateScrollView(dataList2);
			}
			else
			{
				List<RewardData> list2 = new List<RewardData>();
				foreach (KeyValuePair<int, int> item3 in activityBattleLimitExtraDrop2.Reward)
				{
					RewardData item2 = new RewardData((uint)item3.Key, item3.Value);
					list2.Add(item2);
				}
				monoData.scrollReward.UpdateScrollView(list2);
			}
			monoData.txtProgress.gameObject.SetActive(value: false);
			monoData.btnGoto.gameObject.SetActive(value: false);
			monoData.goComplete.gameObject.SetActive(value: false);
			break;
		}
		case UIStyle.Battle:
		{
			int isBattleStage = _modelLimitedTimeEvent.GetIsBattleStage(_actId);
			ActivityBattleLimitExtraDrop activityBattleLimitExtraDrop = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.Get(isBattleStage);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(activityBattleLimitExtraDrop.Reward.First().Key);
			if (itemsBase.ItemsShow.Length != 0)
			{
				List<RewardData> dataList = UIUtils.ItemsShow2RewardDataList(itemsBase.ItemsShow, itemsBase.Type);
				monoData.scrollReward.UpdateScrollView(dataList);
			}
			else
			{
				List<RewardData> list = new List<RewardData>();
				foreach (KeyValuePair<int, int> item4 in activityBattleLimitExtraDrop.Reward)
				{
					RewardData item = new RewardData((uint)item4.Key, item4.Value);
					list.Add(item);
				}
				monoData.scrollReward.UpdateScrollView(list);
			}
			_modelLimitedTimeEvent.GetPreviewRewardList(_actId, isBattleStage);
			int maxCount = _modelLimitedTimeEvent.GetMaxCount(isBattleStage);
			int curCount = _modelLimitedTimeEvent.GetCurCount(_actId, isBattleStage);
			monoData.btnGoto.gameObject.SetActive(curCount < maxCount);
			monoData.goComplete.gameObject.SetActive(curCount >= maxCount);
			monoData.txtProgress.gameObject.SetActive(value: true);
			monoData.txtProgress.SetText($"{curCount}/{maxCount}");
			if (activityBattleLimitExtraDrop != null)
			{
				GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(activityBattleLimitExtraDrop.ModleId);
				if (gameModeLobby != null)
				{
					LocalizationManager.Instance.TryGetLanguage((ulong)gameModeLobby.GameModeName.Value, out var value);
					monoData.txtTaskDesc.SetText(190032uL, value);
				}
			}
			else
			{
				monoData.txtTaskDesc.SetText(190008uL);
			}
			break;
		}
		}
	}

	private LimitedTimeEventInfo GetCurrentOrNextEventData()
	{
		LimitedTimeEventInfo curOpenInfo = _modelLimitedTimeEvent.GetCurOpenInfo();
		if (curOpenInfo != null)
		{
			return curOpenInfo;
		}
		LimitedTimeEventInfo nextOpenInfo = _modelLimitedTimeEvent.GetNextOpenInfo();
		if (nextOpenInfo != null)
		{
			return nextOpenInfo;
		}
		return null;
	}

	private void OnBtnGotoClick()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(28);
	}

	private void OnRefreshTime()
	{
		RefreshTime();
	}

	private void RefreshTime()
	{
		if (_style != UIStyle.None)
		{
			switch (_style)
			{
			case UIStyle.Battle:
			{
				long serverTimeStampMs2 = Util.GetServerTimeStampMs();
				long num2 = Util.GetNextServerRefreshUtc(-1L) * 1000 - serverTimeStampMs2;
				monoData.txtTime.SetText(190012uL, UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num2)));
				break;
			}
			case UIStyle.Preview:
			{
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				int previewRewardItemId = _modelLimitedTimeEvent.GetPreviewRewardItemId(_actId);
				long num = _modelLimitedTimeEvent.GetNextBattleStageStartTime(previewRewardItemId) - serverTimeStampMs;
				monoData.txtTime.SetText(190011uL, UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num)));
				break;
			}
			}
		}
	}

	public override void __RefreshUI()
	{
		RefreshUI();
	}
}

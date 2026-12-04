using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Model;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityTowerRankPanelController : ActivityPanelBase
{
	private enum ERankUpdateTimeType
	{
		None,
		By4AM,
		ByDay
	}

	[SerializeField]
	private List<ActivityTowerRankPlayerScoreShowItem> rankPlayerList;

	private MonoActivityTowerRankPanelController monoData;

	private ModelRank _modelRank;

	private ModelActivity _modelAct;

	private ModelTower _modelTower;

	private int _curActId;

	private ActRankData _curRankActData;

	private RankInfo _curRankData;

	private uint _timerId;

	private bool isOnReq;

	private long _nextRefreshTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		monoData.animationActivityComBg.Rewind("Ani_ActivityComBg_In");
		monoData.animationActivityComBg.Play("Ani_ActivityComBg_In");
		InitData();
		InitGO();
		InitListeners();
		RefreshUI();
	}

	protected override void OnClose()
	{
		base.OnClose();
		ClearData();
		ClearGO();
		ClearListeners();
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_curActId);
	}

	private void OnBtnRankClick()
	{
		int id = _curRankActData.rankRuleCfg.Id;
		_modelRank.OpenRankWindow(id);
	}

	private void OnBtnRewardClick()
	{
		_modelRank.SetTempData(_curRankData, _curRankActData);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ActivityRankRewardPanelController");
	}

	private void OnBtnComBtnV2ItemYClick()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		NavigateController.Instance.DoActivityNavigateByNavId(28);
	}

	private void InitData()
	{
		if (_modelRank == null)
		{
			_modelRank = ModelFacade4Lobby.GetModel<ModelRank>();
		}
		if (_modelAct == null)
		{
			_modelAct = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelTower == null)
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_curActId = activityParamData.actId;
		}
		_curRankActData = new ActRankData(_curActId);
		if (_curRankActData.rankRuleCfg != null)
		{
			SendReq();
		}
	}

	private void InitGO()
	{
	}

	private void InitListeners()
	{
		Signals.Get<RankServerDataUpdated>().AddListener(RefreshRankData);
	}

	private void ClearData()
	{
		DestroyTimer();
		if (_curRankData != null)
		{
			_curRankData.Dispose();
			_curRankData = null;
		}
		_curRankActData.Dispose();
	}

	private void ClearGO()
	{
	}

	private void ClearListeners()
	{
		Signals.Get<RankServerDataUpdated>().RemoveListener(RefreshRankData);
	}

	private void RefreshUI()
	{
		RefreshTitle();
		RefreshDataUI();
		CheckDailyTimer();
	}

	private void RefreshRankData(SC_GetRank rankData)
	{
		isOnReq = false;
		if (rankData != null)
		{
			if (_curRankData == null)
			{
				_curRankData = new RankInfo(rankData, _modelRank.Gap);
			}
			else
			{
				_curRankData.UpdateRankList(rankData);
			}
			RefreshDataUI();
		}
	}

	private void RefreshDataUI()
	{
		RefreshRankList();
		RefreshSelfRank();
	}

	private void RefreshTitle()
	{
		monoData.txtTitle.SetText(8025uL);
	}

	private void RefreshRankList()
	{
		monoData.goRankList.gameObject.SetActive(!isOnReq);
		if (isOnReq)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			ActivityTowerRankPlayerScoreShowItem activityTowerRankPlayerScoreShowItem = rankPlayerList.get_Item(i);
			ActivityRankReward rewardData = ((i < _curRankActData.actRankRewardData.topRewardList.Count) ? _curRankActData.actRankRewardData.topRewardList.get_Item(i) : null);
			if (_curRankData == null || _curRankData.showRankList.Count == 0 || i >= _curRankData.showRankList.Count)
			{
				activityTowerRankPlayerScoreShowItem.SetData(isEmpty: true, rewardData);
			}
			else
			{
				activityTowerRankPlayerScoreShowItem.SetData(isEmpty: false, rewardData, _curRankData.showRankList.get_Item(i));
			}
		}
	}

	private void RefreshSelfRank()
	{
		if (_curRankData == null || _curRankData.GetSelfRankData() == null)
		{
			monoData.txtSelfRank.SetText(8037uL);
			monoData.txtSelfScore.SetText($"0");
			monoData.txtSelfReward.SetTBText(8116);
			UIUtils.SetActive(monoData.scrollRewardList.gameObject, flag: false);
			return;
		}
		RankData selfRankData = _curRankData.GetSelfRankData();
		if (_curRankData.GetSelfRankData().RankIndex == 0)
		{
			monoData.txtSelfRank.SetText(8037uL);
			monoData.txtSelfScore.SetText(LongToStringCache.ToStringCached(selfRankData.Score));
			monoData.txtSelfReward.SetTBText(8116);
			UIUtils.SetActive(monoData.scrollRewardList.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.scrollRewardList.gameObject, flag: true);
		(bool, int) rankRange = GetRankRange();
		bool item = rankRange.Item1;
		int num = (item ? 8038 : 8109);
		LocalizationManager.Instance.TryGetLanguage((ulong)num, out var value);
		if (item)
		{
			string text = string.Format(value, rankRange.Item2);
			monoData.txtSelfRank.SetText(text);
			monoData.txtSelfReward.SetText(IntToStringCache.ToStringCached(rankRange.Item2));
			ActivityRankReward activityRankReward = _curRankActData.actRankRewardData.topRewardList.get_Item(_curRankData.GetSelfRankData().RankIndex - 1);
			List<RewardData> list = new List<RewardData>();
			foreach (KeyValuePair<int, int> item3 in activityRankReward.Reward)
			{
				list.Add(new RewardData((uint)item3.Key, item3.Value));
			}
			monoData.scrollRewardList.UpdateScrollView(list);
			_modelRank.SetTempRange(_curRankData.GetSelfRankData().RankIndex, isTopThree: true);
		}
		else
		{
			int item2 = rankRange.Item2;
			_modelRank.SetTempRange(item2, isTopThree: false);
			for (int i = 0; i < _curRankActData.actRankRewardData.rankRangeRewardList.Count; i++)
			{
				ActivityRankReward activityRankReward2 = _curRankActData.actRankRewardData.rankRangeRewardList.get_Item(i);
				if (item2 <= activityRankReward2.RankFirst / 100 || item2 > activityRankReward2.RankSecond / 100)
				{
					continue;
				}
				bool flag = activityRankReward2.RankFirst == 0;
				int num2 = activityRankReward2.RankFirst / 100;
				int num3 = activityRankReward2.RankSecond / 100;
				string value2 = "";
				if (flag)
				{
					LocalizationManager.Instance.TryGetLanguage(8029uL, out value2);
					monoData.txtSelfReward.SetText(string.Format(value2, num3));
				}
				else
				{
					LocalizationManager.Instance.TryGetLanguage(8030uL, out value2);
					monoData.txtSelfReward.SetText(string.Format(value2, num2, num3));
				}
				List<RewardData> list2 = new List<RewardData>();
				foreach (KeyValuePair<int, int> item4 in activityRankReward2.Reward)
				{
					list2.Add(new RewardData((uint)item4.Key, item4.Value));
				}
				monoData.scrollRewardList.UpdateScrollView(list2);
			}
			monoData.txtSelfRank.SetText(string.Format(value, item2));
		}
		monoData.txtSelfScore.SetText(LongToStringCache.ToStringCached(selfRankData.Score));
	}

	private void RefreshTimeCD()
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (serverTimeStamp <= _nextRefreshTime)
		{
			LocalizationManager.Instance.TryGetLanguage(8032uL, out var value);
			string text = $"{value}{UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromSeconds(_nextRefreshTime - serverTimeStamp))}";
			monoData.txtTimeLeft.SetText(text);
		}
		else
		{
			DestroyTimer();
			UpdateNextRefreshTime();
			SendReq();
		}
	}

	private void UpdateNextRefreshTime()
	{
		if (_curRankActData.actRankCtrCfg.RefreshType == 2)
		{
			_nextRefreshTime = Util.GetCurrentDayKeyTimestamp(24, 0, 0, -1L);
		}
		else if (_curRankActData.actRankCtrCfg.RefreshType == 1)
		{
			_nextRefreshTime = Util.GetNextServerRefreshUtc(-1L);
		}
	}

	private void CheckDailyTimer()
	{
		UpdateNextRefreshTime();
		RefreshTimeCD();
		DestroyTimer();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTimeCD, 0f, -1, 1f);
	}

	private void DestroyTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private (bool, int) GetRankRange()
	{
		if (_curRankData != null && _curRankData.GetSelfRankData() != null)
		{
			RankData selfRankData = _curRankData.GetSelfRankData();
			List<ActivityRankReward> dataList = PbConfigManager.GetTables().TbActivityRankReward.DataList;
			int num = 0;
			foreach (ActivityRankReward item in dataList)
			{
				if (item.Type == 1 && item.RankFirst > num)
				{
					num = item.RankFirst;
				}
			}
			if (selfRankData.RankIndex <= num)
			{
				return (true, selfRankData.RankIndex);
			}
			int rewardMiniCount = _curRankActData.actRankCtrCfg.RewardMiniCount;
			return (false, (int)math.ceil((float)selfRankData.RankIndex * 100f / (float)math.max(_curRankData.totalCount, rewardMiniCount)));
		}
		return (false, 0);
	}

	private void SendReq()
	{
		isOnReq = true;
		_ = _curRankActData.actRankRewardData.topRewardList.get_Item(0).RankFirst;
		_ = _curRankActData.actRankRewardData.topRewardList.Count;
		int id = _curRankActData.rankRuleCfg.Id;
		_modelRank.ReqRankDataByNum(id, 1, 3);
	}

	protected override void __RefreshId(int id)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityTowerRankPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnRank.onClick.AddListener(OnBtnRankClick);
		monoData.btnReward.onClick.AddListener(OnBtnRewardClick);
		monoData.btnComBtnV2ItemY.onClick.AddListener(OnBtnComBtnV2ItemYClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnRank.onClick.RemoveListener(OnBtnRankClick);
		monoData.btnReward.onClick.RemoveListener(OnBtnRewardClick);
		monoData.btnComBtnV2ItemY.onClick.RemoveListener(OnBtnComBtnV2ItemYClick);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaRewardUITask(string _1) : UITask(_1)
{
	private const string TabTypeParam = "ArenaRewardTabType";

	private ArenaRewardUIController m_mainCtrl;

	private ArenaPlayerInfo m_arenaPlayerInfo;

	private ConfigDataArenaSeasonLevelInfo m_currentLevelInfo;

	private ArenaRewardTabType m_tabType;

	private DateTime m_lastUpdateTime;

	private float m_countdownTimer;

	private readonly List<ConfigDataArenaSeasonLevelInfo> m_seasonLevelInfos = new List<ConfigDataArenaSeasonLevelInfo>();

	private readonly List<ArenaShiLunMissionUIData> m_shiLunMissions = new List<ArenaShiLunMissionUIData>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaRewardUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaRewardUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaRewardUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaRewardUIController"),
			m_ctrlName = "ArenaRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaRewardUITask StartUITask(ArenaRewardTabType _1 = ArenaRewardTabType.Reward)
	{
		if (!ArenaHelper._0024GDb())
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArenaRewardUITask).Name);
		uIIntentCustom.SetParam("ArenaRewardTabType", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as ArenaRewardUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractIntent(_1 as UIIntentCustom);
		RegisterEvents();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractIntent(_1 as UIIntentCustom);
		RegisterEvents();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		UnregisterEvents();
		base.OnPause();
	}

	protected override void OnStop()
	{
		UnregisterEvents();
		base.OnStop();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		ExtractIntent(_1 as UIIntentCustom);
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		RefreshData();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ArenaRewardUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.EventOnClose = OnClose;
			m_mainCtrl.EventOnTabChanged = OnTabChanged;
			m_mainCtrl.EventOnGetLevelReward = OnGetLevelReward;
			m_mainCtrl.EventOnGetMissionReward = OnGetMissionReward;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowUI(m_arenaPlayerInfo, m_currentLevelInfo, m_seasonLevelInfos, m_shiLunMissions, m_tabType);
		UpdateRedPoint();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose = null;
			m_mainCtrl.EventOnTabChanged = null;
			m_mainCtrl.EventOnGetLevelReward = null;
			m_mainCtrl.EventOnGetMissionReward = null;
		}
		m_mainCtrl = null;
		m_currentLevelInfo = null;
		m_seasonLevelInfos.Clear();
		m_shiLunMissions.Clear();
		base.ClearAllContextAndRes();
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_countdownTimer += Time.deltaTime;
		if (!(m_countdownTimer < 1f))
		{
			m_countdownTimer--;
			DateTime now = GameStaticVar.gamePlayer._0024Jpd();
			bool flag = m_shiLunMissions.Any((ArenaShiLunMissionUIData arenaShiLunMissionUIData) => arenaShiLunMissionUIData.IsRewardLocked(m_lastUpdateTime) != arenaShiLunMissionUIData.IsRewardLocked(now));
			m_lastUpdateTime = now;
			if (flag)
			{
				RefreshData();
				RefreshViewData();
				UpdateRedPoint();
			}
			m_mainCtrl.UpdateCountdown(now);
		}
	}

	private void ExtractIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_tabType = _1.GetStructParam<ArenaRewardTabType>("ArenaRewardTabType");
		}
	}

	private void RefreshData()
	{
		m_arenaPlayerInfo = GameStaticVar.gamePlayer._0024KBD();
		m_lastUpdateTime = GameStaticVar.gamePlayer._0024Jpd();
		RefreshSeasonLevelInfos();
		RefreshShiLunMissions();
	}

	private void RefreshSeasonLevelInfos()
	{
		m_currentLevelInfo = null;
		m_seasonLevelInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == m_arenaPlayerInfo.Season)
			{
				if (item.Value.Level == m_arenaPlayerInfo.Level)
				{
					m_currentLevelInfo = item.Value;
				}
				if (item.Value.RewardDrop != 0)
				{
					m_seasonLevelInfos.Add(item.Value);
				}
			}
		}
		m_seasonLevelInfos.Sort((ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo2, ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo3) => configDataArenaSeasonLevelInfo2.Level.CompareTo(configDataArenaSeasonLevelInfo3.Level));
		foreach (int level in m_arenaPlayerInfo.RewardReceivedLevel)
		{
			ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = m_seasonLevelInfos.Find((ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo2) => configDataArenaSeasonLevelInfo2.Level == level);
			if (configDataArenaSeasonLevelInfo != null)
			{
				m_seasonLevelInfos.Remove(configDataArenaSeasonLevelInfo);
				m_seasonLevelInfos.Add(configDataArenaSeasonLevelInfo);
			}
		}
	}

	private void RefreshShiLunMissions()
	{
		m_shiLunMissions.Clear();
		List<ILBGamePlayerProcessingMissionBase> list = GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_ArenaCopreation).ToList();
		List<int> list2 = GameStaticVar.gamePlayer._0024uRD().ToList();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(m_arenaPlayerInfo.Season);
		if (configDataArenaSeasonInfo == null || configDataArenaSeasonInfo.CopreationTaskList.Count == 0)
		{
			return;
		}
		DateTime now = GameStaticVar.gamePlayer._0024Jpd();
		DateTime dateTime = GameStaticVar.gamePlayer._0024JBD();
		foreach (ArenaSeasonInfoCopreationTaskList taskInfo in configDataArenaSeasonInfo.CopreationTaskList)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = list.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2) => iLBGamePlayerProcessingMissionBase2._0024GBe() == taskInfo.MissionId);
			bool flag = list2.Contains(taskInfo.MissionId);
			if (iLBGamePlayerProcessingMissionBase == null && !flag)
			{
				continue;
			}
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(taskInfo.MissionId);
			if (configDataMissionInfo != null)
			{
				DateTime dateTime2 = ((iLBGamePlayerProcessingMissionBase != null && taskInfo.RewardLockTime > 0) ? dateTime.AddDays(taskInfo.RewardLockTime) : DateTime.MinValue);
				if (dateTime2 <= now)
				{
					dateTime2 = DateTime.MinValue;
				}
				m_shiLunMissions.Add(new ArenaShiLunMissionUIData
				{
					Mission = iLBGamePlayerProcessingMissionBase,
					Config = configDataMissionInfo,
					RewardLockTime = dateTime2,
					IsReceived = flag
				});
			}
		}
		m_shiLunMissions.Sort((ArenaShiLunMissionUIData arenaShiLunMissionUIData, ArenaShiLunMissionUIData arenaShiLunMissionUIData2) =>
		{
			int num = arenaShiLunMissionUIData.IsRewardLocked(now).CompareTo(arenaShiLunMissionUIData2.IsRewardLocked(now));
			if (num != 0)
			{
				return num;
			}
			num = GetMissionSortState(arenaShiLunMissionUIData).CompareTo(GetMissionSortState(arenaShiLunMissionUIData2));
			return (num == 0) ? arenaShiLunMissionUIData.Config.SortId.CompareTo(arenaShiLunMissionUIData2.Config.SortId) : num;
		});
	}

	private static int GetMissionSortState(ArenaShiLunMissionUIData _1)
	{
		if (_1.IsReceived)
		{
			return 2;
		}
		if (_1.Mission == null || !_1.Mission._0024hBe())
		{
			return 1;
		}
		return 0;
	}

	private void OnClose()
	{
		m_mainCtrl.CloseUI(Pause);
	}

	private void OnTabChanged(ArenaRewardTabType _1)
	{
		m_tabType = _1;
	}

	private void OnGetLevelReward(int _1, int _1)
	{
		if (!ArenaHelper._0024GDb())
		{
			return;
		}
		ArenaReceiveLevelRewardReqNetTask arenaReceiveLevelRewardReqNetTask = new ArenaReceiveLevelRewardReqNetTask(_1, _1);
		arenaReceiveLevelRewardReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is ArenaReceiveLevelRewardReqNetTask { IsNetworkError: false, Result: 0 } arenaReceiveLevelRewardReqNetTask2)
			{
				RefreshData();
				RefreshViewData();
				UpdateRedPoint();
				ShowRewardUITask.StartUITask(arenaReceiveLevelRewardReqNetTask2.Rewards);
			}
		};
		arenaReceiveLevelRewardReqNetTask.Start();
	}

	private void OnGetMissionReward(int _1)
	{
		if (!ArenaHelper._0024GDb())
		{
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024URD(_1);
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		if (iLBGamePlayerProcessingMissionBase == null || !iLBGamePlayerProcessingMissionBase._0024hBe() || iLBGamePlayerProcessingMissionBase._0024KBe(dateTime))
		{
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is MissionCompletedConfirmReqNetTask { IsNetworkError: false, Result: 0 } missionCompletedConfirmReqNetTask2)
			{
				RefreshData();
				RefreshViewData();
				UpdateRedPoint();
				RefreshArenaMainTaskTopInfo();
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void EventOnInitArenaSeasonNtf()
	{
		RefreshData();
		RefreshViewData();
		UpdateRedPoint();
	}

	private void RefreshViewData()
	{
		m_mainCtrl.RefreshData(m_arenaPlayerInfo, m_currentLevelInfo, m_seasonLevelInfos, m_shiLunMissions);
	}

	private void UpdateRedPoint()
	{
		ArenaHelper._0024kDb(m_arenaPlayerInfo);
		m_mainCtrl.UpdateTabRedPoint(ArenaHelper._0024HDb(m_arenaPlayerInfo), ArenaHelper._0024KDb(m_arenaPlayerInfo));
	}

	private void RefreshArenaMainTaskTopInfo()
	{
		(UIManager.Instance.FindUITaskWithName(typeof(ArenaUITask).Name, _1: false) as ArenaUITask)?.RefreshTopInfo();
	}

	private void RegisterEvents()
	{
		m_playerContext.EventOnInitArenaSeasonNtf -= EventOnInitArenaSeasonNtf;
		m_playerContext.EventOnInitArenaSeasonNtf += EventOnInitArenaSeasonNtf;
	}

	private void UnregisterEvents()
	{
		m_playerContext.EventOnInitArenaSeasonNtf -= EventOnInitArenaSeasonNtf;
	}
}

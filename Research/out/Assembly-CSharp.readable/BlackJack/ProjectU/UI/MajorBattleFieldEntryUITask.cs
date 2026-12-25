using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldEntryUITask(string p1) : UITask(p1)
{
	private const string EntryIdKey = "EntryId";

	private int m_entryId;

	private MajorBattleFieldEntryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldEntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoGameEntryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldEntryUIController"),
			m_ctrlName = "MajorBattleFieldEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MajorBattleFieldEntryUITask StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_MajorBattleField) || !OperateActivityUIUtil.IsActivityOpen(p2, p2: true))
		{
			return null;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo().Values.FirstOrDefault((ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo2) => configDataMajorBattleFieldEntryInfo2.OperationalActivityId == p2);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			Debug.LogError("[大战场] MajorBattleField entry config not found, activityId:" + p2);
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "MajorBattleFieldEntryUITask");
		uIIntentReturnable.SetParam("EntryId", configDataMajorBattleFieldEntryInfo.ID);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, (bool flag) =>
		{
			if (flag)
			{
				p3?.Invoke();
			}
		}) as MajorBattleFieldEntryUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void InitIntent(UIIntent p1)
	{
		m_entryId = ((UIIntentCustom)p1).GetStructParam<int>("EntryId");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = (MajorBattleFieldEntryUIController)m_uiCtrlArray[0];
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		m_mainCtrl.SetButtonClickListener("m_startButton", OnStartButtonClick);
		m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionButtonClick);
		m_mainCtrl.SetButtonClickListener("m_anecdoteButton", OnAnecdoteButtonClick);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWait);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWait);
		base.UnregisterPlayerContextEvents();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateRedPoints(m_entryId);
	}

	internal static bool UpdateRedPoints(int p1)
	{
		bool flag = CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_MajorBattleField);
		bool flag2 = HasAnecdoteReward(p1);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MAJORBATTLE_MISSION, flag ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MAJORBATTLE_EASTEREGG, flag2 ? 1 : 0);
		return flag | flag2;
	}

	private static bool HasAnecdoteReward(int p1)
	{
		MajorBattleFieldEntryInfo entry = GameStaticVar.gamePlayer._0024ODe(p1);
		if (entry == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo().Values.Any((ConfigDataMajorBattleFieldAnecdoteInfo configDataMajorBattleFieldAnecdoteInfo) => configDataMajorBattleFieldAnecdoteInfo.EntryId == p1 && configDataMajorBattleFieldAnecdoteInfo.AchievementIds.Count > 0 && configDataMajorBattleFieldAnecdoteInfo.AchievementIds.All(GameStaticVar.gamePlayer._0024yKd) && (!entry.AnecdoteRewardStates.ContainsKey(configDataMajorBattleFieldAnecdoteInfo.ID) || !entry.AnecdoteRewardStates.get_Item(configDataMajorBattleFieldAnecdoteInfo.ID) || (configDataMajorBattleFieldAnecdoteInfo.PerformanceId > 0 && (!entry.PerformanceRewardStates.ContainsKey(configDataMajorBattleFieldAnecdoteInfo.PerformanceId) || !entry.PerformanceRewardStates.get_Item(configDataMajorBattleFieldAnecdoteInfo.PerformanceId)))));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
			MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
			if (majorBattleFieldRunInfo != null && majorBattleFieldRunInfo.IsFinish)
			{
				new MajorBattleFieldRunResetReqNetTask(m_entryId).Send(null);
			}
		}
		m_mainCtrl.Refresh(ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId).SubTitle);
	}

	protected override void OnReconnectInitEnd()
	{
		RefreshRedPoints();
	}

	private void OnMissionCompleteWait(ILBGamePlayerProcessingMissionBase p1)
	{
		RefreshRedPoints();
	}

	private void RefreshRedPoints()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
			{
				if (flag2)
				{
					Pause();
				}
			});
		});
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MajorBattleField);
	}

	private void OnMissionButtonClick(UIControllerBase p1)
	{
		CommonActivityAchievementUITask.StartUITask(m_currIntent, MissionType.MissionType_MajorBattleField, RefreshRedPoints, RefreshRedPoints, StringTableId.StringTableId_ActivityMissionTabStr.GetString(), p6: true);
	}

	private void OnStartButtonClick(UIControllerBase p1)
	{
		if (!OperateActivityUIUtil.IsActivityOpen(ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId).OperationalActivityId, p2: true))
		{
			return;
		}
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
		if (majorBattleFieldRunInfo != null && !majorBattleFieldRunInfo.IsFinish)
		{
			MajorBattleFieldMapUITask.StartUITask(m_currIntent, m_entryId, null, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			});
			return;
		}
		MajorBattleFieldStageUITask.StartUITask(m_currIntent, m_entryId, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAnecdoteButtonClick(UIControllerBase p1)
	{
		MajorBattleFieldEasterEggUITask.StartUITask(m_entryId);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_RenShengRuXi");
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaMiniGameEntryUITask(string p1) : UITask(typeof(UnRealSeaMiniGameEntryUITask).Name)
{
	private enum EntryState
	{
		StartEntry,
		ShowAchievement,
		ReturnToEntry,
		None
	}

	private new ProjectUPlayerContext m_playerContext;

	private EntryState m_entryState;

	private UnRealSeaMiniGameEntryUIController m_mainController;

	private bool m_activityIsOpen;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaMiniGameEntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanHaiMiChengNewPrefab_ABS/HHMCEntryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaMiniGameEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaMiniGameEntryUIController"),
			m_ctrlName = "UnRealSeaMiniGameEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaMiniGameEntryUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(UnRealSeaMiniGameEntryUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) is UnRealSeaMiniGameEntryUITask result))
		{
			Debug.LogError("start MiniGameShiLiPoEntryUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_entryState = EntryState.StartEntry;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_entryState = EntryState.StartEntry;
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
		if (m_entryState == EntryState.StartEntry)
		{
			ShowEntryUI(p1: true);
		}
		else if (m_entryState == EntryState.ShowAchievement)
		{
			ShowAchievementUi();
		}
		else if (m_entryState == EntryState.ReturnToEntry)
		{
			ShowEntryUI(p1: false);
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as UnRealSeaMiniGameEntryUIController;
			if ((bool)m_mainController)
			{
				m_mainController.m_entryUITask = this;
				RegisterListener();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_startGameBtn", OnStartGameBtnClick);
		m_mainController.SetButtonClickListener("m_achievementBtn", OnAchievementOpenBtnClick);
		m_mainController.SetButtonClickListener("m_desButton", OnDescriptionBtnClick);
		m_mainController.SetButtonClickListener("m_closeButton", OnCloseBtnClick);
		m_mainController.EventOnAchievementCloseBtn += CloseAchievementUI;
	}

	private void UnRegisterListener()
	{
		m_mainController.EventOnAchievementCloseBtn -= CloseAchievementUI;
	}

	private void Clear()
	{
	}

	private void EventOnGetAchievementReward(int p1)
	{
		Debug.Log($"点击领取任务ID:{p1.ToString()}");
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("ShiLiPoRewardReqNetTask == null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ShiLiPoRewardReqNetTask.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				UpdateAchievementViewData();
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnStartGameBtnClick(UIControllerBase p1)
	{
		GetXianJianActivityState();
		if (!m_activityIsOpen)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen));
			return;
		}
		int num = m_playerContext.GamePlayer._0024dBe();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value;
		if (num < value)
		{
			Pause();
			UnRealSeaMiniGameUITask.StartUITask(new UIIntentReturnable(m_currIntent, typeof(UnRealSeaMiniGameUITask).Name));
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_NewYearChallgeLimit));
		}
	}

	private void OnDescriptionBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TianQueWanLiHan);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Clear();
		Pause();
		ReturnPrevUITask();
	}

	private void OnAchievementOpenBtnClick(UIControllerBase p1)
	{
		m_entryState = EntryState.ShowAchievement;
		StartUpdatePipeLine();
	}

	private void ShowEntryUI(bool p1)
	{
		GetXianJianActivityState();
		if (m_activityIsOpen)
		{
			int num = m_playerContext.GamePlayer._0024dBe();
			int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value;
			m_mainController.UpdateGameNumTxt(value - num, value);
		}
		else
		{
			m_mainController.UpdateGameNumTxt(0, 0);
		}
		MiniGameShiLiPoHelper.UpdateXianJianShiLiPoChallengeRedPoint();
		MiniGameShiLiPoHelper.UpdateShiLiPoIconRedPoint();
		if (p1)
		{
			PlayUIProcess(m_mainController.CreateUIProcess("Entrance"));
		}
		else
		{
			PlayUIProcess(m_mainController.CreateUIProcess("EntranceNoneAnimation"));
		}
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (ActivityCampMapTask.IsActive)
		{
			ActivityCampMapTask.Instance.PlayCampMusic();
		}
	}

	private void ShowAchievementUi()
	{
		UpdateAchievementViewData();
		m_mainController.AchievementUIScrollToTop();
		PlayUIProcess(m_mainController.CreateUIProcess("Achievement"));
	}

	private void UpdateAchievementViewData()
	{
		int p = m_playerContext.GamePlayer._0024eBe();
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<int> list2 = new List<int>();
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = m_playerContext.GamePlayer._0024MyD();
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(p).MissionList)
		{
			if (m_playerContext.GamePlayer._0024tyD(mission))
			{
				list2.Add(mission);
				continue;
			}
			foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
			{
				if (item._0024Hje() == mission)
				{
					list.Add(item);
				}
			}
		}
		m_mainController.UpdateAchievementView(list, list2);
		m_mainController.RegisterRewardEvent(EventOnGetAchievementReward);
	}

	private void CloseAchievementUI()
	{
		m_mainController.ClearAchievementUI();
		m_entryState = EntryState.ReturnToEntry;
		StartUpdatePipeLine();
	}

	private void GetXianJianActivityState()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		if (iLBOperationalActivityBase == null)
		{
			Debug.Log("仙剑活动 is null");
			m_activityIsOpen = false;
		}
		else
		{
			m_activityIsOpen = iLBOperationalActivityBase._0024Kke(m_playerContext.GetCurrServerTime()) && !iLBOperationalActivityBase._0024jke(m_playerContext.GetCurrServerTime());
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LuShaoYi");
	}
}

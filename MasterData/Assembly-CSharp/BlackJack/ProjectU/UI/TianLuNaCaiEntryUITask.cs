using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiEntryUITask(string p1) : UITask(typeof(TianLuNaCaiEntryUITask).Name)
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

	private TianLuNaCaiEntryUIController m_mainController;

	private bool m_activityIsOpen;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TianLuNaCaiEntryUILayer",
			m_layerResPath = ConstDefine.m_tianLuNaCaiEntryUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianLuNaCaiEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianLuNaCaiEntryUIController"),
			m_ctrlName = "TianLuNaCaiEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TianLuNaCaiEntryUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(TianLuNaCaiEntryUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is TianLuNaCaiEntryUITask result))
		{
			Debug.LogError("start TianLuNaCaiEntryUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_entryState = EntryState.StartEntry;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_entryState = EntryState.StartEntry;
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
			m_mainController = m_uiCtrlArray[0] as TianLuNaCaiEntryUIController;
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
		if (!FestivalUtility.CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen));
			return;
		}
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = m_playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney) as ILBSpringFestivalMakeMoneyOperationalActivityBase;
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024CKe());
		int num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024eKe();
		int num2 = configDataSpringFestivalInfo?.PlayMakeMoneyCount ?? 0;
		if (num < num2)
		{
			Pause();
			TianLuNaCaiGameUITask.StartUITask(new UIIntentReturnable(m_currIntent, typeof(TianLuNaCaiGameUITask).Name));
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_NewYearChallgeLimit));
		}
	}

	private void OnDescriptionBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SpringFestivallMakeMoney);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainController.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Clear();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnAchievementOpenBtnClick(UIControllerBase p1)
	{
		if (FestivalUtility.CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney))
		{
			m_entryState = EntryState.ShowAchievement;
			StartUpdatePipeLine();
		}
	}

	private void ShowEntryUI(bool p1)
	{
		if (FestivalUtility.CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, p2: false))
		{
			if (!(GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney) is ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase))
			{
				Debug.LogError("TianLuNaCaiEntryUITask :: ShowEntryUI: MakeMoney activity is null");
				return;
			}
			ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024CKe());
			if (configDataSpringFestivalInfo == null)
			{
				return;
			}
			int num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024eKe();
			int playMakeMoneyCount = configDataSpringFestivalInfo.PlayMakeMoneyCount;
			m_mainController.UpdateGameNumTxt(playMakeMoneyCount - num, playMakeMoneyCount);
		}
		else
		{
			m_mainController.UpdateGameNumTxt(0, 0);
		}
		TianLuNaCaiHelper.UpdateTianLuNaCaiChallengeRedPoint();
		TianLuNaCaiHelper.UpdateTianLuNaCaiIconRedPoint();
		if (p1)
		{
			PlayUIProcess(m_mainController.CreateUIProcess("Entrance"));
		}
		else
		{
			PlayUIProcess(m_mainController.CreateUIProcess("EntranceNoneAnimation"));
		}
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
	}

	private void ShowAchievementUi()
	{
		PlayUIProcess(m_mainController.CreateUIProcess("Achievement"));
		UpdateAchievementViewData();
	}

	private void UpdateAchievementViewData()
	{
		List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024nyD(MissionType.MissionType_SpringFestivalMakeMoneyInfo).ToList();
		foreach (ILBGamePlayerProcessingMissionBase item in list)
		{
			if (item._0024ije())
			{
				Debug.Log($"可领取成就： {ConfigDataUtils._0024Shb(item._0024Gje().TitleStrKey)}");
			}
		}
		List<int> p = m_playerContext.GamePlayer._0024NyD().ToList();
		Debug.Log(list.Count.ToString());
		m_mainController.UpdateAchievementView(list, p);
		Debug.Log(list.Count.ToString());
		m_mainController.RegisterRewardEvent(EventOnGetAchievementReward);
	}

	private void CloseAchievementUI()
	{
		m_mainController.ClearAchievementUI();
		m_entryState = EntryState.ReturnToEntry;
		StartUpdatePipeLine();
	}
}

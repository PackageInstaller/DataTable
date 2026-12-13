using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMissionUITask(string _1) : UITask(_1)
{
	public enum MoziMissionType
	{
		Daily,
		Weekily,
		Challenge
	}

	private MoziRoadMissionUIController m_mainCtrl;

	private MoziMissionType m_missionType;

	private bool m_hasWeeklyMission;

	private bool m_hasChallengeMission;

	private readonly LayerDesc[][] m_layerDescs = new LayerDesc[4][]
	{
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadMissionUILayer",
				m_layerResPath = ConstDefine.m_moziRoadMissionResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadMissionUILayer",
				m_layerResPath = ConstDefine.m_xuanHaiYaoMissionResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadMissionUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaMissionResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadMissionUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaMissionResPath,
				m_isUILayer = true
			}
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadMissionUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadMissionUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadMissionUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs[(int)(MoziRoadUITask.m_type - 1)];

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MoziRoadMissionUITask StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MoziRoadMissionUITask).Name);
		MoziRoadMissionUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as MoziRoadMissionUITask;
		if (obj == null)
		{
			Debug.LogError("MoziRoadMissionUITask start failed!");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		m_missionType = MoziMissionType.Weekily;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		m_missionType = MoziMissionType.Weekily;
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		MoziRoadUtils.HasMissionType(out m_hasWeeklyMission, out m_hasChallengeMission);
		if (!m_hasWeeklyMission && !m_hasChallengeMission)
		{
			Debug.LogError("MoziRoadMiisionUITask: no mission");
		}
		if (m_missionType == MoziMissionType.Weekily && !m_hasWeeklyMission)
		{
			m_missionType = MoziMissionType.Challenge;
		}
		if (m_missionType == MoziMissionType.Challenge && !m_hasChallengeMission)
		{
			m_missionType = MoziMissionType.Weekily;
		}
	}

	private void AnalyseParam(UIIntent _1)
	{
		if (_1 is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable)
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(uIIntentReturnable.PrevTaskIntent.TargetTaskName, _1: false);
			if (uITaskBase == null || uITaskBase.State != TaskState.Running)
			{
				UIManager.Instance.StartUITask(uIIntentReturnable.PrevTaskIntent);
			}
		}
	}

	private void AddLogicEventListener()
	{
		m_playerContext.GamePlayer._0024xod(OnMissionUpdate);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyMissionRefreshNtf;
	}

	private void RemoveLogicEventListener()
	{
		m_playerContext.GamePlayer._0024Xod(OnMissionUpdate);
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyMissionRefreshNtf;
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as MoziRoadMissionUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_missionBtn0", OnWeeklyToggleClick);
			m_mainCtrl.SetButtonClickListener("m_missionBtn1", OnChallegeToggleClick);
			m_mainCtrl.EventOnRewardGetBtnClick = OnRewardGetBtnClick;
			m_mainCtrl.EventOnGotoBtnClick = OnMissionGotoBtnClick;
			m_mainCtrl.EventOnMissionScoreRewardGetBtnClick = OnMissionScoreRewardGetBtnClick;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnRewardGetBtnClick = null;
			m_mainCtrl.EventOnGotoBtnClick = null;
			m_mainCtrl.EventOnMissionScoreRewardGetBtnClick = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || !m_mainCtrl.IsInShowState())
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			m_mainCtrl.InitMissionTab(m_hasWeeklyMission, m_hasChallengeMission);
		}
		m_mainCtrl.UpdateView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume, m_missionType);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			UIManager.Instance.RemoveIntentFromStack(m_currIntent);
		});
	}

	private void OnChallegeToggleClick(UIControllerBase _1)
	{
		if (m_hasChallengeMission)
		{
			m_missionType = MoziMissionType.Challenge;
			StartUpdatePipeLine();
		}
	}

	private void OnWeeklyToggleClick(UIControllerBase _1)
	{
		if (m_hasWeeklyMission)
		{
			m_missionType = MoziMissionType.Weekily;
			StartUpdatePipeLine();
		}
	}

	private void OnRewardGetBtnClick(int _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
		}
		else if (MoziRoadUtils.IsActivityOpen(MoziRoadUITask.s_moziActivityId))
		{
			SendMissionCompleteConfirmReq(_1);
		}
	}

	private void OnMissionGotoBtnClick(int _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, MoziRoadUITask.s_moziActivityId, 0, _1: true))
		{
			Pause();
			UIManager.Instance.PauseUITask(GetPrevTaskName(m_currIntent));
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent
			{
				m_prevIntent = m_currIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, true);
		}
	}

	private void OnMissionScoreRewardGetBtnClick(int _1)
	{
		if (MoziRoadUtils.IsActivityOpen(MoziRoadUITask.s_moziActivityId))
		{
			SendMissionScoreRewardReceiveReq(_1);
		}
	}

	private void OnMissionUpdate(ILBGamePlayerProcessingMissionBase _1)
	{
		StartUpdatePipeLine();
	}

	private void OnDailyMissionRefreshNtf()
	{
		StartUpdatePipeLine();
	}

	private string GetPrevTaskName(UIIntent _1)
	{
		if (!(_1 is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable))
		{
			return string.Empty;
		}
		return uIIntentReturnable.PrevTaskIntent.TargetTaskName;
	}

	private void SendMissionCompleteConfirmReq(int _1)
	{
		new MoziRoadMissionCompleteConfirmReqNetTask(_1).Send((MoziRoadMissionCompleteConfirmReqNetTask moziRoadMissionCompleteConfirmReqNetTask) =>
		{
			if (moziRoadMissionCompleteConfirmReqNetTask.Result == 0)
			{
				if (moziRoadMissionCompleteConfirmReqNetTask.Rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(moziRoadMissionCompleteConfirmReqNetTask.Rewards);
				}
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024vNb(EventID.MoziRoad_RefreshRedPoint);
			}
		});
	}

	private void SendMissionScoreRewardReceiveReq(int _1)
	{
		new MoziRoadReceiveMissionScoreRewardNetTask(_1).Send((MoziRoadReceiveMissionScoreRewardNetTask moziRoadReceiveMissionScoreRewardNetTask) =>
		{
			if (moziRoadReceiveMissionScoreRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(moziRoadReceiveMissionScoreRewardNetTask.Rewards);
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024vNb(EventID.MoziRoad_RefreshRedPoint);
			}
		});
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaUITask(string p1) : UITask(p1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[6]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaRwdUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaRewardUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaFirstRwdUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/GradeRewardPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaReportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaReportUIPrefabNew.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/TopArenaRankUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaAchievementUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaAchievemtUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaUIController"),
			m_ctrlName = "PeakArenaUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaRwdUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaRewardUIController"),
			m_ctrlName = "PeakArenaRewardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaFirstRwdUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaFirstRwdUIController"),
			m_ctrlName = "PeakArenaFirstRwdUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaBattleReportUIController"),
			m_ctrlName = "PeakArenaBattleReportUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaRankUIController"),
			m_ctrlName = "PeakArenaRankUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaAchievementUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaAchievementUIController"),
			m_ctrlName = "ArenaAchievementUIController"
		}
	};

	public PeakArenaUIController m_peakArenaUIController;

	public PeakArenaRankUIController mRankCtrl;

	public PeakArenaRewardUIController mRwdCtrl;

	public PeakArenaFirstRwdUIController mFRwdCtrl;

	public PeakArenaBattleReportUIController m_reportCtrl;

	private ArenaAchievementUIController m_arenaAchievementUIController;

	public int m_nowSeconds;

	private DateTime m_matchingUIBeginTime = DateTime.MinValue;

	private DateTime m_matchingReqSendTime = DateTime.MinValue;

	public BattleType m_BattleType;

	private bool m_canFlushOfflineTopRankPlayers = true;

	public static int s_gmDelayClosePeakArenaPanel;

	private bool m_isStartOrResume;

	private bool m_isNeedResetRankProtect = true;

	private bool m_isMultiMatch;

	public static int TopDanRank => 6;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		return StartUITaskWithIntent(new UIIntentReturnable(p1, typeof(PeakArenaUITask).Name), p2);
	}

	public static PeakArenaUITask StartUITaskWithIntent(UIIntentReturnable p1, Action p2 = null)
	{
		PeakArenaDataUtils.Init();
		PeakArenaUITask result = UIManager.Instance.StartUITask(p1, p2: true, p3: false, p2) as PeakArenaUITask;
		SendGetSeasonInfoNetTask();
		return result;
	}

	private static void TryEnterEquipSeparator()
	{
		TryEnterEquipSeparator(PeakArenaUtils.GetPeakArenaEquipSeparatorType(p1: false), () =>
		{
			TryEnterEquipSeparator(PeakArenaUtils.GetPeakArenaEquipSeparatorType(p1: true), null);
		});
	}

	private static void TryEnterEquipSeparator(EquipSeparatorType p1, Action p2)
	{
		if (!GameStaticVar.gamePlayer._0024HWd(p1))
		{
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		new EquipSeparatorEnterReqNetTask(p1).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private static void SendGetSeasonInfoNetTask()
	{
		_ = GameManager.Instance.PlayerContext;
		PeakArenaKOInfoReqNetTask peakArenaKOInfoReqNetTask = new PeakArenaKOInfoReqNetTask();
		peakArenaKOInfoReqNetTask.EventOnStop += (Task p1) =>
		{
			PeakArenaKOInfoReqNetTask peakArenaKOInfoReqNetTask2 = p1 as PeakArenaKOInfoReqNetTask;
			if (peakArenaKOInfoReqNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(peakArenaKOInfoReqNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
		};
		peakArenaKOInfoReqNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
		RegisterEvent();
		InitDataFromUIIntent(p1);
		HandleUIAudio();
		m_isStartOrResume = true;
		m_isNeedResetRankProtect = true;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
		RegisterEvent();
		InitDataFromUIIntent(p1);
		HandleUIAudio();
		m_isStartOrResume = true;
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		InitPeakArenaUIController();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UninitPeakArenaUIController();
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
		UnReisterEvent();
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
		UnReisterEvent();
		base.OnStop();
	}

	public void RegisterEvent()
	{
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate += OnUpdateKOState;
	}

	public void UnReisterEvent()
	{
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate -= OnUpdateKOState;
	}

	public void OnUpdateKOState()
	{
		if (!(m_peakArenaUIController == null) && State == TaskState.Running)
		{
			m_peakArenaUIController.m_refreshTimer = KORefreshTime();
			UpdateView();
		}
	}

	public static float KORefreshTime()
	{
		return 5f;
	}

	private void InitPeakArenaUIController()
	{
		if (m_peakArenaUIController == null)
		{
			if (m_uiCtrlArray.Length != 0)
			{
				m_peakArenaUIController = m_uiCtrlArray[0] as PeakArenaUIController;
			}
			if (!(m_peakArenaUIController != null))
			{
				Debug.LogError("PeakArenaUIController is null");
				return;
			}
			if (m_peakArenaUIController.playerresourceUIController != null)
			{
				m_peakArenaUIController.playerresourceUIController.m_belongTask = this;
			}
			m_peakArenaUIController.EventOnReturn += PeakArenaUIController_OnReturn;
			m_peakArenaUIController.EventOnPeakClashCasualChallengeButtonClick += PeakArenaUIController_OnPeakClashCasualChallengeButtonClick;
			m_peakArenaUIController.EventOnPeakClashLadderChallengeButtonClick += PeakArenaUIController_OnPeakClashLadderChallengeButtonClick;
			m_peakArenaUIController.EventOnPeakPlusChallengeButtonClick += PeakArenaUIController_OnPeakPlusChallengeButtonClick;
			m_peakArenaUIController.EventOnMatchingCancel += PeakArenaUIController_OnMatchingCancel;
			m_peakArenaUIController.SetButtonClickListener("m_btnIcon", OnOpenFirstGetRwdPanel);
			m_peakArenaUIController.SetButtonClickListener("m_btnRwd", OnOpenRwdPanel);
			m_peakArenaUIController.SetButtonClickListener("m_peakGetFirstWinRwd", OnGetFirstWinRwd);
			m_peakArenaUIController.SetButtonClickListener("m_btnReport", OnOpenBattleReportBtnClick);
			m_peakArenaUIController.SetButtonClickListener("m_btnRank", OnOpenRank);
			m_peakArenaUIController.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_peakArenaUIController.SetButtonClickListener("m_buildTeamBtn", OnOpenBuildTeamBtnClick);
			m_peakArenaUIController.SetButtonClickListener("m_peakKOBtn", OnOpenKOScehduleClick);
			m_peakArenaUIController.SetButtonClickListener("m_btnKo", OnKOReadyClick);
			m_peakArenaUIController.SetButtonClickListener("m_seasonDataBtn", OnOpenSeasonData);
			m_peakArenaUIController.SetButtonClickListener("m_plusAchieveBtn", OnArenaAchievementButtonClick);
			ToggleEx rankProtectionToggle = m_peakArenaUIController.m_rankProtectionToggle;
			rankProtectionToggle.OnClickBefore = (Func<bool>)Delegate.Combine(rankProtectionToggle.OnClickBefore, new Func<bool>(OnRankProtectionToggleClickBefore));
			m_peakArenaUIController.m_rankProtectionToggle.onValueChanged.AddListener(OnRankProtectionToggleClick);
			m_peakArenaUIController.SetButtonClickListener("m_matchModeBtn", OnMatchModeSelectClick);
		}
		if (mRwdCtrl == null && m_uiCtrlArray.Length > 1)
		{
			mRwdCtrl = m_uiCtrlArray[1] as PeakArenaRewardUIController;
			mRwdCtrl.EventOnReturn += OnEventRwdClose;
		}
		if (mFRwdCtrl == null && m_uiCtrlArray.Length > 2)
		{
			mFRwdCtrl = m_uiCtrlArray[2] as PeakArenaFirstRwdUIController;
			mFRwdCtrl.EventOnReturn += OnEventFRRwdClose;
			mFRwdCtrl.SetButtonClickListener("m_btnSkinPreview", OnSkinPrev);
		}
		if (m_uiCtrlArray.Length > 3)
		{
			m_reportCtrl = m_uiCtrlArray[3] as PeakArenaBattleReportUIController;
			if ((bool)m_reportCtrl)
			{
				m_reportCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseBattleReportBtnClick);
				m_reportCtrl.SetButtonClickListener("m_closeBtn", OnCloseBattleReportBtnClick);
			}
		}
		if (mRankCtrl == null && m_uiCtrlArray.Length > 4)
		{
			mRankCtrl = m_uiCtrlArray[4] as PeakArenaRankUIController;
			PeakArenaRankUIController peakArenaRankUIController = mRankCtrl;
			peakArenaRankUIController.EventOnReturn = (Action)Delegate.Combine(peakArenaRankUIController.EventOnReturn, new Action(OnEventRankClose));
			mRankCtrl.SetButtonClickListener("mbtnYunDianLu", OnOpenYunDianLu);
		}
		if (m_uiCtrlArray.Length > 5)
		{
			m_arenaAchievementUIController = m_uiCtrlArray[5] as ArenaAchievementUIController;
			if (m_arenaAchievementUIController != null)
			{
				m_arenaAchievementUIController.EventOnGetMissionReward += EventOnGetAchievementReward;
				m_arenaAchievementUIController.EventOnClose += EventOnAchievementClose;
			}
		}
	}

	private void UninitPeakArenaUIController()
	{
		if (m_peakArenaUIController != null)
		{
			m_peakArenaUIController.EventOnReturn -= PeakArenaUIController_OnReturn;
			m_peakArenaUIController.EventOnPeakClashCasualChallengeButtonClick -= PeakArenaUIController_OnPeakClashCasualChallengeButtonClick;
			m_peakArenaUIController.EventOnPeakClashLadderChallengeButtonClick -= PeakArenaUIController_OnPeakClashLadderChallengeButtonClick;
			m_peakArenaUIController.EventOnMatchingCancel -= PeakArenaUIController_OnMatchingCancel;
		}
		if (mRwdCtrl != null)
		{
			mRwdCtrl.EventOnReturn -= OnEventRwdClose;
		}
		if (mFRwdCtrl != null)
		{
			mFRwdCtrl.EventOnReturn -= OnEventFRRwdClose;
		}
		if (mRankCtrl != null)
		{
			PeakArenaRankUIController peakArenaRankUIController = mRankCtrl;
			peakArenaRankUIController.EventOnReturn = (Action)Delegate.Remove(peakArenaRankUIController.EventOnReturn, new Action(OnEventRankClose));
		}
		if (m_arenaAchievementUIController != null)
		{
			m_arenaAchievementUIController.EventOnGetMissionReward -= EventOnGetAchievementReward;
			m_arenaAchievementUIController.EventOnClose -= EventOnAchievementClose;
		}
	}

	public void OnOpenRwdPanel(UIControllerBase p1)
	{
		if (mRwdCtrl != null)
		{
			mRwdCtrl.UpdateContent();
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			PlayUIProcess(mRwdCtrl.CreateShowUIProcess());
		}
	}

	public void OnOpenFirstGetRwdPanel(UIControllerBase p1)
	{
		int p2 = m_playerContext.GamePlayer._0024QAe();
		if (ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p2) == null)
		{
			TipWindowUITask.ShowTipWindow(8900, TipWindowUITask.TipType.Normal);
		}
		else if (mFRwdCtrl != null)
		{
			mFRwdCtrl.ToGrade();
			if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[2]);
			}
			PlayUIProcess(mFRwdCtrl.CreateShowUIProcess());
		}
	}

	public void OnGetFirstWinRwd(UIControllerBase p1)
	{
		if (!PeakArenaUtils.CanGetFirstRwd())
		{
			return;
		}
		_ = GameManager.Instance.PlayerContext;
		PeakArenaSeasonInfo peakArenaSeasonInfo = PeakArenaDataUtils.GetPeakArenaSeasonInfo();
		if (peakArenaSeasonInfo == null)
		{
			return;
		}
		if (peakArenaSeasonInfo.WeekFirstWinRewardStatus > 0)
		{
			PeakArenaAcquireWinsBonusNetTask peakArenaAcquireWinsBonusNetTask = new PeakArenaAcquireWinsBonusNetTask();
			peakArenaAcquireWinsBonusNetTask.EventOnStop += (Task task) =>
			{
				if (task is PeakArenaAcquireWinsBonusNetTask { IsNetworkError: false } peakArenaAcquireWinsBonusNetTask2)
				{
					if (peakArenaAcquireWinsBonusNetTask2.Result == 0)
					{
						if (peakArenaAcquireWinsBonusNetTask2.Reward.Count > 0)
						{
							ShowRewardUITask.StartUITask(peakArenaAcquireWinsBonusNetTask2.Reward);
						}
						UpdateView();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(peakArenaAcquireWinsBonusNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("PeakArenaAcquireWinsBonusNetTask is null or error !");
				}
			};
			peakArenaAcquireWinsBonusNetTask.Start();
		}
		else
		{
			int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
			ConfigDataPeakArenaFirstWeekWinRewardInfo configDataPeakArenaFirstWeekWinRewardInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaFirstWeekWinRewardInfo(peakArenaCurrentSeasonId);
			if (configDataPeakArenaFirstWeekWinRewardInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPeakArenaFirstWeekWinRewardInfo.FirstDrop, out var p2);
				PreviewRewardUITask.StartUITask(m_currIntent, p2);
			}
		}
	}

	public void OnEventRwdClose()
	{
		if (mRwdCtrl != null && m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(mRwdCtrl.CreateCloseUIProcess(), p2: true, (UIProcess p1, bool p2) =>
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			});
		}
	}

	public void OnEventFRRwdClose()
	{
		if (!(mFRwdCtrl != null))
		{
			return;
		}
		if (m_layerArray[2].State == SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(mFRwdCtrl.CreateCloseUIProcess(), p2: true, (UIProcess p1, bool p2) =>
			{
				SceneManager.Instance.PopLayer(m_layerArray[2]);
			});
		}
		if (m_peakArenaUIController != null)
		{
			m_peakArenaUIController.UpdatePeakArena();
		}
	}

	public void OnOpenRank(UIControllerBase p1)
	{
		if (mRankCtrl != null)
		{
			if (m_layerArray[4].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[4]);
			}
			PlayUIProcess(mRankCtrl.CreateShowUIProcess());
			mRankCtrl.StartShow();
		}
	}

	public void OnEventRankClose()
	{
		if (mRankCtrl != null && m_layerArray[4].State == SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(mRankCtrl.CreateCloseUIProcess(), p2: true, (UIProcess p1, bool p2) =>
			{
				SceneManager.Instance.PopLayer(m_layerArray[4]);
			});
		}
	}

	private void OnOpenYunDianLu(UIControllerBase p1)
	{
		PeakArenaYunDianLuUITask.StartUITask(CurrentIntent);
	}

	private void OnArenaAchievementButtonClick(UIControllerBase p1)
	{
		MissionType missionType = MissionType.MissionType_None;
		if (PeakArenaUtils.IsPlusFuncOpen())
		{
			missionType = MissionType.MissionType_PeakArenaPlus;
		}
		if (PeakArenaUtils.IsOldWorldFuncOpen(p1: false))
		{
			missionType = MissionType.MissionType_PeakArenaOldWorld;
		}
		if (missionType != MissionType.MissionType_None)
		{
			if (m_layerArray[5].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[5]);
			}
			List<ILBGamePlayerProcessingMissionBase> p2 = m_playerContext.GamePlayer._0024nyD(missionType).ToList();
			List<int> p3 = m_playerContext.GamePlayer._0024NyD().ToList();
			m_arenaAchievementUIController.UpdateView(p2, p3, missionType);
		}
	}

	private void EventOnGetAchievementReward(int p1)
	{
		if (!PeakArenaUtils.IsPlusFuncOpen(p1: false) && !PeakArenaUtils.IsOldWorldFuncOpen(p1: false))
		{
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, p1, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask == null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				MissionType missionType = MissionType.MissionType_PeakArenaPlus;
				if (PeakArenaUtils.IsPlusFuncOpen())
				{
					missionType = MissionType.MissionType_PeakArenaPlus;
				}
				if (PeakArenaUtils.IsOldWorldFuncOpen(p1: false))
				{
					missionType = MissionType.MissionType_PeakArenaOldWorld;
				}
				List<ILBGamePlayerProcessingMissionBase> p2 = m_playerContext.GamePlayer._0024nyD(missionType).ToList();
				List<int> p3 = m_playerContext.GamePlayer._0024NyD().ToList();
				m_arenaAchievementUIController.UpdateView(p2, p3, missionType);
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void EventOnAchievementClose()
	{
		m_peakArenaUIController.UpdatePeakPlusAchieveBoxState();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaMatchingResultNtf += PlayerContext_OnRealTimePVPMatchupNtf;
			projectUPlayerContext.EventPeakArenaDataUpdateNtf += PlayerContext_OnPeakArenaDataUpdateNtf;
			projectUPlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaMatchingResultNtf -= PlayerContext_OnRealTimePVPMatchupNtf;
			projectUPlayerContext.EventPeakArenaDataUpdateNtf -= PlayerContext_OnPeakArenaDataUpdateNtf;
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!(m_peakArenaUIController == null))
		{
			int second = DateTime.Now.Second;
			if (second != m_nowSeconds)
			{
				m_nowSeconds = second;
				UpdatePeakMatchingTime();
			}
		}
	}

	protected override void UpdateView()
	{
		if (PeakArenaUIController.mKOState.MatchInfo != null)
		{
			PeakArenaPlayOffMatchupInfo matchInfo = PeakArenaUIController.mKOState.MatchInfo;
			if (matchInfo.PlayerOnLeft != null && matchInfo.PlayerOnLeft.UserId == m_playerContext.GamePlayer._0024qkD())
			{
				PeakArenaUIController.mKOState.SelfReady = matchInfo.BattleInfos.Count >= 0 && matchInfo.BattleInfos.get_Item(0).PlayerOnLeftReady;
			}
			else if (matchInfo.PlayerOnRight != null && matchInfo.PlayerOnRight.UserId == m_playerContext.GamePlayer._0024qkD())
			{
				PeakArenaUIController.mKOState.SelfReady = matchInfo.BattleInfos.Count >= 0 && matchInfo.BattleInfos.get_Item(0).PlayerOnRightReady;
			}
		}
		else
		{
			PeakArenaUIController.mKOState.SelfReady = false;
		}
		m_peakArenaUIController.UpdatePeakArena(m_isStartOrResume);
		m_peakArenaUIController.CheckShowGuideBuildSpareTeam();
		if (m_isStartOrResume)
		{
			m_peakArenaUIController.RefreshRankProtectionUIOnEnter(m_isNeedResetRankProtect);
			m_peakArenaUIController.RefreshRedPointOnEnter();
			m_isStartOrResume = false;
			m_isNeedResetRankProtect = false;
			TryEnterEquipSeparator();
			ModeSelectBack();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (PeakArenaUtils.IsPlusFuncOpen(p1: false))
		{
			int currentOrBreakSeasonId = ArenaKnockoutsHelper.GetCurrentOrBreakSeasonId();
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_PeakArenaPlus, currentOrBreakSeasonId, 1);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA_SEASONDATA, PeakArenaSeasonDataUtils.UpdateAnySeasonHeroDataRedPoint() ? 1 : 0);
	}

	protected override void PostUpdateViewBeforeClearContext()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom && !uIIntentCustom.GetStructParam<bool>("CheckAutoEnterKnockoutHasDone"))
		{
			uIIntentCustom.SetParam("CheckAutoEnterKnockoutHasDone", true);
			if (uIIntentCustom.TryGetParam("EnterKnockoutSituationAndSelectGroup", out var p))
			{
				Debug.Log("根据 Intent 自动跳转赛况界面" + p.ToString());
				OpenArenaKnockoutSituationMainUI((ArenaKnockoutsGroupType)p);
			}
			if (uIIntentCustom.TryGetParam("reportinsid", out var p2))
			{
				OpenBattleReport((ulong)p2);
			}
		}
	}

	private void UpdatePeakArenaPopWindow()
	{
		int num = 0;
		int num2 = 0;
		if (num != 0)
		{
			m_peakArenaUIController.ShowDanChange(num);
		}
		m_peakArenaUIController.SetLadderWeekWinRewardStatus();
	}

	private void UpdatePeakMatchingTime()
	{
		if (m_matchingUIBeginTime != DateTime.MinValue)
		{
			DateTime now = DateTime.Now;
			TimeSpan matchingNowTime = now - m_matchingUIBeginTime;
			m_peakArenaUIController.SetMatchingNowTime(matchingNowTime);
			if (m_matchingReqSendTime != DateTime.MinValue && now >= m_matchingReqSendTime)
			{
				StartRealTimePVPWaitingForOpponentNetTask();
				m_matchingReqSendTime = DateTime.MinValue;
			}
		}
	}

	private bool CanMultiMatch()
	{
		if (m_isMultiMatch && m_BattleType != BattleType.BattleType_FastMatchingArena)
		{
			return PeakArenaUtils.CanMultiMatch();
		}
		return false;
	}

	private void StartRealTimePVPWaitingForOpponentNetTask()
	{
		bool isOn = m_peakArenaUIController.m_rankProtectionToggle.isOn;
		Debug.Log($"StartRealTimePVPWaitingForOpponentNetTask enableRankProtection:{isOn}");
		int p = 0;
		if (CanMultiMatch())
		{
			p = 60;
		}
		PeakPVPWaitingForOpponentNetTask peakPVPWaitingForOpponentNetTask = new PeakPVPWaitingForOpponentNetTask((int)m_BattleType, isOn, p);
		peakPVPWaitingForOpponentNetTask.EventOnStop += (Task task) =>
		{
			PeakPVPWaitingForOpponentNetTask peakPVPWaitingForOpponentNetTask2 = task as PeakPVPWaitingForOpponentNetTask;
			if (peakPVPWaitingForOpponentNetTask2.Result == 0)
			{
				m_peakArenaUIController.SetMatchingPredictTime(TimeSpan.FromMilliseconds(peakPVPWaitingForOpponentNetTask2.ExpectedWaitingTime));
			}
			else if (peakPVPWaitingForOpponentNetTask2.Result != 8909)
			{
				m_matchingUIBeginTime = (m_matchingReqSendTime = DateTime.MinValue);
				m_peakArenaUIController.HideMatchingNow();
				if (peakPVPWaitingForOpponentNetTask2.Result == 8913)
				{
					string arg = UIUtility.TimeSpanToStringByMinu(new TimeSpan(0, peakPVPWaitingForOpponentNetTask2.BanMinu, 0));
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaBanMatchWarning1), arg));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(peakPVPWaitingForOpponentNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			}
		};
		peakPVPWaitingForOpponentNetTask.Start();
	}

	private void StartMatching(BattleType p1)
	{
		m_BattleType = p1;
		m_peakArenaUIController.ShowMatchingNow(CanMultiMatch(), m_isMultiMatch);
		m_peakArenaUIController.SetMatchingNowTime(TimeSpan.Zero);
		m_peakArenaUIController.SetMatchingPredictTime(TimeSpan.MinValue);
		m_matchingUIBeginTime = (m_matchingReqSendTime = DateTime.Now);
	}

	public void PlayerContext_OnRealTimePVPMatchupNtf(int p1, int p2, ulong p3)
	{
		if (p1 != 0)
		{
			m_peakArenaUIController.ShowMatchingFailed(p1);
			m_peakArenaUIController.HideMatchingNow();
			m_matchingUIBeginTime = (m_matchingReqSendTime = DateTime.MinValue);
		}
	}

	public void PlayerContext_OnPeakArenaDataUpdateNtf(int p1, int p2, int p3, int p4, int p5)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	public void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running && m_peakArenaUIController.m_isMatchingNow)
		{
			PeakArenaUIController_OnMatchingCancel();
		}
	}

	private void PeakArenaUIController_OnReturn()
	{
		m_isNeedResetRankProtect = true;
		float p = (((s_gmDelayClosePeakArenaPanel & 1) == 1) ? 10f : (-1f));
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (CommonUITask.Instance != null)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
			m_canFlushOfflineTopRankPlayers = true;
			Pause();
			if ((s_gmDelayClosePeakArenaPanel & 2) == 0 && Singleton<BattleManager>.HasInstance)
			{
				Debug.Log("[PeakArenaUITask]黑屏中进入战斗");
			}
			else if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask();
			}
			else if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
			{
				CommonUITask.Instance.EnterWorldMap();
			}
			else
			{
				CommonUITask.Instance.EnterCamp();
			}
		}, FadeStyle.Black, p);
	}

	private void PeakArenaUIController_OnPeakClashCasualChallengeButtonClick()
	{
		if (PeakArenaUtils.CanMatchLeisure() && !m_peakArenaUIController.m_isMatchingNow)
		{
			if (PeakArenaUIController.mKOState.IsParticpant() && PeakArenaUIController.mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime() + new TimeSpan(0, 5, 0)))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaKOWarningReady);
			}
			StartMatching(BattleType.BattleType_FastMatchingArena);
		}
	}

	private void PeakArenaUIController_OnPeakClashLadderChallengeButtonClick()
	{
		if (!PeakArenaUtils.CanMatch())
		{
			return;
		}
		if (!PeakArenaUtils.IsMatchTime())
		{
			TipWindowUITask.ShowTipWindow(8921, TipWindowUITask.TipType.Normal);
		}
		else
		{
			if (m_peakArenaUIController.m_isMatchingNow)
			{
				return;
			}
			if (!PeakArenaUtils.IsMyTeamOk())
			{
				m_peakArenaUIController.ShowGuideBuildTeam();
			}
			else if (!PeakArenaUtils.IsReinforceFull() && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.PvpReinforceNotFull))
			{
				MessageBox.Show(StringTableId.StringTableId_ReinforceTips13.GetString(), OnPeakClashLadderChallengeConfirm, null, (bool p1) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.PvpReinforceNotFull, !p1);
				});
			}
			else
			{
				OnPeakClashLadderChallengeConfirm();
			}
		}
	}

	private void OnPeakClashLadderChallengeConfirm()
	{
		if (PeakArenaUIController.mKOState.IsParticpant() && PeakArenaUIController.mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime() + new TimeSpan(0, 5, 0)))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaKOWarningReady);
		}
		StartMatching(BattleType.BattleType_PeakArena);
	}

	private void PeakArenaUIController_OnPeakPlusChallengeButtonClick()
	{
		if (!PeakArenaUtils.CanMatchPeakPlus())
		{
			return;
		}
		if (!PeakArenaUtils.IsMatchTime())
		{
			TipWindowUITask.ShowTipWindow(8921, TipWindowUITask.TipType.Normal);
		}
		else if (!m_peakArenaUIController.m_isMatchingNow)
		{
			if (PeakArenaUIController.mKOState.IsParticpant() && PeakArenaUIController.mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime() + new TimeSpan(0, 5, 0)))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaKOWarningReady);
			}
			BattleType p = (PeakArenaUtils.IsOldWorldFuncOpen(p1: false) ? BattleType.BattleType_PeakArenaOldWorld : BattleType.BattleType_PeakArenaPlus);
			StartMatching(p);
		}
	}

	private void PeakArenaUIController_OnMatchingCancel()
	{
		PeakPVPCancelWaitingForOpponentNetTask peakPVPCancelWaitingForOpponentNetTask = new PeakPVPCancelWaitingForOpponentNetTask((int)m_BattleType);
		peakPVPCancelWaitingForOpponentNetTask.EventOnStop += (Task p1) =>
		{
			PeakArenaUITask peakArenaUITask = UIUtility.FindUITaskWithType<PeakArenaUITask>();
			if (peakArenaUITask != null && peakArenaUITask.State == TaskState.Running)
			{
				if (m_peakArenaUIController != null)
				{
					m_peakArenaUIController.HideMatchingNow();
				}
				m_matchingUIBeginTime = (m_matchingReqSendTime = DateTime.MinValue);
			}
		};
		peakPVPCancelWaitingForOpponentNetTask.Start();
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnOpenBattleReportBtnClick(UIControllerBase p1)
	{
		OpenBattleReport(0uL);
	}

	private void OpenBattleReport(ulong p1 = 0uL)
	{
		if (!PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		new PeakArenaBattleReportListReqNetTask().Send((PeakArenaBattleReportListReqNetTask peakArenaBattleReportListReqNetTask) =>
		{
			if (peakArenaBattleReportListReqNetTask.Result == 0)
			{
				SceneManager.Instance.PushLayer(m_layerArray[3]);
				m_reportCtrl.UpdateListView(m_playerContext.GamePlayer._0024SAe());
				m_reportCtrl.m_scrollView.enabled = false;
				PlayUIProcess(m_reportCtrl.GetUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					if (flag && p1 != 0)
					{
						m_reportCtrl.UpdateSearchView(p1);
					}
				});
				PostDelayTimeExecuteAction(() =>
				{
					m_reportCtrl.m_scrollView.enabled = true;
				}, 0.5f);
			}
		});
	}

	private void OnCloseBattleReportBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_reportCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[3]);
		});
	}

	private void OnOpenBuildTeamBtnClick(UIControllerBase p1)
	{
		if (PeakArenaUtils.IsFuncOpen())
		{
			PeakArenaBuildTeamUITask.StartTask(m_currIntent, Pause);
		}
	}

	public void OnOpenKOScehduleClick(UIControllerBase p1)
	{
		OpenArenaKnockoutSituationMainUI();
	}

	public void OpenArenaKnockoutSituationMainUI(ArenaKnockoutsGroupType p1 = ArenaKnockoutsGroupType.GroupNone)
	{
		PeakArenaKOInfoReqNetTask peakArenaKOInfoReqNetTask = new PeakArenaKOInfoReqNetTask(ArenaKnockoutsHelper.GetCurrentOrBreakSeasonId());
		peakArenaKOInfoReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PeakArenaKOInfoReqNetTask { IsNetworkError: false } peakArenaKOInfoReqNetTask2)
			{
				if (peakArenaKOInfoReqNetTask2.Result == 0)
				{
					CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
					{
						Pause();
						UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(m_currIntent, typeof(ArenaKnockoutsSituationMainUITask).Name);
						if (p1 != ArenaKnockoutsGroupType.GroupNone)
						{
							uIIntentReturnable.SetParam("SelectGroupType", p1);
						}
						ArenaKnockoutsSituationMainUITask.StartUITask(uIIntentReturnable, () =>
						{
							CommonUITask.Instance.HideFadeOutLoadingFadeIn();
							UIUtility.FindUITaskWithType(typeof(ArenaKnockoutsSituationMainUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
						});
					}, FadeStyle.Black, 0.05f, 0.05f);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(peakArenaKOInfoReqNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("PeakArenaKOInfoReqNetTask is null or Error!");
			}
		};
		peakArenaKOInfoReqNetTask.Start();
	}

	public void OnKOReadyClick(UIControllerBase p1)
	{
		if (PeakArenaUIController.mKOState.CurrentRound <= 0)
		{
			return;
		}
		if (!PeakArenaUIController.mKOState.IsParticpant())
		{
			OnOpenKOScehduleClick(null);
		}
		else if (!PeakArenaUIController.mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime()))
		{
			OnOpenKOScehduleClick(null);
		}
		else if (PeakArenaUIController.mKOState.MatchInfo.WinnerId._0024Lkb())
		{
			OnOpenKOScehduleClick(null);
		}
		else
		{
			if (!PeakArenaUtils.IsMyTeamOk())
			{
				return;
			}
			if (!PeakArenaUtils.IsReinforceFull() && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.PvpReinforceNotFull))
			{
				MessageBox.Show(StringTableId.StringTableId_ReinforceTips13.GetString(), onOKReadyConfirm, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.PvpReinforceNotFull, !flag);
				});
			}
			else
			{
				onOKReadyConfirm();
			}
		}
	}

	private void onOKReadyConfirm()
	{
		PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask = new PeakArenaKOReadyReqNetTask(!PeakArenaUIController.mKOState.SelfReady);
		peakArenaKOReadyReqNetTask.EventOnStop += (Task p1) =>
		{
			PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask2 = p1 as PeakArenaKOReadyReqNetTask;
			if (peakArenaKOReadyReqNetTask2.Result == 0)
			{
				if (State == TaskState.Running)
				{
					UpdateView();
				}
			}
			else
			{
				if (peakArenaKOReadyReqNetTask2.Result == 8945)
				{
					UpdateView();
				}
				CommonUtility.ShowErrorCodeStringInfo(peakArenaKOReadyReqNetTask2.Result);
			}
		};
		peakArenaKOReadyReqNetTask.Start();
	}

	private void OnSkinPrev(UIControllerBase p1)
	{
		Debug.Log("OnSkinPrev");
		_ = GameManager.Instance.PlayerContext;
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		if (configDataPeakArenaSeasonInfo != null && configDataPeakArenaSeasonInfo.SeasonSkin > 0)
		{
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataPeakArenaSeasonInfo.SeasonSkin);
			if (configDataCharacterSkinInfo != null)
			{
				CharacterSkinUITask.StartTask(configDataCharacterSkinInfo, CurrentIntent, null, CharacterSkinShowMode.SkinShow);
			}
		}
	}

	private void OnOpenSeasonData(UIControllerBase p1)
	{
		PeakArenaSeasonDataMainUITask.StartUITask(CurrentIntent);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TopArena");
	}

	private void OnRankProtectionToggleClick(bool p1)
	{
		Debug.Log($"OnRankProtectionToggleClick isOn:{p1}");
		if (p1 && !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024cYD())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CourseArenaNoneedCard);
		}
	}

	private bool OnRankProtectionToggleClickBefore()
	{
		if (TryShowProtectStarItemDescTip())
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer._0024FYD() <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CourseArenaCardAlreadyEmpty);
			return false;
		}
		if (projectUPlayerContext.GamePlayer._0024aYD() <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CourseArenaInsufficientCard);
			ItemGetApproachUITask.StartUITask(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConst(595).Value, CurrentIntent);
			return false;
		}
		projectUPlayerContext.GamePlayer._0024AYD(22, out var p);
		if (p == 8968)
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return false;
		}
		return true;
	}

	private bool TryShowProtectStarItemDescTip()
	{
		if (PeakArenaUtils.IsProtectStarActivityValid(out var p, out var _, out var _))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p._0024Fke();
			ConfigDataPeakArenaProtectStarActivityInfo configDataPeakArenaProtectStarActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaProtectStarActivityInfo(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataPeakArenaProtectStarActivityInfo.ProtectItemID);
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, CurrentIntent);
			return true;
		}
		return false;
	}

	private void OnMatchModeSelectClick(UIControllerBase p1)
	{
		PeakArenaModeSelectUITask.StartTask(ModeSelectBack);
	}

	private void ModeSelectBack()
	{
		m_isMultiMatch = false;
		if (PeakArenaUtils.CanMultiMatch())
		{
			m_isMultiMatch = LocalUserConfig.Instance.Data.PeakArenaMultiSelectOpen;
		}
	}
}

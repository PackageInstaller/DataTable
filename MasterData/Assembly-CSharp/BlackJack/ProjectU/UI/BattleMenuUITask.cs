using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleMenuUITask : UITask
{
	private int m_messageBoxId = -1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BattleMenuUILayer",
			m_layerResPath = ConstDefine.m_battleMenuResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "LiuYanBanUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LiuyanListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleMenuUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleMenuUIController"),
			m_ctrlName = "BattleMenuUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "LiuYanBanUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LiuYanBanUIController"),
			m_ctrlName = "LiuYanBanUIController"
		}
	};

	private BattleMenuUIController m_mainCtrl;

	private LiuYanBanUIController m_liuYanBanUIController;

	private ConfigDataBattleSceneInfo m_curSceneInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void Show()
	{
		UIIntent p = new UIIntent(typeof(BattleMenuUITask).Name);
		UIManager.Instance.StartUITask(p);
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(BattleMenuUITask).Name, p2: false) is BattleMenuUITask battleMenuUITask)
		{
			if (!battleMenuUITask.m_isOpeningUI)
			{
				battleMenuUITask.Pause();
			}
			else
			{
				battleMenuUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		if (m_messageBoxId != -1)
		{
			MessageBox.Close(m_messageBoxId);
			m_messageBoxId = -1;
		}
		UIManager.Instance.PauseUITask(typeof(FunctionDescUITask).Name);
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		if (m_messageBoxId != -1)
		{
			MessageBox.Close(m_messageBoxId);
			m_messageBoxId = -1;
		}
		UIManager.Instance.PauseUITask(typeof(FunctionDescUITask).Name);
		base.OnStop();
	}

	public BattleMenuUITask(string p1)
		: base(p1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleMenuUIController;
		m_liuYanBanUIController = m_uiCtrlArray[1] as LiuYanBanUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_quitButton", OnQuitButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnQuitButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_retreatButton", OnRetreatButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_settingButton", OnSettingButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_achieveButton", OnAchieveButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_strategyButton", OnStrategyButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_entrustButton", OnEntrustButtonClickCallBack);
			m_mainCtrl.SetButtonClickListener("m_secretButton", OnSecretButtonClickCallBack);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		UIUtility.SetLayerProperty(m_layerArray[1], 100);
	}

	protected override void UpdateView()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			m_curSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
			m_mainCtrl.UpdateView(m_curSceneInfo);
		}
	}

	private void OnRetreatButtonClickCallBack(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_QuitBattle, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_QuitBattle);
		}
		else if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaReportReplayExitTip), BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_ArenaAttack)
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaEndBattle), BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster)
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleQuitConfirm), BattleRetreat, null);
		}
		else if ((BattleStaticVar.battleType == BattleType.BattleType_PeakArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld) && BattleStaticVar.isSpectator)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_StringTable_MsgBoxAudienceExitWatch, BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_AbysslChallenge || (BattleStaticVar.battleType == BattleType.BattleType_SouShenBoss && GameStaticVar.gamePlayer._0024KKd(1) == 1) || BattleStaticVar.battleType == BattleType.BattleType_XiyouBoss)
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AbyssChallengeEndBattle), BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_AbysslChallengeNewHard)
		{
			if (GameStaticVar.gamePlayer._0024QTd())
			{
				m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AbyssChallengeNewHardFirstHalfBattleRetreatTip), BattleRetreat, null);
			}
			else
			{
				m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AbyssChallengeEndBattle), BattleRetreat, null);
			}
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			m_messageBoxId = MessageBox.Show(GetSixXuanXuRetreatTip(), BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_TearlessGate)
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTip3), BattleRetreat, null);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_SBSectBattleQuitConfirmTip.GetString(), BattleRetreat, null);
		}
		else if (BattleHelper._0024GVb())
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AbyssChallengeEndBattle), BattleRetreat, null);
		}
		else if (BattleStaticVar.isOnlineBattle || (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.Prepare))
		{
			int num = BattleHelper._0024Lvb(BattleStaticVar.battleType);
			if (num > 0)
			{
				string p3 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_EndBattleCostEnergy), num);
				if (BattleStaticVar.isTeamUpMode && Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattleStateType == EBattleStateType.MainBattleScene && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_TeamQuitVote, 0, p3: false))
				{
					string p4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleVote2Retreat);
					string p5 = ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleForce2Retreat);
					m_messageBoxId = MessageBox.Show(p3, BattleVoteRetreat, BattleRetreat, p4, p5, MessageBoxType.Normal, p7: true);
				}
				else
				{
					m_messageBoxId = MessageBox.Show(p3, BattleRetreat, null);
				}
			}
			else
			{
				m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_EndBattle), BattleRetreat, null);
			}
		}
		else
		{
			m_messageBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_EndBattle), BattleRetreat, null);
		}
	}

	private string GetSixXuanXuRetreatTip()
	{
		if (SixXuanXuUtil.IsChallengeLevel(GetSixXuanXuCurrentBattleLevelInfo()))
		{
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_AbyssChallengeEndBattle);
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_EndBattle);
	}

	private ConfigDataSixXuanXuLevelInfo GetSixXuanXuCurrentBattleLevelInfo()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return null;
		}
		int p = GameStaticVar.gamePlayer._0024KKd(0);
		return ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p);
	}

	private void OnSettingButtonClickCallBack(UIControllerBase p1)
	{
		PlayerSettingUITask.StartTask(PlayerSettingUIController.SettingPanelType.Battle);
	}

	private void OnQuitButtonClickCallBack(UIControllerBase p1)
	{
		Pause();
	}

	private void OnAchieveButtonClickCallBack(UIControllerBase p1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_Crossword)
		{
			CrosswordAchievementUITask.StartUITask(m_curSceneInfo);
		}
		else
		{
			AchievementUITask.Show(m_curSceneInfo, p2: true, BattleStaticVar.battleType);
		}
	}

	private void OnStrategyButtonClickCallBack(UIControllerBase p1)
	{
		if (BattleHelper._0024svb())
		{
			m_liuYanBanUIController.UpdateViewWithSystemDanmu();
			return;
		}
		BattleType battleType = BattleStaticVar.battleType;
		int iD = Singleton<BattleManager>.Instance.mainBattle._0024ied().ID;
		GetLevelDanmakuReqNetTask getLevelDanmakuReqNetTask = new GetLevelDanmakuReqNetTask((int)battleType, iD);
		getLevelDanmakuReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is GetLevelDanmakuReqNetTask { IsNetworkError: false, Result: 0 })
			{
				m_liuYanBanUIController.UpdateViewWithUserDanmu(m_playerContext.GamePlayer._0024Twd());
			}
		};
		getLevelDanmakuReqNetTask.Start();
	}

	private void OnEntrustButtonClickCallBack(UIControllerBase p1)
	{
		EntrustTipUITask.StartTask();
	}

	private void OnSecretButtonClickCallBack(UIControllerBase p1)
	{
		FlopGameBagUITask.StartUITask(CurrentIntent);
	}

	private void BattleVoteRetreat()
	{
		if (!m_playerContext.StartTeamQuitVote(BattleStaticVar.hostTeamControllerId, out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
		}
		else
		{
			Pause();
		}
	}

	private void BattleRetreat()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			Singleton<BattleManager>.Instance.HandleBattleQuit();
		}
		else if ((BattleStaticVar.battleType == BattleType.BattleType_PeakArena || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaPlus || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld || BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby) && BattleStaticVar.isSpectator)
		{
			new PeakArenaBattleLiveRoomQuitReqNetTask(GameStaticVar.gamePlayer._0024dbe()).Send((PeakArenaBattleLiveRoomQuitReqNetTask p1) =>
			{
				Singleton<BattleManager>.Instance.HandleWatchEnd();
			});
		}
		else
		{
			HandlePlayerBattleRetreatByBattleType();
		}
	}

	private void HandlePlayerBattleRetreatByBattleType()
	{
		if (!m_playerContext.GiveUp(BattleStaticVar.hostTeamControllerId, out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
		}
		Pause();
	}
}

using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public static class BattleStaticVar
{
	public static bool onlySendProcess;

	public static bool isSkippingBattlePerformance;

	public static int actionActorId;

	public static int forceNextActionActorId;

	public static ActionProcessExtraActive extraActiveProcess;

	public static ActionProcessExtraAction extraActionProcess;

	public static ActionProcessExtraMove extraMoveProcess;

	public static bool isDuringExtraBehaviour;

	public static bool isPlayerTurnEnd;

	public static bool needPauseAfterReplayEnd;

	public static string hostUserId;

	public static BattleTeamBase hostTeam;

	public static BattleTeamBase activeTeam;

	public static BattleCamp activeCamp;

	public static BattleType battleType;

	public static bool isCutsceneExcuting;

	public static int curTurnNum;

	public static int dialogSelectIndex;

	public static Action actionOnProcessAfterNextFocus;

	public static int CultivationCharId;

	public static bool ForbidEmoji;

	private static int runtimeCombatSpeed;

	private static int runtimeCombatAniMode;

	private static bool m_isReviewBattle;

	private static BattleAssistMode m_battleAssisMode;

	private static IStaticActorPool m_staticPool;

	public static BattleCardInstanceInfo CurrentDragCard;

	public static Grid2D LastDragTouchGrid = Grid2D.Null;

	public static bool hasShowNotRecomendAutoBattleTips;

	public static UIIntent PreIntent { get; set; }

	public static BattleAssistMode BattleAssistMode => m_battleAssisMode;

	public static bool isBattleBusy
	{
		get
		{
			if (Singleton<BattleManager>.HasInstance)
			{
				return Singleton<BattleManager>.Instance.isBusy;
			}
			return false;
		}
	}

	public static BattleBase mainBattle
	{
		get
		{
			if (!Singleton<BattleManager>.HasInstance)
			{
				return null;
			}
			return Singleton<BattleManager>.Instance.mainBattle;
		}
	}

	public static IStaticActorPool StaticPool
	{
		get
		{
			if (m_staticPool == null && battleSceneConfig != null && mainBattle != null)
			{
				int num = GameStaticVar.gamePlayer._0024hkd(battleSceneConfig);
				m_staticPool = GameStaticVar.gamePlayer._0024EMD(mainBattle._0024gdd().AttackStaticActorPoolId, num);
			}
			return m_staticPool;
		}
	}

	public static bool isInPrepareState => IsInBattleState(EBattleStateType.Prepare);

	public static bool isInMainBattleState => IsInBattleState(EBattleStateType.MainBattleScene);

	public static bool isInPreCutSceneState => IsInBattleState(EBattleStateType.PreCutScene);

	public static bool isInPostCutSceneState => IsInBattleState(EBattleStateType.PostCutScene);

	public static bool isInCutSceneState
	{
		get
		{
			if (!isInPreCutSceneState)
			{
				return isInPostCutSceneState;
			}
			return true;
		}
	}

	public static bool isPerformanceBattle
	{
		get
		{
			if (mainBattle != null)
			{
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = mainBattle._0024gdd();
				if (configDataBattleSceneInfo != null)
				{
					return configDataBattleSceneInfo.IsSkipBattle;
				}
			}
			return false;
		}
	}

	public static bool HasPveWarFog
	{
		get
		{
			if (mainBattle != null)
			{
				return mainBattle._0024jdd();
			}
			return false;
		}
	}

	public static bool isOnlineBattle
	{
		get
		{
			if (Singleton<BattleManager>.HasInstance)
			{
				return Singleton<BattleManager>.Instance.isOnlineBattle;
			}
			return false;
		}
	}

	public static bool isTeamUpMode
	{
		get
		{
			if (mainBattle != null && hostTeam != null)
			{
				return mainBattle._0024bXC(hostTeam._0024NHA()).Count() > 1;
			}
			return false;
		}
	}

	public static bool isSpectator
	{
		get
		{
			if (isOnlineBattle && hostTeam == null)
			{
				return true;
			}
			return false;
		}
	}

	public static int achievementBattleSceneId
	{
		get
		{
			return LocalUserConfig.Instance.Data.AchievementBattleSceneId;
		}
		set
		{
			LocalUserConfig.Instance.Data.AchievementBattleSceneId = value;
			LocalUserConfig.Instance.Save();
		}
	}

	public static ConfigDataBattleSceneInfo battleSceneConfig
	{
		get
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				return Singleton<BattleManager>.Instance.mainBattle._0024gdd();
			}
			return null;
		}
	}

	public static int battleSceneId => battleSceneConfig?.ID ?? 0;

	public static ControllerId hostTeamControllerId
	{
		get
		{
			if (hostTeam != null)
			{
				return hostTeam._0024oHA();
			}
			if (mainBattle != null)
			{
				BattleTeamPlayer battleTeamPlayer = mainBattle._0024zUC(hostUserId);
				if (battleTeamPlayer != null)
				{
					return battleTeamPlayer._0024oHA();
				}
			}
			return ControllerId.ControllerId_None;
		}
	}

	public static BattleCamp hostTeamCamp
	{
		get
		{
			if (hostTeam != null)
			{
				return hostTeam._0024NHA();
			}
			if (mainBattle != null)
			{
				BattleTeamPlayer battleTeamPlayer = mainBattle._0024zUC(hostUserId);
				if (battleTeamPlayer != null)
				{
					return battleTeamPlayer._0024NHA();
				}
			}
			return BattleCamp.Attack;
		}
	}

	public static bool HostIsFirstHand
	{
		get
		{
			if (!Singleton<BattleManager>.HasInstance)
			{
				return false;
			}
			BattleCamp battleCamp = Singleton<BattleManager>.Instance.mainBattle._0024wXA();
			BattleCamp battleCamp2 = ControllerIdHelper._0024deb(hostTeamControllerId);
			return battleCamp == battleCamp2;
		}
	}

	public static ControllerId ActiveTeamControllerId
	{
		get
		{
			if (activeTeam != null)
			{
				return activeTeam._0024oHA();
			}
			return ControllerId.ControllerId_None;
		}
	}

	public static bool isHostTeamTrusteeship
	{
		get
		{
			if (hostTeam != null)
			{
				return hostTeam._0024uub();
			}
			return false;
		}
	}

	public static bool IsReviewBattle => m_isReviewBattle;

	public static int CombatSpeAniMode => LocalUserConfig.Instance.Data.CombatSpecialAniMode;

	public static int CombatAniMode
	{
		get
		{
			int combatAniMode = LocalUserConfig.Instance.Data.CombatAniMode;
			if (mainBattle != null)
			{
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = mainBattle._0024gdd();
				int combatAniModeLimit = configDataBattleSceneInfo.CombatAniModeLimit;
				if (combatAniModeLimit > 0 && (combatAniModeLimit & (1 << combatAniMode)) == 0)
				{
					if (runtimeCombatAniMode < 0)
					{
						runtimeCombatAniMode = combatAniMode;
					}
					if ((combatAniModeLimit & (1 << runtimeCombatAniMode)) == 0)
					{
						for (int i = 0; i < 3; i++)
						{
							runtimeCombatAniMode = (runtimeCombatAniMode + 1) % 3;
							if ((combatAniModeLimit & (1 << runtimeCombatAniMode)) != 0)
							{
								return runtimeCombatAniMode;
							}
						}
						Debug.LogError("BattleScene.CombatAniModeLimit error, " + configDataBattleSceneInfo.ID);
						return 0;
					}
					return runtimeCombatAniMode;
				}
			}
			return combatAniMode;
		}
		set
		{
			int combatAniMode = LocalUserConfig.Instance.Data.CombatAniMode;
			int num = value % 3;
			if (mainBattle != null)
			{
				int combatAniModeLimit = mainBattle._0024gdd().CombatAniModeLimit;
				if (combatAniModeLimit > 0)
				{
					if ((combatAniModeLimit & (1 << num)) == 0)
					{
						for (int i = 0; i < 3; i++)
						{
							num = (num + 1) % 3;
							if ((combatAniModeLimit & (1 << num)) != 0)
							{
								break;
							}
						}
					}
					if ((combatAniModeLimit & (1 << combatAniMode)) == 0)
					{
						runtimeCombatAniMode = num;
						return;
					}
				}
			}
			LocalUserConfig.Instance.Data.CombatAniMode = num;
			LocalUserConfig.Instance.Save();
		}
	}

	public static int CombatSpeed
	{
		get
		{
			int combatSpeed = LocalUserConfig.Instance.Data.CombatSpeed;
			if (mainBattle != null)
			{
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = mainBattle._0024gdd();
				int combatSpeedLimit = configDataBattleSceneInfo.CombatSpeedLimit;
				if (combatSpeedLimit > 0 && (combatSpeedLimit & (1 << combatSpeed - 1)) == 0)
				{
					if (runtimeCombatSpeed < 0)
					{
						runtimeCombatSpeed = combatSpeed;
					}
					if ((combatSpeedLimit & (1 << runtimeCombatSpeed - 1)) == 0)
					{
						for (int i = 0; i < 3; i++)
						{
							runtimeCombatSpeed = runtimeCombatSpeed % 3 + 1;
							if ((combatSpeedLimit & (1 << runtimeCombatSpeed - 1)) != 0)
							{
								return runtimeCombatSpeed;
							}
						}
						Debug.LogError("BattleScene.CombatSpeedLimit error, " + configDataBattleSceneInfo.ID);
						return 1;
					}
					return runtimeCombatSpeed;
				}
			}
			return combatSpeed;
		}
		set
		{
			int combatSpeed = LocalUserConfig.Instance.Data.CombatSpeed;
			int num = (value - 1) % 3 + 1;
			if (mainBattle != null)
			{
				int combatSpeedLimit = mainBattle._0024gdd().CombatSpeedLimit;
				if (combatSpeedLimit > 0)
				{
					if ((combatSpeedLimit & (1 << num - 1)) == 0)
					{
						for (int i = 0; i < 3; i++)
						{
							num = num % 3 + 1;
							if ((combatSpeedLimit & (1 << num - 1)) != 0)
							{
								break;
							}
						}
					}
					if ((combatSpeedLimit & (1 << combatSpeed - 1)) == 0)
					{
						runtimeCombatSpeed = num;
						return;
					}
				}
			}
			LocalUserConfig.Instance.Data.CombatSpeed = num;
			LocalUserConfig.Instance.Save();
		}
	}

	public static bool IsHostTeamActiveInClient
	{
		get
		{
			BattleTeamBase battleTeamBase = mainBattle._0024HDd();
			if (battleTeamBase != null)
			{
				return battleTeamBase._0024oHA() == hostTeam._0024oHA();
			}
			return false;
		}
	}

	public static bool IsSouShenPVPTest
	{
		get
		{
			if (battleType == BattleType.BattleType_SouShenMonsterRefiner)
			{
				return GameStaticVar.gamePlayer._0024IJd(3) == 3;
			}
			return false;
		}
	}

	public static void SetReviewBattle()
	{
		m_isReviewBattle = true;
	}

	public static void ResetAfterEndBattle()
	{
		m_isReviewBattle = false;
	}

	public static void ResetBeforeStartBattle()
	{
		actionActorId = 0;
		forceNextActionActorId = 0;
		extraActiveProcess = null;
		extraActionProcess = null;
		extraMoveProcess = null;
		isPlayerTurnEnd = false;
		hostUserId = string.Empty;
		hostTeam = null;
		activeTeam = null;
		activeCamp = BattleCamp.Invalid;
		battleType = BattleType.BattleType_None;
		curTurnNum = 0;
		isCutsceneExcuting = false;
		onlySendProcess = false;
		isSkippingBattlePerformance = false;
		isDuringExtraBehaviour = false;
		dialogSelectIndex = 0;
		actionOnProcessAfterNextFocus = null;
		CultivationCharId = 0;
		hasShowNotRecomendAutoBattleTips = false;
		runtimeCombatSpeed = -1;
		runtimeCombatAniMode = -1;
		ForbidEmoji = false;
		CurrentDragCard = null;
		LastDragTouchGrid = Grid2D.Null;
		m_battleAssisMode = BattleAssistMode.None;
		m_staticPool = null;
	}

	private static bool IsInBattleState(EBattleStateType _1)
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			return false;
		}
		return Singleton<BattleManager>.Instance.curBattleStateType == _1;
	}

	public static bool CheckOnLineBattle()
	{
		IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024QTd();
		if (clientGameSession == null)
		{
			return false;
		}
		return clientGameSession._0024bId() != 0;
	}

	public static bool isReviewBattle()
	{
		if (battleType != BattleType.BattleType_YunShanReview)
		{
			return IsReviewBattle;
		}
		return true;
	}

	public static void SetBattleAssistMode(BattleAssistMode _1)
	{
		m_battleAssisMode = _1;
	}
}

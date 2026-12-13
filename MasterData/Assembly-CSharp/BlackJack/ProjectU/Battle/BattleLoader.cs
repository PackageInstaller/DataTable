using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using BlackJack.Utils;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleLoader
{
	private TinyCorutineHelper m_coroutine = new TinyCorutineHelper();

	private Action m_actionOnEnd;

	private bool m_isComplete;

	protected BattleBase m_battleBase;

	public bool isComplete => m_isComplete;

	public void Load(BattleBase _1, Action _1)
	{
		if (m_isComplete)
		{
			LoadEnd();
			return;
		}
		m_battleBase = _1;
		m_actionOnEnd = _1;
		Action action = () =>
		{
			m_coroutine.StartCorutine(LoadStart());
		};
		if (BattleStaticVar.battleType == BattleType.BattleType_ArenaAttack)
		{
			if (Singleton<BattleManager>.Instance.isReportReplay)
			{
				if (Singleton<BattleManager>.Instance.replayContext.arenaReport != null)
				{
					PlayerSimpleInfo attackerInfo = Singleton<BattleManager>.Instance.replayContext.arenaReport.ReportInfo.AttackerInfo;
					PlayerSimpleInfo defenderInfo = Singleton<BattleManager>.Instance.replayContext.arenaReport.ReportInfo.DefenderInfo;
					LoadingUITask.StartLoadingUITask(LoadingType.EnterArenaBattleCustom, attackerInfo, defenderInfo, action);
				}
				else
				{
					LoadingUITask.StartLoadingUITask(LoadingType.EnterBattleCustom, _1._0024gdd().ID, action);
				}
			}
			else
			{
				PlayerSimpleInfo playerSimpleInfo = new ArenaPlayerSimpleInfo
				{
					HeadIcon = GameStaticVar.gamePlayer._0024wiD(),
					BattleShowIcon = GameStaticVar.gamePlayer._0024XiD(),
					Level = GameStaticVar.gamePlayer._0024uiD(),
					Name = GameStaticVar.gamePlayer._0024tiD(),
					EquipTitle = GameStaticVar.gamePlayer._0024iyD()
				};
				PlayerSimpleInfo playerInfo = GameStaticVar.gamePlayer._0024fGD().Snapshot.PlayerInfo;
				LoadingUITask.StartLoadingUITask(LoadingType.EnterArenaBattleCustom, playerSimpleInfo, playerInfo, action);
			}
		}
		else if (BattleHelper._0024NUb(_1: false))
		{
			if (Singleton<BattleManager>.Instance.replayContext != null)
			{
				PeakArenaPlayerSimpleInfo attackerInfo2 = Singleton<BattleManager>.Instance.replayContext.peakArenaReport.ReportInfo.AttackerInfo;
				PeakArenaPlayerSimpleInfo defenderInfo2 = Singleton<BattleManager>.Instance.replayContext.peakArenaReport.ReportInfo.DefenderInfo;
				LoadingUITask.StartLoadingUITask(LoadingType.EnterPeakArenaBattleCustom, attackerInfo2, defenderInfo2, action);
				return;
			}
			FormationPlayerInfo formationPlayerInfo = m_battleBase._0024UxC(ControllerId.ControllerId_AttackPlayer0);
			FormationPlayerInfo formationPlayerInfo2 = m_battleBase._0024UxC(ControllerId.ControllerId_DefendPlayer0);
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = new PeakArenaPlayerSimpleInfo
			{
				UserId = formationPlayerInfo.UserId,
				HeadIcon = formationPlayerInfo.HeadIcon,
				BattleShowIcon = formationPlayerInfo.BattleShowIcon,
				Level = formationPlayerInfo.Level,
				Name = formationPlayerInfo.Name,
				EquipTitle = formationPlayerInfo.EquipTitleId
			};
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo2 = new PeakArenaPlayerSimpleInfo
			{
				UserId = formationPlayerInfo2.UserId,
				HeadIcon = formationPlayerInfo2.HeadIcon,
				BattleShowIcon = formationPlayerInfo2.BattleShowIcon,
				Level = formationPlayerInfo2.Level,
				Name = formationPlayerInfo2.Name,
				EquipTitle = formationPlayerInfo2.EquipTitleId
			};
			IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024QTd();
			GameSessionControllerInfo gameSessionControllerInfo = clientGameSession._0024Ajd(formationPlayerInfo.UserId)._0024cjd();
			RawPeakArenaExtraInfo rawPeakArenaExtraInfo = ((gameSessionControllerInfo.ExtraInfoType == 1) ? (gameSessionControllerInfo.ExtraInfo as RawPeakArenaExtraInfo) : null);
			if (rawPeakArenaExtraInfo != null)
			{
				peakArenaPlayerSimpleInfo.Grade = rawPeakArenaExtraInfo.Grade;
				peakArenaPlayerSimpleInfo.Star = rawPeakArenaExtraInfo.Star;
				peakArenaPlayerSimpleInfo.Score = rawPeakArenaExtraInfo.Score;
				peakArenaPlayerSimpleInfo.AchieveTagIds = rawPeakArenaExtraInfo.AchieveTagIds;
			}
			gameSessionControllerInfo = clientGameSession._0024Ajd(formationPlayerInfo2.UserId)._0024cjd();
			rawPeakArenaExtraInfo = ((gameSessionControllerInfo.ExtraInfoType == 1) ? (gameSessionControllerInfo.ExtraInfo as RawPeakArenaExtraInfo) : null);
			if (rawPeakArenaExtraInfo != null)
			{
				peakArenaPlayerSimpleInfo2.Grade = rawPeakArenaExtraInfo.Grade;
				peakArenaPlayerSimpleInfo2.Star = rawPeakArenaExtraInfo.Star;
				peakArenaPlayerSimpleInfo2.Score = rawPeakArenaExtraInfo.Score;
				peakArenaPlayerSimpleInfo2.AchieveTagIds = rawPeakArenaExtraInfo.AchieveTagIds;
			}
			LoadingUITask.StartLoadingUITask(LoadingType.EnterPeakArenaBattleCustom, peakArenaPlayerSimpleInfo, peakArenaPlayerSimpleInfo2, action);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby)
		{
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo3 = null;
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo4 = null;
			if (Singleton<BattleManager>.Instance.replayContext != null)
			{
				PVPLobbyPlayerSimpleInfo attackerInfo3 = Singleton<BattleManager>.Instance.replayContext.pvpLobbyReport.ReportInfo.AttackerInfo;
				PVPLobbyPlayerSimpleInfo defenderInfo3 = Singleton<BattleManager>.Instance.replayContext.pvpLobbyReport.ReportInfo.DefenderInfo;
				peakArenaPlayerSimpleInfo3 = new PeakArenaPlayerSimpleInfo
				{
					UserId = attackerInfo3.UserId,
					HeadIcon = attackerInfo3.HeadIcon,
					BattleShowIcon = attackerInfo3.BattleShowIcon,
					Level = attackerInfo3.Level,
					Name = attackerInfo3.Name,
					EquipTitle = attackerInfo3.EquipTitle,
					Grade = attackerInfo3.Grade,
					AchieveTagIds = attackerInfo3.AchieveTagIds
				};
				peakArenaPlayerSimpleInfo4 = new PeakArenaPlayerSimpleInfo
				{
					UserId = defenderInfo3.UserId,
					HeadIcon = defenderInfo3.HeadIcon,
					BattleShowIcon = defenderInfo3.BattleShowIcon,
					Level = defenderInfo3.Level,
					Name = defenderInfo3.Name,
					EquipTitle = defenderInfo3.EquipTitle,
					Grade = defenderInfo3.Grade,
					AchieveTagIds = defenderInfo3.AchieveTagIds
				};
			}
			else
			{
				FormationPlayerInfo formationPlayerInfo3 = m_battleBase._0024UxC(ControllerId.ControllerId_AttackPlayer0);
				FormationPlayerInfo formationPlayerInfo4 = m_battleBase._0024UxC(ControllerId.ControllerId_DefendPlayer0);
				peakArenaPlayerSimpleInfo3 = new PeakArenaPlayerSimpleInfo
				{
					UserId = formationPlayerInfo3.UserId,
					HeadIcon = formationPlayerInfo3.HeadIcon,
					BattleShowIcon = formationPlayerInfo3.BattleShowIcon,
					Level = formationPlayerInfo3.Level,
					Name = formationPlayerInfo3.Name,
					EquipTitle = formationPlayerInfo3.EquipTitleId
				};
				peakArenaPlayerSimpleInfo4 = new PeakArenaPlayerSimpleInfo
				{
					UserId = formationPlayerInfo4.UserId,
					HeadIcon = formationPlayerInfo4.HeadIcon,
					BattleShowIcon = formationPlayerInfo4.BattleShowIcon,
					Level = formationPlayerInfo4.Level,
					Name = formationPlayerInfo4.Name,
					EquipTitle = formationPlayerInfo4.EquipTitleId
				};
				IClientGameSession clientGameSession2 = GameStaticVar.gamePlayer._0024QTd();
				if (clientGameSession2 != null)
				{
					GameSessionControllerInfo gameSessionControllerInfo2 = clientGameSession2._0024Ajd(formationPlayerInfo3.UserId)._0024cjd();
					RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo = ((gameSessionControllerInfo2.ExtraInfoType == 2) ? (gameSessionControllerInfo2.ExtraInfo as RawPeakArenaLobbyExtraInfo) : null);
					if (rawPeakArenaLobbyExtraInfo != null)
					{
						peakArenaPlayerSimpleInfo3.Grade = rawPeakArenaLobbyExtraInfo.Grade;
						peakArenaPlayerSimpleInfo3.AchieveTagIds = rawPeakArenaLobbyExtraInfo.AchieveTagIds;
						peakArenaPlayerSimpleInfo3.Score = rawPeakArenaLobbyExtraInfo.Score;
						peakArenaPlayerSimpleInfo3.Star = rawPeakArenaLobbyExtraInfo.Star;
					}
					gameSessionControllerInfo2 = clientGameSession2._0024Ajd(formationPlayerInfo4.UserId)._0024cjd();
					rawPeakArenaLobbyExtraInfo = ((gameSessionControllerInfo2.ExtraInfoType == 2) ? (gameSessionControllerInfo2.ExtraInfo as RawPeakArenaLobbyExtraInfo) : null);
					if (rawPeakArenaLobbyExtraInfo != null)
					{
						peakArenaPlayerSimpleInfo4.Grade = rawPeakArenaLobbyExtraInfo.Grade;
						peakArenaPlayerSimpleInfo4.AchieveTagIds = rawPeakArenaLobbyExtraInfo.AchieveTagIds;
						peakArenaPlayerSimpleInfo4.Score = rawPeakArenaLobbyExtraInfo.Score;
						peakArenaPlayerSimpleInfo4.Star = rawPeakArenaLobbyExtraInfo.Star;
					}
				}
			}
			LoadingUITask.StartLoadingUITask(LoadingType.EnterPeakArenaBattleCustom, peakArenaPlayerSimpleInfo3, peakArenaPlayerSimpleInfo4, action);
		}
		else if (BattleHelper._0024nUb())
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_battleBase._0024vXC(ControllerId.ControllerId_AttackPlayer0);
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = m_battleBase._0024vXC(ControllerId.ControllerId_DefendPlayer0);
			SouShenPVPPlayerSimpleInfoClient souShenPVPPlayerSimpleInfoClient = new SouShenPVPPlayerSimpleInfoClient
			{
				UserId = playerTeamBattleFormationInfo.m_playerInfo.UserId,
				HeadIcon = playerTeamBattleFormationInfo.m_playerInfo.HeadIcon,
				BattleShowIcon = playerTeamBattleFormationInfo.m_playerInfo.BattleShowIcon,
				Level = playerTeamBattleFormationInfo.m_playerInfo.Level,
				Name = playerTeamBattleFormationInfo.m_playerInfo.Name,
				EquipTitle = playerTeamBattleFormationInfo.m_playerInfo.EquipTitleId,
				MonsterRefinerId = playerTeamBattleFormationInfo.m_cardGroupInfo._0024QLb(),
				MonsterRefinerSkinId = playerTeamBattleFormationInfo.m_cardGroupInfo.MonsterRefinerSkinId
			};
			SouShenPVPPlayerSimpleInfoClient souShenPVPPlayerSimpleInfoClient2 = new SouShenPVPPlayerSimpleInfoClient
			{
				UserId = playerTeamBattleFormationInfo2.m_playerInfo.UserId,
				HeadIcon = playerTeamBattleFormationInfo2.m_playerInfo.HeadIcon,
				BattleShowIcon = playerTeamBattleFormationInfo2.m_playerInfo.BattleShowIcon,
				Level = playerTeamBattleFormationInfo2.m_playerInfo.Level,
				Name = playerTeamBattleFormationInfo2.m_playerInfo.Name,
				EquipTitle = playerTeamBattleFormationInfo2.m_playerInfo.EquipTitleId,
				MonsterRefinerId = playerTeamBattleFormationInfo2.m_cardGroupInfo._0024QLb(),
				MonsterRefinerSkinId = playerTeamBattleFormationInfo2.m_cardGroupInfo.MonsterRefinerSkinId
			};
			LoadingUITask.StartLoadingUITask(LoadingType.EnterSouShenPVP, souShenPVPPlayerSimpleInfoClient, souShenPVPPlayerSimpleInfoClient2, action);
		}
		else if (BattleHelper._0024MUb())
		{
			FormationPlayerInfo formationPlayerInfo5 = m_battleBase._0024UxC(ControllerId.ControllerId_AttackPlayer0);
			FormationPlayerInfo formationPlayerInfo6 = m_battleBase._0024UxC(ControllerId.ControllerId_DefendPlayer0);
			LoadingUITask.StartLoadingUITask(LoadingType.EnterArenaBattleCustom, formationPlayerInfo5, formationPlayerInfo6, action);
		}
		else
		{
			LoadingUITask.StartLoadingUITask(LoadingType.EnterBattleCustom, _1._0024gdd().ID, action);
		}
	}

	public void Tick()
	{
		m_coroutine.Tick();
	}

	protected virtual IEnumerator LoadStart()
	{
		yield return UnloadPreScene();
		yield return WaitForResourceManagerClear();
		yield return GCForLowMemory();
		yield return InitBattle();
		yield return LoadScene();
		yield return LoadUI();
		yield return LoadOther();
		yield return WaitOther();
		LoadEnd();
	}

	private IEnumerator GCForLowMemory()
	{
		if (DeviceInfoRatingHelper._0024mNb())
		{
			Debug.Log("[BattleLoader] GCForLowMemory");
			for (int i = 0; i < 6; i++)
			{
				GC.Collect();
			}
			AsyncOperation operation = Resources.UnloadUnusedAssets();
			while (!operation.isDone)
			{
				yield return null;
			}
			GC.Collect();
			Resources.UnloadUnusedAssets();
		}
	}

	private IEnumerator InitBattle()
	{
		yield return null;
		BattleActorInfoManager.CreateBattleActorInfoManager();
	}

	protected virtual IEnumerator UnloadPreScene()
	{
		Singleton<GuideManager>.Instance.RestartAllTrigger();
		yield return null;
		Singleton<EventManager>.Instance._0024vNb(EventID.StopOutOfBattleUITaskBeforeEntryBattle);
		UIManager.Instance.StopUITaskByGroup(4);
		Singleton<EZ_PoolManager>.DestroyInstance();
		Singleton<EquipSeparatorDataManager>.DestroyInstance();
		AssetUtility.Clear();
		Singleton<ClassPoolManager>.Instance.Clear();
		MonoSingleton<TimelineManager>.Instance.Clear();
		Singleton<LoaderManager>.Instance.Clear();
		MonoSingleton<CharacterResourceManager>.Instance.RemoveAllCharacter();
		DialogUITask.ActorWrapClear();
		WorldMapTask.StopTask();
		MonoSingleton<UITaskPoolManager>.Instance._0024Cqb();
		CampMapTask.StopTask();
		BaoQingTianMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		PlayerSettingUITask.StopUITask();
	}

	protected virtual IEnumerator LoadScene()
	{
		Debug.Log("[BattleLoader] LoadScene");
		bool isSceneManagerInitOver = false;
		int iD = m_battleBase._0024gdd().ID;
		Singleton<BattleSceneManager>.Instance.Start(iD, SceneType.Battle, () =>
		{
			isSceneManagerInitOver = true;
		});
		while (!isSceneManagerInitOver)
		{
			yield return null;
		}
		Singleton<BattleSceneManager>.Instance.LoadBattleSceneObjects();
		Singleton<BattleSceneManager>.Instance.SceneOverlay.Init();
		Singleton<SceneActorLoadTask>.CreateInstance();
	}

	protected IEnumerator LoadUI()
	{
		Debug.Log("[BattleLoader] LoadUI");
		BattlePerformUITask.StartUITask(null);
		yield return WaitUITask._0024Etb(BattlePerformUITask.Instance, WaitUITaskNtfType.LoadComplete);
		BattleUITask.StartUITask(null);
		yield return WaitUITask._0024Etb(BattleUITask.GetUITask(), WaitUITaskNtfType.LoadComplete);
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			ReplayReportUITask.StartTask(null);
			yield return WaitUITask._0024Etb(UIManager.Instance.FindUITaskWithName(typeof(ReplayReportUITask).Name), WaitUITaskNtfType.LoadComplete);
		}
	}

	private IEnumerator LoadOther()
	{
		Debug.Log("[BattleLoader] LoadOther");
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024Etb(guideUITask, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator WaitOther()
	{
		Debug.Log("[BattleLoader] WaitOther");
		if (BattleStaticVar.isOnlineBattle && (BattleHelper._0024NUb() || BattleHelper._0024nUb()))
		{
			yield return new WaitOtherPlayerLoadOk();
		}
	}

	private IEnumerator WaitForResourceManagerClear()
	{
		Debug.Log("[BattleLoader] WaitForResourceManagerClear");
		float timestarttowait = Time.realtimeSinceStartup;
		ResourceManager.Instance.UnloadAllBundle("BattleLoader.LoadStart");
		ResourceManager.Instance.UnloadUnusedResourceAll();
		while (ResourceManager.Instance.WaitingUnloading())
		{
			if (Time.realtimeSinceStartup - timestarttowait > 10f)
			{
				Debug.LogError("BattleLoader, WaitUnLoading expired 10s");
				ResourceManager.Instance.LogUnLoadingState();
				break;
			}
			yield return null;
		}
	}

	protected void LoadEnd()
	{
		Debug.Log("[BattleLoader] LoadEnd");
		m_isComplete = true;
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}

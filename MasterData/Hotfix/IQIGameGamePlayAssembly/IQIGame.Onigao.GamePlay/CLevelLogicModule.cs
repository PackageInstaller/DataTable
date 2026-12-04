using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class CLevelLogicModule : Singleton<CLevelLogicModule>, CNetLevelLogic, INetClientModule
{
	private bool m_IsLocal;

	public static CNetLevelLogic NetCore => Singleton<CLevelLogicModule>.Instance;

	public bool IsLocal => m_IsLocal;

	private CLevelLogicModule()
	{
	}

	ISession CNetLevelLogic.GetSession()
	{
		if (m_IsLocal)
		{
			return Singleton<LocalLogicManager>.Instance.localLogicClientSession;
		}
		return Singleton<LogicServerModule>.Instance.CurrSession;
	}

	public void InitLocalLevel(CreateLevelPOD levelPOD, LevelSavePOD levelSavePOD, LogicPlayerPOD playerPOD)
	{
		if (!levelPOD.isLocal)
		{
			throw new ArgumentException();
		}
		LevelSaveUpgrader.Initialize();
		m_IsLocal = true;
		Singleton<LocalLogicManager>.Instance.Init(playerPOD);
		LogicPlayer logicPlayer = Singleton<LocalLogicManager>.Instance.logicPlayer;
		GameEnterLevelPOD enterLevelPOD = playerPOD.enterLevelPOD;
		logicPlayer.playData.reason = ConnectLogicReason.TryEnterLevel;
		logicPlayer.playData.levelId = enterLevelPOD.levelId;
		logicPlayer.playData.levelCid = enterLevelPOD.levelCid;
		logicPlayer.playData.regionCid = enterLevelPOD.regionCid;
		logicPlayer.playData.portalId = enterLevelPOD.portalId;
		if (!Singleton<SLevelLogicModule>.Instance.CreateLevel(levelPOD, levelSavePOD, DateTimeUtil.CurrentTimeMillis()) || !Singleton<SLevelLogicModule>.Instance.OnPlayerConnect(logicPlayer, levelPOD.id))
		{
			LogicHelper.OnPlayerLeaveLevel = null;
			ShutdownLocalLevelService();
			throw new InvalidOperationException($"本地关卡创建或初始化失败: levelCid={levelPOD.cid}, levelId={levelPOD.id}");
		}
	}

	public bool ShutdownLocalLevelService()
	{
		if (!m_IsLocal)
		{
			return false;
		}
		m_IsLocal = false;
		Level localLevel = Singleton<SLevelLogicModule>.Instance.GetLocalLevel();
		if (localLevel != null)
		{
			foreach (LevelPlayer item in new List<LevelPlayer>(localLevel.players))
			{
				Singleton<SLevelLogicModule>.Instance.KickPlayerOut(item.id);
			}
			Singleton<SLevelLogicModule>.Instance.ShutdownLevel(localLevel.id);
		}
		LogicHelper.Router = NullProtocolRouter.Inst;
		LogicHelper.OnPlayerEnterLevel = null;
		LogicHelper.SaveLevel = null;
		LogicHelper.OnPlayerLeaveLevel = null;
		return true;
	}

	void CNetLevelLogic.SC_NotifyLeave(ISession session, int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		session.Close(active: true);
		if (!Singleton<GameplayAreaManager>.Instance.isOutOfGame && Singleton<LevelPlayModule>.Instance.inLevelPlay)
		{
			Singleton<LevelPlayModule>.Instance.levelPlay.BeforeLeaveLevel();
			if (anotherLevelCid > 0)
			{
				GameScenePlayUtil.EnterLevelAfterLeftPreviousLevel(anotherLevelCid, outRegionCid, outPortalMcid);
				return;
			}
			EnterMainCityData data = ((outRegionCid == 0 && outPortalMcid == 0) ? null : new EnterMainCityData
			{
				regionCid = outRegionCid,
				portalMcid = outPortalMcid
			});
			FromLevelToMainCity(data).Forget();
		}
	}

	private async UniTaskVoid FromLevelToMainCity(EnterMainCityData data)
	{
		await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.MainCity, data);
		Singleton<LevelPlayModule>.Instance.TryCompleteLevelSwitchTask();
	}

	void CNetLevelLogic.SC_NotifyEnterRegion(ISession session, LevelRegionPOD region)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_EnterRegion, region);
	}

	void CNetLevelLogic.SC_NotifySyncMove(ISession session, LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType)
	{
		int num = targetPosList?.Count ?? 0;
		if (num != 3 && num != 6)
		{
			LogGame.LogError($"参数targetPosList长度错误，length：{num}");
			return;
		}
		SyncMoveParam syncMoveParam = ClassPool<SyncMoveParam>.Get();
		syncMoveParam.Update(reason, entityId, entityType, x, y, z, targetPosList, speedRatio, dirType);
		MsgDispatcher.Broadcast(MsgEventType.Level_SyncEntityPos, syncMoveParam);
		ClassPool<SyncMoveParam>.Put(syncMoveParam);
	}

	void CNetLevelLogic.SC_UpdateEntities(ISession session, List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateEntities, modifiedList, removedList, showHideAction, stopMoveAndSyncPos);
		if (modifiedList == null)
		{
			return;
		}
		foreach (LevelEntityPOD modified in modifiedList)
		{
			PODPool<LevelEntityPOD>.Put(modified);
		}
		modifiedList.Clear();
	}

	void CNetLevelLogic.SC_NotifyShowSpeechBubble(ISession session, List<int> entities, int bubbleGroupId, List<int> validBubbleIds)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ShowBubble, entities, bubbleGroupId, validBubbleIds);
	}

	void CNetLevelLogic.SC_UpdateEntityActivation(ISession session, List<int> entityIdList, bool isActive, int animActionId, bool isSetRotation, int rotationY)
	{
		LogGame.LogError("该接口暂时屏蔽，详情参考方法注释：LevelPlayEntityCtrl_MsgListener.RecvEntityActivation");
	}

	void CNetLevelLogic.SC_NotifyActivateElevator(ISession session, int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ElevatorMoveOrStop, elevatorEntityId, targetFloor, isRidingMode, isMoveState);
	}

	void CNetLevelLogic.SC_NotifyStartCameraMotion(ISession session, int levelScreenSwitchCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyStartCameraMotion, levelScreenSwitchCid);
	}

	void CNetLevelLogic.SC_NotifyEntityObstacleChange(ISession session, List<int> entityIdList, bool isObstacleActive)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyEntityObstacleChange, entityIdList, isObstacleActive);
	}

	void CNetLevelLogic.SC_NotifyPlayEntityAnimAction(ISession session, List<int> entityIds, int actionId, bool isOneTime)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyPlayEntityAnimAction, entityIds, actionId, isOneTime);
	}

	void CNetLevelLogic.SC_NotifyLevelTimeShowChange(ISession session, int timeHour)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyLevelTimeShowChange, timeHour);
	}

	void CNetLevelLogic.SC_NotifyChangeSceneEffect(ISession session, int entityId, int sceneEffectId, bool isAdd)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyChangeAreaEffectGroup, entityId, sceneEffectId, isAdd);
	}

	void CNetLevelLogic.SC_UpdateEntityRotationY(ISession session, int entityId, LevelEntityType entityType, int rotationY, bool isInstantly)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateEntityRotationY, entityId, entityType, rotationY, isInstantly);
	}

	void CNetLevelLogic.SC_NotifyActiveCheckPoint(ISession session, int entityId, bool isActive)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyActiveCheckPoint, entityId, isActive);
	}

	void CNetLevelLogic.SC_NotifyBuffChange(ISession session, List<LevelBuffChangePOD> changes)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyBuffChange, changes);
		foreach (LevelBuffChangePOD change in changes)
		{
			PODPool<LevelBuffChangePOD>.Put(change);
		}
		changes.Clear();
	}

	void CNetLevelLogic.SC_NotifyCustomBgmChange(ISession session, int bgmAudioCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyCustomBgmChange, bgmAudioCid);
	}

	void CNetLevelLogic.SC_NotifyStartStoryDialog(ISession session, int cid, int jumpCid, int interactingEntityId)
	{
		TViewEntity interactingEntity = ((interactingEntityId == 0) ? null : Singleton<GameplayAreaManager>.Instance.curSceneArea.GetEntityById(interactingEntityId));
		Singleton<StoryManager>.Instance.StartPlayStoryById(cid, jumpCid, interactingEntity, EStoryMode.Level).Forget();
	}

	void CNetLevelLogic.SC_NotifyEnter(ISession session, EnterLevelPOD level)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_Enter, level);
	}

	void CNetLevelLogic.SC_NotifyStart(ISession session)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay.OnLevelPlayStart();
	}

	void CNetLevelLogic.SC_NotifyChangeLevelParam(ISession session, int key, int value)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyLevelParamChange, key, value);
	}

	void CNetLevelLogic.SC_NotifyHeroFollowerChange(ISession session, int id)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyHeroFollowerChange, id);
	}

	void CNetLevelLogic.SC_NotifyChangePlayerCamera(ISession session, int cameraCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyChangePlayerCamera, cameraCid);
	}

	void CNetLevelLogic.SC_NotifyChangeWeather(ISession session, int id, int weatherType)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyChangeWeather, id, weatherType);
	}

	void CNetLevelLogic.SC_UpdateEntityAlert(ISession session, int entityId, int targetEntityId, int alertValue)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateEntityAlert, entityId, targetEntityId, alertValue);
	}

	void CNetLevelLogic.SC_UpdateHeroCarrier(ISession session, int heroEntityId, int entityId, bool forbiddenMove, bool isRemoved)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateCarrier, heroEntityId, entityId, forbiddenMove, isRemoved);
	}

	void CNetLevelLogic.SC_NotifyLeaderHeroChanged(ISession session, int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_LeaderChanged, heroEntityId, leaderHeroPOD, dirEuler);
	}

	void CNetLevelLogic.SC_NotifyStartItemSubmit(ISession session, int itemSubmitCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_StartItemSubmit, itemSubmitCid);
	}

	void CNetLevelLogic.SC_NotifyBattleSettlement(ISession session, BattleSettlementPOD settlementPOD)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay.UpdateBattleSettlementInfo(settlementPOD);
		MsgDispatcher.Broadcast(MsgEventType.Level_BattleSettlement);
	}

	void CNetLevelLogic.SC_NotifyDrop(ISession session, int srcEntityId, List<ItemShowPOD> items)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay?.regionCtrl.entityCtrl.ShowEntityDrop(srcEntityId, items).Forget();
		if (items == null)
		{
			return;
		}
		foreach (ItemShowPOD item in items)
		{
			PODPool<ItemShowPOD>.Put(item);
		}
		items.Clear();
	}

	void CNetLevelLogic.SC_NotifyClearHeroBuff(ISession session, long playerId, long heroId, bool isForceClearAll)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay?.ClearHeroBuff(playerId, heroId, isForceClearAll);
	}

	void CNetLevelLogic.SC_NotifyTeamWipe(ISession session, long playerId, long leaderHeroId)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay?.regionCtrl.OnTeamWipe(playerId, leaderHeroId);
	}

	void CNetLevelLogic.SC_NotifyHeroesAttr(ISession session, long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay?.SyncHeroAttr(pid, heroAttrs, reason);
		foreach (LevelHeroAttrSyncPOD heroAttr in heroAttrs)
		{
			PODPool<LevelHeroAttrSyncPOD>.Put(heroAttr);
		}
		heroAttrs.Clear();
	}

	void CNetLevelLogic.SC_NotifyPlayOrStopEntityEffect(ISession session, int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_NotifyChangeBindEffect, singleEntityId, multiEntityIds, effectResCid, bindPointCid, isAdd);
	}

	void CNetLevelLogic.SC_NotifyRevive(ISession session, long pid)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay?.RevivePlayer(pid);
	}

	void CNetLevelLogic.SC_NotifyPushEntity(ISession session, int entityId, int maxDistance)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_PushEntity, entityId, maxDistance);
	}

	void CNetLevelLogic.SC_NotifyStartMiniGame(ISession session, MiniGameType type, int miniGameCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.StartMiniGame, type, miniGameCid);
	}

	void CNetLevelLogic.SC_NotifyChangeEntityAudio(ISession session, List<int> entities, int loopAudioCid, int shortLivedAudioCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ChangeEntityAudio, entities, loopAudioCid, shortLivedAudioCid);
	}

	void CNetLevelLogic.SC_NotifyFormationChange(ISession session, long pid, List<LevelHeroPOD> formationHeroes, long leaderHeroId, bool isFormationChange)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ServerNotifyFormationChange, pid, formationHeroes, leaderHeroId, isFormationChange);
	}

	void CNetLevelLogic.SC_NotifyChangeCustomEntityCid(ISession session, List<int> entityIdList, int entityCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ChangeCustomEntityCid, entityIdList, entityCid);
	}

	void CNetLevelLogic.SC_NotifyChangeSceneAsset(ISession session, int regionCid, int sceneCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ChangeSceneAsset, regionCid, sceneCid);
	}

	void CNetLevelLogic.SC_NotifyMonsterAttack(ISession session, long targetPid, int enemyEntityId)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_MonsterStartAttack, targetPid, enemyEntityId);
	}

	void CNetLevelLogic.SC_NotifyRefreshPushEntityGrid(ISession session)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_RefreshPushEntityGrid);
	}

	void CNetLevelLogic.SC_NotifyMonsterChasingState(ISession session, int entityId, long targetPid, bool isChasing)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_MonsterChasing, entityId, targetPid, isChasing);
	}

	void CNetLevelLogic.SC_NotifyPlaySmallTheatre(ISession session, int cid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_PlaySmallTheatre, cid);
	}

	void CNetLevelLogic.SC_NotifyCameraShake(ISession session, int index, int duration)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_CameraShake, index, duration);
	}

	void CNetLevelLogic.SC_NotifyShowEntityDescriptionUI(ISession session, int cid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ShowEntityDescriptionUI, cid);
	}

	void CNetLevelLogic.SC_NotifyMapUIEntityIconChange(ISession session, List<int> entities, int mapUIEntityCid)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_MapUIEntityIconChanged, entities, mapUIEntityCid);
	}

	void CNetLevelLogic.SC_NotifyStartGuideBattle(ISession session, int cid, int conectingLoadingType)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_StartGuideBattle, cid, conectingLoadingType);
	}

	void CNetLevelLogic.SC_UpdatePlayerOccupation(ISession session, long pid, long status)
	{
		MsgDispatcher.Broadcast(MsgEventType.Level_ServerUpdatePlayerOccupation, pid, status);
	}

	void CNetLevelLogic.SC_NotifySystemMessage(ISession session, LogicSimulateSysMsgType type, int paramNum, int dynParam1)
	{
		switch (paramNum)
		{
		case 0:
			Singleton<Level2SysMsgSyncManager>.Instance.BroadcastLvMsg(type);
			break;
		case 1:
			Singleton<Level2SysMsgSyncManager>.Instance.BroadcastLvMsg(type, dynParam1);
			break;
		default:
			LogGame.LogError($"paramNum:{paramNum} Not supported.");
			break;
		}
	}
}

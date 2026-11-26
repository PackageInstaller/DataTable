using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class ReviveComponent : MyPlayerComponent
{
	private readonly List<ulong> m_NeedReviveHeroGuid = new List<ulong>();

	private int m_RecordDeadHeroEntityId;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnStartReviveFlow, OnStartReviveFlow);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnReviveStatusRefresh, OnReviveStatusChange);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnClientTransferStartFlowEnd);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoObjBattleInfoSync, OnSocket_CSProtoObjBattleInfoSync);
		EntityManager.AddOnEntityDyingHandler(OnEntityDying);
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
		m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	protected override void OnDispose()
	{
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnStartReviveFlow, OnStartReviveFlow);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnClientTransferStartFlowEnd);
		NetManager.RemoveListener(CSProtoIDType.CSProtoObjBattleInfoSync, OnSocket_CSProtoObjBattleInfoSync);
		EntityManager.RemoveOnEntityDyingHandler(OnEntityDying);
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		base.OnDispose();
	}

	protected override void OnWorldDispose()
	{
		base.OnWorldDispose();
		m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
	}

	private bool CheckCanRevive()
	{
		if (!LuaShitManager.GetTable("L_FormationManager").DoFunc<bool>("checkCanReviveHeros"))
		{
			return false;
		}
		return true;
	}

	private bool CheckNeedRevive()
	{
		foreach (FormationHero value in m_PlayerData.formationHeroes.Values)
		{
			if (m_NeedReviveHeroGuid.Contains(value.createData.heroGuid))
			{
				m_NeedReviveHeroGuid.Clear();
				return true;
			}
		}
		m_NeedReviveHeroGuid.Clear();
		return false;
	}

	private void AutoRevive()
	{
		if (CheckCanRevive())
		{
			if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				DoReviveFlow();
				return;
			}
			m_PlayerData.reviveStatus = EPlayerReviveStatus.WaitBattle;
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		}
	}

	private void DoReviveFlow()
	{
		if (CheckCanRevive())
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.ReqReviveNet;
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldMapPlayerRevive, null, OnReviveNetRespond);
		}
	}

	private void BeforeCustomReviveStart()
	{
		if (CheckCanRevive())
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.ReqReviveNet;
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
		}
	}

	private void LastHeroDead()
	{
		switch (AzurWorld.proxyCenter.curProxy.proxyType)
		{
		case EWorldType.CulTrial:
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.FightCharacterDeath);
			break;
		case EWorldType.Dungeon:
		{
			PageFailureEntrustParams pageFailureEntrustParams = ClassManager.Get<PageFailureEntrustParams>();
			pageFailureEntrustParams.restartCallback = AutoRevive;
			TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(AzurWorld.DungeonMgr.GetServerDungeonInfo().curSceneId);
			if (data != null && data.HasTrialFormation)
			{
				pageFailureEntrustParams.showJumpParent = false;
			}
			AzurWorld.DungeonMgr.LeaveBattle();
			AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.DungeonFail, ESettleCondition.SkillEnd, pageFailureEntrustParams, null, isRoot: false);
			break;
		}
		case EWorldType.Interim:
			AutoRevive();
			break;
		case EWorldType.Rogue:
			RogueUtil.RogueDungeonEndRevive(BeforeCustomReviveStart, OnReviveNetRespond);
			break;
		default:
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
			AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.BigWorldFail, ESettleCondition.SkillEnd, null, null, isRoot: false);
			break;
		case EWorldType.MultiDungeon:
		case EWorldType.BigBattleWorld:
		case EWorldType.Abyss:
			break;
		}
	}

	private void LastHeroDying()
	{
	}

	private void DeadSwitch(int entityId)
	{
		m_PlayerData.reviveStatus = EPlayerReviveStatus.SwitchHero;
		EntityHandle hero = EntityManager.GetHero(entityId);
		if (hero == null || !hero.IsValid())
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
			return;
		}
		HeroEntity heroEntity = EntityManager.GetHero(entityId).entity as HeroEntity;
		if (heroEntity.isAlive)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
			return;
		}
		HeroEntity heroEntity2 = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2 != null && heroEntity2.data.entityId != heroEntity.data.entityId && heroEntity2.isAlive)
		{
			if (!heroEntity.data.controlProperty.background)
			{
				heroEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
				heroEntity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
			return;
		}
		int nextAliveHeroIndex = m_PlayerData.GetNextAliveHeroIndex(heroEntity.data.UUID);
		if (nextAliveHeroIndex == -1)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		}
		else if (heroEntity2 != null && heroEntity2.isAlive)
		{
			CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
			commonValueTransmitArgs.SetInt(entityId);
			EntityManager.GetPlayer(heroEntity.data.playerId).entity.Transmit(ETransmitType.ForceSwitchExit, commonValueTransmitArgs);
			ClassManager.Free(commonValueTransmitArgs);
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		}
		else
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(nextAliveHeroIndex, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Battle);
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		}
	}

	private void OnReviveStatusChange(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		vars.GetInt(0);
		EPlayerReviveStatus ePlayerReviveStatus = (EPlayerReviveStatus)vars.GetInt(1);
		bool flag = ePlayerReviveStatus != EPlayerReviveStatus.None;
		InputManager.ForbidInput(flag, InputManager.EForbidInputReason.ReviveHeros);
		InputManager.SetUIActionEnabled(!flag);
		if (flag)
		{
			WorldHelper.AddForbidBattleSourceType(EForbidBattleSourceType.Reviving);
		}
		else
		{
			WorldHelper.RemoveForbidBattleSourceType(EForbidBattleSourceType.Reviving);
		}
	}

	private void OnBattleRelationChanged(EBattleEvents id, VarList args)
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
			DoReviveFlow();
		}
	}

	private void OnReviveNetRespond(int errCode, object netInfo)
	{
		AzurWorld.playerMgr?.Dispatch(EPlayerEvent.EDoReviveFlowClosePage);
		if (m_PlayerUnit != null)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
			if (m_NeedReviveHeroGuid.Count != 0 && CheckNeedRevive() && CheckCanRevive())
			{
				m_PlayerData.reviveStatus = EPlayerReviveStatus.Transfer;
			}
		}
	}

	private void OnSocket_CSProtoObjBattleInfoSync(int protoId, object netInfo)
	{
		if (m_PlayerData.reviveStatus != EPlayerReviveStatus.ReqReviveNet)
		{
			return;
		}
		m_NeedReviveHeroGuid.Clear();
		if (!(netInfo is SCObjBattleInfoSync sCObjBattleInfoSync))
		{
			return;
		}
		int count = sCObjBattleInfoSync.infos.Count;
		for (int i = 0; i < count; i++)
		{
			ObjBattleInfo objBattleInfo = sCObjBattleInfoSync.infos.get_Item(i);
			if (objBattleInfo.reason == 2)
			{
				m_NeedReviveHeroGuid.Add(objBattleInfo.uuid);
			}
		}
	}

	private void OnClientTransferStartFlowEnd(EGameFlowEvent id, VarList args)
	{
		if (m_PlayerData.reviveStatus != EPlayerReviveStatus.None)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		}
	}

	private void OnStartReviveFlow(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		DoReviveFlow();
	}

	private void OnEntityDead(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.entityType != EEntityType.Hero || !entity.data.isMainControl)
		{
			return;
		}
		m_PlayerData.reviveStatus = EPlayerReviveStatus.Dead;
		foreach (KeyValuePair<int, FormationHero> formationHero in m_PlayerData.formationHeroes)
		{
			if (formationHero.Value.heroEntityCreateStatus != EntityCreateStatus.Completed)
			{
				m_RecordDeadHeroEntityId = entity.data.entityId;
				return;
			}
		}
		if (m_PlayerData.IsFormationAce(entity.data.entityId))
		{
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.EFormationAllDead);
			DriveManager.DispatchDrive(EExternalDrive.HeroAllDead, null);
			LastHeroDead();
		}
		else
		{
			DeadSwitch(entity.data.entityId);
		}
	}

	private void OnEntityDying(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity != null && entity.data.entityType == EEntityType.Hero && entity.data.isMainControl)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.Dying;
			if (m_PlayerData.IsFormationAce(entity.data.entityId))
			{
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.EFormationAllDying);
				UIManager.BackToRoot();
				LastHeroDying();
			}
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_RecordDeadHeroEntityId != 0)
		{
			int recordDeadHeroEntityId = m_RecordDeadHeroEntityId;
			m_RecordDeadHeroEntityId = 0;
			if (m_PlayerData.IsFormationAce())
			{
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.EFormationAllDead);
				DriveManager.DispatchDrive(EExternalDrive.HeroAllDead, null);
				LastHeroDead();
			}
			else
			{
				DeadSwitch(recordDeadHeroEntityId);
			}
		}
		else if (m_PlayerData.reviveStatus != EPlayerReviveStatus.None)
		{
			m_PlayerData.reviveStatus = EPlayerReviveStatus.None;
		}
	}
}

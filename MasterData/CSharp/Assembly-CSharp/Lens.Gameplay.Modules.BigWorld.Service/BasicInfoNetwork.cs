using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Service;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class BasicInfoNetwork : BaseNetwork
{
	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
		if (m_entity.data.UUID == 0)
		{
			return;
		}
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(m_entity.data.UUID, out var syncBlock))
		{
			SyncServerBaseData(syncBlock);
		}
		if (!AzurWorld.service.entity.TryGetEntityFightInfo(m_entity.data.UUID, out var entityFightInfo))
		{
			return;
		}
		if (m_entity is MonsterEntity monsterEntity)
		{
			if (monsterEntity.data.aliveProperty.hpIndex != entityFightInfo.phase)
			{
				MJLog.LogError("设置当前血量{0}_{1}", entityFightInfo.phase, m_entity.data.UUID, ELogModule.Entity);
				monsterEntity.data.aliveProperty.SetHpIndex((int)entityFightInfo.phase);
				monsterEntity.data.OnHpIndexChange((int)entityFightInfo.phase);
			}
			if (WeakBreakSystem.UseLocalBreakLogic)
			{
				return;
			}
			bool isReleased = false;
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			foreach (uint triggered_player in entityFightInfo.triggered_players)
			{
				if (myPlayerId == triggered_player)
				{
					isReleased = true;
					break;
				}
			}
			monsterEntity.GetSystem<WeaknessPointToBreakSystem>()?.RestoreServerJointStrikeWindow((int)entityFightInfo.break_stage, entityFightInfo.break_endTime, isReleased);
			monsterEntity.data.EnterBreakStateStartTime = entityFightInfo.breaking_startTime;
			if (monsterEntity.data.isMainControl && monsterEntity.data.EnterBreakStateStartTime != 0)
			{
				monsterEntity.GetSystem<WeakBreakSystem>()?.SyncLittleWeakStateBySTime();
			}
			if (entityFightInfo.break_combine_endTime == 0)
			{
				return;
			}
			monsterEntity.data.SetBreakCombineCoolDownEndTime(entityFightInfo.break_combine_endTime);
			monsterEntity.data.IsInBreakCombineState = true;
			monsterEntity.data.BreakCombinePlayerNum = entityFightInfo.break_combine_playerNum;
			foreach (MonsterData.BreakCombinePlayerInfo break_combine_triggered_player in entityFightInfo.break_combine_triggered_players)
			{
				monsterEntity.data.AddPlayerTriggeredBreakCombine(break_combine_triggered_player.playerUuid, break_combine_triggered_player.heroUUID, break_combine_triggered_player.heroId);
			}
			MonsterData data = monsterEntity.data;
			CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
			e.boolArg = data.IsInBreakCombineState && !data.HasPlayerTriggeredBreakCombine(myPlayerId);
			ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
			ClassManager.Free(e);
		}
		else if (m_entity is KiBoBossEntity kiBoBossEntity && kiBoBossEntity.data.aliveProperty.hpIndex != entityFightInfo.phase)
		{
			kiBoBossEntity.data.aliveProperty.SetHpIndex((int)entityFightInfo.phase);
			kiBoBossEntity.data.OnHpIndexChange((int)entityFightInfo.phase);
		}
	}

	private void OnDataChange(EServiceEvent id, VarList args)
	{
		if (m_entity != null && AzurWorld.service.entity != null)
		{
			ulong num = args.GetUlong(0);
			if (num == m_entity.data.UUID && m_entity.data.UUID != 0 && AzurWorld.service.entity.TryGetEntitySyncBlock(num, out var syncBlock) && (syncBlock.aliveState != AliveStateType.ASTDead || m_entity.data.entityType != EEntityType.Mount))
			{
				SyncServerBaseData(syncBlock);
			}
		}
	}

	public override void Dispose()
	{
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
		base.Dispose();
	}

	private void SyncServerBaseData(EntitySyncBlock syncBlock)
	{
		if (syncBlock.aliveState != AliveStateType.ASTDead || m_entity.data.entityType != EEntityType.Mount)
		{
			m_entity.data.SyncServerBaseData(syncBlock);
		}
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldAbility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.EEP;

public class EEPEntityHandler : IEEPEntityHandler
{
	private Action m_BreakAction;

	private List<int> m_ControlledEntityIds = new List<int>();

	private List<int> m_SpecialSceneEntityIdList = new List<int>();

	private List<int> m_CampTypeChangedEntityIdList = new List<int>();

	private Dictionary<int, HashSet<GameplayTag>> m_AddedGameplayTagDict = new Dictionary<int, HashSet<GameplayTag>>();

	public void RegisterBreakAction(Action action)
	{
		m_BreakAction = action;
	}

	public void BindControlOnlyMonsters(IList<int> entityIdList)
	{
		foreach (int entityId in entityIdList)
		{
			if (m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.entity is MonsterEntity)
			{
				TagAbilityManager.AddTagAbilityToEntity(aliveEntity, "Logic/GroupBehavior", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.EEP);
				if (!m_ControlledEntityIds.Contains(entityId))
				{
					m_ControlledEntityIds.Add(entityId);
				}
			}
		}
	}

	public void BindControl(IList<int> entityIdList)
	{
		foreach (int entityId in entityIdList)
		{
			if (m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				TagAbilityManager.AddTagAbilityToEntity(aliveEntity, "Logic/GroupBehavior", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.EEP);
				if (!m_ControlledEntityIds.Contains(entityId))
				{
					m_ControlledEntityIds.Add(entityId);
				}
			}
		}
	}

	public void ReleaseControl(IList<int> entityIdList)
	{
		CutSceneType(entityIdList, Lens.Gameplay.Modules.BigWorld.EEntityScene.World);
		CutCampType(entityIdList, ECampType.Monster);
		foreach (int entityId in entityIdList)
		{
			if (!m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			AliveEntity aliveEntity2 = aliveEntity?.GetEntity<AliveEntity>();
			if (aliveEntity2 == null)
			{
				continue;
			}
			m_ControlledEntityIds.Remove(entityId);
			GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
			aliveEntity2.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
			ClassManager.Free(graphOwnerOperateData);
			if (m_AddedGameplayTagDict.ContainsKey(entityId))
			{
				foreach (GameplayTag item in m_AddedGameplayTagDict.get_Item(entityId))
				{
					aliveEntity2.data.gameplayTagContainer.RemoveTag(item);
				}
				m_AddedGameplayTagDict.Remove(entityId);
			}
			TagAbilityManager.RemoveTagAbilityFromEntity(aliveEntity, "Logic/GroupBehavior", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.EEP);
		}
	}

	public void CutSceneType(IList<int> entityIdList, Lens.Gameplay.Modules.BigWorld.EEntityScene sceneType)
	{
		SyncSceneType(entityIdList, sceneType);
		foreach (int entityId in entityIdList)
		{
			if (!m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity == null || entity.entity == null || !(entity.entity is MonsterEntity monsterEntity))
			{
				continue;
			}
			Lens.Gameplay.Modules.BigWorld.EEntityScene monsterScene = monsterEntity.GetMonsterScene();
			if (monsterScene == sceneType)
			{
				continue;
			}
			switch (sceneType)
			{
			case Lens.Gameplay.Modules.BigWorld.EEntityScene.BattlePerform:
				monsterEntity.CutToBattlePerform();
				break;
			case Lens.Gameplay.Modules.BigWorld.EEntityScene.World:
				if (monsterScene == Lens.Gameplay.Modules.BigWorld.EEntityScene.BattlePerform)
				{
					monsterEntity.data.gameplayTagContainer.AddTag("Monster.QuitBattlePerform");
					monsterEntity.CutOutBattlePerform();
				}
				break;
			}
			if (sceneType != Lens.Gameplay.Modules.BigWorld.EEntityScene.World)
			{
				if (!m_SpecialSceneEntityIdList.Contains(entityId))
				{
					m_SpecialSceneEntityIdList.Add(entityId);
				}
			}
			else
			{
				m_SpecialSceneEntityIdList.Remove(entityId);
			}
		}
	}

	private void SyncSceneType(IList<int> entityIdList, Lens.Gameplay.Modules.BigWorld.EEntityScene cSceneType)
	{
		if (entityIdList == null || entityIdList.Count == 0)
		{
			return;
		}
		Protocal.Cs.EEntityScene scene = Protocal.Cs.EEntityScene.None;
		switch (cSceneType)
		{
		case Lens.Gameplay.Modules.BigWorld.EEntityScene.World:
			scene = Protocal.Cs.EEntityScene.World;
			break;
		case Lens.Gameplay.Modules.BigWorld.EEntityScene.BattlePerform:
			scene = Protocal.Cs.EEntityScene.BattlePerform;
			break;
		}
		CSMonsterScene cSMonsterScene = ProtoFactory.Get<CSMonsterScene>();
		foreach (int entityId in entityIdList)
		{
			if (m_ControlledEntityIds.Contains(entityId))
			{
				EntityHandle entity = EntityManager.GetEntity(entityId);
				if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity)
				{
					MonsterSceneInfo monsterSceneInfo = ProtoFactory.Get<MonsterSceneInfo>();
					monsterSceneInfo.tarId = monsterEntity.data.UUID;
					monsterSceneInfo.scene = scene;
					cSMonsterScene.infos.Add(monsterSceneInfo);
				}
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMonsterSceneChange, cSMonsterScene);
	}

	public void CutCampType(IList<int> entityIdList, ECampType campType)
	{
		foreach (int entityId in entityIdList)
		{
			if (!m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.entity != null && entity.entity is WorldEntity worldEntity && worldEntity.data.campType != campType)
			{
				worldEntity.data.SetCampType(campType);
				if (!m_CampTypeChangedEntityIdList.Contains(entityId))
				{
					m_CampTypeChangedEntityIdList.Add(entityId);
				}
			}
		}
	}

	public void AddGameplayTag(IList<int> entityIdList, GameplayTag tag)
	{
		foreach (int entityId in entityIdList)
		{
			if (!m_ControlledEntityIds.Contains(entityId))
			{
				continue;
			}
			AliveEntity aliveEntity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.data.gameplayTagContainer.AddTag(tag);
				if (!m_AddedGameplayTagDict.ContainsKey(entityId))
				{
					m_AddedGameplayTagDict.set_Item(entityId, new HashSet<GameplayTag>());
				}
				m_AddedGameplayTagDict.get_Item(entityId).Add(tag);
			}
		}
	}

	public void RemoveGameplayTag(IList<int> entityIdList, GameplayTag tag)
	{
		foreach (int entityId in entityIdList)
		{
			if (m_ControlledEntityIds.Contains(entityId))
			{
				if (m_AddedGameplayTagDict.ContainsKey(entityId))
				{
					m_AddedGameplayTagDict.get_Item(entityId).Remove(tag);
				}
				(EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>())?.data.gameplayTagContainer.RemoveTag(tag);
			}
		}
	}

	public void ClearEntityBindings()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(m_ControlledEntityIds);
		ReleaseControl(list);
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		m_ControlledEntityIds.Clear();
		m_SpecialSceneEntityIdList.Clear();
		m_CampTypeChangedEntityIdList.Clear();
		m_AddedGameplayTagDict.Clear();
	}

	public void RegisterCallbacksAndListeners()
	{
		EntityManager.AddEntityOnRemoveHandler(OnBindedEntityFreed);
		EntityManager.AddOnEntityDeadHandler(OnBindedEntityFreed);
		EntityManager.AddOnEntityDyingHandler(OnBindedEntityFreed);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
	}

	public void UnregisterCallbacksAndListeners()
	{
		EntityManager.RemoveEntityOnRemoveHandler(OnBindedEntityFreed);
		EntityManager.RemoveOnEntityDeadHandler(OnBindedEntityFreed);
		EntityManager.RemoveOnEntityDyingHandler(OnBindedEntityFreed);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
	}

	private void OnBindedEntityFreed(EntityHandle entityHandle)
	{
		int entityId = entityHandle.entity.data.entityId;
		if (m_ControlledEntityIds.Contains(entityId))
		{
			m_BreakAction?.Invoke();
		}
	}

	private void OnMonsterSceneStateChange(EWorldEvent evt, VarList ed)
	{
		int item = ed.GetInt(0);
		if (ed.GetInt(1) == 1 && m_ControlledEntityIds.Contains(item))
		{
			m_BreakAction?.Invoke();
		}
	}

	public void Reset()
	{
		ClearEntityBindings();
		UnregisterCallbacksAndListeners();
		m_BreakAction = null;
	}
}

using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BoardCastBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigBoardCastBehaviorData m_data;

	public override string behaviorName { get; set; } = "BoardCastBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigBoardCastBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		if (m_data.eventType == EBoardCastEventType.TriggerSystemFlyMsg || m_data.eventType == EBoardCastEventType.TriggerElementSKillFrame)
		{
			OnBoardCastEventNoTarget();
		}
		else
		{
			SetBoardCastTarget();
		}
	}

	private void OnBoardCastEventNoTarget()
	{
		switch (m_data.eventType)
		{
		case EBoardCastEventType.TriggerSystemFlyMsg:
			AzurWorld.FlymsgManager.EnqueueBattle(TDWordsTable.Get(m_data.stringValue), m_data.value);
			break;
		case EBoardCastEventType.TriggerElementSKillFrame:
		{
			int slotBySkillID = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSlotBySkillID(skillId);
			SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.CastingSkillFrame, slotBySkillID, skillId);
			break;
		}
		}
	}

	private void SetBoardCastTarget()
	{
		if (m_data.boardCastType == BoardCastBehaviorData.BoardCastType.Item)
		{
			List<EntityHandle> allItems = EntityManager.GetAllItems();
			for (int num = allItems.Count - 1; num >= 0; num--)
			{
				EntityHandle target = allItems.get_Item(num);
				OnBoardCastEventTarget(target);
			}
			List<EntityHandle> worldEntitiesByType = EntityManager.GetWorldEntitiesByType(EWorldObjectType.Item);
			worldEntitiesByType.AddRange(EntityManager.GetWorldEntitiesByType(EWorldObjectType.Chest));
			worldEntitiesByType.AddRange(EntityManager.GetWorldEntitiesByType(EWorldObjectType.KiboEgg));
			worldEntitiesByType.AddRange(EntityManager.GetWorldEntitiesByType(EWorldObjectType.WeeklyBossEntrance));
			worldEntitiesByType.AddRange(EntityManager.GetWorldEntitiesByType(EWorldObjectType.FishingPoint));
			for (int i = 0; i < worldEntitiesByType.Count; i++)
			{
				EntityHandle entityHandle = worldEntitiesByType.get_Item(i);
				if (entityHandle != null)
				{
					OnBoardCastEventTarget(entityHandle);
				}
			}
		}
		else if (m_data.boardCastType == BoardCastBehaviorData.BoardCastType.Self)
		{
			if (m_entity.entity is HeroEntity)
			{
				OnBoardCastEventTarget(m_entity);
			}
			else
			{
				OnBoardCastEventTarget(m_entity);
			}
		}
		else if (m_data.boardCastType == BoardCastBehaviorData.BoardCastType.Pet)
		{
			if (m_entity.entity is HeroEntity heroEntity)
			{
				EntityHandle petEntity = heroEntity.data.petEntity;
				if (petEntity != null)
				{
					OnBoardCastEventTarget(petEntity);
				}
			}
			else if (m_entity.entity is MountEntity mountEntity && mountEntity.data.entityType == EEntityType.Mount)
			{
				_ = mountEntity.data.rider;
				HeroEntity heroEntity2 = mountEntity.data.rider?.GetEntity<HeroEntity>();
				if (heroEntity2 != null)
				{
					EntityHandle petEntity2 = heroEntity2.data.petEntity;
					OnBoardCastEventTarget(petEntity2);
				}
			}
		}
		else if (m_data.boardCastType == BoardCastBehaviorData.BoardCastType.Dungeon)
		{
			OnSetDungeonBlackValue();
		}
	}

	private void OnBoardCastEventTarget(EntityHandle target)
	{
		if (target != null && target.IsValid())
		{
			switch (m_data.eventType)
			{
			case EBoardCastEventType.PetSkillFire:
			case EBoardCastEventType.CastSkill:
			case EBoardCastEventType.PetSkillHit:
			case EBoardCastEventType.PlayerCommandSkillTake:
			case EBoardCastEventType.PlayerHomeSkillEffect:
				target.entity.handler.boardCastEventHandler?.Invoke(m_data.eventType, m_data.value);
				target.entity.handler.boardCastEventPerfectHandler?.Invoke(m_data.eventType, m_data);
				break;
			case EBoardCastEventType.SetBehaviorTreeBlackValue:
				OnSetBehaviorTreeBlackValue(target);
				break;
			}
		}
	}

	private void OnSetDungeonBlackValue()
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType valueType = m_data.setBehaviorTreeInfo.valueType;
		string blackBoardName = m_data.setBehaviorTreeInfo.blackBoardName;
		switch (valueType)
		{
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Float:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.floatValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Int:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.intValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Bool:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.boolValue);
			break;
		}
	}

	private void OnSetBehaviorTreeBlackValue(EntityHandle aliveEntity)
	{
		BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType valueType = m_data.setBehaviorTreeInfo.valueType;
		string blackBoardName = m_data.setBehaviorTreeInfo.blackBoardName;
		switch (valueType)
		{
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Float:
			aliveEntity.GetEntity<AliveEntity>().ai.graph.blackboard.SetVariableValue(blackBoardName, m_data.setBehaviorTreeInfo.floatValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Int:
			aliveEntity.GetEntity<AliveEntity>().ai.graph.blackboard.SetVariableValue(blackBoardName, m_data.setBehaviorTreeInfo.intValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Bool:
			aliveEntity.GetEntity<AliveEntity>().ai.graph.blackboard.SetVariableValue(blackBoardName, m_data.setBehaviorTreeInfo.boolValue);
			break;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}

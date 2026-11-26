using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class AreaElement : BaseElement
{
	private struct CrossEndChild
	{
		public ulong uniqueId;

		public int executorId;

		public ulong executorUuid;

		public EntityHandle executor;
	}

	private CollisionFilter m_collisionFilter;

	private List<CollisionInfo> m_collisionResults = new List<CollisionInfo>();

	private List<Collider> m_performanceColliders = new List<Collider>();

	private List<EntityHandle> m_tempCheckedEntities = new List<EntityHandle>();

	private Vector3 m_checkPosition;

	private Quaternion m_checkRotation;

	private List<IElement> m_elementsWithDelete = new List<IElement>();

	private List<ulong> m_elementUniqueIDsWithDelete = new List<ulong>();

	private List<EntityHandle> m_injectedEntitiesWithDelete = new List<EntityHandle>();

	private List<CrossEndChild> m_crossEndChildren = new List<CrossEndChild>();

	private float m_intervalTimer;

	private ConfigTAreaElementParams realConfig;

	private ConfigTAreaElementParams areaParams => realConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		realConfig = param.ReadAs<ConfigTAreaElementParams>();
		ParseBase(realConfig, source, verifyInf);
		_ = realConfig;
		isLasting = true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(realConfig.Duration) / 1000.ToFloat();
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		AreaElement areaElement = (AreaElement)element;
		areaElement.totalTime = totalTime;
		areaElement.realConfig = realConfig;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		base.Execute();
		AliveEntity entity = p_executor.GetEntity<AliveEntity>();
		m_collisionFilter = new CollisionFilter
		{
			typeFilter = areaParams.TargetType,
			campMask = ECampTypeFilter.ALL
		};
		m_checkPosition = entity.transform.position + entity.transform.forward * areaParams.Offset.z + entity.transform.right * areaParams.Offset.x + Vector3.up * areaParams.Offset.y;
		if (areaParams.OnGround)
		{
			m_checkPosition.y = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(m_checkPosition);
		}
		m_checkRotation = Quaternion.LookRotation(entity.transform.forward);
		Check();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattleField, ExecutorExitBattleFieldCallback);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoBackToCard, OnExecutorKiBoBackToCard);
	}

	public override void ExecuteEffect()
	{
		base.ExecuteEffect();
		if (!hasEffect || areaParams.FollowWithXZ)
		{
			return;
		}
		foreach (KeyValuePair<string, List<EffectInfo>> effectId in effectIds)
		{
			foreach (EffectInfo item in effectId.Value)
			{
				EffectPool.EffectHandle effectHandle = item.effectHandle;
				if (effectHandle != null)
				{
					IEffect effectGo = effectHandle.effectGo;
					if (effectGo != null)
					{
						OnEffectCreated(effectGo, item.effectHandleRef);
					}
					else
					{
						effectHandle.RegisterComplete(OnEffectCreated);
					}
				}
			}
		}
	}

	private void OnEffectCreated(IEffect effect, EffectPool.EffectHandleRef effectRef)
	{
		effect.transform.SetParent(null);
	}

	public override void SetChildElement(IElement element)
	{
		base.SetChildElement(element);
		if (!element.free && !m_elementUniqueIDsWithDelete.Contains(element.uniqueId))
		{
			m_elementsWithDelete.Add(element);
			m_elementUniqueIDsWithDelete.Add(element.uniqueId);
		}
	}

	protected override void OnSwitchToLocal()
	{
		base.OnSwitchToLocal();
		m_elementsWithDelete.Clear();
		foreach (ulong item in m_elementUniqueIDsWithDelete)
		{
			if (BuffService.ElementMap.TryGetValue(item, out var value))
			{
				m_elementsWithDelete.Add(value);
			}
		}
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		Clear();
		realConfig = default;
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattleField, ExecutorExitBattleFieldCallback);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoBackToCard, OnExecutorKiBoBackToCard);
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_intervalTimer -= deltaTime;
		if (m_intervalTimer <= 0f)
		{
			Check();
		}
	}

	private void Check()
	{
		m_intervalTimer = (float)areaParams.CheckInterval / 1000f;
		m_tempCheckedEntities.Clear();
		AliveEntity entity = p_executor.GetEntity<AliveEntity>();
		if (areaParams.FollowWithXZ)
		{
			Vector3 vector = entity.transform.position + entity.transform.forward * areaParams.Offset.z + entity.transform.right * areaParams.Offset.x;
			m_checkPosition = new Vector3(vector.x, m_checkPosition.y, vector.z);
			if (areaParams.OnGround)
			{
				m_checkPosition.y = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(entity.transform.position);
			}
			m_checkRotation = Quaternion.LookRotation(entity.transform.forward);
		}
		if (areaParams.FollowWithY && !areaParams.OnGround)
		{
			m_checkPosition.y = entity.transform.position.y + areaParams.Offset.y;
		}
		switch (areaParams.ShapeType)
		{
		case TAreaElementParams.EShapeType.Cylinder:
			m_collisionResults = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = areaParams.Radius,
				dir = (m_checkRotation * Vector3.forward).normalized,
				topPos = m_checkPosition + Vector3.up * areaParams.Height,
				botPos = m_checkPosition,
				angle = 360f,
				rot = m_checkRotation
			}, m_collisionFilter, m_performanceColliders);
			break;
		case TAreaElementParams.EShapeType.Box:
			m_collisionResults = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = m_checkPosition,
				halfExtents = areaParams.HalfSize,
				rot = m_checkRotation
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter: false, m_performanceColliders);
			break;
		}
		for (int i = 0; i < m_collisionResults.Count; i++)
		{
			EntityHandle entity2 = m_collisionResults.get_Item(i).entity;
			if (entity2 != null && entity2.IsValid())
			{
				m_tempCheckedEntities.Add(entity2);
			}
		}
		for (int num = m_injectedEntitiesWithDelete.Count - 1; num >= 0; num--)
		{
			if (!m_tempCheckedEntities.Contains(m_injectedEntitiesWithDelete.get_Item(num)))
			{
				m_injectedEntitiesWithDelete.RemoveAt(num);
			}
		}
		for (int j = 0; j < m_elementsWithDelete.Count; j++)
		{
			IElement element = m_elementsWithDelete.get_Item(j);
			if (element.free || element.uniqueId != m_elementUniqueIDsWithDelete.get_Item(j))
			{
				m_elementsWithDelete.RemoveAt(j);
				m_elementUniqueIDsWithDelete.RemoveAt(j);
				j--;
			}
			else if (element.executor == null || element.executor.entity == null || !element.executor.entity.IsValid())
			{
				m_elementsWithDelete.RemoveAt(j);
				m_elementUniqueIDsWithDelete.RemoveAt(j);
				j--;
			}
			else if (!m_tempCheckedEntities.Contains(element.executor))
			{
				AliveElementSystem.FreeElementByUniqueID(element.uniqueId, element.executor.entity.data.entityId);
				m_elementsWithDelete.RemoveAt(j);
				m_elementUniqueIDsWithDelete.RemoveAt(j);
				j--;
			}
		}
		for (int k = 0; k < m_crossEndChildren.Count; k++)
		{
			CrossEndChild crossEndChild = m_crossEndChildren.get_Item(k);
			EntityHandle entityHandle = crossEndChild.executor;
			if (entityHandle == null || entityHandle.entity == null || !entityHandle.entity.IsValid() || !m_tempCheckedEntities.Contains(entityHandle))
			{
				AliveElementSystem.FreeChildElementByUniqueID(crossEndChild.uniqueId, crossEndChild.executorId, crossEndChild.executorUuid);
				m_crossEndChildren.RemoveAt(k);
				k--;
			}
		}
		foreach (EntityHandle tempCheckedEntity in m_tempCheckedEntities)
		{
			if ((areaParams.OnlyAffectTargetsInBattle && !BattleManager.IsInBattle(tempCheckedEntity)) || (areaParams.InjectOnEnter && m_injectedEntitiesWithDelete.Contains(tempCheckedEntity)))
			{
				continue;
			}
			if (!m_injectedEntitiesWithDelete.Contains(tempCheckedEntity))
			{
				m_injectedEntitiesWithDelete.Add(tempCheckedEntity);
			}
			foreach (ConfigElementAddStruct item in areaParams.ElementAddListWithDelete)
			{
				if ((item.CampType != ETargetType.Self || tempCheckedEntity.entity == executor.entity) && (int)((uint)LockUtility.GetTargetCampType(executor.entity.data.campType, item.CampType) & (uint)(1 << (int)tempCheckedEntity.entity.data.campType)) > 0)
				{
					IElement element2 = ParseChild(item.ElementParams);
					element2.SetExecutor(p_attacker, tempCheckedEntity, p_source);
					element2.Parse(item.ElementParams, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
					element2.snapshot = snapshot;
					element2.snapshotKey = snapshotKey;
					element2.inheritSnapshot = true;
					element2.parentUniqueId = uniqueId;
					ulong num2 = element2.uniqueId;
					tempCheckedEntity.entity.Execute(element2);
					SetChildElement(element2);
					if (element2.free && num2 != 0L && tempCheckedEntity.entity.data is AliveData { UUID: not 0uL } aliveData)
					{
						m_crossEndChildren.Add(new CrossEndChild
						{
							uniqueId = num2,
							executorId = tempCheckedEntity.entity.data.entityId,
							executorUuid = aliveData.UUID,
							executor = tempCheckedEntity
						});
					}
				}
			}
			foreach (ConfigElementAddStruct item2 in areaParams.ElementAddListWithoutDelete)
			{
				if ((item2.CampType != ETargetType.Self || tempCheckedEntity.entity == executor.entity) && (int)((uint)LockUtility.GetTargetCampType(executor.entity.data.campType, item2.CampType) & (uint)(1 << (int)tempCheckedEntity.entity.data.campType)) > 0)
				{
					IElement element3 = ParseChild(item2.ElementParams);
					element3.SetExecutor(p_attacker, tempCheckedEntity, p_source);
					element3.Parse(item2.ElementParams, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
					element3.snapshot = snapshot;
					element3.snapshotKey = snapshotKey;
					element3.inheritSnapshot = true;
					tempCheckedEntity.entity.Execute(element3);
				}
			}
		}
	}

	private void Clear()
	{
		int num;
		for (num = 0; num < m_elementsWithDelete.Count; num++)
		{
			IElement element = m_elementsWithDelete.get_Item(num);
			if (element.free || element.uniqueId != m_elementUniqueIDsWithDelete.get_Item(num))
			{
				m_elementsWithDelete.RemoveAt(num);
				m_elementUniqueIDsWithDelete.RemoveAt(num);
				num--;
			}
			else if (element.executor == null || element.executor.entity == null || !element.executor.entity.IsValid())
			{
				m_elementsWithDelete.RemoveAt(num);
				m_elementUniqueIDsWithDelete.RemoveAt(num);
				num--;
			}
			else
			{
				AliveElementSystem.FreeElementByUniqueID(element.uniqueId, element.executor.entity.data.entityId);
				m_elementsWithDelete.RemoveAt(num);
				m_elementUniqueIDsWithDelete.RemoveAt(num);
				num--;
			}
		}
		for (int i = 0; i < m_crossEndChildren.Count; i++)
		{
			AliveElementSystem.FreeChildElementByUniqueID(m_crossEndChildren.get_Item(i).uniqueId, m_crossEndChildren.get_Item(i).executorId, m_crossEndChildren.get_Item(i).executorUuid);
		}
		m_collisionResults.Clear();
		m_performanceColliders.Clear();
		m_tempCheckedEntities.Clear();
		m_elementsWithDelete.Clear();
		m_elementUniqueIDsWithDelete.Clear();
		m_injectedEntitiesWithDelete.Clear();
		m_crossEndChildren.Clear();
	}

	private void ExecutorExitBattleFieldCallback(BaseTriggerParams tp)
	{
		if (tp is ExitBattleFieldTriggerParams exitBattleFieldTriggerParams && exitBattleFieldTriggerParams.entity == p_executor)
		{
			Clear();
		}
	}

	private void OnExecutorKiBoBackToCard(BaseTriggerParams obj)
	{
		if (obj is KiboCardStateChangePrarams kiboCardStateChangePrarams && p_executeData != null && kiboCardStateChangePrarams.guid == p_executeData.UUID)
		{
			Clear();
		}
	}
}

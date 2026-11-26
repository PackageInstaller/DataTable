using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetLockTargetBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigSetLockTargetBehaviorData m_data;

	private RequestSearchArgs m_requestSearchArgs;

	private Dictionary<int, int> m_selectionCountByEntityId;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "SetLockTargetBehavior";

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_requestSearchArgs.Dispose();
		m_requestSearchArgs = null;
		m_selectionCountByEntityId?.Clear();
	}

	public override void Start()
	{
		base.Start();
		m_selectionCountByEntityId?.Clear();
		SetTarget();
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_data == null || m_data.keyFrameDatas == null || m_data.keyFrameDatas.Count == 0)
		{
			return;
		}
		int num = frame - startFrame;
		foreach (ConfigKeyFrameData_SetLockTargetBehaviorData keyFrameData in m_data.keyFrameDatas)
		{
			if (keyFrameData.frame == num)
			{
				SetTarget();
				break;
			}
		}
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigSetLockTargetBehaviorData>();
		m_requestSearchArgs = ClassManager.Get<RequestSearchArgs>();
		m_requestSearchArgs.targetType = m_data.targetType;
		m_requestSearchArgs.excludePet = m_data.excludePet;
		m_requestSearchArgs.requireAliveTarget = m_data.onlyWhenTargetDyingOrDead;
		m_requestSearchArgs.lockConditionType.AddRange(m_data.lockConditionType);
		m_requestSearchArgs.angle = m_data.angle;
		m_requestSearchArgs.range = m_data.range;
		m_requestSearchArgs.alertRange = m_data.alertRange;
		m_requestSearchArgs.checkAngle = m_data.checkAngle;
		m_requestSearchArgs.skillId = skillId;
		foreach (IConfigTElementParams item in m_data.elementDataList.AsInterfaceArray<IConfigTElementParams>())
		{
			m_requestSearchArgs.elementIDs.Add(item.elementConfigId);
		}
		m_requestSearchArgs.cacheTargetPosition = m_data.cacheTargetPosition;
		m_requestSearchArgs.lockSelectTargetType = m_data.lockSelectTargetType;
		m_requestSearchArgs.offset = m_data.offset;
		m_requestSearchArgs.useCacheTargetPosition = m_data.useCacheTargetPosition;
		m_selectionCountByEntityId = new Dictionary<int, int>();
	}

	private bool ShouldForceRefreshTarget()
	{
		if (!m_data.setWhenTargetNotNull && !m_data.lowerPriorityIfSelected && !m_data.onlyWhenTargetDyingOrDead)
		{
			return LockUtility.IsExcludedSearchTarget(m_entity.GetEntity<AliveEntity>().data.lockTarget, m_requestSearchArgs);
		}
		return true;
	}

	private void SetTarget()
	{
		if (m_data.onlyWhenTargetDyingOrDead)
		{
			EntityHandle lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			AliveEntity aliveEntity = ((lockTarget != null && lockTarget.IsValid()) ? lockTarget.GetEntity<AliveEntity>() : null);
			if (aliveEntity == null)
			{
				return;
			}
			EEntityAliveState aliveState = aliveEntity.data.aliveState;
			if (aliveState != EEntityAliveState.OverHurt && aliveState != EEntityAliveState.Dying && aliveState != EEntityAliveState.Dead)
			{
				return;
			}
		}
		MyFloat myFloat = MyMath.Atan2(m_entity.GetEntity<AliveEntity>().data.transform.forward.x, m_entity.GetEntity<AliveEntity>().data.transform.forward.z) * 180 / MyMath.Pi;
		if (myFloat < 0)
		{
			myFloat += (MyFloat)360;
		}
		m_requestSearchArgs.direction = myFloat;
		if (m_data.cacheTargetPosition)
		{
			if (m_data.useCacheTargetPosition && m_entity.GetEntity<AliveEntity>() is MonsterEntity monsterEntity)
			{
				SkillProperty.Skill skill = monsterEntity.data.skillProperty.GetSkill(skillId);
				skill.hasLockTarget = true;
				skill.lockTargetPosition = monsterEntity.data.BelongGroup?.GroupCenter ?? new Vector3(0f, 1f, 0f);
				skill.lockTargetForward = (monsterEntity.data.BelongGroup?.GroupRotation * Vector3.forward) ?? ((Vector3)MyVector3.zero);
				return;
			}
			if (ShouldForceRefreshTarget())
			{
				m_requestSearchArgs.onlyCacheTargetPosition = false;
			}
			else
			{
				m_requestSearchArgs.onlyCacheTargetPosition = m_entity.GetEntity<AliveEntity>().data.lockTarget != null;
			}
			m_requestSearchArgs.lowerPriorityIfSelected = m_data.lowerPriorityIfSelected;
			m_requestSearchArgs.selectionCountByEntityId = m_selectionCountByEntityId;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SearchTarget, m_requestSearchArgs);
		}
		else if (m_entity.GetEntity<AliveEntity>().data.lockTarget == null || m_entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive || ShouldForceRefreshTarget())
		{
			if (m_data.useCacheTargetPosition)
			{
				return;
			}
			m_requestSearchArgs.onlyCacheTargetPosition = false;
			m_requestSearchArgs.lowerPriorityIfSelected = m_data.lowerPriorityIfSelected;
			m_requestSearchArgs.selectionCountByEntityId = m_selectionCountByEntityId;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SearchTarget, m_requestSearchArgs);
		}
		if (!m_data.lowerPriorityIfSelected)
		{
			return;
		}
		EntityHandle lockTarget2 = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		if (lockTarget2 != null && lockTarget2.IsValid())
		{
			int entityId = lockTarget2.GetEntity<AliveEntity>().data.entityId;
			if (!m_selectionCountByEntityId.TryGetValue(entityId, out var value))
			{
				value = 0;
			}
			m_selectionCountByEntityId.set_Item(entityId, value + 1);
		}
	}
}

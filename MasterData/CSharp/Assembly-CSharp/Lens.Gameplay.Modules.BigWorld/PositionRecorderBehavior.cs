using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class PositionRecorderBehavior : SkillBehaviorBase
{
	private ConfigPositionRecorderBehaviorData m_data;

	private EntityHandle m_entity;

	private Vector3 m_finalPosition;

	private Quaternion m_finalRotation;

	public override string behaviorName { get; set; } = "PositionRecorderBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		m_entity = entity;
		m_data = data.ReadAs<ConfigPositionRecorderBehaviorData>();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}

	public override void Start()
	{
		base.Start();
		GetTarget(out var _, out var targetPos, out var targetOri);
		if (m_data.orientationType == PositionRecorderBehaviorData.EOrientationType.Self)
		{
			targetOri = m_entity.GetEntity<AliveEntity>().transform.rotation;
		}
		else if (m_data.orientationType != PositionRecorderBehaviorData.EOrientationType.Target)
		{
			if (m_data.orientationType == PositionRecorderBehaviorData.EOrientationType.ToTarget)
			{
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				Vector3 forward = targetPos - entity.transform.position;
				targetOri = ((!(forward.sqrMagnitude > Mathf.Epsilon)) ? entity.transform.rotation : Quaternion.LookRotation(forward));
			}
			else if (m_data.orientationType == PositionRecorderBehaviorData.EOrientationType.World)
			{
				targetOri = Quaternion.identity;
			}
		}
		targetPos += targetOri * m_data.posOffset;
		targetOri *= Quaternion.Euler(m_data.rotOffset);
		m_entity.GetEntity<AliveEntity>().data.SetPositionRecord(m_data.RecordMap, targetPos, targetOri);
		ServiceProxy.Instance.Get<SkillService>().SendPositionRecord(m_entity, m_data.RecordMap, targetPos, targetOri.eulerAngles);
	}

	public bool GetTarget(out Entity target, out Vector3 targetPos, out Quaternion targetOri)
	{
		target = null;
		targetPos = Vector3.zero;
		targetOri = Quaternion.identity;
		if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.WorldPosition)
		{
			targetPos = m_data.worldPosition;
			targetOri = Quaternion.identity;
			return true;
		}
		if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.SkillLockTarget)
		{
			target = m_entity.entity.data.lockTarget?.GetEntity<AliveEntity>();
			if (target != null)
			{
				EntityHandle player = EntityManager.GetPlayer(m_entity.GetEntity<AliveEntity>().data.playerId);
				if (player?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
				{
					target = player.entity.data.lookAtLockTarget.GetEntity<AliveEntity>();
					targetPos = CameraManager.GetLookAtNode().transform.position;
					targetOri = target.data.transform.rotation;
					return true;
				}
				List<string> beHitPoint = (target as AliveEntity).data.unitConfig.GetBeHitPoint();
				if (beHitPoint == null || beHitPoint.Count == 0)
				{
					targetPos = target.data.transform.position;
					targetOri = target.data.transform.rotation;
					return true;
				}
				Transform transform = (target as AliveEntity).model.GetTransform(beHitPoint.get_Item(0))?.transform;
				if (transform != null)
				{
					targetPos = transform.position;
					targetOri = target.data.transform.rotation;
					return true;
				}
			}
		}
		else if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.Item)
		{
			List<EntityHandle> allItems = EntityManager.GetAllItems();
			float num = float.MaxValue;
			foreach (EntityHandle item in allItems)
			{
				if (item.GetEntity<AliveEntity>().data.configId == m_data.followItemId)
				{
					float sqrMagnitude = (item.GetEntity<AliveEntity>().data.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						target = item.GetEntity<AliveEntity>();
					}
				}
			}
			if (target != null)
			{
				targetPos = target.transform.position;
				targetOri = target.transform.rotation;
				return true;
			}
		}
		else if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.Master)
		{
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
			{
				target = m_entity.GetEntity<PetEntity>().data.heroEntity?.GetEntity<AliveEntity>();
				if (target != null)
				{
					targetPos = target.transform.position;
					targetOri = target.transform.rotation;
					return true;
				}
			}
		}
		else if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.Pet)
		{
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
			{
				target = m_entity.GetEntity<HeroEntity>().data.petEntity?.GetEntity<AliveEntity>();
				if (target != null)
				{
					targetPos = target.transform.position;
					targetOri = target.transform.rotation;
					return true;
				}
			}
		}
		else
		{
			if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.Self)
			{
				target = m_entity.GetEntity<AliveEntity>();
				if (target != null)
				{
					targetPos = target.transform.position;
					targetOri = target.transform.rotation;
				}
				return true;
			}
			if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.MonsterGroupConfigPos)
			{
				targetPos = (m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupCenter ?? Vector3.zero;
				targetOri = (m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation ?? Quaternion.identity;
				return true;
			}
			if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.SpawnLocation)
			{
				targetPos = m_entity.GetEntity<AliveEntity>().data.bornPos;
				targetOri = (m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupRotation ?? Quaternion.identity;
				return true;
			}
			if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.BattleFieldBornLocation)
			{
				targetPos = m_entity.GetEntity<AliveEntity>().data.battlefieldBornPosition;
				targetOri = Quaternion.LookRotation(m_entity.GetEntity<AliveEntity>().data.battlefieldBornForward);
				return true;
			}
			if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.SkillTargetPosition)
			{
				SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
				if (skill.hasLockTarget)
				{
					targetPos = skill.lockTargetPosition;
					targetOri = Quaternion.LookRotation(skill.lockTargetForward);
					return true;
				}
				target = m_entity.entity.data.lockTarget?.GetEntity<AliveEntity>();
				if (target != null)
				{
					targetPos = target.transform.position;
					targetOri = target.transform.rotation;
					return true;
				}
			}
			else if (m_data.targetType == PositionRecorderBehaviorData.ETargetType.BlackBoardPos)
			{
				targetOri = Quaternion.LookRotation(m_entity.GetEntity<AliveEntity>().transform.forward);
				if ((bool)m_entity.GetEntity<AliveEntity>().ai)
				{
					targetPos = m_entity.GetEntity<AliveEntity>().ai.graph.blackboard.GetVariableValue<Vector3>(m_data.blackBoardName);
					return true;
				}
			}
		}
		target = m_entity.GetEntity<AliveEntity>();
		targetPos = target.transform.position;
		targetOri = target.transform.rotation;
		return false;
	}
}

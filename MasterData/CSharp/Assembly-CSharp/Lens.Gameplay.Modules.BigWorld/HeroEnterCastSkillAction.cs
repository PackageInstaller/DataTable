using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroEnterCastSkillAction : EntityAction
{
	public int slot { get; set; }

	public bool finishIfNotIllegal { get; set; }

	public bool finishImmediately { get; set; }

	private bool skillCastSuccess { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
		if (Macro.log)
		{
			LogManager.Log($"施放技能:{slot}");
		}
		if (skillBySlot == null)
		{
			finishImmediately = true;
			return;
		}
		Vector2 vector = m_entity.entity.data.transform.forward.ToVector2XZ();
		EntityHandle entityHandle = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			entityHandle = LockUtility.GetInRangeTarget(m_entity.GetEntity<AliveEntity>().data, (ETargetType)skillBySlot.config.targetType, ELockSelectTargetType.NearestTarget, skillBySlot.config.lockRange, Vector3.zero);
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			finishImmediately = true;
			return;
		}
		p_blackBoard.SetBoolParameter("IgnoreMoveDirection", value: true);
		vector = (entityHandle.entity.data.transform.position - m_entity.entity.data.transform.position).ToVector2XZ().normalized;
		skillCastSuccess = CastSkill(skillBySlot, vector);
		_ = skillCastSuccess;
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!finishImmediately)
		{
			SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
			if (!skillCastSuccess)
			{
				Vector2 vector = m_entity.GetEntity<AliveEntity>().data.transform.forward.ToVector2XZ();
				skillCastSuccess = CastSkill(skillBySlot, vector);
				_ = skillCastSuccess;
			}
		}
	}

	public override bool IsFinished()
	{
		if (finishImmediately)
		{
			return true;
		}
		if (!skillCastSuccess && finishIfNotIllegal)
		{
			return true;
		}
		SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
		if (skillCastSuccess && m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId != skillBySlot.id)
		{
			return true;
		}
		return false;
	}

	private bool SearchTarget(SkillProperty.Skill skill, MyVector2 dir)
	{
		MyFloat myFloat = MyMath.Atan2(dir.x, dir.y) * 180 / MyMath.Pi;
		if (myFloat < 0)
		{
			myFloat += (MyFloat)360;
		}
		using RequestSearchArgs requestSearchArgs = ClassManager.Get<RequestSearchArgs>();
		requestSearchArgs.range = skill.config.lockRange.ToFloat().ToFloat();
		requestSearchArgs.alertRange = skill.config.lockAlertRange.ToFloat().ToFloat();
		requestSearchArgs.targetType = (ETargetType)skill.config.targetType;
		foreach (int item in skill.config.GetLockCondition())
		{
			requestSearchArgs.lockConditionType.Add((ELockConditionType)item);
		}
		requestSearchArgs.angle = skill.config.lockAngle.ToFloat().ToFloat();
		requestSearchArgs.direction = myFloat;
		requestSearchArgs.useDirection = skill.config.useDirection;
		requestSearchArgs.canNullResetTarget = false;
		requestSearchArgs.lockPriority = skill.config.GetBattleLockPriority();
		m_entity.entity.Transmit(ETransmitType.SearchTarget, requestSearchArgs);
		return m_entity.entity.data.lockTarget != null;
	}

	private bool CastSkill(SkillProperty.Skill skill, MyVector2 dir)
	{
		EntityHandle controllingEntity = m_entity.GetEntity<AliveEntity>().GetPlayer().GetEntity<PlayerEntity>()
			.data.controllingEntity;
		if (controllingEntity.IsValid() && controllingEntity.GetEntity<AliveEntity>().state.IsSwimming())
		{
			finishImmediately = true;
			return false;
		}
		SkillCDManager.MakeSkillReady(m_entity.GetEntity<AliveEntity>().data, skill.id);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		m_entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		return m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skill.id;
	}

	public override void OnReset()
	{
		base.OnReset();
		finishImmediately = false;
		finishIfNotIllegal = false;
		skillCastSuccess = false;
	}
}

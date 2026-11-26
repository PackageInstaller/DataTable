using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class CastPetUltimateAction : EntityAction
{
	private MyVector2 dir;

	private int slot { get; set; }

	private bool finishIfNotIllegal { get; set; } = true;

	private bool finishImmediately { get; set; }

	private bool skillCastSuccess { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		slot = 206;
		PetEntity petEntity = m_entity.entity as PetEntity;
		SkillProperty.Skill skillBySlot = petEntity.data.skillProperty.GetSkillBySlot(slot);
		if (Macro.log)
		{
			LogManager.Log($"施放技能:{slot}");
		}
		if (skillBySlot == null)
		{
			slot = 1;
			if (Macro.log)
			{
				LogManager.Log($"未找到技能，施放技能:{slot}");
			}
			skillBySlot = petEntity.data.skillProperty.GetSkillBySlot(slot);
		}
		if (skillBySlot == null || petEntity == null || petEntity.data.heroEntity == null)
		{
			finishImmediately = true;
			return;
		}
		dir = petEntity.data.heroEntity.entity.data.transform.forward.ToVector2XZ();
		if (skillBySlot.config.targetType == 1)
		{
			EntityHandle lockTarget = petEntity.data.heroEntity.entity.data.lockTarget;
			m_entity.entity.data.SetLockTarget(lockTarget);
			if (m_entity.entity.data.lockTarget != null)
			{
				dir = (lockTarget.entity.data.transform.position - petEntity.data.transform.position).ToVector2XZ().normalized;
				m_entity.entity.data.SetLockPosition(lockTarget.entity.transform.position);
			}
			else
			{
				m_entity.entity.data.SetLockPosition(MyVector3.zero);
			}
		}
		_ = 4;
		skillCastSuccess = CastSkill(skillBySlot, dir);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!finishImmediately)
		{
			SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
			if (!skillCastSuccess)
			{
				skillCastSuccess = CastSkill(skillBySlot, dir);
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

	private bool CastSkill(SkillProperty.Skill skill, MyVector2 dir)
	{
		SkillCDManager.MakeSkillReady(m_entity.GetEntity<AliveEntity>().data, skill.id);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		m_entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		return m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skill.id;
	}

	public override void Interrupt()
	{
		m_entity.entity.Transmit(ETransmitType.SkillStop, null);
	}

	public override void OnReset()
	{
		base.OnReset();
		finishImmediately = false;
		finishIfNotIllegal = false;
		skillCastSuccess = false;
	}
}

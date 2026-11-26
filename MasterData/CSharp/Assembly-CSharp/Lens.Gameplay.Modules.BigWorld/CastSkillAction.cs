using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CastSkillAction : EntityAction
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
		Vector2 vector = m_entity.GetEntity<AliveEntity>().LogicForward.ToVector2XZ();
		skillCastSuccess = CastSkill(skillBySlot, vector);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!finishImmediately)
		{
			SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
			if (!skillCastSuccess)
			{
				Vector2 vector = m_entity.GetEntity<AliveEntity>().LogicForward.ToVector2XZ();
				SearchTarget(skillBySlot, vector);
				skillCastSuccess = CastSkill(skillBySlot, vector);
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
		return m_entity.entity.data.lockTarget != null;
	}

	private bool CastSkill(SkillProperty.Skill skill, MyVector2 dir)
	{
		SkillCDManager.MakeSkillReady(m_entity.GetEntity<AliveEntity>().data, skill.id);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		m_entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		if (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.GetLastSkillId() == skill.id)
		{
			return true;
		}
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

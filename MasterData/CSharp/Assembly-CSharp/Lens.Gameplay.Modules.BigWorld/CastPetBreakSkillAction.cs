using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class CastPetBreakSkillAction : EntityAction
{
	public int slot { get; set; }

	public MyVector2 dir { get; set; }

	public bool finishIfNotIllegal { get; set; }

	public bool finishImmediately { get; set; }

	private bool skillCastSuccess { get; set; }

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
			slot = 601;
			if (Macro.log)
			{
				LogManager.Log($"未找到技能，施放技能:{slot}");
			}
			skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
		}
		if (skillBySlot == null)
		{
			finishImmediately = true;
		}
		else
		{
			skillCastSuccess = CastSkill(skillBySlot, slot, dir);
		}
	}

	private bool CastSkill(SkillProperty.Skill skill, int slot, MyVector2 dir)
	{
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		m_entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		return m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skill.id;
	}
}

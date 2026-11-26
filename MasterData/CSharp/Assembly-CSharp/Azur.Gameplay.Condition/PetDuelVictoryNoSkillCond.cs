using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelVictoryNoSkillCond : WorldCondBase
{
	private bool m_useSkill;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelVictoryNoSkill;
	}

	protected override void OnInit(List<int> cond)
	{
		m_useSkill = false;
		EventManager.AddEvent(EEventType.CastSkill, OnCastSkill);
	}

	protected override bool OnCheckCond()
	{
		return !m_useSkill;
	}

	protected override void OnClear()
	{
		m_useSkill = false;
		EventManager.RemoveEvent(EEventType.CastSkill, OnCastSkill);
	}

	private void OnCastSkill(EEventType type, BaseEventArgs args)
	{
		if (args is CastSkillArgs castSkillArgs && (castSkillArgs.type == 701 || castSkillArgs.type == 702))
		{
			m_useSkill = true;
			NotifyConditionChange();
		}
	}
}

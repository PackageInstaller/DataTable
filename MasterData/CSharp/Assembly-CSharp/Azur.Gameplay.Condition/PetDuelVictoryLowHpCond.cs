using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelVictoryLowHpCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelVictoryLowHp;
	}

	protected override void OnInit(List<int> cond)
	{
		EventManager.AddEvent(EEventType.CastSkill, OnCastSkill);
	}

	protected override bool OnCheckCond()
	{
		return true;
	}

	protected override void OnClear()
	{
		EventManager.RemoveEvent(EEventType.CastSkill, OnCastSkill);
	}

	private void OnCastSkill(EEventType type, BaseEventArgs args)
	{
		if (args is CastSkillArgs)
		{
			NotifyConditionChange();
		}
	}
}

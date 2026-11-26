using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelVictoryAllSkillCond : WorldCondBase
{
	private int m_leftCount1 = -1;

	private int m_leftCount2 = -1;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelVictoryAllSkill;
	}

	protected override void OnInit(List<int> cond)
	{
		m_leftCount1 = -1;
		m_leftCount2 = -1;
		EventManager.AddEvent(EEventType.CastSkill, OnCastSkill);
	}

	protected override bool OnCheckCond()
	{
		if (m_leftCount1 == 0)
		{
			return m_leftCount2 == 0;
		}
		return false;
	}

	protected override void OnClear()
	{
		m_leftCount1 = -1;
		m_leftCount2 = -1;
		EventManager.RemoveEvent(EEventType.CastSkill, OnCastSkill);
	}

	private void OnCastSkill(EEventType type, BaseEventArgs args)
	{
		if (!(args is CastSkillArgs castSkillArgs))
		{
			return;
		}
		if (castSkillArgs.type == 701)
		{
			if (m_leftCount1 == -1)
			{
				m_leftCount1 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(castSkillArgs.skillId).coolDownCount;
			}
			m_leftCount1--;
		}
		else
		{
			if (castSkillArgs.type != 702)
			{
				return;
			}
			if (m_leftCount2 == -1)
			{
				m_leftCount2 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(castSkillArgs.skillId).coolDownCount;
			}
			m_leftCount2--;
		}
		NotifyConditionChange();
	}
}

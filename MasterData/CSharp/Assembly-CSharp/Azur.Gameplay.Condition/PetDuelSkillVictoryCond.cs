using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelSkillVictoryCond : WorldCondBase
{
	private int m_useCount;

	private int m_targetCount;

	private int m_targetSkill;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelSkillVictory;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("获取奇波对战使用技能的参数缺少，需要3个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_useCount = 0;
		m_targetSkill = cond.get_Item(1);
		m_targetCount = cond.get_Item(2);
		EventManager.AddEvent(EEventType.CastSkill, OnCastSkill);
	}

	protected override bool OnCheckCond()
	{
		return m_useCount >= m_targetCount;
	}

	protected override void OnClear()
	{
		m_useCount = 0;
		m_targetSkill = 0;
		m_targetCount = 0;
		EventManager.RemoveEvent(EEventType.CastSkill, OnCastSkill);
	}

	private void OnCastSkill(EEventType type, BaseEventArgs args)
	{
		if (args is CastSkillArgs castSkillArgs && (castSkillArgs.type == 701 || castSkillArgs.type == 702) && castSkillArgs.skillId == m_targetSkill)
		{
			m_useCount++;
			NotifyConditionChange();
		}
	}
}

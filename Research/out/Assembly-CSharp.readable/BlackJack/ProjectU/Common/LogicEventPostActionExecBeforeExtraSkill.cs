namespace BlackJack.ProjectU.Common;

public class LogicEventPostActionExecBeforeExtraSkill : LogicEvent
{
	public LogicEventPostActionExecBeforeExtraSkill()
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PostActionExecBeforeExtraSkill;
	}
}

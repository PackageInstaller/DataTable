namespace BlackJack.ProjectU.Common;

public class LogicEventCastHeal : LogicEvent
{
	public bool m_isFromActiveSkill;

	public LogicEventCastHeal()
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_CastHeal;
	}
}

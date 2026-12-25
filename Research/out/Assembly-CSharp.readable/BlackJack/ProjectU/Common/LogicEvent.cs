using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class LogicEvent
{
	public LogicEventCategory m_eventCategory;

	public LogicEventIDDefine m_eventId;

	public const int CategoryMax = 31;

	protected LogicEvent()
	{
	}

	protected LogicEvent(LogicEventCategory p1, LogicEventIDDefine p2)
	{
		m_eventCategory = p1;
		m_eventId = p2;
	}
}

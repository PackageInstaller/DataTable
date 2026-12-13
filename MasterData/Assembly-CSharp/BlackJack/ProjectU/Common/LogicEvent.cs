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

	protected LogicEvent(LogicEventCategory _1, LogicEventIDDefine _1)
	{
		m_eventCategory = _1;
		m_eventId = _1;
	}
}

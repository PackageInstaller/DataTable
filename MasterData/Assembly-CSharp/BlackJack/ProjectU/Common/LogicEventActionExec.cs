using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActionExec : LogicEvent
{
	[CompilerGenerated]
	private bool _0024mK;

	public bool IsWait
	{
		[CompilerGenerated]
		get
		{
			return _0024mK;
		}
		[CompilerGenerated]
		private set
		{
			_0024mK = value;
		}
	}

	public LogicEventActionExec(bool _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActionExec;
		IsWait = _1;
	}
}

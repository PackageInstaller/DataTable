using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPostActionExec : LogicEvent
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

	public LogicEventPostActionExec(bool p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PostActionExec;
		IsWait = p1;
	}
}

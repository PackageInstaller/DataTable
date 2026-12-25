using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActionExec : LogicEvent
{
	[CompilerGenerated]
	private bool _0024MK;

	public bool IsWait
	{
		[CompilerGenerated]
		get
		{
			return _0024MK;
		}
		[CompilerGenerated]
		private set
		{
			_0024MK = value;
		}
	}

	public LogicEventActionExec(bool p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActionExec;
		IsWait = p1;
	}
}

using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPreActionExec : LogicEvent
{
	[CompilerGenerated]
	private bool _0024lK;

	public bool IsWait
	{
		[CompilerGenerated]
		get
		{
			return _0024lK;
		}
		[CompilerGenerated]
		private set
		{
			_0024lK = value;
		}
	}

	public LogicEventPreActionExec(bool _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PreActionExec;
	}
}

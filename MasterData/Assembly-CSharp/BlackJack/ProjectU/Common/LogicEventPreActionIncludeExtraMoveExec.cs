using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPreActionIncludeExtraMoveExec : LogicEvent
{
	[CompilerGenerated]
	private bool _0024KK;

	public bool IsWait
	{
		[CompilerGenerated]
		get
		{
			return _0024KK;
		}
		[CompilerGenerated]
		private set
		{
			_0024KK = value;
		}
	}

	public LogicEventPreActionIncludeExtraMoveExec(bool _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec;
	}
}

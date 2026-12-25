using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPreActionIncludeExtraMoveExec : LogicEvent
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

	public LogicEventPreActionIncludeExtraMoveExec(bool p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec;
	}
}

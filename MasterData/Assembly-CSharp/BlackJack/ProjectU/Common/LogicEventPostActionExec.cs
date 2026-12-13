using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPostActionExec : LogicEvent
{
	[CompilerGenerated]
	private bool _0024LK;

	public bool IsWait
	{
		[CompilerGenerated]
		get
		{
			return _0024LK;
		}
		[CompilerGenerated]
		private set
		{
			_0024LK = value;
		}
	}

	public LogicEventPostActionExec(bool _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PostActionExec;
		IsWait = _1;
	}
}

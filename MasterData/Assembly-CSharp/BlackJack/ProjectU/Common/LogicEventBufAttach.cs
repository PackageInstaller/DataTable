using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufAttach : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024eK;

	public ActorBufBase Buf
	{
		[CompilerGenerated]
		get
		{
			return _0024eK;
		}
		[CompilerGenerated]
		private set
		{
			_0024eK = value;
		}
	}

	public LogicEventBufAttach(ActorBufBase _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufAttach;
		Buf = _1;
	}
}

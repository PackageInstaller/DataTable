using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufIsTrigger : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024kK;

	public ActorBufBase Buf
	{
		[CompilerGenerated]
		get
		{
			return _0024kK;
		}
		[CompilerGenerated]
		private set
		{
			_0024kK = value;
		}
	}

	public LogicEventBufIsTrigger(ActorBufBase _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger;
		Buf = _1;
	}
}

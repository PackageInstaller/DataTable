using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufIsTrigger : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024KK;

	public ActorBufBase Buf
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

	public LogicEventBufIsTrigger(ActorBufBase p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger;
		Buf = p1;
	}
}

using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufAttach : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024EK;

	public ActorBufBase Buf
	{
		[CompilerGenerated]
		get
		{
			return _0024EK;
		}
		[CompilerGenerated]
		private set
		{
			_0024EK = value;
		}
	}

	public LogicEventBufAttach(ActorBufBase p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufAttach;
		Buf = p1;
	}
}

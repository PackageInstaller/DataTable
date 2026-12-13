using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufDetach : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024EK;

	[CompilerGenerated]
	private bool _0024fK;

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

	public bool IsReplace
	{
		[CompilerGenerated]
		get
		{
			return _0024fK;
		}
		[CompilerGenerated]
		private set
		{
			_0024fK = value;
		}
	}

	public LogicEventBufDetach(ActorBufBase _1, bool _1 = false)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufDetach;
		Buf = _1;
		IsReplace = _1;
	}
}

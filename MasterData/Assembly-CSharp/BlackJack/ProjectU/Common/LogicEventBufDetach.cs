using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventBufDetach : LogicEvent
{
	[CompilerGenerated]
	private ActorBufBase _0024fK;

	[CompilerGenerated]
	private bool _0024FK;

	public ActorBufBase Buf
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

	public bool IsReplace
	{
		[CompilerGenerated]
		get
		{
			return _0024FK;
		}
		[CompilerGenerated]
		private set
		{
			_0024FK = value;
		}
	}

	public LogicEventBufDetach(ActorBufBase p1, bool p2 = false)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_BufDetach;
		Buf = p1;
		IsReplace = p2;
	}
}

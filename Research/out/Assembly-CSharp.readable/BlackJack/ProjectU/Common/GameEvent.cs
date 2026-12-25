using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEvent
{
	public EventCategory m_eventCategory;

	public GameEventIdDefine m_eventId;

	[CompilerGenerated]
	private string _0024afA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024afA;
		}
		[CompilerGenerated]
		set
		{
			_0024afA = value;
		}
	}

	protected GameEvent(GameEventIdDefine p1)
	{
		m_eventId = p1;
		m_eventCategory = EventPipeHelper._0024KHb()._0024MHb(p1);
	}
}

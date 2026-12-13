using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEvent
{
	public EventCategory m_eventCategory;

	public GameEventIdDefine m_eventId;

	[CompilerGenerated]
	private string _0024iEA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iEA;
		}
		[CompilerGenerated]
		set
		{
			_0024iEA = value;
		}
	}

	protected GameEvent(GameEventIdDefine _1)
	{
		m_eventId = _1;
		m_eventCategory = EventPipeHelper._0024Ehb()._0024Ghb(_1);
	}
}

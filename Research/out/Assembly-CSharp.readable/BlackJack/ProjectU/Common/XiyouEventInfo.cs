using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouEventInfo
{
	[CompilerGenerated]
	private int _0024IxA;

	[CompilerGenerated]
	private XiyouEventType _0024jxA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024IxA;
		}
		[CompilerGenerated]
		set
		{
			_0024IxA = value;
		}
	}

	public XiyouEventType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024jxA;
		}
		[CompilerGenerated]
		set
		{
			_0024jxA = value;
		}
	}

	public XiyouEventInfo(int p1, XiyouEventType p2)
	{
		EventId = p1;
		EventType = p2;
	}
}

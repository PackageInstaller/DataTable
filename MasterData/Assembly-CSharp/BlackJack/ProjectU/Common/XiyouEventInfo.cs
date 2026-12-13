using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouEventInfo
{
	[CompilerGenerated]
	private int _0024nWA;

	[CompilerGenerated]
	private XiyouEventType _0024NWA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024nWA;
		}
		[CompilerGenerated]
		set
		{
			_0024nWA = value;
		}
	}

	public XiyouEventType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024NWA;
		}
		[CompilerGenerated]
		set
		{
			_0024NWA = value;
		}
	}

	public XiyouEventInfo(int _1, XiyouEventType _1)
	{
		EventId = _1;
		EventType = _1;
	}
}

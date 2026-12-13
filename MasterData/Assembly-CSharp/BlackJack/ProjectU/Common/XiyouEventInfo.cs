using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouEventInfo
{
	[CompilerGenerated]
	private int _0024wUA;

	[CompilerGenerated]
	private XiyouEventType _0024WUA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024wUA;
		}
		[CompilerGenerated]
		set
		{
			_0024wUA = value;
		}
	}

	public XiyouEventType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024WUA;
		}
		[CompilerGenerated]
		set
		{
			_0024WUA = value;
		}
	}

	public XiyouEventInfo(int _1, XiyouEventType _1)
	{
		EventId = _1;
		EventType = _1;
	}
}

using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouBattleEventInfo : XiyouEventInfo
{
	public enum EventState
	{
		Init,
		BattleFinish
	}

	[CompilerGenerated]
	private EventState _0024NxA;

	[CompilerGenerated]
	private int _0024oxA;

	public EventState State
	{
		[CompilerGenerated]
		get
		{
			return _0024NxA;
		}
		[CompilerGenerated]
		set
		{
			_0024NxA = value;
		}
	}

	public int ExtraInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024oxA;
		}
		[CompilerGenerated]
		set
		{
			_0024oxA = value;
		}
	}

	public XiyouBattleEventInfo(int p1, XiyouEventType p2)
		: base(p1, p2)
	{
	}
}

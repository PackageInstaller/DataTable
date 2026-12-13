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
	private EventState _0024bvA;

	[CompilerGenerated]
	private int _0024BvA;

	public EventState State
	{
		[CompilerGenerated]
		get
		{
			return _0024bvA;
		}
		[CompilerGenerated]
		set
		{
			_0024bvA = value;
		}
	}

	public int ExtraInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024BvA;
		}
		[CompilerGenerated]
		set
		{
			_0024BvA = value;
		}
	}

	public XiyouBattleEventInfo(int _1, XiyouEventType _1)
		: base(_1, _1)
	{
	}
}

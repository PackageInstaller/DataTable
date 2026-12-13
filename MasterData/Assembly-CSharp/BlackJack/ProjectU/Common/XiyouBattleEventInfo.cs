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
	private EventState _0024sWA;

	[CompilerGenerated]
	private int _0024SWA;

	public EventState State
	{
		[CompilerGenerated]
		get
		{
			return _0024sWA;
		}
		[CompilerGenerated]
		set
		{
			_0024sWA = value;
		}
	}

	public int ExtraInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024SWA;
		}
		[CompilerGenerated]
		set
		{
			_0024SWA = value;
		}
	}

	public XiyouBattleEventInfo(int _1, XiyouEventType _1)
		: base(_1, _1)
	{
	}
}

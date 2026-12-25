using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventBattleParam
{
	[CompilerGenerated]
	private BattleRecord _0024AXA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024bXA;

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024AXA;
		}
		[CompilerGenerated]
		set
		{
			_0024AXA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bXA;
		}
		[CompilerGenerated]
		set
		{
			_0024bXA = value;
		}
	}
}

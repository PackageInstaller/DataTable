using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventBattleParam
{
	[CompilerGenerated]
	private BattleRecord _0024ovA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024OvA;

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024ovA;
		}
		[CompilerGenerated]
		set
		{
			_0024ovA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OvA;
		}
		[CompilerGenerated]
		set
		{
			_0024OvA = value;
		}
	}
}

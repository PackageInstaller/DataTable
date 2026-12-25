using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventParam
{
	[CompilerGenerated]
	private BattleRecord _0024ceA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024CeA;

	public BattleRecord BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024ceA;
		}
		[CompilerGenerated]
		set
		{
			_0024ceA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CeA;
		}
		[CompilerGenerated]
		set
		{
			_0024CeA = value;
		}
	}
}

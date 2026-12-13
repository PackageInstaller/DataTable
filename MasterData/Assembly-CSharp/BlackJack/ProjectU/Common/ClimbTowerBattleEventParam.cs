using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventParam
{
	[CompilerGenerated]
	private BattleRecord _0024hDA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024HDA;

	public BattleRecord BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024hDA;
		}
		[CompilerGenerated]
		set
		{
			_0024hDA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HDA;
		}
		[CompilerGenerated]
		set
		{
			_0024HDA = value;
		}
	}
}

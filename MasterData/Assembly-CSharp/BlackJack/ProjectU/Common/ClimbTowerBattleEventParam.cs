using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventParam
{
	[CompilerGenerated]
	private BattleRecord _0024kDA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024KDA;

	public BattleRecord BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024kDA;
		}
		[CompilerGenerated]
		set
		{
			_0024kDA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KDA;
		}
		[CompilerGenerated]
		set
		{
			_0024KDA = value;
		}
	}
}

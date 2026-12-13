using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GameSessionEndRewardInfo
{
	public List<BagItem> CompletedReward = new List<BagItem>();

	public List<BagItem> DailyReward = new List<BagItem>();

	public List<BagItem> TeamPlusReward = new List<BagItem>();

	public List<BagItem> NoviceSpeedRewards = new List<BagItem>();

	[CompilerGenerated]
	private BattleStatisticsInfo _0024FhA;

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FhA;
		}
		[CompilerGenerated]
		set
		{
			_0024FhA = value;
		}
	}
}

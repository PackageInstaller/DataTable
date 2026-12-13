using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaRank : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024kuA;

	[CompilerGenerated]
	private int _0024KuA;

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024kuA;
		}
		[CompilerGenerated]
		set
		{
			_0024kuA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024KuA;
		}
		[CompilerGenerated]
		set
		{
			_0024KuA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank)
		{
			Grade = tianDiJourneyMilestoneItem_PeakArenaRank.Grade;
			Score = tianDiJourneyMilestoneItem_PeakArenaRank.Score;
		}
	}
}

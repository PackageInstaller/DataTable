using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaRank : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024ZtA;

	[CompilerGenerated]
	private int _0024aTA;

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024ZtA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZtA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024aTA;
		}
		[CompilerGenerated]
		set
		{
			_0024aTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank)
		{
			Grade = tianDiJourneyMilestoneItem_PeakArenaRank.Grade;
			Score = tianDiJourneyMilestoneItem_PeakArenaRank.Score;
		}
	}
}

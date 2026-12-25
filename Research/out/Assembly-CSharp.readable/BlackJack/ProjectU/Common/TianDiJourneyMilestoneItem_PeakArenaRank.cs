using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaRank : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024dUA;

	[CompilerGenerated]
	private int _0024DUA;

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024dUA;
		}
		[CompilerGenerated]
		set
		{
			_0024dUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024DUA;
		}
		[CompilerGenerated]
		set
		{
			_0024DUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank)
		{
			Grade = tianDiJourneyMilestoneItem_PeakArenaRank.Grade;
			Score = tianDiJourneyMilestoneItem_PeakArenaRank.Score;
		}
	}
}

using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaPlayOff : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024luA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024luA;
		}
		[CompilerGenerated]
		set
		{
			_0024luA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff)
		{
			Rank = tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank;
		}
	}
}

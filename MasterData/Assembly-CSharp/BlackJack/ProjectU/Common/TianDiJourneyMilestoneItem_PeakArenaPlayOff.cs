using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaPlayOff : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024ATA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024ATA;
		}
		[CompilerGenerated]
		set
		{
			_0024ATA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff)
		{
			Rank = tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank;
		}
	}
}

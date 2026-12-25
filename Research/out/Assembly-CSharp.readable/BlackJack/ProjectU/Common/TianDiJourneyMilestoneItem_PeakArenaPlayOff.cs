using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_PeakArenaPlayOff : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024eUA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024eUA;
		}
		[CompilerGenerated]
		set
		{
			_0024eUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff)
		{
			Rank = tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank;
		}
	}
}

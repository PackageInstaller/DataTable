using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_Collect : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024nuA;

	public int CollectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024nuA;
		}
		[CompilerGenerated]
		set
		{
			_0024nuA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect)
		{
			CollectCount = tianDiJourneyMilestoneItem_Collect.CollectCount;
		}
	}
}

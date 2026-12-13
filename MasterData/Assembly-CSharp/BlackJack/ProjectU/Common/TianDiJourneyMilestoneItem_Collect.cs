using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_Collect : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024CTA;

	public int CollectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CTA;
		}
		[CompilerGenerated]
		set
		{
			_0024CTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect)
		{
			CollectCount = tianDiJourneyMilestoneItem_Collect.CollectCount;
		}
	}
}

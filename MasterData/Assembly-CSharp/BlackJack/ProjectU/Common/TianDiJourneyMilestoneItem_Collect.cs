using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_Collect : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024gUA;

	public int CollectCount
	{
		[CompilerGenerated]
		get
		{
			return _0024gUA;
		}
		[CompilerGenerated]
		set
		{
			_0024gUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect)
		{
			CollectCount = tianDiJourneyMilestoneItem_Collect.CollectCount;
		}
	}
}

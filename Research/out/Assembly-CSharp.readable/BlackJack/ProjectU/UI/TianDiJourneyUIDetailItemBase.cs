using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyUIDetailItemBase : UIControllerBase
{
	public virtual void UpdateView(TianDiJourneyMilestoneItem p1)
	{
	}

	protected void UpdateTimeText(TianDiJourneyMilestoneItem p1, Text p2)
	{
		p2.SetTextSafely($"{p1.ReachTime.Year}.{p1.ReachTime.Month}.{p1.ReachTime.Day}");
	}
}

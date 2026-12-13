using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyUIDetailItemBase : UIControllerBase
{
	public virtual void UpdateView(TianDiJourneyMilestoneItem _1)
	{
	}

	protected void UpdateTimeText(TianDiJourneyMilestoneItem _1, Text _1)
	{
		_1.SetTextSafely($"{_1.ReachTime.Year}.{_1.ReachTime.Month}.{_1.ReachTime.Day}");
	}
}

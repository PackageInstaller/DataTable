using System.Collections.Generic;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class NDaysGroupComletedCond : WorldCondBase
{
	private int group;

	protected override ECondType OnGetCondType()
	{
		return ECondType.NDaysGroupComplete;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 2)
		{
			group = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<NDaysActivityStore>().IsGroupComplete(group);
	}

	protected override void OnClear()
	{
	}
}

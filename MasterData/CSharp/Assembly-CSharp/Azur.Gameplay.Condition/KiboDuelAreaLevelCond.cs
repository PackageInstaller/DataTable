using System.Collections.Generic;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class KiboDuelAreaLevelCond : WorldCondBase
{
	private int area;

	private int targetLevel;

	protected override ECondType OnGetCondType()
	{
		return ECondType.KiboDuelAreaLevel;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 2)
		{
			area = cond.get_Item(1);
			targetLevel = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetAreaLevel(area) >= targetLevel;
	}

	protected override void OnClear()
	{
		area = 0;
		targetLevel = 0;
	}
}

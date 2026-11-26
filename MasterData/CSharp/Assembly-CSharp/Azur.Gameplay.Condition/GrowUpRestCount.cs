using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRestCount : WorldCondBase
{
	private int scenarioID;

	private int reqTimes;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			reqTimes = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetRestCount(scenarioID) >= reqTimes;
	}

	protected override void OnClear()
	{
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRestCount;
	}
}

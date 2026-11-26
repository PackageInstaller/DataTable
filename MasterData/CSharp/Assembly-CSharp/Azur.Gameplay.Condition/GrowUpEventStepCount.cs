using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpEventStepCount : WorldCondBase
{
	private int scenarioId;

	private int reqTimes;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioId = cond.get_Item(1);
			reqTimes = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetEventStepCount(scenarioId) >= reqTimes;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEventStepCount;
	}
}

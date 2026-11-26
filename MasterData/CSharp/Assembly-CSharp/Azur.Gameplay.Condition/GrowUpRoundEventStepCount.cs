using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundEventStepCount : WorldCondBase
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
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID != scenarioId)
		{
			return false;
		}
		return AzurWorld.scenarioManager.RuntimeData.GetCompletedEventCount(scenarioId) >= reqTimes;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundEventStepCount;
	}
}

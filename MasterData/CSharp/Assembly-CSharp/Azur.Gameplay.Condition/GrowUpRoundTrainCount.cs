using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundTrainCount : WorldCondBase
{
	private int scenarioId;

	private int trainType;

	private int reqTimes;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioId = cond.get_Item(1);
			trainType = cond.get_Item(2);
			reqTimes = cond.get_Item(3);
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
		if (AzurWorld.scenarioManager.RuntimeData.CondData.TrainCounts.TryGetValue(trainType, out var value))
		{
			return value >= reqTimes;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundTrainCount;
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundRandValueRange : WorldCondBase
{
	private int scenarioId;

	private int varId;

	private int minVal;

	private int maxVal;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 5)
		{
			scenarioId = cond.get_Item(1);
			varId = cond.get_Item(2);
			minVal = cond.get_Item(3);
			maxVal = cond.get_Item(4);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		if (scenarioId != AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
			return false;
		}
		AzurWorld.scenarioManager.RuntimeData.TryGetRandValue(scenarioId, varId, out var value);
		if (minVal <= value)
		{
			return value <= maxVal;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundRandValueRange;
	}
}

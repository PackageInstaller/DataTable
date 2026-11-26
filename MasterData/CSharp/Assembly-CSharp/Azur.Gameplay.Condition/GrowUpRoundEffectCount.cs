using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundEffectCount : WorldCondBase
{
	private int scenarioId;

	private int effectId;

	private int reqTimes;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioId = cond.get_Item(1);
			effectId = cond.get_Item(2);
			reqTimes = cond.get_Item(3);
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
		if (AzurWorld.scenarioManager.RuntimeData.CondData.EffectCounts.TryGetValue(effectId, out var value))
		{
			return value >= reqTimes;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundEffectCount;
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundCurMoney : WorldCondBase
{
	private int scenarioId;

	private int reqAmount;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioId = cond.get_Item(1);
			reqAmount = cond.get_Item(2);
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
		return AzurWorld.scenarioManager.RuntimeData.Currency >= reqAmount;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundCurMoney;
	}
}

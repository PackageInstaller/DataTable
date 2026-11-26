using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpTrainStamina : WorldCondBase
{
	private int scenarioId;

	private int reqCons;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioId = cond.get_Item(1);
			reqCons = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetTrainStamina(scenarioId) >= reqCons;
	}

	protected override void OnClear()
	{
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpTrainStamina;
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpEventMoney : WorldCondBase
{
	private int scenarioId;

	private EScenarioMoneyObtainType type;

	private int reqAmount;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioId = cond.get_Item(1);
			type = (EScenarioMoneyObtainType)cond.get_Item(2);
			reqAmount = cond.get_Item(3);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetTotalMoneyObtained(scenarioId, type) >= reqAmount;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEventMoney;
	}
}

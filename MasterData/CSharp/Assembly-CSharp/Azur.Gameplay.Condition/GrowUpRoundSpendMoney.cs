using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundSpendMoney : WorldCondBase
{
	private int scenarioId;

	private EScenarioMoneySpendType way;

	private int typeId;

	private int reqVal;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 5)
		{
			scenarioId = cond.get_Item(1);
			way = (EScenarioMoneySpendType)cond.get_Item(2);
			typeId = cond.get_Item(3);
			reqVal = cond.get_Item(4);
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
		return AzurWorld.scenarioManager.RuntimeData.GetTotalMoneySpent(way, typeId) >= reqVal;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundSpendMoney;
	}
}

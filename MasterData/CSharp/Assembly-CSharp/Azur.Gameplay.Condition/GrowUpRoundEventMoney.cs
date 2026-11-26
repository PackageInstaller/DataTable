using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundEventMoney : WorldCondBase
{
	private int scenarioId;

	private EScenarioMoneyObtainType obtainType;

	private int reqAmount;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioId = cond.get_Item(1);
			obtainType = (EScenarioMoneyObtainType)cond.get_Item(2);
			reqAmount = cond.get_Item(3);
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
		return AzurWorld.scenarioManager.RuntimeData.GetTotalMoneyObtained(obtainType) >= reqAmount;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundEventMoney;
	}
}

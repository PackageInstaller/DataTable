using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundAssistBond : WorldCondBase
{
	private int activityID;

	private int assistCharacterID;

	private int bondValue;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			activityID = cond.get_Item(1);
			assistCharacterID = cond.get_Item(2);
			bondValue = cond.get_Item(3);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (runtimeData.ActivityID != activityID)
		{
			return false;
		}
		if (runtimeData.assistCharData.TryGetValue(assistCharacterID, out var value))
		{
			return value.value >= bondValue;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundAssistBond;
	}
}

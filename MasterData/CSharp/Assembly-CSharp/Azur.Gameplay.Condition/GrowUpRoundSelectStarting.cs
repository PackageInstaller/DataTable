using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpRoundSelectStarting : WorldCondBase
{
	private int activityID;

	private int startingID;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			activityID = cond.get_Item(1);
			startingID = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		if (AzurWorld.scenarioManager.GlobalData.TryGetStartingId(activityID, out var startingId))
		{
			return startingId == startingID;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpRoundSelectStarting;
	}
}

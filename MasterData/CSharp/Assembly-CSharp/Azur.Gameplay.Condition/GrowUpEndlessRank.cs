using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpEndlessRank : WorldCondBase
{
	private int scenarioID;

	private int rank;

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.EndlessTrial.Data.GetHighestGlobalRank(scenarioID) >= rank;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEndlessRank;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			rank = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpFinishEventCond : WorldCondBase
{
	private int scenarioID;

	private int eventID;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpFinishEvent;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			eventID = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.RuntimeData.eventFinishList.Contains((uint)eventID);
	}

	protected override void OnClear()
	{
	}
}

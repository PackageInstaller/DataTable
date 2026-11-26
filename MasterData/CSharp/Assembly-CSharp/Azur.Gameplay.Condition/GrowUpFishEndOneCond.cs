using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;

namespace Azur.Gameplay.Condition;

public class GrowUpFishEndOneCond : WorldCondBase
{
	private int scenarioID;

	private int endingID;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpFishEndOne;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			endingID = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(scenarioID, endingID);
		if (endBookData == null)
		{
			return false;
		}
		return endBookData.State == GrowUpEndStateType.GrowupEndComplete;
	}

	protected override void OnClear()
	{
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Condition;

public class GrowUpEndNumCond : WorldCondBase
{
	private int scenarioID;

	private int endingCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEndNum;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			endingCount = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetEndBookNum(scenarioID, GrowUpEndStateType.GrowupEndComplete) >= endingCount;
	}

	protected override void OnClear()
	{
	}
}

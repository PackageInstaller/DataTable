using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpTrainCount : WorldCondBase
{
	private int scenarioID;

	private int trainType;

	private int reqTimes;

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioID = cond.get_Item(1);
			trainType = cond.get_Item(2);
			reqTimes = cond.get_Item(3);
		}
	}

	protected override void OnClear()
	{
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.GetTrainCount(scenarioID, trainType) >= reqTimes;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpTrainCount;
	}
}

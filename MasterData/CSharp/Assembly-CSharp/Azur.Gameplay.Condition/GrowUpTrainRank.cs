using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpTrainRank : WorldCondBase
{
	private int scenarioID;

	private int attributeID;

	private int rank;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpTrainRank;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioID = cond.get_Item(1);
			attributeID = cond.get_Item(2);
			rank = cond.get_Item(3);
		}
	}

	protected override bool OnCheckCond()
	{
		if (AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(attributeID, out var value))
		{
			TDGameEventsCulAttrRate data = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetData(scenarioID, rank);
			if (data != null)
			{
				return value >= data.needAttr;
			}
		}
		return false;
	}

	protected override void OnClear()
	{
	}
}

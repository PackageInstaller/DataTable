using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpTraningCond : WorldCondBase
{
	private int scenarioID;

	private int attributeID;

	private int value;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpTraning;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioID = cond.get_Item(1);
			attributeID = cond.get_Item(2);
			value = cond.get_Item(3);
		}
	}

	protected override bool OnCheckCond()
	{
		if (attributeID == 0)
		{
			int num = 0;
			foreach (KeyValuePair<int, int> item in AzurWorld.scenarioManager.RuntimeData.attributeValue)
			{
				num += item.Value;
			}
			return num >= value;
		}
		if (AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(attributeID, out var num2))
		{
			return num2 >= value;
		}
		return false;
	}

	protected override void OnClear()
	{
	}
}

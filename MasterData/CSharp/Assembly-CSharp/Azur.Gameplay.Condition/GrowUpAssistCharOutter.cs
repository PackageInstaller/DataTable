using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpAssistCharOutter : WorldCondBase
{
	private int scenarioID;

	private int assistCharacterID;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpAssistCharOutter;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			assistCharacterID = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.GlobalData.IsAssistCharacterUnlocked(scenarioID, assistCharacterID);
	}

	protected override void OnClear()
	{
	}
}

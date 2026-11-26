using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpAssistCharInner : WorldCondBase
{
	private int scenarioID;

	private int assistCharacterID;

	private int assistCharacterCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpAssistCharInner;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 4)
		{
			scenarioID = cond.get_Item(1);
			assistCharacterID = cond.get_Item(2);
			assistCharacterCount = cond.get_Item(3);
		}
	}

	protected override bool OnCheckCond()
	{
		if (assistCharacterID > 0)
		{
			return AzurWorld.scenarioManager.RuntimeData.assistCharData.ContainsKey(assistCharacterID);
		}
		return AzurWorld.scenarioManager.RuntimeData.assistCharData.Count >= assistCharacterCount;
	}

	protected override void OnClear()
	{
	}
}

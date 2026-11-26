using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class GrowUpAssistNum : WorldCondBase
{
	public class GrowUpAssistNumOut : WorldCondBase
	{
		private int scenarioID;

		private int num;

		protected override bool OnCheckCond()
		{
			if (AzurWorld.scenarioManager.GlobalData.TryGetAssistCharacterUnlocks(scenarioID, out var unlocks))
			{
				return unlocks.Count >= num;
			}
			return false;
		}

		protected override ECondType OnGetCondType()
		{
			return ECondType.GrowUpAssistNumOut;
		}

		protected override void OnInit(List<int> cond)
		{
			if (cond != null && cond.Count >= 3)
			{
				scenarioID = cond.get_Item(1);
				num = cond.get_Item(2);
			}
		}

		protected override void OnClear()
		{
		}
	}

	private int scenarioID;

	private int num;

	protected override bool OnCheckCond()
	{
		return AzurWorld.scenarioManager.RuntimeData.assistCharData.Count >= num;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpAssistNum;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			num = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpEndlessGrade : WorldCondBase
{
	private int scenarioID;

	private int grade;

	protected override bool OnCheckCond()
	{
		if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetActivitySave(scenarioID, out var data))
		{
			foreach (ScenarioEndlessSave archive in data.Archives)
			{
				if (archive.FinalScore >= (ulong)grade)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEndlessGrade;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			scenarioID = cond.get_Item(1);
			grade = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}
}

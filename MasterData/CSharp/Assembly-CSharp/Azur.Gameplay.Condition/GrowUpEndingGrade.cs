using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.Condition;

public class GrowUpEndingGrade : WorldCondBase
{
	private int activityID;

	private int grade;

	protected override bool OnCheckCond()
	{
		EndBookSave highestEnding = AzurWorld.scenarioManager.GlobalData.GetHighestEnding(activityID);
		if (highestEnding != null)
		{
			return highestEnding.HistoryTopRating >= (ulong)grade;
		}
		return false;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.GrowUpEndingGrade;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			activityID = cond.get_Item(1);
			grade = cond.get_Item(2);
		}
	}

	protected override void OnClear()
	{
	}
}

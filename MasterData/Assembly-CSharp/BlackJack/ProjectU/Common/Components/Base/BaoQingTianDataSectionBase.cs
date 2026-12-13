using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BaoQingTianDataSectionBase : DataSection
{
	public int ActivityId;

	public List<BaoQingTianCaseInfo> CaseInfos = new List<BaoQingTianCaseInfo>();

	public List<int> BookDialogueIds = new List<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_BaoQingTian;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		ActivityId = 0;
		CaseInfos.Clear();
		BookDialogueIds.Clear();
	}
}

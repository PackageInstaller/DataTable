using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class StorySummaryDataSectionBase : DataSection
{
	public Dictionary<int, int> m_cataLogRewards = new Dictionary<int, int>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_StorySummary;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_cataLogRewards.Clear();
	}
}

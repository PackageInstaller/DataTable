using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PrestigeDataSectionBase : DataSection
{
	public List<DistrictPrestigeInfo> m_districtPrestigeInfos = new List<DistrictPrestigeInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Prestige;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_districtPrestigeInfos.Clear();
	}
}

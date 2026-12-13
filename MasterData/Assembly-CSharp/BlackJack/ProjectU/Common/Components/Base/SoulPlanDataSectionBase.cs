using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SoulPlanDataSectionBase : DataSection
{
	public List<SoulPlanInfo> m_soulPlanInfoList = new List<SoulPlanInfo>();

	public List<SoulFilterPlanInfo> m_filterPlanInfos = new List<SoulFilterPlanInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_SoulPlan;
	}
}

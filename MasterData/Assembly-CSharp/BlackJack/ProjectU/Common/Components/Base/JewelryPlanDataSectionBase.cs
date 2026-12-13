using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JewelryPlanDataSectionBase : DataSection
{
	public List<JewelryPlanInfo> m_jewelryPlanInfoList = new List<JewelryPlanInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_JewelryPlan;
	}
}

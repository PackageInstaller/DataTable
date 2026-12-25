using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class JewelryPlanDataSection : JewelryPlanDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		JewelryPlanDataSectionNtf jewelryPlanDataSectionNtf = p1 as JewelryPlanDataSectionNtf;
		_0024PCb((ushort)jewelryPlanDataSectionNtf.Version, (ushort)jewelryPlanDataSectionNtf.Version);
		foreach (ProJewelryPlanInfo jewelryPlanInfo in jewelryPlanDataSectionNtf.JewelryPlanInfos)
		{
			m_jewelryPlanInfoList.Add(PBTransformer._0024IcB(jewelryPlanInfo));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_jewelryPlanInfoList.Clear();
	}
}

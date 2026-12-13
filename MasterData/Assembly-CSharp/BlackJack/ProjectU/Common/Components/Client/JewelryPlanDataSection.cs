using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class JewelryPlanDataSection : JewelryPlanDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		JewelryPlanDataSectionNtf jewelryPlanDataSectionNtf = _1 as JewelryPlanDataSectionNtf;
		_0024Kcb((ushort)jewelryPlanDataSectionNtf.Version, (ushort)jewelryPlanDataSectionNtf.Version);
		foreach (ProJewelryPlanInfo jewelryPlanInfo in jewelryPlanDataSectionNtf.JewelryPlanInfos)
		{
			m_jewelryPlanInfoList.Add(PBTransformer._0024bBB(jewelryPlanInfo));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_jewelryPlanInfoList.Clear();
	}
}

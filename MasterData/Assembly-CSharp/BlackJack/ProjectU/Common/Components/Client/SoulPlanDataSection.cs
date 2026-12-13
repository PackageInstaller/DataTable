using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SoulPlanDataSection : SoulPlanDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SoulPlanDataSectionNtf soulPlanDataSectionNtf = _1 as SoulPlanDataSectionNtf;
		_0024Kcb((ushort)soulPlanDataSectionNtf.Version, (ushort)soulPlanDataSectionNtf.Version);
		foreach (ProSoulPlanInfo soulPlanInfo in soulPlanDataSectionNtf.SoulPlanInfos)
		{
			m_soulPlanInfoList.Add(PBTransformer._0024efB(soulPlanInfo));
		}
		foreach (ProSoulFilterPlanInfo filterPlanInfo in soulPlanDataSectionNtf.FilterPlanInfos)
		{
			m_filterPlanInfos.Add(PBTransformer._0024ffB(filterPlanInfo));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_soulPlanInfoList.Clear();
		m_filterPlanInfos.Clear();
	}
}

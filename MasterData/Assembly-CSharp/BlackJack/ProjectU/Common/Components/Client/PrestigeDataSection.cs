using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PrestigeDataSection : PrestigeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		PrestigeDataSectionNtf prestigeDataSectionNtf = _1 as PrestigeDataSectionNtf;
		_0024jcb((ushort)prestigeDataSectionNtf.Version, (ushort)prestigeDataSectionNtf.Version);
		ClearInitedData();
		foreach (ProDistrictPrestigeInfo item in prestigeDataSectionNtf.DistrictPrestigeInfo)
		{
			m_districtPrestigeInfos.Add(PBTransformer._0024AdB(item));
		}
	}
}

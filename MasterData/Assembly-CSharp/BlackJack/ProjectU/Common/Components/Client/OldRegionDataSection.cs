using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldRegionDataSection : OldRegionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		OldRegionDataSectionNtf oldRegionDataSectionNtf = _1 as OldRegionDataSectionNtf;
		_0024Kcb((ushort)oldRegionDataSectionNtf.Version, (ushort)oldRegionDataSectionNtf.Version);
		foreach (ProOldRegionCopyInfo copyInfo in oldRegionDataSectionNtf.CopyInfos)
		{
			m_copyInfos.Add(copyInfo.Id, PBTransformer._0024ZBB(copyInfo));
		}
		foreach (ProOldRegionLevelInfo passedLeveInfo in oldRegionDataSectionNtf.PassedLeveInfos)
		{
			m_passedLevelInfos.Add(passedLeveInfo.Id, PBTransformer._0024AcB(passedLeveInfo));
		}
		foreach (ProOldRegionHighestInfo highestInfo in oldRegionDataSectionNtf.HighestInfos)
		{
			m_highestInfos.Add(PBTransformer._0024BcB(highestInfo));
		}
		m_isHighestInfosInit = oldRegionDataSectionNtf.IsHighestInfosInit;
	}
}

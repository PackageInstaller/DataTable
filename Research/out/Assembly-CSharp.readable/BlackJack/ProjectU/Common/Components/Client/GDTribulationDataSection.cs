using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GDTribulationDataSection : GDTribulationDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		GDTribulationDataSectionNtf gDTribulationDataSectionNtf = p1 as GDTribulationDataSectionNtf;
		_0024PCb((ushort)gDTribulationDataSectionNtf.Version, (ushort)gDTribulationDataSectionNtf.Version);
		foreach (ProGDTribulationEntryInfo entryInfo in gDTribulationDataSectionNtf.EntryInfos)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = PBTransformer._0024iAB(entryInfo);
			if (gDTribulationEntryInfo != null)
			{
				m_entryInfos.set_Item(gDTribulationEntryInfo.Id, gDTribulationEntryInfo);
			}
		}
		foreach (ProGDTribulationChallengeActInfo actInfo in gDTribulationDataSectionNtf.ActInfos)
		{
			GDTribulationChallengeActInfo gDTribulationChallengeActInfo = PBTransformer._0024NAB(actInfo);
			if (gDTribulationChallengeActInfo != null)
			{
				m_actInfos.set_Item(actInfo.ActivityId, gDTribulationChallengeActInfo);
			}
		}
	}
}

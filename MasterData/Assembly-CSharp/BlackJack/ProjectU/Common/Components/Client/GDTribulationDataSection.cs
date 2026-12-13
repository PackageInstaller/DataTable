using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GDTribulationDataSection : GDTribulationDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		GDTribulationDataSectionNtf gDTribulationDataSectionNtf = _1 as GDTribulationDataSectionNtf;
		_0024jcb((ushort)gDTribulationDataSectionNtf.Version, (ushort)gDTribulationDataSectionNtf.Version);
		foreach (ProGDTribulationEntryInfo entryInfo in gDTribulationDataSectionNtf.EntryInfos)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = PBTransformer._0024vZb(entryInfo);
			if (gDTribulationEntryInfo != null)
			{
				m_entryInfos.set_Item(gDTribulationEntryInfo.Id, gDTribulationEntryInfo);
			}
		}
		foreach (ProGDTribulationChallengeActInfo actInfo in gDTribulationDataSectionNtf.ActInfos)
		{
			GDTribulationChallengeActInfo gDTribulationChallengeActInfo = PBTransformer._0024AaB(actInfo);
			if (gDTribulationChallengeActInfo != null)
			{
				m_actInfos.set_Item(actInfo.ActivityId, gDTribulationChallengeActInfo);
			}
		}
	}
}

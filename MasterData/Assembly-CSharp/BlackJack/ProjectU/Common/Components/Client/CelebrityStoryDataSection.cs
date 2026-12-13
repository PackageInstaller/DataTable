using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CelebrityStoryDataSection : CelebrityStoryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CelebrityStoryDataSectionNtf celebrityStoryDataSectionNtf = _1 as CelebrityStoryDataSectionNtf;
		_0024Kcb((ushort)celebrityStoryDataSectionNtf.Version, (ushort)celebrityStoryDataSectionNtf.Version);
		foreach (ProCelebrityStoryEntryInfo entryInfo in celebrityStoryDataSectionNtf.EntryInfos)
		{
			CelebrityStoryEntryInfo celebrityStoryEntryInfo = PBTransformer._0024jXb(entryInfo);
			if (celebrityStoryEntryInfo != null)
			{
				m_entryInfos.set_Item(celebrityStoryEntryInfo.EntryId, celebrityStoryEntryInfo);
			}
		}
	}
}

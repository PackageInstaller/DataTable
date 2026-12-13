using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CloudGalleryDataSection : CloudGalleryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CloudGalleryDataSectionNtf cloudGalleryDataSectionNtf = _1 as CloudGalleryDataSectionNtf;
		_0024jcb((ushort)cloudGalleryDataSectionNtf.Version, (ushort)cloudGalleryDataSectionNtf.Version);
		foreach (ProCloudGalleryEntryInfo entry in cloudGalleryDataSectionNtf.Entries)
		{
			CloudGalleryEntryInfo value = PBTransformer._0024HYb(entry);
			m_entryInfoDict.set_Item(entry.EntryId, value);
		}
	}
}

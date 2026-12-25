using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CloudGalleryDataSection : CloudGalleryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		CloudGalleryDataSectionNtf cloudGalleryDataSectionNtf = p1 as CloudGalleryDataSectionNtf;
		_0024PCb((ushort)cloudGalleryDataSectionNtf.Version, (ushort)cloudGalleryDataSectionNtf.Version);
		foreach (ProCloudGalleryEntryInfo entry in cloudGalleryDataSectionNtf.Entries)
		{
			CloudGalleryEntryInfo value = PBTransformer._0024Uzb(entry);
			m_entryInfoDict.set_Item(entry.EntryId, value);
		}
	}
}

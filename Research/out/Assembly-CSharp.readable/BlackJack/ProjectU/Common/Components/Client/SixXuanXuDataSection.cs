using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SixXuanXuDataSection : SixXuanXuDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		SixXuanXuDataSectionNtf sixXuanXuDataSectionNtf = p1 as SixXuanXuDataSectionNtf;
		_0024PCb((ushort)sixXuanXuDataSectionNtf.Version, (ushort)sixXuanXuDataSectionNtf.Version);
		foreach (ProSixXuanXuEntryInfo entry in sixXuanXuDataSectionNtf.Entries)
		{
			SixXuanXuEntryInfo sixXuanXuEntryInfo = PBTransformer._0024OfB(entry);
			if (sixXuanXuEntryInfo != null)
			{
				m_entryInfos.set_Item(sixXuanXuEntryInfo.EntryId, sixXuanXuEntryInfo);
			}
		}
	}
}

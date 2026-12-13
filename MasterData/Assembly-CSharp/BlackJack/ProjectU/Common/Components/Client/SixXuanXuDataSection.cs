using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SixXuanXuDataSection : SixXuanXuDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SixXuanXuDataSectionNtf sixXuanXuDataSectionNtf = _1 as SixXuanXuDataSectionNtf;
		_0024Kcb((ushort)sixXuanXuDataSectionNtf.Version, (ushort)sixXuanXuDataSectionNtf.Version);
		foreach (ProSixXuanXuEntryInfo entry in sixXuanXuDataSectionNtf.Entries)
		{
			SixXuanXuEntryInfo sixXuanXuEntryInfo = PBTransformer._0024hEB(entry);
			if (sixXuanXuEntryInfo != null)
			{
				m_entryInfos.set_Item(sixXuanXuEntryInfo.EntryId, sixXuanXuEntryInfo);
			}
		}
	}
}

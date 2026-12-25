using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CTriditionalStyleDataSection : CTriditionalStyleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		CTriditionalStyleDataSectionNtf cTriditionalStyleDataSectionNtf = p1 as CTriditionalStyleDataSectionNtf;
		_0024PCb((ushort)cTriditionalStyleDataSectionNtf.Version, (ushort)cTriditionalStyleDataSectionNtf.Version);
		foreach (ProCTriditionalStyleEntryInfo entryInfo in cTriditionalStyleDataSectionNtf.EntryInfos)
		{
			CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = PBTransformer._0024Lyb(entryInfo);
			if (cTriditionalStyleEntryInfo != null)
			{
				m_entryInfos.set_Item(cTriditionalStyleEntryInfo.Id, cTriditionalStyleEntryInfo);
			}
		}
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CTriditionalStyleDataSection : CTriditionalStyleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CTriditionalStyleDataSectionNtf cTriditionalStyleDataSectionNtf = _1 as CTriditionalStyleDataSectionNtf;
		_0024Kcb((ushort)cTriditionalStyleDataSectionNtf.Version, (ushort)cTriditionalStyleDataSectionNtf.Version);
		foreach (ProCTriditionalStyleEntryInfo entryInfo in cTriditionalStyleDataSectionNtf.EntryInfos)
		{
			CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = PBTransformer._0024eXb(entryInfo);
			if (cTriditionalStyleEntryInfo != null)
			{
				m_entryInfos.set_Item(cTriditionalStyleEntryInfo.Id, cTriditionalStyleEntryInfo);
			}
		}
	}
}

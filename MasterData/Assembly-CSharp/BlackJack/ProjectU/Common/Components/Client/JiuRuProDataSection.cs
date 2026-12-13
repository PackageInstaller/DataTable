using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuRuProDataSection : JiuRuProDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		JiuRuProDataSectionNtf jiuRuProDataSectionNtf = _1 as JiuRuProDataSectionNtf;
		_0024jcb((ushort)jiuRuProDataSectionNtf.Version, (ushort)jiuRuProDataSectionNtf.Version);
		foreach (ProJiuRuProEntryInfo entryInfo in jiuRuProDataSectionNtf.EntryInfos)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = PBTransformer._0024xbB(entryInfo);
			if (jiuRuProEntryInfo != null)
			{
				m_entryInfos.set_Item(jiuRuProEntryInfo.EntryId, jiuRuProEntryInfo);
			}
		}
	}
}

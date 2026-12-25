using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuRuProDataSection : JiuRuProDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		JiuRuProDataSectionNtf jiuRuProDataSectionNtf = p1 as JiuRuProDataSectionNtf;
		_0024PCb((ushort)jiuRuProDataSectionNtf.Version, (ushort)jiuRuProDataSectionNtf.Version);
		foreach (ProJiuRuProEntryInfo entryInfo in jiuRuProDataSectionNtf.EntryInfos)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = PBTransformer._0024kcB(entryInfo);
			if (jiuRuProEntryInfo != null)
			{
				m_entryInfos.set_Item(jiuRuProEntryInfo.EntryId, jiuRuProEntryInfo);
			}
		}
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RelicBattleDataSection : RelicBattleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		RelicBattleDataSectionNtf relicBattleDataSectionNtf = p1 as RelicBattleDataSectionNtf;
		_0024PCb((ushort)relicBattleDataSectionNtf.Version, (ushort)relicBattleDataSectionNtf.Version);
		foreach (ProRelicBattleEntryInfo entryInfo in relicBattleDataSectionNtf.EntryInfos)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = PBTransformer._0024jeB(entryInfo);
			if (relicBattleEntryInfo != null)
			{
				m_entryInfos.set_Item(relicBattleEntryInfo.Id, relicBattleEntryInfo);
			}
		}
	}
}

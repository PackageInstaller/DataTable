using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RelicBattleDataSection : RelicBattleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		RelicBattleDataSectionNtf relicBattleDataSectionNtf = _1 as RelicBattleDataSectionNtf;
		_0024jcb((ushort)relicBattleDataSectionNtf.Version, (ushort)relicBattleDataSectionNtf.Version);
		foreach (ProRelicBattleEntryInfo entryInfo in relicBattleDataSectionNtf.EntryInfos)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = PBTransformer._0024odB(entryInfo);
			if (relicBattleEntryInfo != null)
			{
				m_entryInfos.set_Item(relicBattleEntryInfo.Id, relicBattleEntryInfo);
			}
		}
	}
}

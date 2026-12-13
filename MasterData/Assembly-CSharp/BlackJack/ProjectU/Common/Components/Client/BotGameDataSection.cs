using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BotGameDataSection : BotGameDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BotGameDataSectionNtf botGameDataSectionNtf = _1 as BotGameDataSectionNtf;
		_0024Kcb((ushort)botGameDataSectionNtf.Version, (ushort)botGameDataSectionNtf.Version);
		foreach (KeyValuePair<int, ProBotGameGSEntryInfo> entryInfo in botGameDataSectionNtf.EntryInfos)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = PBTransformer._0024nxb(entryInfo.Value);
			if (botGameGSEntryInfo != null)
			{
				m_entryInfos.set_Item(botGameGSEntryInfo.EntryId, botGameGSEntryInfo);
			}
		}
		CurBottedInfoRT = PBTransformer._0024jxb(botGameDataSectionNtf.BottedInfoRT);
		CurSeasonInfoRT = PBTransformer._0024oxb(botGameDataSectionNtf.SeasonInfoRT);
		foreach (ProBotGameAidLogInfo aidLogInfo in botGameDataSectionNtf.AidLogInfos)
		{
			int value = m_aidLogInfos._0024Bnb(PBTransformer._0024zxb(aidLogInfo));
			m_instanceId2CacheIndex.Add(aidLogInfo.Id, value);
		}
		m_nextAidLogIndex = botGameDataSectionNtf.AidLogIndex;
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeDataSection : BossChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		BossChallengeDataSectionNtf bossChallengeDataSectionNtf = p1 as BossChallengeDataSectionNtf;
		_0024PCb((ushort)bossChallengeDataSectionNtf.Version, (ushort)bossChallengeDataSectionNtf.Version);
		foreach (int clearedLevelId in bossChallengeDataSectionNtf.ClearedLevelIds)
		{
			m_clearedLevelIds.Add(clearedLevelId);
		}
		foreach (ProBossChallengeEntryInfo entryInfo in bossChallengeDataSectionNtf.EntryInfos)
		{
			m_entryInfos.Add(entryInfo.EntryId, PBTransformer._0024lXb(entryInfo));
		}
	}
}

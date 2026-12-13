using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeDataSection : BossChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BossChallengeDataSectionNtf bossChallengeDataSectionNtf = _1 as BossChallengeDataSectionNtf;
		_0024Kcb((ushort)bossChallengeDataSectionNtf.Version, (ushort)bossChallengeDataSectionNtf.Version);
		foreach (int clearedLevelId in bossChallengeDataSectionNtf.ClearedLevelIds)
		{
			m_clearedLevelIds.Add(clearedLevelId);
		}
		foreach (ProBossChallengeEntryInfo entryInfo in bossChallengeDataSectionNtf.EntryInfos)
		{
			m_entryInfos.Add(entryInfo.EntryId, PBTransformer._0024Dxb(entryInfo));
		}
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CliqueManualDataSection : CliqueManualDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CliqueManualDataSectionNtf cliqueManualDataSectionNtf = _1 as CliqueManualDataSectionNtf;
		_0024jcb((ushort)cliqueManualDataSectionNtf.Version, (ushort)cliqueManualDataSectionNtf.Version);
		foreach (int unlockMnaualId in cliqueManualDataSectionNtf.UnlockMnaualIds)
		{
			m_unlockCliqueManualIds.Add(unlockMnaualId);
		}
		foreach (int unlockCharacterId in cliqueManualDataSectionNtf.UnlockCharacterIds)
		{
			m_unlockCliqueCharacterIds.Add(unlockCharacterId);
		}
		foreach (ProCliqueMissionInfo unlockMissionInfo in cliqueManualDataSectionNtf.UnlockMissionInfos)
		{
			m_unlockCliqueMissionInfos.Add(unlockMissionInfo.Id, PBTransformer._0024gYb(unlockMissionInfo));
		}
	}
}

using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeExDataSection : BossChallengeExDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		BossChallengeExDataSectionNtf bossChallengeExDataSectionNtf = _1 as BossChallengeExDataSectionNtf;
		if (bossChallengeExDataSectionNtf.IsFirstPackage)
		{
			ClearInitedData();
		}
		_0024Kcb((ushort)bossChallengeExDataSectionNtf.Version, (ushort)bossChallengeExDataSectionNtf.Version);
		foreach (ProBossChallengeExEntryInfo entryInfo in bossChallengeExDataSectionNtf.EntryInfos)
		{
			m_entryInfos.Add(entryInfo.Id, PBTransformer._0024cxb(entryInfo));
		}
		foreach (ProBossChallengeExtSignFormationsInfo signFormationInfo in bossChallengeExDataSectionNtf.SignFormationInfos)
		{
			BossChallengeExSignFormationInfo bossChallengeExSignFormationInfo = PBTransformer._0024dxb(signFormationInfo);
			if (bossChallengeExSignFormationInfo != null)
			{
				SignFormationInfos.set_Item((ActorSign)signFormationInfo.Sign, bossChallengeExSignFormationInfo);
			}
		}
	}
}

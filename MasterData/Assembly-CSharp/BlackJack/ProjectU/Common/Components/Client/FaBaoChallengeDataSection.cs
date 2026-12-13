using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoChallengeDataSection : FaBaoChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		FaBaoChallengeDataSectionNtf faBaoChallengeDataSectionNtf = _1 as FaBaoChallengeDataSectionNtf;
		_0024jcb((ushort)faBaoChallengeDataSectionNtf.Version, (ushort)faBaoChallengeDataSectionNtf.Version);
		foreach (ProFaBaoChallengeDifficultyInfo difficultyInfo in faBaoChallengeDataSectionNtf.DifficultyInfos)
		{
			DifficultyInfos.Add(PBTransformer._0024kzb(difficultyInfo));
		}
	}
}

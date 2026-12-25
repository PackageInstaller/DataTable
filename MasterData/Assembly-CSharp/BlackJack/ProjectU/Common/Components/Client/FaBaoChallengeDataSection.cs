using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoChallengeDataSection : FaBaoChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FaBaoChallengeDataSectionNtf faBaoChallengeDataSectionNtf = p1 as FaBaoChallengeDataSectionNtf;
		_0024PCb((ushort)faBaoChallengeDataSectionNtf.Version, (ushort)faBaoChallengeDataSectionNtf.Version);
		foreach (ProFaBaoChallengeDifficultyInfo difficultyInfo in faBaoChallengeDataSectionNtf.DifficultyInfos)
		{
			DifficultyInfos.Add(PBTransformer._0024xZb(difficultyInfo));
		}
	}
}

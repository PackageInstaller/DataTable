using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class FaBaoChallengeDataSectionBase : DataSection
{
	public List<FaBaoChallengeDifficultyInfo> DifficultyInfos = new List<FaBaoChallengeDifficultyInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_FaBaoChallenge;
	}

	public override void ClearInitedData()
	{
		DifficultyInfos.Clear();
	}
}

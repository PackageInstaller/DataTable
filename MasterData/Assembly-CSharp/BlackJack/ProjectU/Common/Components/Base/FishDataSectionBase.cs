using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class FishDataSectionBase : DataSection
{
	public Dictionary<int, int> m_levelId2HighestScore = new Dictionary<int, int>();

	public Dictionary<int, int> m_fishId2CatchCount = new Dictionary<int, int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Fish;
	}
}

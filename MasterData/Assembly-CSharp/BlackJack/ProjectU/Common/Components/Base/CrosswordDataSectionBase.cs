using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CrosswordDataSectionBase : DataSection
{
	public HashSet<int> m_answerIds = new HashSet<int>();

	public int m_answerBestCount;

	public List<int> m_completedLevelIds = new List<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Crossword;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_answerIds.Clear();
		m_answerBestCount = 0;
		m_completedLevelIds.Clear();
	}
}

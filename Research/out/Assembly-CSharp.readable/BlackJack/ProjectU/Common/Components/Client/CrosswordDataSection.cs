using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CrosswordDataSection : CrosswordDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		CrosswordDataSectionNtf crosswordDataSectionNtf = p1 as CrosswordDataSectionNtf;
		_0024PCb((ushort)crosswordDataSectionNtf.Version, (ushort)crosswordDataSectionNtf.Version);
		foreach (int crosswordAnswerId in crosswordDataSectionNtf.CrosswordAnswerIds)
		{
			m_answerIds.Add(crosswordAnswerId);
		}
		m_answerBestCount = crosswordDataSectionNtf.AnswerBestCount;
		m_completedLevelIds.AddRange(crosswordDataSectionNtf.CompletedLevelIds);
	}
}

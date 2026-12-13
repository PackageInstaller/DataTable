using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SwordCompetitionDataSection : SwordCompetitionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SwordCompetitionDataSectionNtf swordCompetitionDataSectionNtf = _1 as SwordCompetitionDataSectionNtf;
		foreach (ProSwordCompetitionChapterInfo chapterInfo in swordCompetitionDataSectionNtf.ChapterInfos)
		{
			ChapterInfos.Add(PBTransformer._0024kfB(chapterInfo));
		}
		SelectedChapter = swordCompetitionDataSectionNtf.SelectedChapter;
	}
}

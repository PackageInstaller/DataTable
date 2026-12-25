using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SwordCompetitionDataSection : SwordCompetitionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		SwordCompetitionDataSectionNtf swordCompetitionDataSectionNtf = p1 as SwordCompetitionDataSectionNtf;
		foreach (ProSwordCompetitionChapterInfo chapterInfo in swordCompetitionDataSectionNtf.ChapterInfos)
		{
			ChapterInfos.Add(PBTransformer._0024RFB(chapterInfo));
		}
		SelectedChapter = swordCompetitionDataSectionNtf.SelectedChapter;
	}
}

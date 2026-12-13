using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SwordCompetitionDataSectionBase : DataSection
{
	public List<SwordCompetitionChapterInfo> ChapterInfos = new List<SwordCompetitionChapterInfo>();

	public int SelectedChapter;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_SwordCompetition;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		ChapterInfos.Clear();
	}
}

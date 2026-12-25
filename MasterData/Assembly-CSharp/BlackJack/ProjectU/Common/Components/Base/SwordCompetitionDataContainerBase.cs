using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SwordCompetitionDataContainerBase : ISwordCompetitionDataContainerBase
{
	protected SwordCompetitionDataSectionBase m_dsBase;

	public void _0024OJE(SwordCompetitionDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024pJE(int p1, int p2)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == p1);
		if (swordCompetitionChapterInfo == null)
		{
			return false;
		}
		return swordCompetitionChapterInfo.FinishedPointIds.IndexOf(p2) >= 0;
	}

	public void _0024PJE(int p1, int p2)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == p1);
		if (swordCompetitionChapterInfo != null)
		{
			if (swordCompetitionChapterInfo.FinishedPointIds.IndexOf(p2) < 0)
			{
				swordCompetitionChapterInfo.FinishedPointIds.Add(p2);
				m_dsBase._0024wHd();
			}
		}
		else
		{
			swordCompetitionChapterInfo = new SwordCompetitionChapterInfo
			{
				ChapterId = p1
			};
			swordCompetitionChapterInfo.FinishedPointIds.Add(p2);
			m_dsBase.ChapterInfos.Add(swordCompetitionChapterInfo);
			m_dsBase._0024wHd();
		}
	}

	public void _0024qJE(int p1)
	{
		if (m_dsBase.SelectedChapter != p1)
		{
			m_dsBase.SelectedChapter = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024QJE()
	{
		return m_dsBase.SelectedChapter;
	}

	public IEnumerable<SwordCompetitionChapterInfo> _0024rJE()
	{
		return m_dsBase.ChapterInfos;
	}
}

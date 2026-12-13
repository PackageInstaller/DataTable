using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SwordCompetitionDataContainerBase : ISwordCompetitionDataContainerBase
{
	protected SwordCompetitionDataSectionBase m_dsBase;

	public void _0024yiE(SwordCompetitionDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024YiE(int _1, int _1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == _1);
		if (swordCompetitionChapterInfo == null)
		{
			return false;
		}
		return swordCompetitionChapterInfo.FinishedPointIds.IndexOf(_1) >= 0;
	}

	public void _0024ziE(int _1, int _1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == _1);
		if (swordCompetitionChapterInfo != null)
		{
			if (swordCompetitionChapterInfo.FinishedPointIds.IndexOf(_1) < 0)
			{
				swordCompetitionChapterInfo.FinishedPointIds.Add(_1);
				m_dsBase._0024uGd();
			}
		}
		else
		{
			swordCompetitionChapterInfo = new SwordCompetitionChapterInfo
			{
				ChapterId = _1
			};
			swordCompetitionChapterInfo.FinishedPointIds.Add(_1);
			m_dsBase.ChapterInfos.Add(swordCompetitionChapterInfo);
			m_dsBase._0024uGd();
		}
	}

	public void _0024ZiE(int _1)
	{
		if (m_dsBase.SelectedChapter != _1)
		{
			m_dsBase.SelectedChapter = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024aIE()
	{
		return m_dsBase.SelectedChapter;
	}

	public IEnumerable<SwordCompetitionChapterInfo> _0024AIE()
	{
		return m_dsBase.ChapterInfos;
	}
}

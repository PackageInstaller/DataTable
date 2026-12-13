using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SwordCompetitionDataContainerBase : ISwordCompetitionDataContainerBase
{
	protected SwordCompetitionDataSectionBase m_dsBase;

	public void _0024PBE(SwordCompetitionDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024qBE(int _1, int _1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == _1);
		if (swordCompetitionChapterInfo == null)
		{
			return false;
		}
		return swordCompetitionChapterInfo.FinishedPointIds.IndexOf(_1) >= 0;
	}

	public void _0024QBE(int _1, int _1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = m_dsBase.ChapterInfos.FirstOrDefault((SwordCompetitionChapterInfo swordCompetitionChapterInfo2) => swordCompetitionChapterInfo2.ChapterId == _1);
		if (swordCompetitionChapterInfo != null)
		{
			if (swordCompetitionChapterInfo.FinishedPointIds.IndexOf(_1) < 0)
			{
				swordCompetitionChapterInfo.FinishedPointIds.Add(_1);
				m_dsBase._0024scd();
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
			m_dsBase._0024scd();
		}
	}

	public void _0024rBE(int _1)
	{
		if (m_dsBase.SelectedChapter != _1)
		{
			m_dsBase.SelectedChapter = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024RBE()
	{
		return m_dsBase.SelectedChapter;
	}

	public IEnumerable<SwordCompetitionChapterInfo> _0024sBE()
	{
		return m_dsBase.ChapterInfos;
	}
}

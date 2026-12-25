using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BaoQingTianDataContainerBase : IBaoQingTianDataContainerBase
{
	protected BaoQingTianDataSectionBase m_dsBase;

	public void _0024Ttc(BaoQingTianDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024uUe()
	{
		return m_dsBase.ActivityId;
	}

	public void _0024UUe(int p1)
	{
		m_dsBase.ActivityId = p1;
		m_dsBase._0024wHd();
	}

	public BaoQingTianCaseInfo _0024vUe(int p1)
	{
		foreach (BaoQingTianCaseInfo caseInfo in m_dsBase.CaseInfos)
		{
			if (caseInfo.Id == p1)
			{
				return caseInfo;
			}
		}
		return null;
	}

	public List<BaoQingTianCaseInfo> _0024VUe()
	{
		return m_dsBase.CaseInfos;
	}

	public void _0024wUe(BaoQingTianCaseInfo p1)
	{
		if (p1 != null && _0024vUe(p1.Id) == null)
		{
			m_dsBase.CaseInfos.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024WUe(int p1)
	{
		for (int i = 0; i < m_dsBase.CaseInfos.Count; i++)
		{
			if (m_dsBase.CaseInfos.get_Item(i).Id == p1)
			{
				m_dsBase.CaseInfos.RemoveAt(i);
				m_dsBase._0024wHd();
				break;
			}
		}
	}

	public void _0024xUe(int p1, int p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024vUe(p1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.CaseDescriptIds.Contains(p2))
		{
			baoQingTianCaseInfo.CaseDescriptIds.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024XUe(int p1, int p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024vUe(p1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.NoteIds.Contains(p2))
		{
			baoQingTianCaseInfo.NoteIds.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024yUe(int p1, BaoQingTianQuestionInfo p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024vUe(p1);
		if (baoQingTianCaseInfo != null && _0024YUe(p1, p2.Id) == null)
		{
			baoQingTianCaseInfo.QuestionInfos.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public BaoQingTianQuestionInfo _0024YUe(int p1, int p2)
	{
		return _0024vUe(p1)?._0024cEb(p2);
	}

	public void _0024zUe(int p1, int p2, bool p3)
	{
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = _0024YUe(p1, p2);
		if (baoQingTianQuestionInfo != null)
		{
			baoQingTianQuestionInfo.IsCompleted = p3;
			m_dsBase._0024wHd();
		}
	}

	public void _0024ZUe(int p1, int p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024vUe(p1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.QuestionClueIds.Contains(p2))
		{
			baoQingTianCaseInfo.QuestionClueIds.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024ave(int p1, bool p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024vUe(p1);
		if (baoQingTianCaseInfo != null)
		{
			baoQingTianCaseInfo.IsCompletedCourtBattle = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Ave(int p1)
	{
		if (!m_dsBase.BookDialogueIds.Contains(p1))
		{
			m_dsBase.BookDialogueIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public List<int> _0024bve()
	{
		return m_dsBase.BookDialogueIds;
	}

	public void _0024Bve()
	{
		m_dsBase.ClearInitedData();
		m_dsBase._0024wHd();
	}
}

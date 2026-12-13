using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BaoQingTianDataContainerBase : IBaoQingTianDataContainerBase
{
	protected BaoQingTianDataSectionBase m_dsBase;

	public void _0024Zsc(BaoQingTianDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024fTe()
	{
		return m_dsBase.ActivityId;
	}

	public void _0024FTe(int _1)
	{
		m_dsBase.ActivityId = _1;
		m_dsBase._0024uGd();
	}

	public BaoQingTianCaseInfo _0024gTe(int _1)
	{
		foreach (BaoQingTianCaseInfo caseInfo in m_dsBase.CaseInfos)
		{
			if (caseInfo.Id == _1)
			{
				return caseInfo;
			}
		}
		return null;
	}

	public List<BaoQingTianCaseInfo> _0024GTe()
	{
		return m_dsBase.CaseInfos;
	}

	public void _0024hTe(BaoQingTianCaseInfo _1)
	{
		if (_1 != null && _0024gTe(_1.Id) == null)
		{
			m_dsBase.CaseInfos.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024HTe(int _1)
	{
		for (int i = 0; i < m_dsBase.CaseInfos.Count; i++)
		{
			if (m_dsBase.CaseInfos.get_Item(i).Id == _1)
			{
				m_dsBase.CaseInfos.RemoveAt(i);
				m_dsBase._0024uGd();
				break;
			}
		}
	}

	public void _0024iTe(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024gTe(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.CaseDescriptIds.Contains(_1))
		{
			baoQingTianCaseInfo.CaseDescriptIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024ITe(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024gTe(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.NoteIds.Contains(_1))
		{
			baoQingTianCaseInfo.NoteIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024jTe(int _1, BaoQingTianQuestionInfo _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024gTe(_1);
		if (baoQingTianCaseInfo != null && _0024JTe(_1, _1.Id) == null)
		{
			baoQingTianCaseInfo.QuestionInfos.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public BaoQingTianQuestionInfo _0024JTe(int _1, int _1)
	{
		return _0024gTe(_1)?._0024WDb(_1);
	}

	public void _0024kTe(int _1, int _1, bool _1)
	{
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = _0024JTe(_1, _1);
		if (baoQingTianQuestionInfo != null)
		{
			baoQingTianQuestionInfo.IsCompleted = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024KTe(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024gTe(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.QuestionClueIds.Contains(_1))
		{
			baoQingTianCaseInfo.QuestionClueIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024lTe(int _1, bool _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024gTe(_1);
		if (baoQingTianCaseInfo != null)
		{
			baoQingTianCaseInfo.IsCompletedCourtBattle = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024LTe(int _1)
	{
		if (!m_dsBase.BookDialogueIds.Contains(_1))
		{
			m_dsBase.BookDialogueIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public List<int> _0024mTe()
	{
		return m_dsBase.BookDialogueIds;
	}

	public void _0024MTe()
	{
		m_dsBase.ClearInitedData();
		m_dsBase._0024uGd();
	}
}

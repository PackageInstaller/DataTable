using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BaoQingTianDataContainerBase : IBaoQingTianDataContainerBase
{
	protected BaoQingTianDataSectionBase m_dsBase;

	public void _0024HOc(BaoQingTianDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024lne()
	{
		return m_dsBase.ActivityId;
	}

	public void _0024Lne(int _1)
	{
		m_dsBase.ActivityId = _1;
		m_dsBase._0024scd();
	}

	public BaoQingTianCaseInfo _0024mne(int _1)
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

	public List<BaoQingTianCaseInfo> _0024Mne()
	{
		return m_dsBase.CaseInfos;
	}

	public void _0024nne(BaoQingTianCaseInfo _1)
	{
		if (_1 != null && _0024mne(_1.Id) == null)
		{
			m_dsBase.CaseInfos.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024Nne(int _1)
	{
		for (int i = 0; i < m_dsBase.CaseInfos.Count; i++)
		{
			if (m_dsBase.CaseInfos.get_Item(i).Id == _1)
			{
				m_dsBase.CaseInfos.RemoveAt(i);
				m_dsBase._0024scd();
				break;
			}
		}
	}

	public void _0024one(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024mne(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.CaseDescriptIds.Contains(_1))
		{
			baoQingTianCaseInfo.CaseDescriptIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024One(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024mne(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.NoteIds.Contains(_1))
		{
			baoQingTianCaseInfo.NoteIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024pne(int _1, BaoQingTianQuestionInfo _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024mne(_1);
		if (baoQingTianCaseInfo != null && _0024Pne(_1, _1.Id) == null)
		{
			baoQingTianCaseInfo.QuestionInfos.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public BaoQingTianQuestionInfo _0024Pne(int _1, int _1)
	{
		return _0024mne(_1)?._0024vDb(_1);
	}

	public void _0024qne(int _1, int _1, bool _1)
	{
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = _0024Pne(_1, _1);
		if (baoQingTianQuestionInfo != null)
		{
			baoQingTianQuestionInfo.IsCompleted = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024Qne(int _1, int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024mne(_1);
		if (baoQingTianCaseInfo != null && !baoQingTianCaseInfo.QuestionClueIds.Contains(_1))
		{
			baoQingTianCaseInfo.QuestionClueIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024rne(int _1, bool _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024mne(_1);
		if (baoQingTianCaseInfo != null)
		{
			baoQingTianCaseInfo.IsCompletedCourtBattle = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024Rne(int _1)
	{
		if (!m_dsBase.BookDialogueIds.Contains(_1))
		{
			m_dsBase.BookDialogueIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public List<int> _0024sne()
	{
		return m_dsBase.BookDialogueIds;
	}

	public void _0024Sne()
	{
		m_dsBase.ClearInitedData();
		m_dsBase._0024scd();
	}
}

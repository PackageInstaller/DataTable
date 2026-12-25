using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SurveyDataContainerBase : ISurveyDataContainerBase
{
	private SurveyDataSectionBase _0024Ntb;

	public virtual void _0024LgD(SurveyDataSectionBase p1)
	{
		_0024Ntb = p1;
	}

	public Survey _0024kJE(int p1)
	{
		return _0024Ntb.CurrentSurveys.Find((Survey survey) => survey.Id == p1);
	}

	public List<Survey> _0024KJE()
	{
		return _0024Ntb.CurrentSurveys;
	}

	public void _0024lJE(Survey p1)
	{
		Survey survey = _0024kJE(p1.Id);
		if (survey != null)
		{
			_0024Ntb.CurrentSurveys.Remove(survey);
		}
		_0024Ntb.CurrentSurveys.Add(p1);
		_0024Ntb._0024wHd();
	}

	public void _0024LJE(Survey p1)
	{
		Survey survey = _0024kJE(p1.Id);
		if (survey != null)
		{
			survey.IsHide = p1.IsHide;
			survey.StartTime = p1.StartTime;
			survey.EndTime = p1.EndTime;
			survey.StartLevel = p1.StartLevel;
			survey.EndLevel = p1.EndLevel;
			_0024Ntb._0024wHd();
		}
	}

	public void _0024mJE(int p1)
	{
		Survey survey = _0024kJE(p1);
		if (survey != null)
		{
			_0024Ntb.CurrentSurveys.Remove(survey);
			_0024Ntb.FinishedSurveyIds.Add(p1);
			_0024Ntb._0024wHd();
		}
	}

	public void _0024MJE(int p1)
	{
		Survey survey = _0024kJE(p1);
		if (survey != null)
		{
			_0024Ntb.CurrentSurveys.Remove(survey);
			_0024Ntb.FinishedSurveyIds.Add(p1);
			_0024Ntb._0024wHd();
		}
	}

	public void _0024nJE(int p1, bool p2)
	{
		Survey survey = _0024kJE(p1);
		if (survey != null)
		{
			survey.IsHide = p2;
			_0024Ntb._0024wHd();
		}
	}

	public bool _0024NJE(int p1)
	{
		return _0024Ntb.FinishedSurveyIds.Contains(p1);
	}

	public void _0024oJE(int p1, SurveyStatus p2)
	{
		Survey survey = _0024kJE(p1);
		if (survey != null)
		{
			survey.Status = p2;
			_0024Ntb._0024wHd();
		}
	}
}

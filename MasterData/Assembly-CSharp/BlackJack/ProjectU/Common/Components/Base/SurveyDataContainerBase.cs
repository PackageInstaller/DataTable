using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SurveyDataContainerBase : ISurveyDataContainerBase
{
	private SurveyDataSectionBase _0024UPb;

	public virtual void _0024maD(SurveyDataSectionBase _1)
	{
		_0024UPb = _1;
	}

	public Survey _0024lBE(int _1)
	{
		return _0024UPb.CurrentSurveys.Find((Survey survey) => survey.Id == _1);
	}

	public List<Survey> _0024LBE()
	{
		return _0024UPb.CurrentSurveys;
	}

	public void _0024mBE(Survey _1)
	{
		Survey survey = _0024lBE(_1.Id);
		if (survey != null)
		{
			_0024UPb.CurrentSurveys.Remove(survey);
		}
		_0024UPb.CurrentSurveys.Add(_1);
		_0024UPb._0024scd();
	}

	public void _0024MBE(Survey _1)
	{
		Survey survey = _0024lBE(_1.Id);
		if (survey != null)
		{
			survey.IsHide = _1.IsHide;
			survey.StartTime = _1.StartTime;
			survey.EndTime = _1.EndTime;
			survey.StartLevel = _1.StartLevel;
			survey.EndLevel = _1.EndLevel;
			_0024UPb._0024scd();
		}
	}

	public void _0024nBE(int _1)
	{
		Survey survey = _0024lBE(_1);
		if (survey != null)
		{
			_0024UPb.CurrentSurveys.Remove(survey);
			_0024UPb.FinishedSurveyIds.Add(_1);
			_0024UPb._0024scd();
		}
	}

	public void _0024NBE(int _1)
	{
		Survey survey = _0024lBE(_1);
		if (survey != null)
		{
			_0024UPb.CurrentSurveys.Remove(survey);
			_0024UPb.FinishedSurveyIds.Add(_1);
			_0024UPb._0024scd();
		}
	}

	public void _0024oBE(int _1, bool _1)
	{
		Survey survey = _0024lBE(_1);
		if (survey != null)
		{
			survey.IsHide = _1;
			_0024UPb._0024scd();
		}
	}

	public bool _0024OBE(int _1)
	{
		return _0024UPb.FinishedSurveyIds.Contains(_1);
	}

	public void _0024pBE(int _1, SurveyStatus _1)
	{
		Survey survey = _0024lBE(_1);
		if (survey != null)
		{
			survey.Status = _1;
			_0024UPb._0024scd();
		}
	}
}

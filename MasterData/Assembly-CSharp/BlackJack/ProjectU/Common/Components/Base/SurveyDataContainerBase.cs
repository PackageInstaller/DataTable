using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SurveyDataContainerBase : ISurveyDataContainerBase
{
	private SurveyDataSectionBase _0024rSb;

	public virtual void _0024JfD(SurveyDataSectionBase _1)
	{
		_0024rSb = _1;
	}

	public Survey _0024TiE(int _1)
	{
		return _0024rSb.CurrentSurveys.Find((Survey survey) => survey.Id == _1);
	}

	public List<Survey> _0024uiE()
	{
		return _0024rSb.CurrentSurveys;
	}

	public void _0024UiE(Survey _1)
	{
		Survey survey = _0024TiE(_1.Id);
		if (survey != null)
		{
			_0024rSb.CurrentSurveys.Remove(survey);
		}
		_0024rSb.CurrentSurveys.Add(_1);
		_0024rSb._0024uGd();
	}

	public void _0024viE(Survey _1)
	{
		Survey survey = _0024TiE(_1.Id);
		if (survey != null)
		{
			survey.IsHide = _1.IsHide;
			survey.StartTime = _1.StartTime;
			survey.EndTime = _1.EndTime;
			survey.StartLevel = _1.StartLevel;
			survey.EndLevel = _1.EndLevel;
			_0024rSb._0024uGd();
		}
	}

	public void _0024ViE(int _1)
	{
		Survey survey = _0024TiE(_1);
		if (survey != null)
		{
			_0024rSb.CurrentSurveys.Remove(survey);
			_0024rSb.FinishedSurveyIds.Add(_1);
			_0024rSb._0024uGd();
		}
	}

	public void _0024wiE(int _1)
	{
		Survey survey = _0024TiE(_1);
		if (survey != null)
		{
			_0024rSb.CurrentSurveys.Remove(survey);
			_0024rSb.FinishedSurveyIds.Add(_1);
			_0024rSb._0024uGd();
		}
	}

	public void _0024WiE(int _1, bool _1)
	{
		Survey survey = _0024TiE(_1);
		if (survey != null)
		{
			survey.IsHide = _1;
			_0024rSb._0024uGd();
		}
	}

	public bool _0024xiE(int _1)
	{
		return _0024rSb.FinishedSurveyIds.Contains(_1);
	}

	public void _0024XiE(int _1, SurveyStatus _1)
	{
		Survey survey = _0024TiE(_1);
		if (survey != null)
		{
			survey.Status = _1;
			_0024rSb._0024uGd();
		}
	}
}

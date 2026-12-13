using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SurveyDataSection : SurveyDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		SurveyDataSectionNtf surveyDataSectionNtf = _1 as SurveyDataSectionNtf;
		foreach (ProSurvey currentSurvey in surveyDataSectionNtf.CurrentSurveys)
		{
			Survey survey = PBTransformer._0024jfB(currentSurvey);
			if (survey != null)
			{
				CurrentSurveys.Add(survey);
			}
		}
		foreach (int finishedSurveyId in surveyDataSectionNtf.FinishedSurveyIds)
		{
			FinishedSurveyIds.Add(finishedSurveyId);
		}
		_0024Kcb((ushort)surveyDataSectionNtf.Version, (ushort)surveyDataSectionNtf.Version);
	}
}

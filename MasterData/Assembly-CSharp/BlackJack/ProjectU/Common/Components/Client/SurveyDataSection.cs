using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SurveyDataSection : SurveyDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		SurveyDataSectionNtf surveyDataSectionNtf = p1 as SurveyDataSectionNtf;
		foreach (ProSurvey currentSurvey in surveyDataSectionNtf.CurrentSurveys)
		{
			Survey survey = PBTransformer._0024QFB(currentSurvey);
			if (survey != null)
			{
				CurrentSurveys.Add(survey);
			}
		}
		foreach (int finishedSurveyId in surveyDataSectionNtf.FinishedSurveyIds)
		{
			FinishedSurveyIds.Add(finishedSurveyId);
		}
		_0024PCb((ushort)surveyDataSectionNtf.Version, (ushort)surveyDataSectionNtf.Version);
	}
}

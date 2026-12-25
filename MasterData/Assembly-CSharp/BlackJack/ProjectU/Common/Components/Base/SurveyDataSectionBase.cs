using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SurveyDataSectionBase : DataSection
{
	public List<Survey> CurrentSurveys = new List<Survey>();

	public HashSet<int> FinishedSurveyIds = new HashSet<int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Survey;
	}
}

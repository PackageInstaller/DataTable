using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SurveyDataContainer : SurveyDataContainerBase, ISurveyDataContainer, ISurveyDataContainerBase
{
	private SurveyDataSection _0024kGb;

	public override void _0024LgD(SurveyDataSectionBase p1)
	{
		base._0024LgD(p1);
		_0024kGb = p1 as SurveyDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SurveyDataContainer : SurveyDataContainerBase, ISurveyDataContainer, ISurveyDataContainerBase
{
	private SurveyDataSection _0024Oeb;

	public override void _0024maD(SurveyDataSectionBase _1)
	{
		base._0024maD(_1);
		_0024Oeb = _1 as SurveyDataSection;
	}
}

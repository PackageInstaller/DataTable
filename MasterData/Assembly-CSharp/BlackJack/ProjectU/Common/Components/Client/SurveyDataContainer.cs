using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SurveyDataContainer : SurveyDataContainerBase, ISurveyDataContainer, ISurveyDataContainerBase
{
	private SurveyDataSection _0024Mgb;

	public override void _0024JfD(SurveyDataSectionBase _1)
	{
		base._0024JfD(_1);
		_0024Mgb = _1 as SurveyDataSection;
	}
}

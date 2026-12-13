using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ActivityCampDataContainer : ActivityCampDataContainerBase, IActivityCampDataContainer, IActivityCampDataContainerBase
{
	private ActivityCampDataSection _0024nFb;

	public override void _0024teD(ActivityCampDataSectionBase _1)
	{
		base._0024teD(_1);
		_0024nFb = _1 as ActivityCampDataSection;
	}
}

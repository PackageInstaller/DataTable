using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ActivityCampDataContainer : ActivityCampDataContainerBase, IActivityCampDataContainer, IActivityCampDataContainerBase
{
	private ActivityCampDataSection _0024pDb;

	public override void _0024Vzd(ActivityCampDataSectionBase _1)
	{
		base._0024Vzd(_1);
		_0024pDb = _1 as ActivityCampDataSection;
	}
}

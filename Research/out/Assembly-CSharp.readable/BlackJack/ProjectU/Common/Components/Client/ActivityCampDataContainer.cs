using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ActivityCampDataContainer : ActivityCampDataContainerBase, IActivityCampDataContainer, IActivityCampDataContainerBase
{
	private ActivityCampDataSection _0024Kgb;

	public override void _0024vfD(ActivityCampDataSectionBase p1)
	{
		base._0024vfD(p1);
		_0024Kgb = p1 as ActivityCampDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AppointDataContainer : AppointDataContainerBase, IAppointDataContainer, IAppointDataContainerBase
{
	private AppointDataSection _0024lgb;

	public override void _0024VfD(AppointDataSectionBase p1)
	{
		base._0024VfD(p1);
		_0024lgb = p1 as AppointDataSection;
	}
}

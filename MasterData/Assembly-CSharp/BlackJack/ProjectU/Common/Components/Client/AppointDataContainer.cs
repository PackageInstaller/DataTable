using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AppointDataContainer : AppointDataContainerBase, IAppointDataContainer, IAppointDataContainerBase
{
	private AppointDataSection _0024NFb;

	public override void _0024TeD(AppointDataSectionBase _1)
	{
		base._0024TeD(_1);
		_0024NFb = _1 as AppointDataSection;
	}
}

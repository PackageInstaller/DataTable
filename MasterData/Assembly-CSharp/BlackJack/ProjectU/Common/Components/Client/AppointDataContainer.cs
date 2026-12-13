using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AppointDataContainer : AppointDataContainerBase, IAppointDataContainer, IAppointDataContainerBase
{
	private AppointDataSection _0024PDb;

	public override void _0024wzd(AppointDataSectionBase _1)
	{
		base._0024wzd(_1);
		_0024PDb = _1 as AppointDataSection;
	}
}

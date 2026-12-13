using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GDTribulationDataContainer : GDTribulationDataContainerBase, IGDTribulationDataContainer, IGDTribulationDataContainerBase
{
	private GDTribulationDataSection _0024YFb;

	public override void _0024KED(GDTribulationDataSectionBase _1)
	{
		base._0024KED(_1);
		_0024YFb = _1 as GDTribulationDataSection;
	}
}

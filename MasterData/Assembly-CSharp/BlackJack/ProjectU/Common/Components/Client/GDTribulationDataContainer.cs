using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GDTribulationDataContainer : GDTribulationDataContainerBase, IGDTribulationDataContainer, IGDTribulationDataContainerBase
{
	private GDTribulationDataSection _0024Aeb;

	public override void _0024nZd(GDTribulationDataSectionBase _1)
	{
		base._0024nZd(_1);
		_0024Aeb = _1 as GDTribulationDataSection;
	}
}

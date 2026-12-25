using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GDTribulationDataContainer : GDTribulationDataContainerBase, IGDTribulationDataContainer, IGDTribulationDataContainerBase
{
	private GDTribulationDataSection _0024wgb;

	public override void _0024MFD(GDTribulationDataSectionBase p1)
	{
		base._0024MFD(p1);
		_0024wgb = p1 as GDTribulationDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiJourneyDataContainer : TianDiJourneyDataContainerBase, ITianDiJourneyDataContainer, ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSection _0024LGb;

	public override void _0024qgD(TianDiJourneyDataSectionBase p1)
	{
		base._0024qgD(p1);
		_0024LGb = p1 as TianDiJourneyDataSection;
	}
}

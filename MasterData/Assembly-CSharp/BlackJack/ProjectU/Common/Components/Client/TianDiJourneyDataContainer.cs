using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiJourneyDataContainer : TianDiJourneyDataContainerBase, ITianDiJourneyDataContainer, ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSection _0024ogb;

	public override void _0024ofD(TianDiJourneyDataSectionBase _1)
	{
		base._0024ofD(_1);
		_0024ogb = _1 as TianDiJourneyDataSection;
	}
}

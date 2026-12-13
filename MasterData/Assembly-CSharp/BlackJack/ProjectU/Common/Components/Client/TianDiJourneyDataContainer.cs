using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiJourneyDataContainer : TianDiJourneyDataContainerBase, ITianDiJourneyDataContainer, ITianDiJourneyDataContainerBase
{
	private TianDiJourneyDataSection _0024qeb;

	public override void _0024QaD(TianDiJourneyDataSectionBase _1)
	{
		base._0024QaD(_1);
		_0024qeb = _1 as TianDiJourneyDataSection;
	}
}

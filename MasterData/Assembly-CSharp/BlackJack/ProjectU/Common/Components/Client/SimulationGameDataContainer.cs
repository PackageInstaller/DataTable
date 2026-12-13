using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SimulationGameDataContainer : SimulationGameDataContainerBase, ISimulationGameDataContainer, ISimulationGameDataContainerBase
{
	private SimulationGameDataSection _0024Leb;

	public override void _0024faD(SimulationGameDataSectionBase _1)
	{
		base._0024faD(_1);
		_0024Leb = _1 as SimulationGameDataSection;
	}
}

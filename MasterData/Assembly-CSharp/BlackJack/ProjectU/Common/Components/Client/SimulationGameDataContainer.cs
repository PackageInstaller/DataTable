using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SimulationGameDataContainer : SimulationGameDataContainerBase, ISimulationGameDataContainer, ISimulationGameDataContainerBase
{
	private SimulationGameDataSection _0024Jgb;

	public override void _0024CfD(SimulationGameDataSectionBase _1)
	{
		base._0024CfD(_1);
		_0024Jgb = _1 as SimulationGameDataSection;
	}
}

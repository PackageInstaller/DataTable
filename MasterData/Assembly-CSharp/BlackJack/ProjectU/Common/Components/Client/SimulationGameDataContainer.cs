using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SimulationGameDataContainer : SimulationGameDataContainerBase, ISimulationGameDataContainer, ISimulationGameDataContainerBase
{
	private SimulationGameDataSection _0024hGb;

	public override void _0024EgD(SimulationGameDataSectionBase p1)
	{
		base._0024EgD(p1);
		_0024hGb = p1 as SimulationGameDataSection;
	}
}

using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SimulationGameDataSection : SimulationGameDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SimulationGameDataSectionNtf simulationGameDataSectionNtf = _1 as SimulationGameDataSectionNtf;
		_0024Kcb((ushort)simulationGameDataSectionNtf.Version, (ushort)simulationGameDataSectionNtf.Version);
		foreach (ProSimulationGameInfo info in simulationGameDataSectionNtf.Infos)
		{
			SimulationGameInfo simulationGameInfo = PBTransformer._0024fEB(info);
			if (simulationGameInfo != null)
			{
				m_gameInfos.set_Item(simulationGameInfo.EntryId, simulationGameInfo);
			}
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_gameInfos.Clear();
	}
}

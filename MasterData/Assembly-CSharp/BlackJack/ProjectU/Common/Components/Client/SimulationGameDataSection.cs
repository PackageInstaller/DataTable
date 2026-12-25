using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SimulationGameDataSection : SimulationGameDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		SimulationGameDataSectionNtf simulationGameDataSectionNtf = p1 as SimulationGameDataSectionNtf;
		_0024PCb((ushort)simulationGameDataSectionNtf.Version, (ushort)simulationGameDataSectionNtf.Version);
		foreach (ProSimulationGameInfo info in simulationGameDataSectionNtf.Infos)
		{
			SimulationGameInfo simulationGameInfo = PBTransformer._0024MfB(info);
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

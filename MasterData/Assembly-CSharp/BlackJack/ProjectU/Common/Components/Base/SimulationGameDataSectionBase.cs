using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SimulationGameDataSectionBase : DataSection
{
	public Dictionary<int, SimulationGameInfo> m_gameInfos = new Dictionary<int, SimulationGameInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_SimulationGame;
	}
}

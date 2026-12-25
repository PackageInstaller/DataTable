using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSimulationGameBase
{
	bool _0024Kfe(int p1, out int p2);

	bool _0024lfe(int p1, int p2, List<int> p3, bool p4, out int p5);

	bool _0024Lfe(int p1, out int p2);

	bool _0024mfe(int p1, int p2, out int p3);

	bool _0024Mfe(int p1, int p2, out int p3);

	SimulationGameInfo _0024nfe(int p1);

	IEnumerable<int> _0024Nfe(int p1);

	IEnumerable<int> _0024ofe(int p1);

	IEnumerable<int> _0024Ofe(int p1);

	IEnumerable<int> _0024pfe(int p1, int p2);

	bool _0024Pfe(SimulationGameInfo p1, List<SGUnLockCond> p2, List<int> p3);

	bool _0024qfe(SimulationGameInfo p1, SGUnLockCond p2, List<int> p3);

	bool _0024Qfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2);

	bool _0024rfe(List<int> p1, SGShowCond p2);

	int _0024sfe(SimulationGameInfo p1, out List<int> p2);

	int _0024Rfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2, ConfigDataSimulationGameFameInfo p3);
}

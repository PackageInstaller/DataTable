using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSimulationGameBase
{
	bool _0024cee(int _1, out int _1);

	bool _0024Cee(int _1, int _1, List<int> _1, bool _1, out int _1);

	bool _0024dee(int _1, out int _1);

	bool _0024Dee(int _1, int _1, out int _1);

	bool _0024eee(int _1, int _1, out int _1);

	SimulationGameInfo _0024Eee(int _1);

	IEnumerable<int> _0024fee(int _1);

	IEnumerable<int> _0024Fee(int _1);

	IEnumerable<int> _0024gee(int _1);

	IEnumerable<int> _0024Gee(int _1, int _1);

	bool _0024hee(SimulationGameInfo _1, List<SGUnLockCond> _1, List<int> _1);

	bool _0024Hee(SimulationGameInfo _1, SGUnLockCond _1, List<int> _1);

	bool _0024iee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1);

	bool _0024Iee(List<int> _1, SGShowCond _1);

	int _0024Jee(SimulationGameInfo _1, out List<int> _1);

	int _0024jee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1, ConfigDataSimulationGameFameInfo _1);
}

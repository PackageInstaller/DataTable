using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSimulationGameBase
{
	bool _0024eYD(int _1, out int _1);

	bool _0024EYD(int _1, int _1, List<int> _1, bool _1, out int _1);

	bool _0024fYD(int _1, out int _1);

	bool _0024FYD(int _1, int _1, out int _1);

	bool _0024gYD(int _1, int _1, out int _1);

	SimulationGameInfo _0024GYD(int _1);

	IEnumerable<int> _0024hYD(int _1);

	IEnumerable<int> _0024HYD(int _1);

	IEnumerable<int> _0024iYD(int _1);

	IEnumerable<int> _0024IYD(int _1, int _1);

	bool _0024jYD(SimulationGameInfo _1, List<SGUnLockCond> _1, List<int> _1);

	bool _0024JYD(SimulationGameInfo _1, SGUnLockCond _1, List<int> _1);

	bool _0024kYD(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1);

	bool _0024KYD(List<int> _1, SGShowCond _1);

	int _0024LYD(SimulationGameInfo _1, out List<int> _1);

	int _0024lYD(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1, ConfigDataSimulationGameFameInfo _1);
}

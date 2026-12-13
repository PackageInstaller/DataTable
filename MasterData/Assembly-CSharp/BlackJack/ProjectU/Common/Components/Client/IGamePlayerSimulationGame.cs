using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSimulationGame : IGamePlayerSimulationGameBase
{
	void _0024mwd(int _1, SimulationGameOperateInfo _1);

	void _0024Mwd(int _1, int _1, List<int> _1, bool _1);

	void _0024nwd(int _1, int _1);

	void _0024Nwd(int _1, int _1, int _1);

	void _0024owd(int _1, int _1);

	IEnumerable<KeyValuePair<int, bool>> _0024Owd(int _1);

	void _0024pwd(int _1, List<int> _1, out Dictionary<int, int> _1);
}

using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSimulationGame : IGamePlayerSimulationGameBase
{
	void _0024wAD(int _1, SimulationGameOperateInfo _1);

	void _0024WAD(int _1, int _1, List<int> _1, bool _1);

	void _0024xAD(int _1, int _1);

	void _0024XAD(int _1, int _1, int _1);

	void _0024yAD(int _1, int _1);

	IEnumerable<KeyValuePair<int, bool>> _0024YAD(int _1);

	void _0024zAD(int _1, List<int> _1, out Dictionary<int, int> _1);
}

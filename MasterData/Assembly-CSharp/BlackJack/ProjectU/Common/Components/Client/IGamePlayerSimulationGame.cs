using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSimulationGame : IGamePlayerSimulationGameBase
{
	void _0024yBD(int p1, SimulationGameOperateInfo p2);

	void _0024YBD(int p1, int p2, List<int> p3, bool p4);

	void _0024zBD(int p1, int p2);

	void _0024ZBD(int p1, int p2, int p3);

	void _0024acD(int p1, int p2);

	IEnumerable<KeyValuePair<int, bool>> _0024AcD(int p1);

	void _0024bcD(int p1, List<int> p2, out Dictionary<int, int> p3);
}

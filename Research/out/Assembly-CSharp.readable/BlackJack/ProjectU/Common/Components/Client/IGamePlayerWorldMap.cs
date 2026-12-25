using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWorldMap : IGamePlayerWorldMapBase
{
	WayPointInfo _0024lED();

	WayPointInfo _0024LED(int p1);

	int _0024mED();

	int _0024MED();

	int _0024nED(int p1);

	int _0024NED();

	int _0024oED(int p1);

	void _0024OED(ref int p1);

	void _0024pED(int p1, int p2, int p3);

	void _0024PED(int p1, int p2, int p3, bool p4, List<int> p5, List<int> p6, BattleRecord p7, int p8, bool p9);

	void _0024qED(IDictionary<int, int> p1);

	List<RandomEvent> _0024QED();

	RandomEvent _0024rED(int p1, int p2);

	List<KeyValuePair<int, int>> _0024RED(int p1);

	bool _0024sED(int p1);

	bool _0024SED(int p1);

	int _0024tED(int p1);

	void _0024TED(int p1, int p2, int p3);

	bool _0024uED();
}

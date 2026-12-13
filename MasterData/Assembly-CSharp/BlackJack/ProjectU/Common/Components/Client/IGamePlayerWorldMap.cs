using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWorldMap : IGamePlayerWorldMapBase
{
	WayPointInfo _0024LYd();

	WayPointInfo _0024mYd(int _1);

	int _0024MYd();

	int _0024nYd();

	int _0024NYd(int _1);

	int _0024oYd();

	int _0024OYd(int _1);

	void _0024pYd(ref int _1);

	void _0024PYd(int _1, int _1, int _1);

	void _0024qYd(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1);

	void _0024QYd(IDictionary<int, int> _1);

	List<RandomEvent> _0024rYd();

	RandomEvent _0024RYd(int _1, int _1);

	List<KeyValuePair<int, int>> _0024sYd(int _1);

	bool _0024SYd(int _1);

	bool _0024tYd(int _1);

	int _0024TYd(int _1);

	void _0024uYd(int _1, int _1, int _1);

	bool _0024UYd();
}

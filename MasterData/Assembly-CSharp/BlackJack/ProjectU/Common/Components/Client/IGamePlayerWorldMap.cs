using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWorldMap : IGamePlayerWorldMapBase
{
	WayPointInfo _0024jDD();

	WayPointInfo _0024JDD(int _1);

	int _0024kDD();

	int _0024KDD();

	int _0024lDD(int _1);

	int _0024LDD();

	int _0024mDD(int _1);

	void _0024MDD(ref int _1);

	void _0024nDD(int _1, int _1, int _1);

	void _0024NDD(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1);

	void _0024oDD(IDictionary<int, int> _1);

	List<RandomEvent> _0024ODD();

	RandomEvent _0024pDD(int _1, int _1);

	List<KeyValuePair<int, int>> _0024PDD(int _1);

	bool _0024qDD(int _1);

	bool _0024QDD(int _1);

	int _0024rDD(int _1);

	void _0024RDD(int _1, int _1, int _1);

	bool _0024sDD();
}

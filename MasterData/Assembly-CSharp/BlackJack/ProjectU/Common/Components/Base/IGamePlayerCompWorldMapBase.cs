using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompWorldMapBase : IGamePlayerWorldMapBase, IGamePlayerComp
{
	void _0024Lqe(int _1, int _1, bool _1);

	void _0024mqe();

	void _0024UPe();

	void _0024zPe(int _1);

	void _0024YPe(int _1);

	void _0024yPe();

	bool _0024SDD(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1);

	IEnumerable<int> _0024XPe(int _1);

	bool _0024lqe(int _1, out int _1);

	WayPointNode _0024Mqe(int _1);

	int _0024Gqe(int _1);

	bool _0024VPe(int _1, int _1 = 0);

	List<int> _0024xPe();

	bool _0024wPe(int _1, int _1, OperationalActivityType _1);

	IEnumerable<WayPointChapterInfo> _0024WPe();
}

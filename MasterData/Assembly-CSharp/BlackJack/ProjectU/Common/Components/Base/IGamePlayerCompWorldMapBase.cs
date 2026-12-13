using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompWorldMapBase : IGamePlayerWorldMapBase, IGamePlayerComp
{
	void _0024RJe(int _1, int _1, bool _1);

	void _0024sJe();

	void _0024AJe();

	void _0024fJe(int _1);

	void _0024EJe(int _1);

	void _0024eJe();

	bool _0024vYd(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1);

	IEnumerable<int> _0024DJe(int _1);

	bool _0024rJe(int _1, out int _1);

	WayPointNode _0024SJe(int _1);

	int _0024MJe(int _1);

	bool _0024BJe(int _1, int _1 = 0);

	List<int> _0024dJe();

	bool _0024cJe(int _1, int _1, OperationalActivityType _1);

	IEnumerable<WayPointChapterInfo> _0024CJe();
}

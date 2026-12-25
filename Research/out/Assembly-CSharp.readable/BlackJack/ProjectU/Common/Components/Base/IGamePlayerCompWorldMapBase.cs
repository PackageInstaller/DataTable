using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompWorldMapBase : IGamePlayerWorldMapBase, IGamePlayerComp
{
	void _0024ARe(int p1, int p2, bool p3);

	void _0024bRe();

	void _0024Jre();

	void _0024ore(int p1);

	void _0024Nre(int p1);

	void _0024nre();

	bool _0024UED(int p1, int p2, int p3, out int p4, List<BagItem> p5, out int p6);

	IEnumerable<int> _0024Mre(int p1);

	bool _0024aRe(int p1, out int p2);

	WayPointNode _0024BRe(int p1);

	int _0024Vre(int p1);

	bool _0024Kre(int p1, int p2 = 0);

	List<int> _0024mre();

	bool _0024lre(int p1, int p2, OperationalActivityType p3);

	IEnumerable<WayPointChapterInfo> _0024Lre();
}

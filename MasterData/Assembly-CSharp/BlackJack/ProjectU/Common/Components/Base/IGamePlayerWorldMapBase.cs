using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerWorldMapBase
{
	WorldInfo _0024kXD(int p1);

	bool _0024KXD(int p1);

	void _0024GXD(int p1);

	bool _0024hXD(int p1, out int p2, out int p3);

	void _0024HXD(int p1, int p2);

	IChapter _0024iXD(int p1);

	bool _0024JXD(int p1);

	bool _0024IXD(int p1, out int p2);

	void _0024jXD(int p1);

	IPointNode _0024lXD(int p1);

	WayPointInfo _0024eXD(int p1);

	int _0024dXD();

	void _0024DXD(int p1, ConfigDataWorldMapInfo p2);

	bool _0024EXD(int p1, out int p2);

	bool _0024fXD(int p1, int p2 = 0);

	List<int> _0024FXD(int p1);

	List<int> _0024gXD(int p1);

	bool _0024LXD(int p1, int p2, int p3, out int p4);

	bool _0024mXD(int p1, int p2);

	void _0024MXD(RandomEvent p1);

	bool _0024nXD(int p1, int p2, int p3, out int p4);

	bool _0024NXD(int p1, out int p2);

	bool _0024oXD(IDictionary<int, int> p1, out int p2);
}

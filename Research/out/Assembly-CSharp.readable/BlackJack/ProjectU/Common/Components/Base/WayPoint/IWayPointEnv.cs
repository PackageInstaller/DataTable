using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IWayPointEnv
{
	bool _0024wre(List<ConditionInfo> p1, out int p2);

	DateTime _0024Wre();

	DateTime _0024xre(DateTime p1);

	IEventDataContainer _0024yre();

	IPointEvent _0024Xre(int p1);

	ILBOperationalActivityBase _0024Yre(int p1);

	bool _0024zre(List<ItemInfo> p1);

	void _0024Zre(int p1, List<ItemInfo> p2);

	void _0024ARe(int p1, int p2, bool p3 = false);
}

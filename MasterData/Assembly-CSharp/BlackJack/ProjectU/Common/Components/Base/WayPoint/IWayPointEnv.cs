using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IWayPointEnv
{
	bool _0024hqe(List<ConditionInfo> _1, out int _1);

	DateTime _0024Hqe();

	DateTime _0024iqe(DateTime _1);

	IEventDataContainer _0024jqe();

	IPointEvent _0024Iqe(int _1);

	ILBOperationalActivityBase _0024Jqe(int _1);

	bool _0024kqe(List<ItemInfo> _1);

	void _0024Kqe(int _1, List<ItemInfo> _1);

	void _0024Lqe(int _1, int _1, bool _1 = false);
}

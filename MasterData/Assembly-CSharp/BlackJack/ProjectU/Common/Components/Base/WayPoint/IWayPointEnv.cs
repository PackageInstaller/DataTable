using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IWayPointEnv
{
	bool _0024nJe(List<ConditionInfo> _1, out int _1);

	DateTime _0024NJe();

	DateTime _0024oJe(DateTime _1);

	IEventDataContainer _0024pJe();

	IPointEvent _0024OJe(int _1);

	ILBOperationalActivityBase _0024PJe(int _1);

	bool _0024qJe(List<ItemInfo> _1);

	void _0024QJe(int _1, List<ItemInfo> _1);

	void _0024RJe(int _1, int _1, bool _1 = false);
}

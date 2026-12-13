using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointNode : IEventOwner
{
	ConfigDataWayPointInfo Config { get; }

	WayPointInfo _0024aFE();

	WayPointState _0024AFE();

	bool _0024bFE();

	bool _0024BFE();

	void _0024cFE(bool _1);

	IPointNode _0024CFE();

	void _0024dFE(IPointNode _1);

	HashSet<IPointNode> _0024DFE();

	void _0024eFE(IPointNode _1);

	void _0024EFE(IPointEvent _1);

	bool _0024fFE();

	HashSet<IPointEvent> _0024FFE();

	IPointEvent _0024gFE(int _1);

	void _0024GFE(int _1);

	void _0024hFE();

	void _0024HFE();

	void _0024iFE();

	void _0024IFE(Action<IPointEvent> _1, int _1);

	void _0024jFE(Action<IPointEvent> _1, int _1);
}

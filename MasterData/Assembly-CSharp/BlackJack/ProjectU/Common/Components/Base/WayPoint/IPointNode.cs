using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointNode : IEventOwner
{
	ConfigDataWayPointInfo Config { get; }

	WayPointInfo _0024QME();

	WayPointState _0024rME();

	bool _0024RME();

	bool _0024sME();

	void _0024SME(bool _1);

	IPointNode _0024tME();

	void _0024TME(IPointNode _1);

	HashSet<IPointNode> _0024uME();

	void _0024UME(IPointNode _1);

	void _0024vME(IPointEvent _1);

	bool _0024VME();

	HashSet<IPointEvent> _0024wME();

	IPointEvent _0024WME(int _1);

	void _0024xME(int _1);

	void _0024XME();

	void _0024yME();

	void _0024YME();

	void _0024zME(Action<IPointEvent> _1, int _1);

	void _0024ZME(Action<IPointEvent> _1, int _1);
}

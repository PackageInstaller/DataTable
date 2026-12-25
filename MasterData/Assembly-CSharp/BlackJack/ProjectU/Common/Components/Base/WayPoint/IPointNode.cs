using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointNode : IEventOwner
{
	ConfigDataWayPointInfo Config { get; }

	WayPointInfo _0024ioE();

	WayPointState _0024IoE();

	bool _0024joE();

	bool _0024JoE();

	void _0024koE(bool p1);

	IPointNode _0024KoE();

	void _0024loE(IPointNode p1);

	HashSet<IPointNode> _0024LoE();

	void _0024moE(IPointNode p1);

	void _0024MoE(IPointEvent p1);

	bool _0024noE();

	HashSet<IPointEvent> _0024NoE();

	IPointEvent _0024ooE(int p1);

	void _0024OoE(int p1);

	void _0024poE();

	void _0024PoE();

	void _0024qoE();

	void _0024QoE(Action<IPointEvent> p1, int p2);

	void _0024roE(Action<IPointEvent> p1, int p2);
}

using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointEvent
{
	bool _0024AoE(out int p1, int p2 = 0);

	bool _0024boE();

	bool _0024BoE(byte p1 = 0);

	int _0024coE();

	void _0024CoE(int p1);

	WorldWayPointEventInfo _0024doE();

	ConfigDataWayPointEventInfo _0024DoE();

	void _0024eoE();

	IEventDataContainer _0024EoE();

	IEventOwner _0024foE();

	T _0024FoE<T>() where T : class, IPointEvent;

	void _0024goE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2);

	void _0024GoE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2);

	void _0024hoE(Action<IPointEvent> p1);

	void _0024HoE(Action<IPointEvent> p1);
}

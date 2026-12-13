using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointEvent
{
	bool _0024jME(out int _1, int _1 = 0);

	bool _0024JME();

	bool _0024kME(byte _1 = 0);

	int _0024KME();

	void _0024lME(int _1);

	WorldWayPointEventInfo _0024LME();

	ConfigDataWayPointEventInfo _0024mME();

	void _0024MME();

	IEventDataContainer _0024nME();

	IEventOwner _0024NME();

	T _0024oME<T>() where T : class, IPointEvent;

	void _0024OME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1);

	void _0024pME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1);

	void _0024PME(Action<IPointEvent> _1);

	void _0024qME(Action<IPointEvent> _1);
}

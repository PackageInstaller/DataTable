using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public interface IPointEvent
{
	bool _0024SfE(out int _1, int _1 = 0);

	bool _0024tfE();

	bool _0024TfE(byte _1 = 0);

	int _0024ufE();

	void _0024UfE(int _1);

	WorldWayPointEventInfo _0024vfE();

	ConfigDataWayPointEventInfo _0024VfE();

	void _0024wfE();

	IEventDataContainer _0024WfE();

	IEventOwner _0024xfE();

	T _0024XfE<T>() where T : class, IPointEvent;

	void _0024yfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1);

	void _0024YfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1);

	void _0024zfE(Action<IPointEvent> _1);

	void _0024ZfE(Action<IPointEvent> _1);
}

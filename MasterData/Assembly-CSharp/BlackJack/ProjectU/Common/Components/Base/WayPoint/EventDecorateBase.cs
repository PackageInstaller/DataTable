using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public abstract class EventDecorateBase : IPointEvent
{
	protected IEventDataContainer m_dc;

	protected IPointEvent m_event;

	protected int m_eventId;

	protected ConfigDataWayPointEventLogicFuncInfo m_logicData;

	protected EventDecorateBase(IPointEvent _1)
	{
		m_event = _1;
		m_dc = _1._0024WfE();
		m_eventId = _0024vfE().EventId;
		m_logicData = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
	}

	public virtual bool _0024SfE(out int _1, int _1 = 0)
	{
		return m_event._0024SfE(out _1, _1);
	}

	public virtual bool _0024tfE()
	{
		return m_event._0024tfE();
	}

	public virtual bool _0024TfE(byte _1 = 0)
	{
		return m_event._0024TfE(_1);
	}

	public int _0024ufE()
	{
		return m_event._0024ufE();
	}

	public virtual void _0024UfE(int _1)
	{
		m_event._0024UfE(_1);
	}

	public void _0024yfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		m_event._0024yfE(_1, _1);
	}

	public void _0024YfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		m_event._0024YfE(_1, _1);
	}

	public void _0024zfE(Action<IPointEvent> _1)
	{
		m_event._0024zfE(_1);
	}

	public void _0024ZfE(Action<IPointEvent> _1)
	{
		m_event._0024ZfE(_1);
	}

	public WorldWayPointEventInfo _0024vfE()
	{
		return m_event._0024vfE();
	}

	public ConfigDataWayPointEventInfo _0024VfE()
	{
		return m_event._0024VfE();
	}

	public virtual void _0024wfE()
	{
		if (_0024SfE(out var _))
		{
			m_event._0024wfE();
		}
	}

	public IEventDataContainer _0024WfE()
	{
		return m_event._0024WfE();
	}

	public IEventOwner _0024xfE()
	{
		return m_event._0024xfE();
	}

	public T _0024XfE<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return m_event._0024XfE<T>();
	}
}

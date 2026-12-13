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
		m_dc = _1._0024nME();
		m_eventId = _0024LME().EventId;
		m_logicData = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
	}

	public virtual bool _0024jME(out int _1, int _1 = 0)
	{
		return m_event._0024jME(out _1, _1);
	}

	public virtual bool _0024JME()
	{
		return m_event._0024JME();
	}

	public virtual bool _0024kME(byte _1 = 0)
	{
		return m_event._0024kME(_1);
	}

	public int _0024KME()
	{
		return m_event._0024KME();
	}

	public virtual void _0024lME(int _1)
	{
		m_event._0024lME(_1);
	}

	public void _0024OME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		m_event._0024OME(_1, _1);
	}

	public void _0024pME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		m_event._0024pME(_1, _1);
	}

	public void _0024PME(Action<IPointEvent> _1)
	{
		m_event._0024PME(_1);
	}

	public void _0024qME(Action<IPointEvent> _1)
	{
		m_event._0024qME(_1);
	}

	public WorldWayPointEventInfo _0024LME()
	{
		return m_event._0024LME();
	}

	public ConfigDataWayPointEventInfo _0024mME()
	{
		return m_event._0024mME();
	}

	public virtual void _0024MME()
	{
		if (_0024jME(out var _))
		{
			m_event._0024MME();
		}
	}

	public IEventDataContainer _0024nME()
	{
		return m_event._0024nME();
	}

	public IEventOwner _0024NME()
	{
		return m_event._0024NME();
	}

	public T _0024oME<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return m_event._0024oME<T>();
	}
}

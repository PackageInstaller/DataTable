using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public abstract class EventDecorateBase : IPointEvent
{
	protected IEventDataContainer m_dc;

	protected IPointEvent m_event;

	protected int m_eventId;

	protected ConfigDataWayPointEventLogicFuncInfo m_logicData;

	protected EventDecorateBase(IPointEvent p1)
	{
		m_event = p1;
		m_dc = p1._0024EoE();
		m_eventId = _0024doE().EventId;
		m_logicData = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
	}

	public virtual bool _0024AoE(out int p1, int p2 = 0)
	{
		return m_event._0024AoE(out p1, p2);
	}

	public virtual bool _0024boE()
	{
		return m_event._0024boE();
	}

	public virtual bool _0024BoE(byte p1 = 0)
	{
		return m_event._0024BoE(p1);
	}

	public int _0024coE()
	{
		return m_event._0024coE();
	}

	public virtual void _0024CoE(int p1)
	{
		m_event._0024CoE(p1);
	}

	public void _0024goE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2)
	{
		m_event._0024goE(p1, p2);
	}

	public void _0024GoE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2)
	{
		m_event._0024GoE(p1, p2);
	}

	public void _0024hoE(Action<IPointEvent> p1)
	{
		m_event._0024hoE(p1);
	}

	public void _0024HoE(Action<IPointEvent> p1)
	{
		m_event._0024HoE(p1);
	}

	public WorldWayPointEventInfo _0024doE()
	{
		return m_event._0024doE();
	}

	public ConfigDataWayPointEventInfo _0024DoE()
	{
		return m_event._0024DoE();
	}

	public virtual void _0024eoE()
	{
		if (_0024AoE(out var _))
		{
			m_event._0024eoE();
		}
	}

	public IEventDataContainer _0024EoE()
	{
		return m_event._0024EoE();
	}

	public IEventOwner _0024foE()
	{
		return m_event._0024foE();
	}

	public T _0024FoE<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return m_event._0024FoE<T>();
	}
}

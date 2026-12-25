using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public abstract class PointEventBase : IPointEvent
{
	protected bool m_isOpen;

	protected IEventOwner m_owner;

	protected WorldWayPointEventInfo m_info;

	protected IEventDataContainer m_dc;

	protected ConfigDataWayPointEventInfo m_config;

	[CompilerGenerated]
	private Action<IPointEvent> _0024lub;

	[CompilerGenerated]
	private Action<IPointEvent> _0024Lub;

	[CompilerGenerated]
	private Action<IPointEvent> _0024mub;

	[CompilerGenerated]
	private Action<IPointEvent> _0024Mub;

	public event Action<IPointEvent> m_lowCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024lub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024lub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_middleCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024Lub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Lub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024Lub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Lub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_highCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024mub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024mub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_eventOpen
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024Mub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024Mub;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected PointEventBase(int p1, IEventDataContainer p2, IEventOwner p3)
	{
		m_owner = p3;
		m_dc = p2;
		m_config = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
	}

	public virtual bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!m_owner._0024aoE()._0024wre(m_config.UnlockCondition, out p1))
		{
			return false;
		}
		if (TimesLimitEventDecorate._0024mxc(m_config.ID))
		{
			return true;
		}
		if (OptionEventDecorate._0024ixc(m_config.ID))
		{
			return true;
		}
		if (m_config.FuncType == WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return true;
		}
		if (m_dc._0024fmE(m_config.ID, p2))
		{
			p1 = 3114;
			return false;
		}
		return true;
	}

	public abstract bool _0024boE();

	public abstract bool _0024BoE(byte p1 = 0);

	public int _0024coE()
	{
		return m_config.GetWayPointId();
	}

	public virtual void _0024CoE(int p1)
	{
		m_dc._0024imE(m_config.ID);
		if (p1 != 0)
		{
			m_dc._0024ImE(m_config.ID, p1);
		}
		_0024fxc();
	}

	public void _0024eoE()
	{
		if (!m_isOpen && _0024AoE(out var _))
		{
			m_isOpen = true;
			if (_0024Mub != null)
			{
				_0024Mub(this);
			}
		}
	}

	public virtual T _0024FoE<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return null;
	}

	public void _0024goE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2)
	{
		switch (p2)
		{
		case EventCompleteCalBackPriority.High:
			m_highCompleteCallBack += p1;
			break;
		case EventCompleteCalBackPriority.Middle:
			m_middleCompleteCallBack += p1;
			break;
		case EventCompleteCalBackPriority.Low:
			m_lowCompleteCallBack += p1;
			break;
		}
	}

	public void _0024GoE(Action<IPointEvent> p1, EventCompleteCalBackPriority p2)
	{
		switch (p2)
		{
		case EventCompleteCalBackPriority.High:
			m_highCompleteCallBack -= p1;
			break;
		case EventCompleteCalBackPriority.Middle:
			m_middleCompleteCallBack -= p1;
			break;
		case EventCompleteCalBackPriority.Low:
			m_lowCompleteCallBack -= p1;
			break;
		}
	}

	public void _0024hoE(Action<IPointEvent> p1)
	{
		m_eventOpen += p1;
	}

	public void _0024HoE(Action<IPointEvent> p1)
	{
		m_eventOpen -= p1;
	}

	public IEventDataContainer _0024EoE()
	{
		return m_dc;
	}

	public IEventOwner _0024foE()
	{
		return m_owner;
	}

	public WorldWayPointEventInfo _0024doE()
	{
		m_info = m_dc._0024QcE(m_config.ID);
		if (m_info == null)
		{
			m_info = new WorldWayPointEventInfo(m_config.ID);
		}
		return m_info;
	}

	public ConfigDataWayPointEventInfo _0024DoE()
	{
		return m_config;
	}

	protected void _0024fxc()
	{
		if (_0024mub != null)
		{
			_0024mub(this);
		}
		if (_0024Lub != null)
		{
			_0024Lub(this);
		}
		if (_0024lub != null)
		{
			_0024lub(this);
		}
	}

	protected ConfigDataWayPointEventGroupInfo _0024Fxc()
	{
		foreach (KeyValuePair<int, ConfigDataWayPointEventGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointEventGroupInfo())
		{
			if (item.Value.EventIds.Contains(m_config.ID))
			{
				return item.Value;
			}
		}
		return null;
	}
}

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
	private Action<IPointEvent> _0024OTb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024pTb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024PTb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024qTb;

	public event Action<IPointEvent> m_lowCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024OTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024OTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_middleCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024pTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024pTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_highCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024PTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024PTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_eventOpen
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024qTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024qTb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected PointEventBase(int _1, IEventDataContainer _1, IEventOwner _1)
	{
		m_owner = _1;
		m_dc = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
	}

	public virtual bool _0024jME(out int _1, int _1 = 0)
	{
		if (!m_owner._0024IME()._0024hqe(m_config.UnlockCondition, out _1))
		{
			return false;
		}
		if (TimesLimitEventDecorate._0024rwc(m_config.ID))
		{
			return true;
		}
		if (OptionEventDecorate._0024nwc(m_config.ID))
		{
			return true;
		}
		if (m_config.FuncType == WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return true;
		}
		if (m_dc._0024NKE(m_config.ID, _1))
		{
			_1 = 3114;
			return false;
		}
		return true;
	}

	public abstract bool _0024JME();

	public abstract bool _0024kME(byte _1 = 0);

	public int _0024KME()
	{
		return m_config.GetWayPointId();
	}

	public virtual void _0024lME(int _1)
	{
		m_dc._0024QKE(m_config.ID);
		if (_1 != 0)
		{
			m_dc._0024rKE(m_config.ID, _1);
		}
		_0024kwc();
	}

	public void _0024MME()
	{
		if (!m_isOpen && _0024jME(out var _))
		{
			m_isOpen = true;
			if (_0024qTb != null)
			{
				_0024qTb(this);
			}
		}
	}

	public virtual T _0024oME<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return null;
	}

	public void _0024OME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		switch (_1)
		{
		case EventCompleteCalBackPriority.High:
			m_highCompleteCallBack += _1;
			break;
		case EventCompleteCalBackPriority.Middle:
			m_middleCompleteCallBack += _1;
			break;
		case EventCompleteCalBackPriority.Low:
			m_lowCompleteCallBack += _1;
			break;
		}
	}

	public void _0024pME(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
	{
		switch (_1)
		{
		case EventCompleteCalBackPriority.High:
			m_highCompleteCallBack -= _1;
			break;
		case EventCompleteCalBackPriority.Middle:
			m_middleCompleteCallBack -= _1;
			break;
		case EventCompleteCalBackPriority.Low:
			m_lowCompleteCallBack -= _1;
			break;
		}
	}

	public void _0024PME(Action<IPointEvent> _1)
	{
		m_eventOpen += _1;
	}

	public void _0024qME(Action<IPointEvent> _1)
	{
		m_eventOpen -= _1;
	}

	public IEventDataContainer _0024nME()
	{
		return m_dc;
	}

	public IEventOwner _0024NME()
	{
		return m_owner;
	}

	public WorldWayPointEventInfo _0024LME()
	{
		m_info = m_dc._0024BbE(m_config.ID);
		if (m_info == null)
		{
			m_info = new WorldWayPointEventInfo(m_config.ID);
		}
		return m_info;
	}

	public ConfigDataWayPointEventInfo _0024mME()
	{
		return m_config;
	}

	protected void _0024kwc()
	{
		if (_0024PTb != null)
		{
			_0024PTb(this);
		}
		if (_0024pTb != null)
		{
			_0024pTb(this);
		}
		if (_0024OTb != null)
		{
			_0024OTb(this);
		}
	}

	protected ConfigDataWayPointEventGroupInfo _0024Kwc()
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

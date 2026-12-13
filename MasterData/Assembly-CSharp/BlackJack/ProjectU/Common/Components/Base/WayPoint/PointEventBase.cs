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
	private Action<IPointEvent> _0024RQb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024sQb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024SQb;

	[CompilerGenerated]
	private Action<IPointEvent> _0024tQb;

	public event Action<IPointEvent> m_lowCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024RQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024RQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_middleCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024sQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024sQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024sQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024sQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_highCompleteCallBack
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024SQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024SQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024SQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024SQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IPointEvent> m_eventOpen
	{
		[CompilerGenerated]
		add
		{
			Action<IPointEvent> action = _0024tQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPointEvent> action = _0024tQb;
			Action<IPointEvent> action2;
			do
			{
				action2 = action;
				Action<IPointEvent> value2 = (Action<IPointEvent>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tQb, value2, action2);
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

	public virtual bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!m_owner._0024sfE()._0024nJe(m_config.UnlockCondition, out _1))
		{
			return false;
		}
		if (TimesLimitEventDecorate._0024vRc(m_config.ID))
		{
			return true;
		}
		if (OptionEventDecorate._0024rRc(m_config.ID))
		{
			return true;
		}
		if (m_config.FuncType == WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return true;
		}
		if (m_dc._0024xdE(m_config.ID, _1))
		{
			_1 = 3114;
			return false;
		}
		return true;
	}

	public abstract bool _0024tfE();

	public abstract bool _0024TfE(byte _1 = 0);

	public int _0024ufE()
	{
		return m_config.GetWayPointId();
	}

	public virtual void _0024UfE(int _1)
	{
		m_dc._0024aDE(m_config.ID);
		if (_1 != 0)
		{
			m_dc._0024ADE(m_config.ID, _1);
		}
		_0024oRc();
	}

	public void _0024wfE()
	{
		if (!m_isOpen && _0024SfE(out var _))
		{
			m_isOpen = true;
			if (_0024tQb != null)
			{
				_0024tQb(this);
			}
		}
	}

	public virtual T _0024XfE<T>() where T : class, IPointEvent
	{
		if (this is T)
		{
			return this as T;
		}
		return null;
	}

	public void _0024yfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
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

	public void _0024YfE(Action<IPointEvent> _1, EventCompleteCalBackPriority _1)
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

	public void _0024zfE(Action<IPointEvent> _1)
	{
		m_eventOpen += _1;
	}

	public void _0024ZfE(Action<IPointEvent> _1)
	{
		m_eventOpen -= _1;
	}

	public IEventDataContainer _0024WfE()
	{
		return m_dc;
	}

	public IEventOwner _0024xfE()
	{
		return m_owner;
	}

	public WorldWayPointEventInfo _0024vfE()
	{
		m_info = m_dc._0024HUe(m_config.ID);
		if (m_info == null)
		{
			m_info = new WorldWayPointEventInfo(m_config.ID);
		}
		return m_info;
	}

	public ConfigDataWayPointEventInfo _0024VfE()
	{
		return m_config;
	}

	protected void _0024oRc()
	{
		if (_0024SQb != null)
		{
			_0024SQb(this);
		}
		if (_0024sQb != null)
		{
			_0024sQb(this);
		}
		if (_0024RQb != null)
		{
			_0024RQb(this);
		}
	}

	protected ConfigDataWayPointEventGroupInfo _0024ORc()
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

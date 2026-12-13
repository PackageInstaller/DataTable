using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class PointNode : IPointNode, IEventOwner
{
	[CompilerGenerated]
	private ConfigDataWayPointInfo _0024rTb;

	protected IPointNode m_preNode;

	protected WayPointInfo m_wayPointInfo;

	protected HashSet<IPointNode> m_nextNodes = new HashSet<IPointNode>();

	protected HashSet<IPointEvent> m_pointEvents = new HashSet<IPointEvent>();

	protected bool m_isComingWayUnblocked;

	protected IWayPointEnv m_env;

	public ConfigDataWayPointInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024rTb;
		}
		[CompilerGenerated]
		set
		{
			_0024rTb = value;
		}
	}

	public PointNode(int _1)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		m_wayPointInfo = new WayPointInfo(_1);
	}

	public PointNode(int _1, IWayPointEnv _1)
		: this(_1)
	{
		m_env = _1;
		foreach (ConfigDataWayPointEventInfo @event in Config.Events)
		{
			if (@event.EventType != WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024vME(_0024Twc(@event.ID));
			}
		}
	}

	protected IPointEvent _0024Twc(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			DebugUtility._0024rdb("找不到路点事件：" + _1);
			return null;
		}
		IPointEvent pointEvent = null;
		pointEvent = ((configDataWayPointEventInfo.FuncType != WayPointEventFuncType.WayPointEventFuncType_Transfer) ? ((PointEventBase)new NormalPointEvent(_1, m_env._0024jqe(), this)) : ((PointEventBase)new TransferEvent(_1, m_env._0024jqe(), this)));
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			pointEvent = new RefreshEventDecorate(pointEvent);
		}
		else if (TimesLimitEventDecorate._0024rwc(_1))
		{
			pointEvent = new TimesLimitEventDecorate(pointEvent);
		}
		if (ActivityEventDecorate._0024lwc(_1))
		{
			pointEvent = new ActivityEventDecorate(pointEvent);
		}
		if (SemaphoreEventDecorate._0024Pwc(_1))
		{
			pointEvent = new SemaphoreEventDecorate(pointEvent);
		}
		if (configDataWayPointEventLogicFuncInfo != null)
		{
			if (configDataWayPointEventLogicFuncInfo.Option.Count > 0)
			{
				pointEvent = new OptionEventDecorate(pointEvent);
			}
			if (configDataWayPointEventLogicFuncInfo.NeedItems.Count > 0)
			{
				pointEvent = new NeedItemEventDecorate(pointEvent);
			}
			if (configDataWayPointEventLogicFuncInfo.DependEvent > 0)
			{
				pointEvent = new DependEventDecorate(pointEvent);
			}
			if (configDataWayPointEventLogicFuncInfo.ForborneEvent > 0)
			{
				pointEvent = new ForborneEventDecorate(pointEvent);
			}
		}
		return pointEvent;
	}

	public WayPointInfo _0024QME()
	{
		m_wayPointInfo.m_state = _0024rME();
		m_wayPointInfo.OpeningEvents.Clear();
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024jME(out var _))
			{
				m_wayPointInfo.OpeningEvents.Add(pointEvent._0024LME());
			}
		}
		return m_wayPointInfo;
	}

	public WayPointState _0024rME()
	{
		if (!m_env._0024hqe(Config.AppearCondition, out var _))
		{
			return WayPointState.Hide;
		}
		if (m_preNode == null)
		{
			return WayPointState.Completed;
		}
		if (!m_isComingWayUnblocked)
		{
			return WayPointState.Display;
		}
		if (m_pointEvents.Count == 0)
		{
			return WayPointState.Completed;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024kME(0))
			{
				return WayPointState.Completed;
			}
		}
		return WayPointState.Unlock;
	}

	public bool _0024RME()
	{
		if (Config.WayPointType == WayPointType.WayPointType_Empty || Config.WayPointType == WayPointType.WayPointType_Fortuitous)
		{
			return false;
		}
		return _0024rME() >= WayPointState.Unlock;
	}

	public bool _0024sME()
	{
		return m_isComingWayUnblocked;
	}

	public void _0024SME(bool _1)
	{
		if (m_isComingWayUnblocked == _1)
		{
			return;
		}
		m_isComingWayUnblocked = _1;
		if (m_isComingWayUnblocked)
		{
			_0024yME();
		}
		if (_0024rME() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024SME(_1);
		}
	}

	public void _0024YME()
	{
		bool flag = m_isComingWayUnblocked && _0024rME() >= WayPointState.Completed;
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024SME(flag);
		}
	}

	public IPointNode _0024tME()
	{
		return m_preNode;
	}

	public void _0024TME(IPointNode _1)
	{
		m_preNode = _1;
	}

	public HashSet<IPointNode> _0024uME()
	{
		return m_nextNodes;
	}

	public void _0024UME(IPointNode _1)
	{
		m_nextNodes.Add(_1);
	}

	public void _0024vME(IPointEvent _1)
	{
		bool flag = _1 is RandomPointEvent;
		if (flag)
		{
			DebugUtility._0024qdb("start add random event point:{0} event:{1}", Config.ID, _1._0024mME().ID);
		}
		if (_1 == null || m_pointEvents.Contains(_1))
		{
			return;
		}
		_1._0024OME(delegate
		{
			if (_0024rME() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024SME(_1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
		m_pointEvents.Add(_1);
		if (flag)
		{
			DebugUtility._0024qdb("end add random event point:{0} event:{1}", Config.ID, _1._0024mME().ID);
		}
	}

	public bool _0024VME()
	{
		if (m_pointEvents == null || m_pointEvents.Count == 0)
		{
			return false;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024jME(out var _))
			{
				return true;
			}
		}
		return false;
	}

	public HashSet<IPointEvent> _0024wME()
	{
		return m_pointEvents;
	}

	public IPointEvent _0024WME(int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024LME().EventId == _1)
			{
				return pointEvent;
			}
		}
		return null;
	}

	public void _0024xME(int _1)
	{
		IPointEvent pointEvent = null;
		foreach (IPointEvent pointEvent2 in m_pointEvents)
		{
			if (pointEvent2._0024mME().ID == _1)
			{
				pointEvent = pointEvent2;
				break;
			}
		}
		if (pointEvent != null)
		{
			_0024HME(pointEvent);
		}
	}

	public void _0024HME(IPointEvent _1)
	{
		if (_1 == null || !m_pointEvents.Contains(_1))
		{
			return;
		}
		m_pointEvents.Remove(_1);
		m_env._0024jqe()._0024TKE(Config.ID, _1._0024mME().ID);
		_1._0024pME(delegate
		{
			if (_0024rME() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024SME(_1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
	}

	public int _0024iME()
	{
		return Config.ID;
	}

	public IWayPointEnv _0024IME()
	{
		return m_env;
	}

	private void _0024uwc(IPointEvent _1)
	{
		if (_0024rME() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024SME(_1: true);
		}
	}

	public void _0024XME()
	{
		foreach (ConditionInfo item in Config.AppearCondition)
		{
			if (item.CondType != ConditionType.ConditionType_Scenario)
			{
				continue;
			}
			m_env._0024Iqe(item.P1)?._0024OME(delegate
			{
				if (_0024rME() >= WayPointState.Completed)
				{
					foreach (IPointNode nextNode in m_nextNodes)
					{
						nextNode._0024SME(_1: true);
					}
				}
			}, EventCompleteCalBackPriority.Low);
		}
		_0024yME();
	}

	public void _0024yME()
	{
		if (!m_isComingWayUnblocked)
		{
			return;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			pointEvent._0024MME();
		}
	}

	public void _0024zME(Action<IPointEvent> _1, int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024mME().ID == _1 && !pointEvent._0024jME(out var _))
			{
				pointEvent._0024PME(_1);
			}
		}
	}

	public void _0024ZME(Action<IPointEvent> _1, int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024mME().ID == _1)
			{
				pointEvent._0024qME(_1);
			}
		}
	}
}

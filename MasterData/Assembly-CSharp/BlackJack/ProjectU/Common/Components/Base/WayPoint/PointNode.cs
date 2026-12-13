using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class PointNode : IPointNode, IEventOwner
{
	[CompilerGenerated]
	private ConfigDataWayPointInfo _0024uQb;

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
			return _0024uQb;
		}
		[CompilerGenerated]
		set
		{
			_0024uQb = value;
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
				_0024EFE(_0024XRc(@event.ID));
			}
		}
	}

	protected IPointEvent _0024XRc(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			DebugUtility._0024Pdb("找不到路点事件：" + _1);
			return null;
		}
		IPointEvent pointEvent = null;
		pointEvent = ((configDataWayPointEventInfo.FuncType != WayPointEventFuncType.WayPointEventFuncType_Transfer) ? ((PointEventBase)new NormalPointEvent(_1, m_env._0024pJe(), this)) : ((PointEventBase)new TransferEvent(_1, m_env._0024pJe(), this)));
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			pointEvent = new RefreshEventDecorate(pointEvent);
		}
		else if (TimesLimitEventDecorate._0024vRc(_1))
		{
			pointEvent = new TimesLimitEventDecorate(pointEvent);
		}
		if (ActivityEventDecorate._0024pRc(_1))
		{
			pointEvent = new ActivityEventDecorate(pointEvent);
		}
		if (SemaphoreEventDecorate._0024TRc(_1))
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

	public WayPointInfo _0024aFE()
	{
		m_wayPointInfo.m_state = _0024AFE();
		m_wayPointInfo.OpeningEvents.Clear();
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024SfE(out var _))
			{
				m_wayPointInfo.OpeningEvents.Add(pointEvent._0024vfE());
			}
		}
		return m_wayPointInfo;
	}

	public WayPointState _0024AFE()
	{
		if (!m_env._0024nJe(Config.AppearCondition, out var _))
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
			if (pointEvent._0024TfE(0))
			{
				return WayPointState.Completed;
			}
		}
		return WayPointState.Unlock;
	}

	public bool _0024bFE()
	{
		if (Config.WayPointType == WayPointType.WayPointType_Empty || Config.WayPointType == WayPointType.WayPointType_Fortuitous)
		{
			return false;
		}
		return _0024AFE() >= WayPointState.Unlock;
	}

	public bool _0024BFE()
	{
		return m_isComingWayUnblocked;
	}

	public void _0024cFE(bool _1)
	{
		if (m_isComingWayUnblocked == _1)
		{
			return;
		}
		m_isComingWayUnblocked = _1;
		if (m_isComingWayUnblocked)
		{
			_0024HFE();
		}
		if (_0024AFE() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024cFE(_1);
		}
	}

	public void _0024iFE()
	{
		bool flag = m_isComingWayUnblocked && _0024AFE() >= WayPointState.Completed;
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024cFE(flag);
		}
	}

	public IPointNode _0024CFE()
	{
		return m_preNode;
	}

	public void _0024dFE(IPointNode _1)
	{
		m_preNode = _1;
	}

	public HashSet<IPointNode> _0024DFE()
	{
		return m_nextNodes;
	}

	public void _0024eFE(IPointNode _1)
	{
		m_nextNodes.Add(_1);
	}

	public void _0024EFE(IPointEvent _1)
	{
		bool flag = _1 is RandomPointEvent;
		if (flag)
		{
			DebugUtility._0024Odb("start add random event point:{0} event:{1}", Config.ID, _1._0024VfE().ID);
		}
		if (_1 == null || m_pointEvents.Contains(_1))
		{
			return;
		}
		_1._0024yfE(delegate
		{
			if (_0024AFE() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024cFE(_1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
		m_pointEvents.Add(_1);
		if (flag)
		{
			DebugUtility._0024Odb("end add random event point:{0} event:{1}", Config.ID, _1._0024VfE().ID);
		}
	}

	public bool _0024fFE()
	{
		if (m_pointEvents == null || m_pointEvents.Count == 0)
		{
			return false;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024SfE(out var _))
			{
				return true;
			}
		}
		return false;
	}

	public HashSet<IPointEvent> _0024FFE()
	{
		return m_pointEvents;
	}

	public IPointEvent _0024gFE(int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024vfE().EventId == _1)
			{
				return pointEvent;
			}
		}
		return null;
	}

	public void _0024GFE(int _1)
	{
		IPointEvent pointEvent = null;
		foreach (IPointEvent pointEvent2 in m_pointEvents)
		{
			if (pointEvent2._0024VfE().ID == _1)
			{
				pointEvent = pointEvent2;
				break;
			}
		}
		if (pointEvent != null)
		{
			_0024rfE(pointEvent);
		}
	}

	public void _0024rfE(IPointEvent _1)
	{
		if (_1 == null || !m_pointEvents.Contains(_1))
		{
			return;
		}
		m_pointEvents.Remove(_1);
		m_env._0024pJe()._0024dDE(Config.ID, _1._0024VfE().ID);
		_1._0024YfE(delegate
		{
			if (_0024AFE() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024cFE(_1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
	}

	public int _0024RfE()
	{
		return Config.ID;
	}

	public IWayPointEnv _0024sfE()
	{
		return m_env;
	}

	private void _0024yRc(IPointEvent _1)
	{
		if (_0024AFE() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024cFE(_1: true);
		}
	}

	public void _0024hFE()
	{
		foreach (ConditionInfo item in Config.AppearCondition)
		{
			if (item.CondType != ConditionType.ConditionType_Scenario)
			{
				continue;
			}
			m_env._0024OJe(item.P1)?._0024yfE(delegate
			{
				if (_0024AFE() >= WayPointState.Completed)
				{
					foreach (IPointNode nextNode in m_nextNodes)
					{
						nextNode._0024cFE(_1: true);
					}
				}
			}, EventCompleteCalBackPriority.Low);
		}
		_0024HFE();
	}

	public void _0024HFE()
	{
		if (!m_isComingWayUnblocked)
		{
			return;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			pointEvent._0024wfE();
		}
	}

	public void _0024IFE(Action<IPointEvent> _1, int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024VfE().ID == _1 && !pointEvent._0024SfE(out var _))
			{
				pointEvent._0024zfE(_1);
			}
		}
	}

	public void _0024jFE(Action<IPointEvent> _1, int _1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024VfE().ID == _1)
			{
				pointEvent._0024ZfE(_1);
			}
		}
	}
}

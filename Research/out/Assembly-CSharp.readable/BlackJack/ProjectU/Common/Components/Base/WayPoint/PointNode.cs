using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class PointNode : IPointNode, IEventOwner
{
	[CompilerGenerated]
	private ConfigDataWayPointInfo _0024Nub;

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
			return _0024Nub;
		}
		[CompilerGenerated]
		set
		{
			_0024Nub = value;
		}
	}

	public PointNode(int p1)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		m_wayPointInfo = new WayPointInfo(p1);
	}

	public PointNode(int p1, IWayPointEnv p2)
		: this(p1)
	{
		m_env = p2;
		foreach (ConfigDataWayPointEventInfo @event in Config.Events)
		{
			if (@event.EventType != WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024MoE(_0024Oxc(@event.ID));
			}
		}
	}

	protected IPointEvent _0024Oxc(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			DebugUtility._0024WDb("找不到路点事件：" + p1);
			return null;
		}
		IPointEvent pointEvent = null;
		pointEvent = ((configDataWayPointEventInfo.FuncType != WayPointEventFuncType.WayPointEventFuncType_Transfer) ? ((PointEventBase)new NormalPointEvent(p1, m_env._0024yre(), this)) : ((PointEventBase)new TransferEvent(p1, m_env._0024yre(), this)));
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p1);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			pointEvent = new RefreshEventDecorate(pointEvent);
		}
		else if (TimesLimitEventDecorate._0024mxc(p1))
		{
			pointEvent = new TimesLimitEventDecorate(pointEvent);
		}
		if (ActivityEventDecorate._0024gxc(p1))
		{
			pointEvent = new ActivityEventDecorate(pointEvent);
		}
		if (SemaphoreEventDecorate._0024Kxc(p1))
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

	public WayPointInfo _0024ioE()
	{
		m_wayPointInfo.m_state = _0024IoE();
		m_wayPointInfo.OpeningEvents.Clear();
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024AoE(out var _))
			{
				m_wayPointInfo.OpeningEvents.Add(pointEvent._0024doE());
			}
		}
		return m_wayPointInfo;
	}

	public WayPointState _0024IoE()
	{
		if (!m_env._0024wre(Config.AppearCondition, out var _))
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
			if (pointEvent._0024BoE(0))
			{
				return WayPointState.Completed;
			}
		}
		return WayPointState.Unlock;
	}

	public bool _0024joE()
	{
		if (Config.WayPointType == WayPointType.WayPointType_Empty || Config.WayPointType == WayPointType.WayPointType_Fortuitous)
		{
			return false;
		}
		return _0024IoE() >= WayPointState.Unlock;
	}

	public bool _0024JoE()
	{
		return m_isComingWayUnblocked;
	}

	public void _0024koE(bool p1)
	{
		if (m_isComingWayUnblocked == p1)
		{
			return;
		}
		m_isComingWayUnblocked = p1;
		if (m_isComingWayUnblocked)
		{
			_0024PoE();
		}
		if (_0024IoE() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024koE(p1);
		}
	}

	public void _0024qoE()
	{
		bool p = m_isComingWayUnblocked && _0024IoE() >= WayPointState.Completed;
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024koE(p);
		}
	}

	public IPointNode _0024KoE()
	{
		return m_preNode;
	}

	public void _0024loE(IPointNode p1)
	{
		m_preNode = p1;
	}

	public HashSet<IPointNode> _0024LoE()
	{
		return m_nextNodes;
	}

	public void _0024moE(IPointNode p1)
	{
		m_nextNodes.Add(p1);
	}

	public void _0024MoE(IPointEvent p1)
	{
		bool flag = p1 is RandomPointEvent;
		if (flag)
		{
			DebugUtility._0024VDb("start add random event point:{0} event:{1}", Config.ID, p1._0024DoE().ID);
		}
		if (p1 == null || m_pointEvents.Contains(p1))
		{
			return;
		}
		p1._0024goE((IPointEvent pointEvent) =>
		{
			if (_0024IoE() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024koE(p1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
		m_pointEvents.Add(p1);
		if (flag)
		{
			DebugUtility._0024VDb("end add random event point:{0} event:{1}", Config.ID, p1._0024DoE().ID);
		}
	}

	public bool _0024noE()
	{
		if (m_pointEvents == null || m_pointEvents.Count == 0)
		{
			return false;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024AoE(out var _))
			{
				return true;
			}
		}
		return false;
	}

	public HashSet<IPointEvent> _0024NoE()
	{
		return m_pointEvents;
	}

	public IPointEvent _0024ooE(int p1)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024doE().EventId == p1)
			{
				return pointEvent;
			}
		}
		return null;
	}

	public void _0024OoE(int p1)
	{
		IPointEvent pointEvent = null;
		foreach (IPointEvent pointEvent2 in m_pointEvents)
		{
			if (pointEvent2._0024DoE().ID == p1)
			{
				pointEvent = pointEvent2;
				break;
			}
		}
		if (pointEvent != null)
		{
			_0024zNE(pointEvent);
		}
	}

	public void _0024zNE(IPointEvent p1)
	{
		if (p1 == null || !m_pointEvents.Contains(p1))
		{
			return;
		}
		m_pointEvents.Remove(p1);
		m_env._0024yre()._0024lmE(Config.ID, p1._0024DoE().ID);
		p1._0024GoE((IPointEvent pointEvent) =>
		{
			if (_0024IoE() >= WayPointState.Completed)
			{
				foreach (IPointNode nextNode in m_nextNodes)
				{
					nextNode._0024koE(p1: true);
				}
			}
		}, EventCompleteCalBackPriority.High);
	}

	public int _0024ZNE()
	{
		return Config.ID;
	}

	public IWayPointEnv _0024aoE()
	{
		return m_env;
	}

	private void _0024pxc(IPointEvent p1)
	{
		if (_0024IoE() < WayPointState.Completed)
		{
			return;
		}
		foreach (IPointNode nextNode in m_nextNodes)
		{
			nextNode._0024koE(p1: true);
		}
	}

	public void _0024poE()
	{
		foreach (ConditionInfo item in Config.AppearCondition)
		{
			if (item.CondType != ConditionType.ConditionType_Scenario)
			{
				continue;
			}
			m_env._0024Xre(item.P1)?._0024goE((IPointEvent p1) =>
			{
				if (_0024IoE() >= WayPointState.Completed)
				{
					foreach (IPointNode nextNode in m_nextNodes)
					{
						nextNode._0024koE(p1: true);
					}
				}
			}, EventCompleteCalBackPriority.Low);
		}
		_0024PoE();
	}

	public void _0024PoE()
	{
		if (!m_isComingWayUnblocked)
		{
			return;
		}
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			pointEvent._0024eoE();
		}
	}

	public void _0024QoE(Action<IPointEvent> p1, int p2)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024DoE().ID == p2 && !pointEvent._0024AoE(out var _))
			{
				pointEvent._0024hoE(p1);
			}
		}
	}

	public void _0024roE(Action<IPointEvent> p1, int p2)
	{
		foreach (IPointEvent pointEvent in m_pointEvents)
		{
			if (pointEvent._0024DoE().ID == p2)
			{
				pointEvent._0024HoE(p1);
			}
		}
	}
}

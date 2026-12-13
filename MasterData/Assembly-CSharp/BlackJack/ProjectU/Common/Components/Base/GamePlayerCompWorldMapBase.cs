using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompWorldMapBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompWorldMapBase, IGamePlayerWorldMapBase, IGamePlayerComp, ICustomizedProviderForBattle, IWayPointEnv, IChapterEnv, IGameEventPipeListener
{
	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompOldWorldClassicBase m_compOldWorldClassicBase;

	protected Dictionary<int, List<int>> m_worldGroupId2EventCompleteSequence = new Dictionary<int, List<int>>();

	protected List<RandomEvent> m_waitingDeleteEvents = new List<RandomEvent>();

	protected WorldMapDataContainerBase m_dcBase;

	[CompilerGenerated]
	private Action<List<RandomEvent>> _0024tNb;

	[CompilerGenerated]
	private Action<List<int>> _0024TNb;

	[CompilerGenerated]
	private Action _0024uNb;

	[CompilerGenerated]
	private Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _0024UNb;

	protected Dictionary<int, Chapter> m_chapterId2Info = new Dictionary<int, Chapter>();

	protected Dictionary<int, Dictionary<int, IPointNode>> m_worldId2Nodes = new Dictionary<int, Dictionary<int, IPointNode>>();

	private List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>> _0024vNb = new List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>();

	protected const int kStrageMazeId = 1;

	protected int ActionRandomEventTotalCountEveryday;

	private IOperateLog _0024VNb;

	public event Action<List<RandomEvent>> EventOnRandomEventDelete
	{
		[CompilerGenerated]
		add
		{
			Action<List<RandomEvent>> action = _0024tNb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<RandomEvent>> action = _0024tNb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<int>> EventOnWayPointEventUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<List<int>> action = _0024TNb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024TNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<int>> action = _0024TNb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024TNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWayPointDailyRefreshEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024uNb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024uNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024uNb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024uNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> EventOnWayPointChapterStateChange
	{
		[CompilerGenerated]
		add
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024UNb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024UNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024UNb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024UNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "WorldMap";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024sld() as WorldMapDataContainerBase;
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compRiftBase = _0024kPB()._0024ikD<IGamePlayerCompRiftBase>("Rift");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldWorldClassicBase = _0024kPB()._0024ikD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		ActionRandomEventTotalCountEveryday = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ActionEventMaxCount);
		m_compPipeBase._0024ZMD(this);
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024iUe())
			{
				if (item.Value.DailyCompleteTimes > 0)
				{
					m_dcBase._0024zdE(item.Key, 0);
				}
			}
			m_dcBase._0024WdE();
			_0024Vmc();
			if (_0024uNb != null)
			{
				_0024uNb();
			}
		};
		_0024wmc();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		_0024VNb = _0024kPB()._0024jkD().GetOperateLog();
		m_compActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_XianJian || iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1)
				{
					int p = operationalActivityParms.get_Item(0).P3;
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
					if (configDataWorldMapInfo != null)
					{
						_0024krD(p, configDataWorldMapInfo);
					}
				}
			}
		};
		return true;
	}

	public virtual void _0024AJe()
	{
		_0024omc();
		_0024nmc();
		int num = _0024JrD();
		_0024Rmc(num);
		bool flag = false;
		if (!m_compBattleBase._0024Zfd())
		{
			flag = true;
		}
		else
		{
			int num2 = m_dcBase._0024CUe();
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num2);
			flag = configDataWorldMapInfo == null || !_0024Mmc(configDataWorldMapInfo);
		}
		if (flag)
		{
			_0024Lmc();
		}
	}

	private void _0024Lmc()
	{
		int num = m_dcBase._0024CUe();
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null || configDataWorldMapInfo.Type._0024gnb())
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			if (item.Value.Type == WorldMapType.WorldMapType_Normal)
			{
				m_dcBase._0024dUe(item.Key);
				break;
			}
		}
	}

	private bool _0024mmc(ConfigDataWorldMapInfo _1)
	{
		if (_1.Type._0024gnb() || _1.ID == m_dcBase._0024CUe())
		{
			return true;
		}
		return _0024Mmc(_1);
	}

	private bool _0024Mmc(ConfigDataWorldMapInfo _1)
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (_1.Type == WorldMapType.WorldMapType_XianJian || _1.Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			OperationalActivityType operationalActivityType = _1.Type._0024Fnb();
			foreach (ILBOperationalActivityBase item in m_compActivityBase._0024cTD(operationalActivityType))
			{
				RepeatedField<ActivityParam> operationalActivityParms = item._0024ECe().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1 && operationalActivityParms.get_Item(0).P3 == _1.ID)
				{
					DateTime dateTime2 = item._0024gCe();
					if (!(dateTime >= dateTime2))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void _0024nmc()
	{
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			_0024krD(item.Key, item.Value);
		}
	}

	private void _0024Nmc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() != OperationalActivityType.OperationalActivityType_XianJian && _1._0024eCe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
		if (operationalActivityParms.Count >= 1)
		{
			int p = operationalActivityParms.get_Item(0).P3;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
			if (configDataWorldMapInfo != null)
			{
				_0024krD(p, configDataWorldMapInfo);
			}
		}
	}

	protected virtual void _0024bJe()
	{
		foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024iUe())
		{
			if (item.Value.DailyCompleteTimes > 0)
			{
				m_dcBase._0024zdE(item.Key, 0);
			}
		}
		m_dcBase._0024WdE();
		_0024Vmc();
		if (_0024uNb != null)
		{
			_0024uNb();
		}
	}

	private void _0024omc()
	{
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			if (item2.Value.PreChapter == null)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = item2.Value;
				int num = 100;
				while (configDataWayPointChapterInfo != null && num > 0)
				{
					num--;
					m_chapterId2Info.set_Item(configDataWayPointChapterInfo.ID, new Chapter(configDataWayPointChapterInfo.ID, m_dcBase, this));
					configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointChapterInfo.Next);
				}
			}
		}
		foreach (KeyValuePair<int, Chapter> item3 in m_chapterId2Info)
		{
			item3.Value._0024ofE();
			item3.Value._0024qfE((int num2, WorldChapterState worldChapterState, WorldChapterState worldChapterState2) =>
			{
				BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(num2, worldChapterState, worldChapterState2);
				_0024vNb.Add(item);
			});
		}
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		List<RandomEvent> list = m_dcBase._0024nUe();
		DateTime dateTime = _0024NJe();
		foreach (RandomEvent item in list)
		{
			if (item._0024Enb(dateTime) && (m_compBattleBase._0024gfd() != BattleType.BattleType_WayPointEvent || m_compBattleBase._0024Gfd(0) != item.WayPointId || m_compBattleBase._0024Gfd(1) != item.EventId))
			{
				m_waitingDeleteEvents.Add(item);
			}
		}
		if (m_waitingDeleteEvents.Count <= 0)
		{
			return;
		}
		foreach (RandomEvent waitingDeleteEvent in m_waitingDeleteEvents)
		{
			_0024RJe(waitingDeleteEvent.WayPointId, waitingDeleteEvent.EventId, _1: true);
		}
		m_waitingDeleteEvents.Clear();
	}

	public int _0024JrD()
	{
		return m_dcBase._0024BUe(m_dcBase._0024CUe());
	}

	public void _0024krD(int _1, ConfigDataWorldMapInfo _1)
	{
		if (_0024mmc(_1))
		{
			if (!m_worldId2Nodes.ContainsKey(_1))
			{
				_0024tmc(_1);
			}
			_0024Tmc(_1);
			_0024umc(_1);
		}
	}

	public WayPointInfo _0024KrD(int _1)
	{
		return _0024RrD(_1)?._0024aFE();
	}

	public bool _0024lrD(int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3113;
			return false;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		IPointNode pointNode = _0024RrD(wayPointId);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (pointNode._0024AFE() < WayPointState.Unlock)
		{
			_1 = 3100;
			return false;
		}
		if (pointNode._0024gFE(_1) == null)
		{
			_1 = 3113;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024LrD(int _1, int _1 = 0)
	{
		return m_dcBase._0024xdE(_1, _1);
	}

	public bool _0024BJe(int _1, int _1 = 0)
	{
		return m_dcBase._0024XdE(_1, _1);
	}

	public List<int> _0024mrD(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024wfd(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public List<int> _0024MrD(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024Yfd(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public void _0024nrD(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		if (!m_dcBase._0024kUe().ContainsKey(_1))
		{
			WorldInfo worldInfo = new WorldInfo(_1);
			worldInfo.m_playerStayWayPointId = configDataWorldMapInfo.StartWayPoint;
			m_dcBase._0024KUe(worldInfo);
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze || configDataWorldMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
		{
			m_dcBase._0024cUe(configDataWorldMapInfo.StartWayPoint);
		}
		m_dcBase._0024dUe(_1);
		if (!m_worldId2Nodes.ContainsKey(_1))
		{
			_0024tmc(_1);
		}
		_0024Tmc(_1);
		_0024umc(_1);
		if (configDataWorldMapInfo.Type._0024gnb() && m_dcBase._0024rUe(configDataWorldMapInfo.GroupId) != _1)
		{
			m_dcBase._0024RUe(configDataWorldMapInfo.GroupId, _1);
		}
	}

	public bool _0024NrD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = m_dcBase._0024rUe(_1);
		if (_1 != 0)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
			if (configDataWorldMapInfo != null && configDataWorldMapInfo.GroupId == _1)
			{
				return true;
			}
		}
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1);
		if (configDataWorldGroupInfo == null)
		{
			_1 = 3116;
			return false;
		}
		if (configDataWorldGroupInfo.Worlds.Count == 0)
		{
			_1 = 3116;
			return false;
		}
		foreach (ConfigDataWorldMapInfo world in configDataWorldGroupInfo.Worlds)
		{
			if (!world.Type._0024gnb())
			{
				_1 = 3128;
			}
			else if (m_compConditionBase._0024kkD(world.UnlockCond, out _1))
			{
				_1 = world.ID;
				return true;
			}
		}
		return false;
	}

	public void _0024orD(int _1, int _1)
	{
		m_dcBase._0024RUe(_1, _1);
		_0024nrD(_1);
	}

	public bool _0024prD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1) == null)
		{
			_1 = 3913;
			return false;
		}
		if (!m_dcBase._0024eUe(_1))
		{
			_1 = 3911;
			return false;
		}
		if (_0024qrD(_1))
		{
			_1 = 3912;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024PrD(int _1)
	{
		m_dcBase._0024gUe(_1);
	}

	public bool _0024qrD(int _1)
	{
		return m_dcBase._0024GUe(_1)?.IsRewardReceived ?? false;
	}

	public WorldInfo _0024QrD(int _1)
	{
		return m_dcBase._0024JUe(_1);
	}

	protected void _0024Omc(int _1, int _1, int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (_1)
		{
			_0024rmc(_1, _1, _1, _1);
			if (_1 != null)
			{
				m_compBattleBase._0024aFd(BattleType.BattleType_WayPointEvent, _1, _1);
			}
		}
		else
		{
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024VNb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, _1, FinishTaskResult.FinishTaskResult_Failed);
			}
			GameFunctionType gameFunctionType = _0024pmc(configDataWayPointEventInfo.EventType);
			_0024Rmc(_1);
			m_compBasicBase._0024deD(-configDataWayPointEventInfo.EnergyFail, gameFunctionType, _1: true, _1.ToString());
		}
		if (_0024cJe(_1, _1, OperationalActivityType.OperationalActivityType_StrangeMaze))
		{
			_0024VNb.OutputActivityStrangeMaze(_1, _1 ? 2 : 3, (_1 > 0) ? _1.ToString() : "");
		}
		m_compBattleBase._0024nfd();
	}

	public bool _0024cJe(int _1, int _1, OperationalActivityType _1)
	{
		IPointNode pointNode = _0024RrD(_1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024gFE(_1);
		if (pointEvent == null)
		{
			return false;
		}
		ActivityEventDecorate activityEventDecorate = pointEvent._0024XfE<ActivityEventDecorate>();
		if (activityEventDecorate == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = activityEventDecorate._0024PRc();
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		return iLBOperationalActivityBase._0024eCe() == _1;
	}

	public IEnumerable<WayPointChapterInfo> _0024CJe()
	{
		return m_dcBase._0024FUe().Values;
	}

	protected GameFunctionType _0024pmc(WayPointEventType _1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_WorldMapEvent;
		switch (_1)
		{
		case WayPointEventType.WayPointEventType_Fortuitous:
			result = GameFunctionType.GameFunctionType_WorldMapFortuitous;
			break;
		case WayPointEventType.WayPointEventType_Branch:
			result = GameFunctionType.GameFunctionType_SubTask;
			break;
		}
		return result;
	}

	public bool _0024Pmc(int _1, out int _1)
	{
		IPointNode pointNode = _0024RrD(_1);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (!pointNode._0024bFE())
		{
			if (pointNode._0024fFE())
			{
				_1 = 3119;
				return false;
			}
			_1 = 3118;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024qmc(int _1)
	{
		m_dcBase._0024cUe(_1);
	}

	public virtual bool _0024srD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		IPointNode pointNode = _0024RrD(_1);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (pointNode._0024AFE() < WayPointState.Unlock)
		{
			_1 = 3100;
			return false;
		}
		if (!_0024urD(_1, out _1))
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024gFE(_1);
		if (pointEvent == null)
		{
			_1 = 3113;
			_0024MPB("can not start point event point:{0} event:{1}", _1, _1);
			return false;
		}
		if (!pointEvent._0024SfE(out _1, _1))
		{
			ActivityEventDecorate activityEventDecorate = pointEvent._0024XfE<ActivityEventDecorate>();
			if (activityEventDecorate != null && activityEventDecorate._0024PRc()._0024eCe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				return false;
			}
			if (!pointEvent._0024TfE((byte)_1))
			{
				return false;
			}
			_1 = 0;
		}
		int num = configDataWayPointEventInfo.FirstEnergySuccess;
		if (pointEvent._0024TfE(0))
		{
			num = Math.Max(configDataWayPointEventInfo.EnergySuccess, configDataWayPointEventInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024SrD(int _1, int _1)
	{
		IPointNode pointNode = _0024RrD(_1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024gFE(_1);
		if (pointEvent == null)
		{
			return false;
		}
		OptionEventDecorate optionEventDecorate = pointEvent._0024XfE<OptionEventDecorate>();
		if (optionEventDecorate == null)
		{
			return false;
		}
		int num = optionEventDecorate._0024SRc();
		for (int i = 1; i <= num; i++)
		{
			if (pointEvent._0024SfE(out var _, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024TrD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _0024MJe(_1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataWorldMapInfo.Type != WorldMapType.WorldMapType_StrangeMaze && configDataWorldMapInfo.Type != WorldMapType.WorldMapType_XianJian && configDataWorldMapInfo.Type != WorldMapType.WorldMapType_BaoQingTian)
		{
			_1 = 3125;
			return false;
		}
		if (!_0024LrD(_1, _1))
		{
			_1 = 3124;
			return false;
		}
		if (!_0024urD(_1, out _1))
		{
			return false;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!configDataWayPointEventLogicFuncInfo.IsSweep)
		{
			_1 = 3127;
			return false;
		}
		if (!m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1))
		{
			_1 = 3126;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compBasicBase._0024bDD(configDataWayPointEventInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024urD(int _1, out int _1)
	{
		OperationalActivityType operationalActivityType = WayPointHelper._0024Gnb(_1, out _1);
		if (_1 != 0)
		{
			return false;
		}
		if (operationalActivityType != OperationalActivityType.OperationalActivityType_None && !m_compActivityBase._0024SvD(operationalActivityType, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			_1 = 6906;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024Qmc(int _1, int _1, int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		BattleType battleType = ((configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous) ? BattleType.BattleType_WayPointEvent : BattleType.BattleType_WayPointRandomEvent);
		switch (configDataWayPointEventInfo.FuncType)
		{
		case WayPointEventFuncType.WayPointEventFuncType_Dialog:
		case WayPointEventFuncType.WayPointEventFuncType_TreasureBox:
		case WayPointEventFuncType.WayPointEventFuncType_TransferWayPoint:
			_0024rmc(_1, _1, _1, null);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024VNb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishFortuitous, true);
			}
			else
			{
				_0024VNb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishScenario, true);
			}
			_0024VNb.OutputFightOperateLog(_1, battleType, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			if (_0024cJe(_1, _1, OperationalActivityType.OperationalActivityType_StrangeMaze))
			{
				_0024VNb.OutputActivityStrangeMaze(_1, 2, (_1 > 0) ? _1.ToString() : "");
			}
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Battle:
		case WayPointEventFuncType.WayPointEventFuncType_Monster:
		case WayPointEventFuncType.WayPointEventFuncType_DirectBattle:
			m_compBattleBase._0024Hfd(BattleType.BattleType_WayPointEvent, _1, _1, configDataWayPointEventInfo.BattleSceneId);
			_0024VNb.OutputFightOperateLog(_1, battleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Transfer:
			break;
		}
	}

	protected void _0024rmc(int _1, int _1, int _1, List<int> _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		int num = configDataWayPointEventInfo.EnergySuccess;
		int num2 = configDataWayPointEventInfo.PlayerExpReward;
		int num3 = configDataWayPointEventInfo.CharacterExpReward;
		IPointNode pointNode = _0024RrD(_1);
		IPointEvent pointEvent = null;
		if (pointNode != null)
		{
			pointEvent = pointNode._0024gFE(_1);
		}
		else
		{
			_0024lPB("node is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		if (!_0024LrD(_1) && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			num = configDataWayPointEventInfo.FirstEnergySuccess;
			num2 = configDataWayPointEventInfo.FirstPlayerExpReward;
			num3 = configDataWayPointEventInfo.FirstCharacterExpReward;
		}
		GameFunctionType gameFunctionType = _0024pmc(configDataWayPointEventInfo.EventType);
		m_compBasicBase._0024deD(-num, gameFunctionType, _1: true, _1.ToString());
		m_compBasicBase._0024CeD(num2, gameFunctionType, _1.ToString());
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				m_compCharacterBase._0024chD(item, num3, GameFunctionType.GameFunctionType_WorldMapEvent);
			}
		}
		if (pointEvent != null)
		{
			pointEvent._0024UfE(_1);
		}
		else
		{
			m_dcBase._0024aDE(_1);
			m_dcBase._0024ADE(_1, _1);
			if (TimesLimitEventDecorate._0024vRc(_1))
			{
				int num4 = m_dcBase._0024ZdE(_1);
				m_dcBase._0024zdE(_1, num4);
				int num5 = m_dcBase._0024YdE(_1);
				m_dcBase._0024ydE(_1, num5);
			}
			_0024lPB("pointEvent is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		_0024Rmc(_1);
		int num6 = _0024smc(_1);
		m_compPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.CompleteWayPointEvent, _1, 1, _1, num6, 0, 0, _1));
	}

	private void _0024Rmc(int _1)
	{
		IPointNode pointNode = _0024RrD(_1);
		if (pointNode != null)
		{
			int num = 20;
			IPointNode pointNode2 = pointNode;
			do
			{
				num--;
				if (pointNode2._0024bFE() && pointNode2._0024AFE() >= WayPointState.Completed)
				{
					m_dcBase._0024cUe(pointNode2.Config.ID);
					break;
				}
				pointNode2 = pointNode2._0024CFE();
			}
			while (pointNode2 != null && num > 0);
		}
		else
		{
			m_dcBase._0024cUe(_1);
		}
	}

	public virtual bool _0024vYd(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (!m_worldId2Nodes.ContainsKey(configDataWayPointChapterInfo.WorldMapID))
		{
			_0024nrD(configDataWayPointChapterInfo.WorldMapID);
		}
		_0024Omc(_1, _1, _1, _1: true, new List<int>(), null, null);
		_1 = 0;
		_1 = 0;
		return true;
	}

	public List<int> _0024dJe()
	{
		return m_dcBase._0024hUe();
	}

	public IEnumerable<int> _0024DJe(int _1)
	{
		if (m_worldGroupId2EventCompleteSequence.ContainsKey(_1))
		{
			return m_worldGroupId2EventCompleteSequence.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	private int _0024smc(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public void _0024eJe()
	{
		m_dcBase._0024jUe();
		foreach (KeyValuePair<int, WorldInfo> item in m_dcBase._0024kUe())
		{
			int startWayPoint = item.Value.m_config.StartWayPoint;
			m_dcBase._0024cUe(startWayPoint);
		}
	}

	public void _0024EJe(int _1)
	{
		WorldInfo worldInfo = m_dcBase._0024JUe(_1);
		if (worldInfo == null)
		{
			return;
		}
		m_dcBase._0024cUe(worldInfo.m_config.StartWayPoint);
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in worldInfo.m_config.ChapterId2Info)
		{
			foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
			{
				m_dcBase._0024QUe(@event.ID);
			}
		}
	}

	public void _0024fJe(int _1)
	{
		m_dcBase._0024QUe(_1);
	}

	protected void _0024Smc(int _1, bool _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		if (configDataBattleSceneInfo.BattleAchievementIds != null)
		{
			if (_1)
			{
				_1.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
			}
			else
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (!m_compBattleBase._0024ufd(battleAchievementId))
					{
						_1.Add(battleAchievementId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.BattleTreasureBoxIds == null)
		{
			return;
		}
		if (_1)
		{
			_1.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			return;
		}
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			if (!m_compBattleBase._0024Wfd(battleTreasureBoxId))
			{
				_1.Add(battleTreasureBoxId);
			}
		}
	}

	private IEnumerable<BattleType> _0024FJe()
	{
		return new List<BattleType> { BattleType.BattleType_WayPointEvent };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FJe
		return this._0024FJe();
	}

	private bool _0024gJe(BattleType _1, out int _1)
	{
		_1 = 4181;
		if (_1 == BattleType.BattleType_WayPointEvent)
		{
			OperationalActivityType operationalActivityType = WayPointHelper._0024Gnb(m_compBattleBase._0024Gfd(0), out _1);
			if (_1 != 0)
			{
				return false;
			}
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				_1 = 4181;
				return false;
			}
			int num = m_compBattleBase._0024Gfd(1);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num);
			if (configDataWayPointEventInfo != null && (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Master || configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Branch || configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous))
			{
				_1 = 0;
				return true;
			}
			return false;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gJe
		return this._0024gJe(_1, out _1);
	}

	private IEnumerable<int> _0024GJe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GJe
		return this._0024GJe(_1);
	}

	private BattleBase _0024hJe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hJe
		return this._0024hJe(_1, _1);
	}

	private void _0024HJe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HJe
		this._0024HJe(_1);
	}

	private void _0024iJe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iJe
		this._0024iJe(_1, out _1);
	}

	private BattleCamp _0024IJe(BattleType _1)
	{
		if (_1 == BattleType.BattleType_WayPointEvent)
		{
			return BattleCamp.Attack;
		}
		return BattleCamp.Invalid;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IJe
		return this._0024IJe(_1);
	}

	private bool _0024jJe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jJe
		return this._0024jJe(_1);
	}

	private bool _0024JJe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JJe
		return this._0024JJe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024kJe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kJe
		this._0024kJe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024KJe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 != BattleType.BattleType_WayPointEvent)
		{
			return;
		}
		int[] array = m_compBattleBase._0024hfd();
		if (array.Length < 2)
		{
			_0024mPB("BattleType_WayPointEvent param count invalid");
			return;
		}
		int num = array[0];
		int num2 = array[1];
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2);
		if (configDataWayPointEventInfo == null)
		{
			_0024mPB("BattleType_WayPointEvent invalid waypoint event id:{0} wayPointId:{1}", num2, num);
			return;
		}
		_1 = configDataWayPointEventInfo.BattleSceneId;
		if (configDataWayPointEventInfo.WinBuffId > 0 && _0024LrD(num2))
		{
			_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = configDataWayPointEventInfo.WinBuffId,
				SrcType = BufSrcType.WayPointEvent
			});
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KJe
		this._0024KJe(_1, ref _1, ref _1, _1);
	}

	private void _0024lJe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lJe
		this._0024lJe(_1, _1, ref _1, ref _1);
	}

	private void _0024LJe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LJe
		this._0024LJe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024mJe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mJe
		return this._0024mJe(_1);
	}

	protected void _0024tmc(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		Queue<int> queue = new Queue<int>();
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, IPointNode> dictionary = new Dictionary<int, IPointNode>();
		dictionary.set_Item(configDataWorldMapInfo.StartWayPoint, (IPointNode)new PointNode(configDataWorldMapInfo.StartWayPoint, this));
		queue.Enqueue(configDataWorldMapInfo.StartWayPoint);
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			hashSet.Add(num);
			foreach (int allLinkedPoint in dictionary.get_Item(num).Config.AllLinkedPoints)
			{
				if (!queue.Contains(allLinkedPoint) && !hashSet.Contains(allLinkedPoint))
				{
					PointNode pointNode = new PointNode(allLinkedPoint, this);
					pointNode._0024dFE(dictionary.get_Item(num));
					dictionary.get_Item(num)._0024eFE(pointNode);
					queue.Enqueue(allLinkedPoint);
					dictionary.set_Item(allLinkedPoint, (IPointNode)pointNode);
				}
			}
		}
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024hFE();
			foreach (IPointEvent item2 in item.Value._0024FFE())
			{
				item2._0024zfE((IPointEvent pointEvent) =>
				{
					if (_0024TNb != null)
					{
						_0024TNb(new List<int> { pointEvent._0024VfE().ID });
					}
				});
			}
		}
		m_worldId2Nodes.set_Item(_1, dictionary);
	}

	protected void _0024Tmc(int _1)
	{
		if (!m_worldId2Nodes.ContainsKey(_1))
		{
			return;
		}
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(_1);
		List<RandomEvent> list = m_dcBase._0024nUe();
		_0024lPB("AttachRandomEvent2Node random event count:{0}", list.Count);
		foreach (RandomEvent item in list)
		{
			if (!item._0024Enb(_0024NJe()) && dictionary.ContainsKey(item.WayPointId))
			{
				IPointEvent pointEvent = dictionary.get_Item(item.WayPointId)._0024gFE(item.EventId);
				if (pointEvent == null)
				{
					pointEvent = new RandomPointEvent(item, m_dcBase, dictionary.get_Item(item.WayPointId));
					dictionary.get_Item(item.WayPointId)._0024EFE(pointEvent);
				}
			}
		}
	}

	protected void _0024umc(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(_1);
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024cFE(_1: false);
		}
		IPointNode pointNode = dictionary.get_Item(configDataWorldMapInfo.StartWayPoint);
		if (!dictionary.ContainsKey(configDataWorldMapInfo.StartWayPoint))
		{
			_0024MPB("找不到起始路点");
			return;
		}
		pointNode._0024cFE(_1: true);
		Queue<int> queue = new Queue<int>();
		HashSet<int> hashSet = new HashSet<int>();
		queue.Enqueue(configDataWorldMapInfo.StartWayPoint);
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			hashSet.Add(num);
			foreach (int allLinkedPoint in dictionary.get_Item(num).Config.AllLinkedPoints)
			{
				if (!queue.Contains(allLinkedPoint) && !hashSet.Contains(allLinkedPoint))
				{
					WayPointState wayPointState = dictionary.get_Item(num)._0024AFE();
					dictionary.get_Item(allLinkedPoint)._0024cFE(wayPointState >= WayPointState.Completed);
					if (dictionary.ContainsKey(allLinkedPoint))
					{
						queue.Enqueue(allLinkedPoint);
						continue;
					}
					_0024MPB("World {0} dont contain point {1} prePointId:{2}", _1, allLinkedPoint, num);
				}
			}
		}
	}

	public IChapter _0024OrD(int _1)
	{
		if (m_chapterId2Info.ContainsKey(_1))
		{
			return m_chapterId2Info.get_Item(_1);
		}
		return null;
	}

	public IPointNode _0024RrD(int _1)
	{
		foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
		{
			foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
			{
				if (item.Key == _1)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public int _0024MJe(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public bool _0024rrD(int _1)
	{
		foreach (IntPair item in ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1).Progress)
		{
			if (!_0024LrD(item.Key))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024nJe(List<ConditionInfo> _1, out int _1)
	{
		return m_compConditionBase._0024kkD(_1, out _1);
	}

	public DateTime _0024NJe()
	{
		return m_compBasicBase._0024Jpd();
	}

	public DateTime _0024oJe(DateTime _1)
	{
		return m_compBasicBase._0024fDD(_1);
	}

	public IPointEvent _0024OJe(int _1)
	{
		foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
		{
			foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
			{
				IPointEvent pointEvent = item.Value._0024gFE(_1);
				if (pointEvent != null)
				{
					return pointEvent;
				}
			}
		}
		return null;
	}

	public IEventDataContainer _0024pJe()
	{
		return m_dcBase;
	}

	public ILBOperationalActivityBase _0024PJe(int _1)
	{
		return m_compActivityBase._0024eTD(_1);
	}

	public bool _0024qJe(List<ItemInfo> _1)
	{
		return m_compBagBase._0024ucD(_1);
	}

	public void _0024QJe(int _1, List<ItemInfo> _1)
	{
		m_compBagBase._0024rcD(_1, GameFunctionType.GameFunctionType_WorldMapEvent, _1.ToString());
	}

	protected void _0024Umc()
	{
		if (!m_compOldWorldClassicBase._0024lxD())
		{
			return;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (RandomEvent item in m_dcBase._0024nUe().ToList())
		{
			if (!item._0024fnb(dateTime) && !item._0024Enb(dateTime))
			{
				int eventId = item.EventId;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(eventId);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = item.WayPointId;
					m_dcBase._0024MUe(wayPointId, eventId);
					_0024RrD(wayPointId)?._0024GFE(eventId);
					m_dcBase._0024dDE(wayPointId, eventId);
					_0024lPB("[OldWorldClassic] force remove EventId:{0} wayPointId:{1}", eventId, wayPointId);
				}
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CompleteWayPointEvent,
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.RiftSectionPass,
			GameEventIdDefine.SelectCard,
			GameEventIdDefine.CompleteMission,
			GameEventIdDefine.CampDialogComplete,
			GameEventIdDefine.ChasmGlobalEventListUpdate
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.SelectCard:
		case GameEventIdDefine.CompleteMission:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.CampDialogComplete:
		case GameEventIdDefine.ChasmGlobalEventListUpdate:
			foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
			{
				foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
				{
					item.Value._0024iFE();
					item.Value._0024HFE();
				}
			}
			foreach (KeyValuePair<int, Chapter> item2 in m_chapterId2Info)
			{
				item2.Value._0024PfE();
			}
			if (_0024vNb.Count > 0)
			{
				if (_0024UNb != null)
				{
					_0024UNb(_0024vNb);
				}
				_0024vNb.Clear();
			}
			if (_1.m_eventId == GameEventIdDefine.PlayerLevelUp)
			{
				_0024Umc();
			}
			break;
		}
	}

	private void _0024vmc(int _1, WorldChapterState _1, WorldChapterState _1)
	{
		BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(_1, _1, _1);
		_0024vNb.Add(item);
	}

	public bool _0024UrD(IDictionary<int, int> _1, out int _1)
	{
		if (_1.Count == 0)
		{
			_1 = -41;
			return false;
		}
		if (_1.Distinct().Count() != Enumerable.Count(_1))
		{
			_1 = int.MinValue;
		}
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => _0024RrD(keyValuePair.Key)).Any((IPointNode pointNode) => pointNode == null))
		{
			_1 = 3103;
			return false;
		}
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => _0024RrD(keyValuePair.Key)._0024gFE(keyValuePair.Value)).Any((IPointEvent pointEvent) => pointEvent == null))
		{
			_1 = 3113;
			return false;
		}
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Any((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous))
		{
			_1 = 3103;
			return false;
		}
		int num = _1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Sum((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EnergySuccess);
		if (!m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		int num2 = m_compBasicBase._0024VdD();
		int canSweepLevel = ConfigDataLoader.Instance.GetConfigDataRandomEventSweepRuleInfo(num2).SweepLevel;
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Any((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataWayPointEventInfo.BattleSceneId).DefaultNpcLevel > canSweepLevel))
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024Vmc()
	{
		foreach (KeyValuePair<int, ConfigDataStrangeMazeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStrangeMazeInfo())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024eTD(item.Value.ActivityId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(_0024NJe()))
			{
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, item.Value.KeyItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024QcD(bagItem, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	public bool _0024rJe(int _1, out int _1)
	{
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1);
		if (configDataWorldGroupInfo == null)
		{
			_1 = 4002;
			return false;
		}
		foreach (ConfigDataWorldMapInfo world in configDataWorldGroupInfo.Worlds)
		{
			m_dcBase._0024LUe(world.ID);
			m_dcBase._0024lUe(world.ID);
			foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(world.ID).ChapterId2Info)
			{
				foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
				{
					m_dcBase._0024QUe(@event.ID);
				}
			}
		}
		_1 = 0;
		return true;
	}

	private void _0024wmc()
	{
		List<RandomEvent> expireEvents = new List<RandomEvent>();
		m_dcBase._0024nUe().ForEach((RandomEvent randomEvent) =>
		{
			if (randomEvent._0024Enb(_0024NJe()))
			{
				expireEvents.Add(randomEvent);
			}
		});
		expireEvents.ForEach((RandomEvent randomEvent) =>
		{
			m_dcBase._0024dDE(randomEvent.WayPointId, randomEvent.EventId);
			_0024lPB("{0} ClearExpireRandomEvent event expire waypointId:{1} eventId:{2}", m_compBasicBase._0024PeD(), randomEvent.WayPointId, randomEvent.EventId);
		});
	}

	public void _0024RJe(int _1, int _1, bool _1 = false)
	{
		foreach (KeyValuePair<int, ConfigDataTreasureEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTreasureEventInfo())
		{
			if (item.Value.EventIds.Contains(_1))
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				m_compBagBase._0024ocD(configDataItemInfo.ItemType, item.Key, 1, GameFunctionType.GameFunctionType_WorldMapFortuitous);
			}
		}
		RandomEvent randomEvent = m_dcBase._0024MUe(_1, _1);
		_0024RrD(_1)?._0024GFE(_1);
		m_dcBase._0024dDE(_1, _1);
		if (randomEvent != null)
		{
			if (_0024tNb != null)
			{
				_0024tNb(new List<RandomEvent> { randomEvent });
			}
		}
		else
		{
			_0024MPB("OnRandomEventComplete event is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		_0024VNb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, _1, (!_1) ? FinishTaskResult.FinishTaskResult_Succ : FinishTaskResult.FinishTaskResult_TimeOutMiss);
	}

	public void _0024trD(RandomEvent _1)
	{
		if (_1 == null)
		{
			_0024MPB("random event is null");
			return;
		}
		IPointNode pointNode = _0024RrD(_1.WayPointId);
		if (pointNode == null)
		{
			_0024MPB("WayPointNode is null:" + _1.WayPointId);
			return;
		}
		IPointEvent pointEvent = new RandomPointEvent(_1, m_dcBase, pointNode);
		pointNode._0024EFE(pointEvent);
		m_dcBase._0024mUe(_1);
	}

	public void _0024sJe()
	{
		m_dcBase._0024NUe();
	}

	public WayPointNode _0024SJe(int _1)
	{
		int num = _0024MJe(_1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null)
		{
			return null;
		}
		WayPointNode wayPointNode = new WayPointNode
		{
			WayPointId = configDataWorldMapInfo.StartWayPoint
		};
		if (_1 == configDataWorldMapInfo.StartWayPoint)
		{
			return wayPointNode;
		}
		Dictionary<int, WayPointNode> dictionary = new Dictionary<int, WayPointNode>();
		Queue<int> queue = new Queue<int>();
		queue.Enqueue(configDataWorldMapInfo.StartWayPoint);
		dictionary.set_Item(configDataWorldMapInfo.StartWayPoint, wayPointNode);
		List<int> list = new List<int>();
		while (queue.Count > 0)
		{
			int num2 = queue.Dequeue();
			list.Add(num2);
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num2);
			if (configDataWayPointInfo == null)
			{
				break;
			}
			foreach (int allLinkedPoint in configDataWayPointInfo.AllLinkedPoints)
			{
				if (queue.Contains(allLinkedPoint) || list.Contains(allLinkedPoint))
				{
					continue;
				}
				dictionary.set_Item(allLinkedPoint, new WayPointNode
				{
					WayPointId = allLinkedPoint,
					PrevNode = dictionary.get_Item(num2)
				});
				if (allLinkedPoint == _1)
				{
					WayPointNode wayPointNode2 = dictionary.get_Item(allLinkedPoint);
					while (wayPointNode2.PrevNode != null)
					{
						wayPointNode2.PrevNode.NextNode = wayPointNode2;
						wayPointNode2 = wayPointNode2.PrevNode;
					}
					return wayPointNode2;
				}
				queue.Enqueue(allLinkedPoint);
			}
		}
		return null;
	}
}

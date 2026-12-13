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
	private Action<List<RandomEvent>> _0024PQb;

	[CompilerGenerated]
	private Action<List<int>> _0024qQb;

	[CompilerGenerated]
	private Action _0024QQb;

	[CompilerGenerated]
	private Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _0024rQb;

	protected Dictionary<int, Chapter> m_chapterId2Info = new Dictionary<int, Chapter>();

	protected Dictionary<int, Dictionary<int, IPointNode>> m_worldId2Nodes = new Dictionary<int, Dictionary<int, IPointNode>>();

	private List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>> _0024RQb = new List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>();

	protected const int kStrageMazeId = 1;

	protected int ActionRandomEventTotalCountEveryday;

	private IOperateLog _0024sQb;

	public event Action<List<RandomEvent>> EventOnRandomEventDelete
	{
		[CompilerGenerated]
		add
		{
			Action<List<RandomEvent>> action = _0024PQb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<RandomEvent>> action = _0024PQb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<int>> EventOnWayPointEventUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<List<int>> action = _0024qQb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<int>> action = _0024qQb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWayPointDailyRefreshEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024QQb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024QQb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> EventOnWayPointChapterStateChange
	{
		[CompilerGenerated]
		add
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024rQb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024rQb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rQb, value2, action2);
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
		m_dcBase = _0024fQB()._0024vPd() as WorldMapDataContainerBase;
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compRiftBase = _0024fQB()._0024ypD<IGamePlayerCompRiftBase>("Rift");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldWorldClassicBase = _0024fQB()._0024ypD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		ActionRandomEventTotalCountEveryday = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ActionEventMaxCount);
		m_compPipeBase._0024PsD(this);
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024cbE())
			{
				if (item.Value.DailyCompleteTimes > 0)
				{
					m_dcBase._0024PKE(item.Key, 0);
				}
			}
			m_dcBase._0024nKE();
			_0024Nqc();
			if (_0024QQb != null)
			{
				_0024QQb();
			}
		};
		_0024oqc();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		_0024sQb = _0024fQB()._0024zpD().GetOperateLog();
		m_compActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_XianJian || iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1)
				{
					int p = operationalActivityParms.get_Item(0).P3;
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
					if (configDataWorldMapInfo != null)
					{
						_0024BWD(p, configDataWorldMapInfo);
					}
				}
			}
		};
		return true;
	}

	public virtual void _0024UPe()
	{
		_0024gqc();
		_0024fqc();
		int num = _0024bWD();
		_0024Jqc(num);
		bool flag = false;
		if (!m_compBattleBase._0024ckd())
		{
			flag = true;
		}
		else
		{
			int num2 = m_dcBase._0024WAE();
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num2);
			flag = configDataWorldMapInfo == null || !_0024Eqc(configDataWorldMapInfo);
		}
		if (flag)
		{
			_0024Dqc();
		}
	}

	private void _0024Dqc()
	{
		int num = m_dcBase._0024WAE();
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null || configDataWorldMapInfo.Type._0024Jnb())
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			if (item.Value.Type == WorldMapType.WorldMapType_Normal)
			{
				m_dcBase._0024xAE(item.Key);
				break;
			}
		}
	}

	private bool _0024eqc(ConfigDataWorldMapInfo _1)
	{
		if (_1.Type._0024Jnb() || _1.ID == m_dcBase._0024WAE())
		{
			return true;
		}
		return _0024Eqc(_1);
	}

	private bool _0024Eqc(ConfigDataWorldMapInfo _1)
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (_1.Type == WorldMapType.WorldMapType_XianJian || _1.Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			OperationalActivityType operationalActivityType = _1.Type._0024jnb();
			foreach (ILBOperationalActivityBase item in m_compActivityBase._0024TYD(operationalActivityType))
			{
				RepeatedField<ActivityParam> operationalActivityParms = item._0024QIe().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1 && operationalActivityParms.get_Item(0).P3 == _1.ID)
				{
					DateTime dateTime2 = item._0024sIe();
					if (!(dateTime >= dateTime2))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void _0024fqc()
	{
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			_0024BWD(item.Key, item.Value);
		}
	}

	private void _0024Fqc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() != OperationalActivityType.OperationalActivityType_XianJian && _1._0024qIe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		if (operationalActivityParms.Count >= 1)
		{
			int p = operationalActivityParms.get_Item(0).P3;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
			if (configDataWorldMapInfo != null)
			{
				_0024BWD(p, configDataWorldMapInfo);
			}
		}
	}

	protected virtual void _0024vPe()
	{
		foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024cbE())
		{
			if (item.Value.DailyCompleteTimes > 0)
			{
				m_dcBase._0024PKE(item.Key, 0);
			}
		}
		m_dcBase._0024nKE();
		_0024Nqc();
		if (_0024QQb != null)
		{
			_0024QQb();
		}
	}

	private void _0024gqc()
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
			item3.Value._0024EME();
			item3.Value._0024GME((int num2, WorldChapterState worldChapterState, WorldChapterState worldChapterState2) =>
			{
				BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(num2, worldChapterState, worldChapterState2);
				_0024RQb.Add(item);
			});
		}
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		List<RandomEvent> list = m_dcBase._0024hbE();
		DateTime dateTime = _0024Hqe();
		foreach (RandomEvent item in list)
		{
			if (item._0024inb(dateTime) && (m_compBattleBase._0024iJd() != BattleType.BattleType_WayPointEvent || m_compBattleBase._0024IJd(0) != item.WayPointId || m_compBattleBase._0024IJd(1) != item.EventId))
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
			_0024Lqe(waitingDeleteEvent.WayPointId, waitingDeleteEvent.EventId, _1: true);
		}
		m_waitingDeleteEvents.Clear();
	}

	public int _0024bWD()
	{
		return m_dcBase._0024VAE(m_dcBase._0024WAE());
	}

	public void _0024BWD(int _1, ConfigDataWorldMapInfo _1)
	{
		if (_0024eqc(_1))
		{
			if (!m_worldId2Nodes.ContainsKey(_1))
			{
				_0024lqc(_1);
			}
			_0024Lqc(_1);
			_0024mqc(_1);
		}
	}

	public WayPointInfo _0024cWD(int _1)
	{
		return _0024jWD(_1)?._0024QME();
	}

	public bool _0024CWD(int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3113;
			return false;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		IPointNode pointNode = _0024jWD(wayPointId);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (pointNode._0024rME() < WayPointState.Unlock)
		{
			_1 = 3100;
			return false;
		}
		if (pointNode._0024WME(_1) == null)
		{
			_1 = 3113;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024dWD(int _1, int _1 = 0)
	{
		return m_dcBase._0024NKE(_1, _1);
	}

	public bool _0024VPe(int _1, int _1 = 0)
	{
		return m_dcBase._0024oKE(_1, _1);
	}

	public List<int> _0024DWD(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024yJd(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public List<int> _0024eWD(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024bkd(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public void _0024EWD(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		if (!m_dcBase._0024ebE().ContainsKey(_1))
		{
			WorldInfo worldInfo = new WorldInfo(_1);
			worldInfo.m_playerStayWayPointId = configDataWorldMapInfo.StartWayPoint;
			m_dcBase._0024EbE(worldInfo);
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze || configDataWorldMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
		{
			m_dcBase._0024wAE(configDataWorldMapInfo.StartWayPoint);
		}
		m_dcBase._0024xAE(_1);
		if (!m_worldId2Nodes.ContainsKey(_1))
		{
			_0024lqc(_1);
		}
		_0024Lqc(_1);
		_0024mqc(_1);
		if (configDataWorldMapInfo.Type._0024Jnb() && m_dcBase._0024lbE(configDataWorldMapInfo.GroupId) != _1)
		{
			m_dcBase._0024LbE(configDataWorldMapInfo.GroupId, _1);
		}
	}

	public bool _0024fWD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = m_dcBase._0024lbE(_1);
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
			if (!world.Type._0024Jnb())
			{
				_1 = 3128;
			}
			else if (m_compConditionBase._0024aPD(world.UnlockCond, out _1))
			{
				_1 = world.ID;
				return true;
			}
		}
		return false;
	}

	public void _0024FWD(int _1, int _1)
	{
		m_dcBase._0024LbE(_1, _1);
		_0024EWD(_1);
	}

	public bool _0024GWD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1) == null)
		{
			_1 = 3913;
			return false;
		}
		if (!m_dcBase._0024yAE(_1))
		{
			_1 = 3911;
			return false;
		}
		if (_0024HWD(_1))
		{
			_1 = 3912;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024hWD(int _1)
	{
		m_dcBase._0024abE(_1);
	}

	public bool _0024HWD(int _1)
	{
		return m_dcBase._0024AbE(_1)?.IsRewardReceived ?? false;
	}

	public WorldInfo _0024iWD(int _1)
	{
		return m_dcBase._0024DbE(_1);
	}

	protected void _0024Gqc(int _1, int _1, int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (_1)
		{
			_0024jqc(_1, _1, _1, _1);
			if (_1 != null)
			{
				m_compBattleBase._0024Ckd(BattleType.BattleType_WayPointEvent, _1, _1);
			}
		}
		else
		{
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024sQb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, _1, FinishTaskResult.FinishTaskResult_Failed);
			}
			GameFunctionType gameFunctionType = _0024hqc(configDataWayPointEventInfo.EventType);
			_0024Jqc(_1);
			m_compBasicBase._0024BjD(-configDataWayPointEventInfo.EnergyFail, gameFunctionType, _1: true, _1.ToString());
		}
		if (_0024wPe(_1, _1, OperationalActivityType.OperationalActivityType_StrangeMaze))
		{
			_0024sQb.OutputActivityStrangeMaze(_1, _1 ? 2 : 3, (_1 > 0) ? _1.ToString() : "");
		}
		m_compBattleBase._0024pJd();
	}

	public bool _0024wPe(int _1, int _1, OperationalActivityType _1)
	{
		IPointNode pointNode = _0024jWD(_1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024WME(_1);
		if (pointEvent == null)
		{
			return false;
		}
		ActivityEventDecorate activityEventDecorate = pointEvent._0024oME<ActivityEventDecorate>();
		if (activityEventDecorate == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = activityEventDecorate._0024Lwc();
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		return iLBOperationalActivityBase._0024qIe() == _1;
	}

	public IEnumerable<WayPointChapterInfo> _0024WPe()
	{
		return m_dcBase._0024ZAE().Values;
	}

	protected GameFunctionType _0024hqc(WayPointEventType _1)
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

	public bool _0024Hqc(int _1, out int _1)
	{
		IPointNode pointNode = _0024jWD(_1);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (!pointNode._0024RME())
		{
			if (pointNode._0024VME())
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

	protected void _0024iqc(int _1)
	{
		m_dcBase._0024wAE(_1);
	}

	public virtual bool _0024JWD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		IPointNode pointNode = _0024jWD(_1);
		if (pointNode == null)
		{
			_1 = 3103;
			return false;
		}
		if (pointNode._0024rME() < WayPointState.Unlock)
		{
			_1 = 3100;
			return false;
		}
		if (!_0024LWD(_1, out _1))
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024WME(_1);
		if (pointEvent == null)
		{
			_1 = 3113;
			_0024HQB("can not start point event point:{0} event:{1}", _1, _1);
			return false;
		}
		if (!pointEvent._0024jME(out _1, _1))
		{
			ActivityEventDecorate activityEventDecorate = pointEvent._0024oME<ActivityEventDecorate>();
			if (activityEventDecorate != null && activityEventDecorate._0024Lwc()._0024qIe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				return false;
			}
			if (!pointEvent._0024kME((byte)_1))
			{
				return false;
			}
			_1 = 0;
		}
		int num = configDataWayPointEventInfo.FirstEnergySuccess;
		if (pointEvent._0024kME(0))
		{
			num = Math.Max(configDataWayPointEventInfo.EnergySuccess, configDataWayPointEventInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024kWD(int _1, int _1)
	{
		IPointNode pointNode = _0024jWD(_1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024WME(_1);
		if (pointEvent == null)
		{
			return false;
		}
		OptionEventDecorate optionEventDecorate = pointEvent._0024oME<OptionEventDecorate>();
		if (optionEventDecorate == null)
		{
			return false;
		}
		int num = optionEventDecorate._0024Owc();
		for (int i = 1; i <= num; i++)
		{
			if (pointEvent._0024jME(out var _, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024lWD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _0024Gqe(_1);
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
		if (!_0024dWD(_1, _1))
		{
			_1 = 3124;
			return false;
		}
		if (!_0024LWD(_1, out _1))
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
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1))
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
		if (!m_compBasicBase._0024ZiD(configDataWayPointEventInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024LWD(int _1, out int _1)
	{
		OperationalActivityType operationalActivityType = WayPointHelper._0024knb(_1, out _1);
		if (_1 != 0)
		{
			return false;
		}
		if (operationalActivityType != OperationalActivityType.OperationalActivityType_None && !m_compActivityBase._0024kAe(operationalActivityType, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			_1 = 6906;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024Iqc(int _1, int _1, int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		BattleType battleType = ((configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous) ? BattleType.BattleType_WayPointEvent : BattleType.BattleType_WayPointRandomEvent);
		switch (configDataWayPointEventInfo.FuncType)
		{
		case WayPointEventFuncType.WayPointEventFuncType_Dialog:
		case WayPointEventFuncType.WayPointEventFuncType_TreasureBox:
		case WayPointEventFuncType.WayPointEventFuncType_TransferWayPoint:
			_0024jqc(_1, _1, _1, null);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024sQb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishFortuitous, true);
			}
			else
			{
				_0024sQb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishScenario, true);
			}
			_0024sQb.OutputFightOperateLog(_1, battleType, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			if (_0024wPe(_1, _1, OperationalActivityType.OperationalActivityType_StrangeMaze))
			{
				_0024sQb.OutputActivityStrangeMaze(_1, 2, (_1 > 0) ? _1.ToString() : "");
			}
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Battle:
		case WayPointEventFuncType.WayPointEventFuncType_Monster:
		case WayPointEventFuncType.WayPointEventFuncType_DirectBattle:
			m_compBattleBase._0024JJd(BattleType.BattleType_WayPointEvent, _1, _1, configDataWayPointEventInfo.BattleSceneId);
			_0024sQb.OutputFightOperateLog(_1, battleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Transfer:
			break;
		}
	}

	protected void _0024jqc(int _1, int _1, int _1, List<int> _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		int num = configDataWayPointEventInfo.EnergySuccess;
		int num2 = configDataWayPointEventInfo.PlayerExpReward;
		int num3 = configDataWayPointEventInfo.CharacterExpReward;
		IPointNode pointNode = _0024jWD(_1);
		IPointEvent pointEvent = null;
		if (pointNode != null)
		{
			pointEvent = pointNode._0024WME(_1);
		}
		else
		{
			_0024gQB("node is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		if (!_0024dWD(_1) && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			num = configDataWayPointEventInfo.FirstEnergySuccess;
			num2 = configDataWayPointEventInfo.FirstPlayerExpReward;
			num3 = configDataWayPointEventInfo.FirstCharacterExpReward;
		}
		GameFunctionType gameFunctionType = _0024hqc(configDataWayPointEventInfo.EventType);
		m_compBasicBase._0024BjD(-num, gameFunctionType, _1: true, _1.ToString());
		m_compBasicBase._0024bjD(num2, gameFunctionType, _1.ToString());
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				m_compCharacterBase._0024smD(item, num3, GameFunctionType.GameFunctionType_WorldMapEvent);
			}
		}
		if (pointEvent != null)
		{
			pointEvent._0024lME(_1);
		}
		else
		{
			m_dcBase._0024QKE(_1);
			m_dcBase._0024rKE(_1, _1);
			if (TimesLimitEventDecorate._0024rwc(_1))
			{
				int num4 = m_dcBase._0024qKE(_1);
				m_dcBase._0024PKE(_1, num4);
				int num5 = m_dcBase._0024pKE(_1);
				m_dcBase._0024OKE(_1, num5);
			}
			_0024gQB("pointEvent is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		_0024Jqc(_1);
		int num6 = _0024kqc(_1);
		m_compPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.CompleteWayPointEvent, _1, 1, _1, num6, 0, 0, _1));
	}

	private void _0024Jqc(int _1)
	{
		IPointNode pointNode = _0024jWD(_1);
		if (pointNode != null)
		{
			int num = 20;
			IPointNode pointNode2 = pointNode;
			do
			{
				num--;
				if (pointNode2._0024RME() && pointNode2._0024rME() >= WayPointState.Completed)
				{
					m_dcBase._0024wAE(pointNode2.Config.ID);
					break;
				}
				pointNode2 = pointNode2._0024tME();
			}
			while (pointNode2 != null && num > 0);
		}
		else
		{
			m_dcBase._0024wAE(_1);
		}
	}

	public virtual bool _0024SDD(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (!m_worldId2Nodes.ContainsKey(configDataWayPointChapterInfo.WorldMapID))
		{
			_0024EWD(configDataWayPointChapterInfo.WorldMapID);
		}
		_0024Gqc(_1, _1, _1, _1: true, new List<int>(), null, null);
		_1 = 0;
		_1 = 0;
		return true;
	}

	public List<int> _0024xPe()
	{
		return m_dcBase._0024bbE();
	}

	public IEnumerable<int> _0024XPe(int _1)
	{
		if (m_worldGroupId2EventCompleteSequence.ContainsKey(_1))
		{
			return m_worldGroupId2EventCompleteSequence.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	private int _0024kqc(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public void _0024yPe()
	{
		m_dcBase._0024dbE();
		foreach (KeyValuePair<int, WorldInfo> item in m_dcBase._0024ebE())
		{
			int startWayPoint = item.Value.m_config.StartWayPoint;
			m_dcBase._0024wAE(startWayPoint);
		}
	}

	public void _0024YPe(int _1)
	{
		WorldInfo worldInfo = m_dcBase._0024DbE(_1);
		if (worldInfo == null)
		{
			return;
		}
		m_dcBase._0024wAE(worldInfo.m_config.StartWayPoint);
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in worldInfo.m_config.ChapterId2Info)
		{
			foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
			{
				m_dcBase._0024KbE(@event.ID);
			}
		}
	}

	public void _0024zPe(int _1)
	{
		m_dcBase._0024KbE(_1);
	}

	protected void _0024Kqc(int _1, bool _1, out List<int> _1, out List<int> _1)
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
					if (!m_compBattleBase._0024wJd(battleAchievementId))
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
			if (!m_compBattleBase._0024YJd(battleTreasureBoxId))
			{
				_1.Add(battleTreasureBoxId);
			}
		}
	}

	private IEnumerable<BattleType> _0024ZPe()
	{
		return new List<BattleType> { BattleType.BattleType_WayPointEvent };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZPe
		return this._0024ZPe();
	}

	private bool _0024aqe(BattleType _1, out int _1)
	{
		_1 = 4181;
		if (_1 == BattleType.BattleType_WayPointEvent)
		{
			OperationalActivityType operationalActivityType = WayPointHelper._0024knb(m_compBattleBase._0024IJd(0), out _1);
			if (_1 != 0)
			{
				return false;
			}
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				_1 = 4181;
				return false;
			}
			int num = m_compBattleBase._0024IJd(1);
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

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aqe
		return this._0024aqe(_1, out _1);
	}

	private IEnumerable<int> _0024Aqe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Aqe
		return this._0024Aqe(_1);
	}

	private BattleBase _0024bqe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bqe
		return this._0024bqe(_1, _1);
	}

	private void _0024Bqe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bqe
		this._0024Bqe(_1);
	}

	private void _0024cqe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cqe
		this._0024cqe(_1, out _1);
	}

	private BattleCamp _0024Cqe(BattleType _1)
	{
		if (_1 == BattleType.BattleType_WayPointEvent)
		{
			return BattleCamp.Attack;
		}
		return BattleCamp.Invalid;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cqe
		return this._0024Cqe(_1);
	}

	private bool _0024dqe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dqe
		return this._0024dqe(_1);
	}

	private bool _0024Dqe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dqe
		return this._0024Dqe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024eqe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eqe
		this._0024eqe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Eqe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 != BattleType.BattleType_WayPointEvent)
		{
			return;
		}
		int[] array = m_compBattleBase._0024jJd();
		if (array.Length < 2)
		{
			_0024hQB("BattleType_WayPointEvent param count invalid");
			return;
		}
		int num = array[0];
		int num2 = array[1];
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2);
		if (configDataWayPointEventInfo == null)
		{
			_0024hQB("BattleType_WayPointEvent invalid waypoint event id:{0} wayPointId:{1}", num2, num);
			return;
		}
		_1 = configDataWayPointEventInfo.BattleSceneId;
		if (configDataWayPointEventInfo.WinBuffId > 0 && _0024dWD(num2))
		{
			_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = configDataWayPointEventInfo.WinBuffId,
				SrcType = BufSrcType.WayPointEvent
			});
		}
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eqe
		this._0024Eqe(_1, ref _1, ref _1, _1);
	}

	private void _0024fqe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fqe
		this._0024fqe(_1, _1, ref _1, ref _1);
	}

	private void _0024Fqe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fqe
		this._0024Fqe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024gqe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gqe
		return this._0024gqe(_1);
	}

	protected void _0024lqc(int _1)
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
					pointNode._0024TME(dictionary.get_Item(num));
					dictionary.get_Item(num)._0024UME(pointNode);
					queue.Enqueue(allLinkedPoint);
					dictionary.set_Item(allLinkedPoint, (IPointNode)pointNode);
				}
			}
		}
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024XME();
			foreach (IPointEvent item2 in item.Value._0024wME())
			{
				item2._0024PME((IPointEvent pointEvent) =>
				{
					if (_0024qQb != null)
					{
						_0024qQb(new List<int> { pointEvent._0024mME().ID });
					}
				});
			}
		}
		m_worldId2Nodes.set_Item(_1, dictionary);
	}

	protected void _0024Lqc(int _1)
	{
		if (!m_worldId2Nodes.ContainsKey(_1))
		{
			return;
		}
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(_1);
		List<RandomEvent> list = m_dcBase._0024hbE();
		_0024gQB("AttachRandomEvent2Node random event count:{0}", list.Count);
		foreach (RandomEvent item in list)
		{
			if (!item._0024inb(_0024Hqe()) && dictionary.ContainsKey(item.WayPointId))
			{
				IPointEvent pointEvent = dictionary.get_Item(item.WayPointId)._0024WME(item.EventId);
				if (pointEvent == null)
				{
					pointEvent = new RandomPointEvent(item, m_dcBase, dictionary.get_Item(item.WayPointId));
					dictionary.get_Item(item.WayPointId)._0024vME(pointEvent);
				}
			}
		}
	}

	protected void _0024mqc(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(_1);
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024SME(_1: false);
		}
		IPointNode pointNode = dictionary.get_Item(configDataWorldMapInfo.StartWayPoint);
		if (!dictionary.ContainsKey(configDataWorldMapInfo.StartWayPoint))
		{
			_0024HQB("找不到起始路点");
			return;
		}
		pointNode._0024SME(_1: true);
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
					WayPointState wayPointState = dictionary.get_Item(num)._0024rME();
					dictionary.get_Item(allLinkedPoint)._0024SME(wayPointState >= WayPointState.Completed);
					if (dictionary.ContainsKey(allLinkedPoint))
					{
						queue.Enqueue(allLinkedPoint);
						continue;
					}
					_0024HQB("World {0} dont contain point {1} prePointId:{2}", _1, allLinkedPoint, num);
				}
			}
		}
	}

	public IChapter _0024gWD(int _1)
	{
		if (m_chapterId2Info.ContainsKey(_1))
		{
			return m_chapterId2Info.get_Item(_1);
		}
		return null;
	}

	public IPointNode _0024jWD(int _1)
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

	public int _0024Gqe(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public bool _0024IWD(int _1)
	{
		foreach (IntPair item in ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1).Progress)
		{
			if (!_0024dWD(item.Key))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024hqe(List<ConditionInfo> _1, out int _1)
	{
		return m_compConditionBase._0024aPD(_1, out _1);
	}

	public DateTime _0024Hqe()
	{
		return m_compBasicBase._0024NTd();
	}

	public DateTime _0024iqe(DateTime _1)
	{
		return m_compBasicBase._0024DID(_1);
	}

	public IPointEvent _0024Iqe(int _1)
	{
		foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
		{
			foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
			{
				IPointEvent pointEvent = item.Value._0024WME(_1);
				if (pointEvent != null)
				{
					return pointEvent;
				}
			}
		}
		return null;
	}

	public IEventDataContainer _0024jqe()
	{
		return m_dcBase;
	}

	public ILBOperationalActivityBase _0024Jqe(int _1)
	{
		return m_compActivityBase._0024VYD(_1);
	}

	public bool _0024kqe(List<ItemInfo> _1)
	{
		return m_compBagBase._0024ShD(_1);
	}

	public void _0024Kqe(int _1, List<ItemInfo> _1)
	{
		m_compBagBase._0024PhD(_1, GameFunctionType.GameFunctionType_WorldMapEvent, _1.ToString());
	}

	protected void _0024Mqc()
	{
		if (!m_compOldWorldClassicBase._0024jCe())
		{
			return;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		foreach (RandomEvent item in m_dcBase._0024hbE().ToList())
		{
			if (!item._0024Inb(dateTime) && !item._0024inb(dateTime))
			{
				int eventId = item.EventId;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(eventId);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = item.WayPointId;
					m_dcBase._0024GbE(wayPointId, eventId);
					_0024jWD(wayPointId)?._0024xME(eventId);
					m_dcBase._0024TKE(wayPointId, eventId);
					_0024gQB("[OldWorldClassic] force remove EventId:{0} wayPointId:{1}", eventId, wayPointId);
				}
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
					item.Value._0024YME();
					item.Value._0024yME();
				}
			}
			foreach (KeyValuePair<int, Chapter> item2 in m_chapterId2Info)
			{
				item2.Value._0024gME();
			}
			if (_0024RQb.Count > 0)
			{
				if (_0024rQb != null)
				{
					_0024rQb(_0024RQb);
				}
				_0024RQb.Clear();
			}
			if (_1.m_eventId == GameEventIdDefine.PlayerLevelUp)
			{
				_0024Mqc();
			}
			break;
		}
	}

	private void _0024nqc(int _1, WorldChapterState _1, WorldChapterState _1)
	{
		BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(_1, _1, _1);
		_0024RQb.Add(item);
	}

	public bool _0024mWD(IDictionary<int, int> _1, out int _1)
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
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => _0024jWD(keyValuePair.Key)).Any((IPointNode pointNode) => pointNode == null))
		{
			_1 = 3103;
			return false;
		}
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => _0024jWD(keyValuePair.Key)._0024WME(keyValuePair.Value)).Any((IPointEvent pointEvent) => pointEvent == null))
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
		if (!m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		int num2 = m_compBasicBase._0024uiD();
		int canSweepLevel = ConfigDataLoader.Instance.GetConfigDataRandomEventSweepRuleInfo(num2).SweepLevel;
		if (_1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Any((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataWayPointEventInfo.BattleSceneId).DefaultNpcLevel > canSweepLevel))
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024Nqc()
	{
		foreach (KeyValuePair<int, ConfigDataStrangeMazeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStrangeMazeInfo())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024VYD(item.Value.ActivityId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(_0024Hqe()))
			{
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, item.Value.KeyItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024phD(bagItem, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	public bool _0024lqe(int _1, out int _1)
	{
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(_1);
		if (configDataWorldGroupInfo == null)
		{
			_1 = 4002;
			return false;
		}
		foreach (ConfigDataWorldMapInfo world in configDataWorldGroupInfo.Worlds)
		{
			m_dcBase._0024FbE(world.ID);
			m_dcBase._0024fbE(world.ID);
			foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(world.ID).ChapterId2Info)
			{
				foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
				{
					m_dcBase._0024KbE(@event.ID);
				}
			}
		}
		_1 = 0;
		return true;
	}

	private void _0024oqc()
	{
		List<RandomEvent> expireEvents = new List<RandomEvent>();
		m_dcBase._0024hbE().ForEach((RandomEvent randomEvent) =>
		{
			if (randomEvent._0024inb(_0024Hqe()))
			{
				expireEvents.Add(randomEvent);
			}
		});
		expireEvents.ForEach((RandomEvent randomEvent) =>
		{
			m_dcBase._0024TKE(randomEvent.WayPointId, randomEvent.EventId);
			_0024gQB("{0} ClearExpireRandomEvent event expire waypointId:{1} eventId:{2}", m_compBasicBase._0024ojD(), randomEvent.WayPointId, randomEvent.EventId);
		});
	}

	public void _0024Lqe(int _1, int _1, bool _1 = false)
	{
		foreach (KeyValuePair<int, ConfigDataTreasureEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTreasureEventInfo())
		{
			if (item.Value.EventIds.Contains(_1))
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, item.Key, 1, GameFunctionType.GameFunctionType_WorldMapFortuitous);
			}
		}
		RandomEvent randomEvent = m_dcBase._0024GbE(_1, _1);
		_0024jWD(_1)?._0024xME(_1);
		m_dcBase._0024TKE(_1, _1);
		if (randomEvent != null)
		{
			if (_0024PQb != null)
			{
				_0024PQb(new List<RandomEvent> { randomEvent });
			}
		}
		else
		{
			_0024HQB("OnRandomEventComplete event is null wayPointId:{0} eventId:{1}", _1, _1);
		}
		_0024sQb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, _1, (!_1) ? FinishTaskResult.FinishTaskResult_Succ : FinishTaskResult.FinishTaskResult_TimeOutMiss);
	}

	public void _0024KWD(RandomEvent _1)
	{
		if (_1 == null)
		{
			_0024HQB("random event is null");
			return;
		}
		IPointNode pointNode = _0024jWD(_1.WayPointId);
		if (pointNode == null)
		{
			_0024HQB("WayPointNode is null:" + _1.WayPointId);
			return;
		}
		IPointEvent pointEvent = new RandomPointEvent(_1, m_dcBase, pointNode);
		pointNode._0024vME(pointEvent);
		m_dcBase._0024gbE(_1);
	}

	public void _0024mqe()
	{
		m_dcBase._0024HbE();
	}

	public WayPointNode _0024Mqe(int _1)
	{
		int num = _0024Gqe(_1);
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

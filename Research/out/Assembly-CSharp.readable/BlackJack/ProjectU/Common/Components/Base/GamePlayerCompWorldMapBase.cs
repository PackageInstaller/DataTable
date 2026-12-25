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

public abstract class GamePlayerCompWorldMapBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompWorldMapBase, IGamePlayerWorldMapBase, IGamePlayerComp, ICustomizedProviderForBattle, IWayPointEnv, IChapterEnv, IGameEventPipeListener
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
	private Action<List<RandomEvent>> _0024mrb;

	[CompilerGenerated]
	private Action<List<int>> _0024Mrb;

	[CompilerGenerated]
	private Action _0024nrb;

	[CompilerGenerated]
	private Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _0024Nrb;

	protected Dictionary<int, Chapter> m_chapterId2Info = new Dictionary<int, Chapter>();

	protected Dictionary<int, Dictionary<int, IPointNode>> m_worldId2Nodes = new Dictionary<int, Dictionary<int, IPointNode>>();

	private List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>> _0024orb = new List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>();

	protected const int kStrageMazeId = 1;

	protected int ActionRandomEventTotalCountEveryday;

	private IOperateLog _0024Orb;

	public event Action<List<RandomEvent>> EventOnRandomEventDelete
	{
		[CompilerGenerated]
		add
		{
			Action<List<RandomEvent>> action = _0024mrb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<RandomEvent>> action = _0024mrb;
			Action<List<RandomEvent>> action2;
			do
			{
				action2 = action;
				Action<List<RandomEvent>> value2 = (Action<List<RandomEvent>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<int>> EventOnWayPointEventUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<List<int>> action = _0024Mrb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<int>> action = _0024Mrb;
			Action<List<int>> action2;
			do
			{
				action2 = action;
				Action<List<int>> value2 = (Action<List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWayPointDailyRefreshEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024nrb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024nrb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> EventOnWayPointChapterStateChange
	{
		[CompilerGenerated]
		add
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024Nrb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action = _0024Nrb;
			Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> action2;
			do
			{
				action2 = action;
				Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> value2 = (Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nrb, value2, action2);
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
		m_dcBase = _0024NrB()._0024xQd() as WorldMapDataContainerBase;
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compRiftBase = _0024NrB()._0024aQD<IGamePlayerCompRiftBase>("Rift");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldWorldClassicBase = _0024NrB()._0024aQD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		ActionRandomEventTotalCountEveryday = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ActionEventMaxCount);
		m_compPipeBase._0024RtD(this);
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024rcE())
			{
				if (item.Value.DailyCompleteTimes > 0)
				{
					m_dcBase._0024hmE(item.Key, 0);
				}
			}
			m_dcBase._0024EmE();
			_0024Hrc();
			if (_0024nrb != null)
			{
				_0024nrb();
			}
		};
		_0024irc();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		_0024Orb = _0024NrB()._0024bQD().GetOperateLog();
		m_compActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_XianJian || p1._0024fke() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1)
				{
					int p2 = operationalActivityParms.get_Item(0).P3;
					ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
					if (configDataWorldMapInfo != null)
					{
						_0024DXD(p2, configDataWorldMapInfo);
					}
				}
			}
		};
		return true;
	}

	public virtual void _0024Jre()
	{
		_0024arc();
		_0024zQc();
		int p = _0024dXD();
		_0024Drc(p);
		bool flag = false;
		if (!m_compBattleBase._0024eld())
		{
			flag = true;
		}
		else
		{
			int p2 = m_dcBase._0024LcE();
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			flag = configDataWorldMapInfo == null || !_0024YQc(configDataWorldMapInfo);
		}
		if (flag)
		{
			_0024XQc();
		}
	}

	private void _0024XQc()
	{
		int p = m_dcBase._0024LcE();
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
		if (configDataWorldMapInfo == null || configDataWorldMapInfo.Type._0024PNb())
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			if (item.Value.Type == WorldMapType.WorldMapType_Normal)
			{
				m_dcBase._0024mcE(item.Key);
				break;
			}
		}
	}

	private bool _0024yQc(ConfigDataWorldMapInfo p1)
	{
		if (p1.Type._0024PNb() || p1.ID == m_dcBase._0024LcE())
		{
			return true;
		}
		return _0024YQc(p1);
	}

	private bool _0024YQc(ConfigDataWorldMapInfo p1)
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		if (p1.Type == WorldMapType.WorldMapType_XianJian || p1.Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			OperationalActivityType p2 = p1.Type._0024pNb();
			foreach (ILBOperationalActivityBase item in m_compActivityBase._0024VZD(p2))
			{
				RepeatedField<ActivityParam> operationalActivityParms = item._0024Fke().OperationalActivityParms;
				if (operationalActivityParms.Count >= 1 && operationalActivityParms.get_Item(0).P3 == p1.ID)
				{
					DateTime dateTime2 = item._0024hke();
					if (!(dateTime >= dateTime2))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void _0024zQc()
	{
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			_0024DXD(item.Key, item.Value);
		}
	}

	private void _0024ZQc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_XianJian && p1._0024fke() != OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		if (operationalActivityParms.Count >= 1)
		{
			int p2 = operationalActivityParms.get_Item(0).P3;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			if (configDataWorldMapInfo != null)
			{
				_0024DXD(p2, configDataWorldMapInfo);
			}
		}
	}

	protected virtual void _0024kre()
	{
		foreach (KeyValuePair<int, WorldWayPointEventInfo> item in m_dcBase._0024rcE())
		{
			if (item.Value.DailyCompleteTimes > 0)
			{
				m_dcBase._0024hmE(item.Key, 0);
			}
		}
		m_dcBase._0024EmE();
		_0024Hrc();
		if (_0024nrb != null)
		{
			_0024nrb();
		}
	}

	private void _0024arc()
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
			item3.Value._0024wNE();
			item3.Value._0024yNE((int p1, WorldChapterState p2, WorldChapterState p3) =>
			{
				BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(p1, p2, p3);
				_0024orb.Add(item);
			});
		}
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		List<RandomEvent> list = m_dcBase._0024wcE();
		DateTime p2 = _0024Wre();
		foreach (RandomEvent item in list)
		{
			if (item._0024oNb(p2) && (m_compBattleBase._0024kKd() != BattleType.BattleType_WayPointEvent || m_compBattleBase._0024KKd(0) != item.WayPointId || m_compBattleBase._0024KKd(1) != item.EventId))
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
			_0024ARe(waitingDeleteEvent.WayPointId, waitingDeleteEvent.EventId, p3: true);
		}
		m_waitingDeleteEvents.Clear();
	}

	public int _0024dXD()
	{
		return m_dcBase._0024KcE(m_dcBase._0024LcE());
	}

	public void _0024DXD(int p1, ConfigDataWorldMapInfo p2)
	{
		if (_0024yQc(p2))
		{
			if (!m_worldId2Nodes.ContainsKey(p1))
			{
				_0024frc(p1);
			}
			_0024Frc(p1);
			_0024grc(p1);
		}
	}

	public WayPointInfo _0024eXD(int p1)
	{
		return _0024lXD(p1)?._0024ioE();
	}

	public bool _0024EXD(int p1, out int p2)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			p2 = 3113;
			return false;
		}
		int wayPointId = configDataWayPointEventInfo.GetWayPointId();
		IPointNode pointNode = _0024lXD(wayPointId);
		if (pointNode == null)
		{
			p2 = 3103;
			return false;
		}
		if (pointNode._0024IoE() < WayPointState.Unlock)
		{
			p2 = 3100;
			return false;
		}
		if (pointNode._0024ooE(p1) == null)
		{
			p2 = 3113;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024fXD(int p1, int p2 = 0)
	{
		return m_dcBase._0024fmE(p1, p2);
	}

	public bool _0024Kre(int p1, int p2 = 0)
	{
		return m_dcBase._0024FmE(p1, p2);
	}

	public List<int> _0024FXD(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024ald(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public List<int> _0024gXD(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster)
		{
			return m_compBattleBase._0024dld(configDataWayPointEventInfo.FuncTypeParam);
		}
		return null;
	}

	public void _0024GXD(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (!m_dcBase._0024tcE().ContainsKey(p1))
		{
			WorldInfo worldInfo = new WorldInfo(p1);
			worldInfo.m_playerStayWayPointId = configDataWorldMapInfo.StartWayPoint;
			m_dcBase._0024TcE(worldInfo);
		}
		if (configDataWorldMapInfo.Type == WorldMapType.WorldMapType_Maze || configDataWorldMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
		{
			m_dcBase._0024lcE(configDataWorldMapInfo.StartWayPoint);
		}
		m_dcBase._0024mcE(p1);
		if (!m_worldId2Nodes.ContainsKey(p1))
		{
			_0024frc(p1);
		}
		_0024Frc(p1);
		_0024grc(p1);
		if (configDataWorldMapInfo.Type._0024PNb() && m_dcBase._0024aCE(configDataWorldMapInfo.GroupId) != p1)
		{
			m_dcBase._0024ACE(configDataWorldMapInfo.GroupId, p1);
		}
	}

	public bool _0024hXD(int p1, out int p2, out int p3)
	{
		p3 = 0;
		p2 = m_dcBase._0024aCE(p1);
		if (p2 != 0)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			if (configDataWorldMapInfo != null && configDataWorldMapInfo.GroupId == p1)
			{
				return true;
			}
		}
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(p1);
		if (configDataWorldGroupInfo == null)
		{
			p3 = 3116;
			return false;
		}
		if (configDataWorldGroupInfo.Worlds.Count == 0)
		{
			p3 = 3116;
			return false;
		}
		foreach (ConfigDataWorldMapInfo world in configDataWorldGroupInfo.Worlds)
		{
			if (!world.Type._0024PNb())
			{
				p3 = 3128;
			}
			else if (m_compConditionBase._0024cQD(world.UnlockCond, out p3))
			{
				p2 = world.ID;
				return true;
			}
		}
		return false;
	}

	public void _0024HXD(int p1, int p2)
	{
		m_dcBase._0024ACE(p1, p2);
		_0024GXD(p2);
	}

	public bool _0024IXD(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1) == null)
		{
			p2 = 3913;
			return false;
		}
		if (!m_dcBase._0024ncE(p1))
		{
			p2 = 3911;
			return false;
		}
		if (_0024JXD(p1))
		{
			p2 = 3912;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024jXD(int p1)
	{
		m_dcBase._0024pcE(p1);
	}

	public bool _0024JXD(int p1)
	{
		return m_dcBase._0024PcE(p1)?.IsRewardReceived ?? false;
	}

	public WorldInfo _0024kXD(int p1)
	{
		return m_dcBase._0024ScE(p1);
	}

	protected void _0024Arc(int p1, int p2, int p3, bool p4, List<int> p5, BattleRecord p6, BattleStatisticsInfo p7)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (p4)
		{
			_0024drc(p1, p2, p3, p5);
			if (p6 != null)
			{
				m_compBattleBase._0024Eld(BattleType.BattleType_WayPointEvent, p6, p7);
			}
		}
		else
		{
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024Orb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, p2, FinishTaskResult.FinishTaskResult_Failed);
			}
			GameFunctionType p8 = _0024brc(configDataWayPointEventInfo.EventType);
			_0024Drc(p1);
			m_compBasicBase._0024DkD(-configDataWayPointEventInfo.EnergyFail, p8, p3: true, p2.ToString());
		}
		if (_0024lre(p1, p2, OperationalActivityType.OperationalActivityType_StrangeMaze))
		{
			_0024Orb.OutputActivityStrangeMaze(p2, p4 ? 2 : 3, (p3 > 0) ? p3.ToString() : "");
		}
		m_compBattleBase._0024rKd();
	}

	public bool _0024lre(int p1, int p2, OperationalActivityType p3)
	{
		IPointNode pointNode = _0024lXD(p1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024ooE(p2);
		if (pointEvent == null)
		{
			return false;
		}
		ActivityEventDecorate activityEventDecorate = pointEvent._0024FoE<ActivityEventDecorate>();
		if (activityEventDecorate == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = activityEventDecorate._0024Gxc();
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		return iLBOperationalActivityBase._0024fke() == p3;
	}

	public IEnumerable<WayPointChapterInfo> _0024Lre()
	{
		return m_dcBase._0024OcE().Values;
	}

	protected GameFunctionType _0024brc(WayPointEventType p1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_WorldMapEvent;
		switch (p1)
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

	public bool _0024Brc(int p1, out int p2)
	{
		IPointNode pointNode = _0024lXD(p1);
		if (pointNode == null)
		{
			p2 = 3103;
			return false;
		}
		if (!pointNode._0024joE())
		{
			if (pointNode._0024noE())
			{
				p2 = 3119;
				return false;
			}
			p2 = 3118;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024crc(int p1)
	{
		m_dcBase._0024lcE(p1);
	}

	public virtual bool _0024LXD(int p1, int p2, int p3, out int p4)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo == null)
		{
			p4 = 3101;
			return false;
		}
		IPointNode pointNode = _0024lXD(p1);
		if (pointNode == null)
		{
			p4 = 3103;
			return false;
		}
		if (pointNode._0024IoE() < WayPointState.Unlock)
		{
			p4 = 3100;
			return false;
		}
		if (!_0024NXD(p1, out p4))
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024ooE(p2);
		if (pointEvent == null)
		{
			p4 = 3113;
			_0024qrB("can not start point event point:{0} event:{1}", p1, p2);
			return false;
		}
		if (!pointEvent._0024AoE(out p4, p3))
		{
			ActivityEventDecorate activityEventDecorate = pointEvent._0024FoE<ActivityEventDecorate>();
			if (activityEventDecorate != null && activityEventDecorate._0024Gxc()._0024fke() != OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				return false;
			}
			if (!pointEvent._0024BoE((byte)p3))
			{
				return false;
			}
			p4 = 0;
		}
		int p5 = configDataWayPointEventInfo.FirstEnergySuccess;
		if (pointEvent._0024BoE(0))
		{
			p5 = Math.Max(configDataWayPointEventInfo.EnergySuccess, configDataWayPointEventInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024BJD(p5))
		{
			p4 = 2005;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024mXD(int p1, int p2)
	{
		IPointNode pointNode = _0024lXD(p1);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024ooE(p2);
		if (pointEvent == null)
		{
			return false;
		}
		OptionEventDecorate optionEventDecorate = pointEvent._0024FoE<OptionEventDecorate>();
		if (optionEventDecorate == null)
		{
			return false;
		}
		int num = optionEventDecorate._0024Jxc();
		for (int i = 1; i <= num; i++)
		{
			if (pointEvent._0024AoE(out var _, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024nXD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		int p5 = _0024Vre(p1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p5);
		if (configDataWorldMapInfo == null)
		{
			p4 = 3101;
			return false;
		}
		if (configDataWorldMapInfo.Type != WorldMapType.WorldMapType_StrangeMaze && configDataWorldMapInfo.Type != WorldMapType.WorldMapType_XianJian && configDataWorldMapInfo.Type != WorldMapType.WorldMapType_BaoQingTian)
		{
			p4 = 3125;
			return false;
		}
		if (!_0024fXD(p2, p3))
		{
			p4 = 3124;
			return false;
		}
		if (!_0024NXD(p1, out p4))
		{
			return false;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p2);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			p4 = 3101;
			return false;
		}
		if (!configDataWayPointEventLogicFuncInfo.IsSweep)
		{
			p4 = 3127;
			return false;
		}
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1))
		{
			p4 = 3126;
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo == null)
		{
			p4 = 3101;
			return false;
		}
		if (!m_compBasicBase._0024BJD(configDataWayPointEventInfo.EnergySuccess))
		{
			p4 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024NXD(int p1, out int p2)
	{
		OperationalActivityType operationalActivityType = WayPointHelper._0024qNb(p1, out p2);
		if (p2 != 0)
		{
			return false;
		}
		if (operationalActivityType != OperationalActivityType.OperationalActivityType_None && !m_compActivityBase._0024mBe(operationalActivityType, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			p2 = 6906;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024Crc(int p1, int p2, int p3)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		BattleType p4 = ((configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous) ? BattleType.BattleType_WayPointEvent : BattleType.BattleType_WayPointRandomEvent);
		switch (configDataWayPointEventInfo.FuncType)
		{
		case WayPointEventFuncType.WayPointEventFuncType_Dialog:
		case WayPointEventFuncType.WayPointEventFuncType_TreasureBox:
		case WayPointEventFuncType.WayPointEventFuncType_TransferWayPoint:
			_0024drc(p1, p2, p3, null);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				_0024Orb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishFortuitous, p2: true);
			}
			else
			{
				_0024Orb.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishScenario, p2: true);
			}
			_0024Orb.OutputFightOperateLog(p2, p4, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			if (_0024lre(p1, p2, OperationalActivityType.OperationalActivityType_StrangeMaze))
			{
				_0024Orb.OutputActivityStrangeMaze(p2, 2, (p3 > 0) ? p3.ToString() : "");
			}
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Battle:
		case WayPointEventFuncType.WayPointEventFuncType_Monster:
		case WayPointEventFuncType.WayPointEventFuncType_DirectBattle:
			m_compBattleBase._0024LKd(BattleType.BattleType_WayPointEvent, p1, p2, configDataWayPointEventInfo.BattleSceneId);
			_0024Orb.OutputFightOperateLog(p2, p4, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		case WayPointEventFuncType.WayPointEventFuncType_Transfer:
			break;
		}
	}

	protected void _0024drc(int p1, int p2, int p3, List<int> p4)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		int num = configDataWayPointEventInfo.EnergySuccess;
		int p5 = configDataWayPointEventInfo.PlayerExpReward;
		int p6 = configDataWayPointEventInfo.CharacterExpReward;
		IPointNode pointNode = _0024lXD(p1);
		IPointEvent pointEvent = null;
		if (pointNode != null)
		{
			pointEvent = pointNode._0024ooE(p2);
		}
		else
		{
			_0024OrB("node is null wayPointId:{0} eventId:{1}", p1, p2);
		}
		if (!_0024fXD(p2) && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			num = configDataWayPointEventInfo.FirstEnergySuccess;
			p5 = configDataWayPointEventInfo.FirstPlayerExpReward;
			p6 = configDataWayPointEventInfo.FirstCharacterExpReward;
		}
		GameFunctionType p7 = _0024brc(configDataWayPointEventInfo.EventType);
		m_compBasicBase._0024DkD(-num, p7, p3: true, p2.ToString());
		m_compBasicBase._0024dkD(p5, p7, p2.ToString());
		if (p4 != null)
		{
			foreach (int item in p4)
			{
				m_compCharacterBase._0024unD(item, p6, GameFunctionType.GameFunctionType_WorldMapEvent);
			}
		}
		if (pointEvent != null)
		{
			pointEvent._0024CoE(p3);
		}
		else
		{
			m_dcBase._0024imE(p2);
			m_dcBase._0024ImE(p2, p3);
			if (TimesLimitEventDecorate._0024mxc(p2))
			{
				int p8 = m_dcBase._0024HmE(p2);
				m_dcBase._0024hmE(p2, p8);
				int p9 = m_dcBase._0024GmE(p2);
				m_dcBase._0024gmE(p2, p9);
			}
			_0024OrB("pointEvent is null wayPointId:{0} eventId:{1}", p1, p2);
		}
		_0024Drc(p1);
		int p10 = _0024erc(p1);
		m_compPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.CompleteWayPointEvent, p2, 1, p1, p10, 0, 0, p4));
	}

	private void _0024Drc(int p1)
	{
		IPointNode pointNode = _0024lXD(p1);
		if (pointNode != null)
		{
			int num = 20;
			IPointNode pointNode2 = pointNode;
			do
			{
				num--;
				if (pointNode2._0024joE() && pointNode2._0024IoE() >= WayPointState.Completed)
				{
					m_dcBase._0024lcE(pointNode2.Config.ID);
					break;
				}
				pointNode2 = pointNode2._0024KoE();
			}
			while (pointNode2 != null && num > 0);
		}
		else
		{
			m_dcBase._0024lcE(p1);
		}
	}

	public virtual bool _0024UED(int p1, int p2, int p3, out int p4, List<BagItem> p5, out int p6)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (!m_worldId2Nodes.ContainsKey(configDataWayPointChapterInfo.WorldMapID))
		{
			_0024GXD(configDataWayPointChapterInfo.WorldMapID);
		}
		_0024Arc(p1, p2, p3, p4: true, new List<int>(), null, null);
		p4 = 0;
		p6 = 0;
		return true;
	}

	public List<int> _0024mre()
	{
		return m_dcBase._0024qcE();
	}

	public IEnumerable<int> _0024Mre(int p1)
	{
		if (m_worldGroupId2EventCompleteSequence.ContainsKey(p1))
		{
			return m_worldGroupId2EventCompleteSequence.get_Item(p1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	private int _0024erc(int p1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public void _0024nre()
	{
		m_dcBase._0024scE();
		foreach (KeyValuePair<int, WorldInfo> item in m_dcBase._0024tcE())
		{
			int startWayPoint = item.Value.m_config.StartWayPoint;
			m_dcBase._0024lcE(startWayPoint);
		}
	}

	public void _0024Nre(int p1)
	{
		WorldInfo worldInfo = m_dcBase._0024ScE(p1);
		if (worldInfo == null)
		{
			return;
		}
		m_dcBase._0024lcE(worldInfo.m_config.StartWayPoint);
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in worldInfo.m_config.ChapterId2Info)
		{
			foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
			{
				m_dcBase._0024ZcE(@event.ID);
			}
		}
	}

	public void _0024ore(int p1)
	{
		m_dcBase._0024ZcE(p1);
	}

	protected void _0024Erc(int p1, bool p2, out List<int> p3, out List<int> p4)
	{
		p3 = new List<int>();
		p4 = new List<int>();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		if (configDataBattleSceneInfo.BattleAchievementIds != null)
		{
			if (p2)
			{
				p3.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
			}
			else
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (!m_compBattleBase._0024yKd(battleAchievementId))
					{
						p3.Add(battleAchievementId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.BattleTreasureBoxIds == null)
		{
			return;
		}
		if (p2)
		{
			p4.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			return;
		}
		foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
		{
			if (!m_compBattleBase._0024Ald(battleTreasureBoxId))
			{
				p4.Add(battleTreasureBoxId);
			}
		}
	}

	private IEnumerable<BattleType> _0024Ore()
	{
		return new List<BattleType> { BattleType.BattleType_WayPointEvent };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ore
		return this._0024Ore();
	}

	private bool _0024pre(BattleType p1, out int p2)
	{
		p2 = 4181;
		if (p1 == BattleType.BattleType_WayPointEvent)
		{
			OperationalActivityType operationalActivityType = WayPointHelper._0024qNb(m_compBattleBase._0024KKd(0), out p2);
			if (p2 != 0)
			{
				return false;
			}
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				p2 = 4181;
				return false;
			}
			int p3 = m_compBattleBase._0024KKd(1);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p3);
			if (configDataWayPointEventInfo != null && (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Master || configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Branch || configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous))
			{
				p2 = 0;
				return true;
			}
			return false;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pre
		return this._0024pre(p1, out p2);
	}

	private IEnumerable<int> _0024Pre(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pre
		return this._0024Pre(p1);
	}

	private BattleBase _0024qre(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qre
		return this._0024qre(p1, p2);
	}

	private void _0024Qre(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qre
		this._0024Qre(p1);
	}

	private void _0024rre(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rre
		this._0024rre(p1, out p2);
	}

	private BattleCamp _0024Rre(BattleType p1)
	{
		if (p1 == BattleType.BattleType_WayPointEvent)
		{
			return BattleCamp.Attack;
		}
		return BattleCamp.Invalid;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rre
		return this._0024Rre(p1);
	}

	private bool _0024sre(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sre
		return this._0024sre(p1);
	}

	private bool _0024Sre(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sre
		return this._0024Sre(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024tre(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tre
		this._0024tre(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024Tre(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		if (p1 != BattleType.BattleType_WayPointEvent)
		{
			return;
		}
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length < 2)
		{
			_0024PrB("BattleType_WayPointEvent param count invalid");
			return;
		}
		int num = array[0];
		int num2 = array[1];
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2);
		if (configDataWayPointEventInfo == null)
		{
			_0024PrB("BattleType_WayPointEvent invalid waypoint event id:{0} wayPointId:{1}", num2, num);
			return;
		}
		p3 = configDataWayPointEventInfo.BattleSceneId;
		if (configDataWayPointEventInfo.WinBuffId > 0 && _0024fXD(num2))
		{
			p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = configDataWayPointEventInfo.WinBuffId,
				SrcType = BufSrcType.WayPointEvent
			});
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tre
		this._0024Tre(p1, ref p2, ref p3, p4);
	}

	private void _0024ure(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ure
		this._0024ure(p1, p2, ref p3, ref p4);
	}

	private void _0024Ure(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ure
		this._0024Ure(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024vre(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vre
		return this._0024vre(p1);
	}

	protected void _0024frc(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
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
					pointNode._0024loE(dictionary.get_Item(num));
					dictionary.get_Item(num)._0024moE(pointNode);
					queue.Enqueue(allLinkedPoint);
					dictionary.set_Item(allLinkedPoint, (IPointNode)pointNode);
				}
			}
		}
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024poE();
			foreach (IPointEvent item2 in item.Value._0024NoE())
			{
				item2._0024hoE((IPointEvent pointEvent) =>
				{
					if (_0024Mrb != null)
					{
						_0024Mrb(new List<int> { pointEvent._0024DoE().ID });
					}
				});
			}
		}
		m_worldId2Nodes.set_Item(p1, dictionary);
	}

	protected void _0024Frc(int p1)
	{
		if (!m_worldId2Nodes.ContainsKey(p1))
		{
			return;
		}
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(p1);
		List<RandomEvent> list = m_dcBase._0024wcE();
		_0024OrB("AttachRandomEvent2Node random event count:{0}", list.Count);
		foreach (RandomEvent item in list)
		{
			if (!item._0024oNb(_0024Wre()) && dictionary.ContainsKey(item.WayPointId))
			{
				IPointEvent pointEvent = dictionary.get_Item(item.WayPointId)._0024ooE(item.EventId);
				if (pointEvent == null)
				{
					pointEvent = new RandomPointEvent(item, m_dcBase, dictionary.get_Item(item.WayPointId));
					dictionary.get_Item(item.WayPointId)._0024MoE(pointEvent);
				}
			}
		}
	}

	protected void _0024grc(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		Dictionary<int, IPointNode> dictionary = m_worldId2Nodes.get_Item(p1);
		foreach (KeyValuePair<int, IPointNode> item in dictionary)
		{
			item.Value._0024koE(p1: false);
		}
		IPointNode pointNode = dictionary.get_Item(configDataWorldMapInfo.StartWayPoint);
		if (!dictionary.ContainsKey(configDataWorldMapInfo.StartWayPoint))
		{
			_0024qrB("找不到起始路点");
			return;
		}
		pointNode._0024koE(p1: true);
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
					WayPointState wayPointState = dictionary.get_Item(num)._0024IoE();
					dictionary.get_Item(allLinkedPoint)._0024koE(wayPointState >= WayPointState.Completed);
					if (dictionary.ContainsKey(allLinkedPoint))
					{
						queue.Enqueue(allLinkedPoint);
						continue;
					}
					_0024qrB("World {0} dont contain point {1} prePointId:{2}", p1, allLinkedPoint, num);
				}
			}
		}
	}

	public IChapter _0024iXD(int p1)
	{
		if (m_chapterId2Info.ContainsKey(p1))
		{
			return m_chapterId2Info.get_Item(p1);
		}
		return null;
	}

	public IPointNode _0024lXD(int p1)
	{
		foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
		{
			foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
			{
				if (item.Key == p1)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public int _0024Vre(int p1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public bool _0024KXD(int p1)
	{
		foreach (IntPair item in ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(p1).Progress)
		{
			if (!_0024fXD(item.Key))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024wre(List<ConditionInfo> p1, out int p2)
	{
		return m_compConditionBase._0024cQD(p1, out p2);
	}

	public DateTime _0024Wre()
	{
		return m_compBasicBase._0024PUd();
	}

	public DateTime _0024xre(DateTime p1)
	{
		return m_compBasicBase._0024FJD(p1);
	}

	public IPointEvent _0024Xre(int p1)
	{
		foreach (KeyValuePair<int, Dictionary<int, IPointNode>> worldId2Node in m_worldId2Nodes)
		{
			foreach (KeyValuePair<int, IPointNode> item in worldId2Node.Value)
			{
				IPointEvent pointEvent = item.Value._0024ooE(p1);
				if (pointEvent != null)
				{
					return pointEvent;
				}
			}
		}
		return null;
	}

	public IEventDataContainer _0024yre()
	{
		return m_dcBase;
	}

	public ILBOperationalActivityBase _0024Yre(int p1)
	{
		return m_compActivityBase._0024XZD(p1);
	}

	public bool _0024zre(List<ItemInfo> p1)
	{
		return m_compBagBase._0024UiD(p1);
	}

	public void _0024Zre(int p1, List<ItemInfo> p2)
	{
		m_compBagBase._0024RiD(p2, GameFunctionType.GameFunctionType_WorldMapEvent, p1.ToString());
	}

	protected void _0024Grc()
	{
		if (!m_compOldWorldClassicBase._0024RDe())
		{
			return;
		}
		DateTime p = m_compBasicBase._0024PUd();
		foreach (RandomEvent item in m_dcBase._0024wcE().ToList())
		{
			if (!item._0024ONb(p) && !item._0024oNb(p))
			{
				int eventId = item.EventId;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(eventId);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					int wayPointId = item.WayPointId;
					m_dcBase._0024VcE(wayPointId, eventId);
					_0024lXD(wayPointId)?._0024OoE(eventId);
					m_dcBase._0024lmE(wayPointId, eventId);
					_0024OrB("[OldWorldClassic] force remove EventId:{0} wayPointId:{1}", eventId, wayPointId);
				}
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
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

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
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
					item.Value._0024qoE();
					item.Value._0024PoE();
				}
			}
			foreach (KeyValuePair<int, Chapter> item2 in m_chapterId2Info)
			{
				item2.Value._0024XNE();
			}
			if (_0024orb.Count > 0)
			{
				if (_0024Nrb != null)
				{
					_0024Nrb(_0024orb);
				}
				_0024orb.Clear();
			}
			if (p1.m_eventId == GameEventIdDefine.PlayerLevelUp)
			{
				_0024Grc();
			}
			break;
		}
	}

	private void _0024hrc(int p1, WorldChapterState p2, WorldChapterState p3)
	{
		BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState> item = new BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>(p1, p2, p3);
		_0024orb.Add(item);
	}

	public bool _0024oXD(IDictionary<int, int> p1, out int p2)
	{
		if (p1.Count == 0)
		{
			p2 = -41;
			return false;
		}
		if (p1.Distinct().Count() != Enumerable.Count(p1))
		{
			p2 = int.MinValue;
		}
		if (p1.Select((KeyValuePair<int, int> keyValuePair) => _0024lXD(keyValuePair.Key)).Any((IPointNode pointNode) => pointNode == null))
		{
			p2 = 3103;
			return false;
		}
		if (p1.Select((KeyValuePair<int, int> keyValuePair) => _0024lXD(keyValuePair.Key)._0024ooE(keyValuePair.Value)).Any((IPointEvent pointEvent) => pointEvent == null))
		{
			p2 = 3113;
			return false;
		}
		if (p1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Any((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous))
		{
			p2 = 3103;
			return false;
		}
		int p3 = p1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Sum((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.EnergySuccess);
		if (!m_compBasicBase._0024BJD(p3))
		{
			p2 = 2005;
			return false;
		}
		int p4 = m_compBasicBase._0024wjD();
		int canSweepLevel = ConfigDataLoader.Instance.GetConfigDataRandomEventSweepRuleInfo(p4).SweepLevel;
		if (p1.Select((KeyValuePair<int, int> keyValuePair) => ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(keyValuePair.Value)).Any((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataWayPointEventInfo.BattleSceneId).DefaultNpcLevel > canSweepLevel))
		{
			p2 = 2006;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024Hrc()
	{
		foreach (KeyValuePair<int, ConfigDataStrangeMazeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStrangeMazeInfo())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024XZD(item.Value.ActivityId);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(_0024Wre()))
			{
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, item.Value.KeyItemId);
				if (bagItem != null)
				{
					m_compBagBase._0024riD(bagItem, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	public bool _0024aRe(int p1, out int p2)
	{
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(p1);
		if (configDataWorldGroupInfo == null)
		{
			p2 = 4002;
			return false;
		}
		foreach (ConfigDataWorldMapInfo world in configDataWorldGroupInfo.Worlds)
		{
			m_dcBase._0024UcE(world.ID);
			m_dcBase._0024ucE(world.ID);
			foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(world.ID).ChapterId2Info)
			{
				foreach (ConfigDataWayPointEventInfo @event in item.Value.Events)
				{
					m_dcBase._0024ZcE(@event.ID);
				}
			}
		}
		p2 = 0;
		return true;
	}

	private void _0024irc()
	{
		List<RandomEvent> expireEvents = new List<RandomEvent>();
		m_dcBase._0024wcE().ForEach((RandomEvent p1) =>
		{
			if (p1._0024oNb(_0024Wre()))
			{
				expireEvents.Add(p1);
			}
		});
		expireEvents.ForEach((RandomEvent p1) =>
		{
			m_dcBase._0024lmE(p1.WayPointId, p1.EventId);
			_0024OrB("{0} ClearExpireRandomEvent event expire waypointId:{1} eventId:{2}", m_compBasicBase._0024qkD(), p1.WayPointId, p1.EventId);
		});
	}

	public void _0024ARe(int p1, int p2, bool p3 = false)
	{
		foreach (KeyValuePair<int, ConfigDataTreasureEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTreasureEventInfo())
		{
			if (item.Value.EventIds.Contains(p2))
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, item.Key, 1, GameFunctionType.GameFunctionType_WorldMapFortuitous);
			}
		}
		RandomEvent randomEvent = m_dcBase._0024VcE(p1, p2);
		_0024lXD(p1)?._0024OoE(p2);
		m_dcBase._0024lmE(p1, p2);
		if (randomEvent != null)
		{
			if (_0024mrb != null)
			{
				_0024mrb(new List<RandomEvent> { randomEvent });
			}
		}
		else
		{
			_0024qrB("OnRandomEventComplete event is null wayPointId:{0} eventId:{1}", p1, p2);
		}
		_0024Orb.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_BigMapRandomEvent, p2, (!p3) ? FinishTaskResult.FinishTaskResult_Succ : FinishTaskResult.FinishTaskResult_TimeOutMiss);
	}

	public void _0024MXD(RandomEvent p1)
	{
		if (p1 == null)
		{
			_0024qrB("random event is null");
			return;
		}
		IPointNode pointNode = _0024lXD(p1.WayPointId);
		if (pointNode == null)
		{
			_0024qrB("WayPointNode is null:" + p1.WayPointId);
			return;
		}
		IPointEvent p2 = new RandomPointEvent(p1, m_dcBase, pointNode);
		pointNode._0024MoE(p2);
		m_dcBase._0024vcE(p1);
	}

	public void _0024bRe()
	{
		m_dcBase._0024WcE();
	}

	public WayPointNode _0024BRe(int p1)
	{
		int p2 = _0024Vre(p1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
		if (configDataWorldMapInfo == null)
		{
			return null;
		}
		WayPointNode wayPointNode = new WayPointNode
		{
			WayPointId = configDataWorldMapInfo.StartWayPoint
		};
		if (p1 == configDataWorldMapInfo.StartWayPoint)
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
			int num = queue.Dequeue();
			list.Add(num);
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num);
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
					PrevNode = dictionary.get_Item(num)
				});
				if (allLinkedPoint == p1)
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

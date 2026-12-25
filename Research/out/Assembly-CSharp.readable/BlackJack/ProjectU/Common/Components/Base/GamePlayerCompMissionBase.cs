using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMissionBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompMissionBase, IGamePlayerMissionBase, IGamePlayerComp, IGameEventPipeListener
{
	protected IMissionDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompArenaBase _0024GNb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompBattlePassBase _0024hNb;

	private IGamePlayerCompCharacterBase _0024HNb;

	private IGamePlayerCompDataStatisticsBase _0024iNb;

	private IGamePlayerCompSelfBuildSectBase _0024INb;

	private IGamePlayerCompFishBase _0024jNb;

	protected IOperateLog m_operateLog;

	private Func<int> _0024JNb;

	protected List<ILBGamePlayerProcessingMissionBase> m_lbProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> _0024kNb = new List<int>();

	[CompilerGenerated]
	private Action<int, int> _0024KNb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, bool> _0024lNb;

	[CompilerGenerated]
	private Action _0024LNb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024mNb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _0024MNb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024nNb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, int, int> _0024NNb;

	private static readonly List<ILBGamePlayerProcessingMissionBase> _0024oNb = new List<ILBGamePlayerProcessingMissionBase>();

	public event Action<int, int> EventOnAcceptPrayerMission
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024KNb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024KNb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, bool> EventOnAcceptMission
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024lNb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024lNb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnRemoveDailyMission
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024LNb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024LNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024LNb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024LNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionCompleteWait
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024mNb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024mNb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024MNb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024MNb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionFailed
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024nNb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024nNb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, int, int> EventOnMissionCompleteCondProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024NNb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024NNb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_lbProcessingMissions.Clear();
		m_dcBase = _0024NrB()._0024Erd();
		_0024JNb = m_dcBase._0024qdE();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024RtD(this);
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024GNb = _0024NrB()._0024aQD<IGamePlayerCompArenaBase>("Arena");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024hNb = _0024NrB()._0024aQD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024HNb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024iNb = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024INb = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024jNb = _0024NrB()._0024aQD<IGamePlayerCompFishBase>("Fish");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			switch (p1._0024fke())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024cBc(p1._0024eke());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024HBc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024hBc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024GBc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024jNb._0024BvD();
				_0024PIe();
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024IBc(p1._0024eke(), p2: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(p1._0024eke(), out var value))
			{
				foreach (int item2 in value)
				{
					_0024jIe(item2);
				}
			}
			switch (p1._0024fke())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024CBc(p1._0024eke());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024PIe();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024LIe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024LIe(MissionType.MissionType_SpringFestivalLionDance);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024LIe(MissionType.MissionType_SpringFestivalWordsAuspicious);
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024IBc(p1._0024eke(), p2: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(p1._0024eke(), out var value))
			{
				return;
			}
			foreach (int item3 in value)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item3);
				if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
				{
					_0024VYD(item3, out var _, out var _);
				}
			}
		};
		List<int> list = null;
		foreach (ProcessingMissionInfo item4 in m_dcBase._0024MdE())
		{
			if (ConfigDataLoader.Instance.GetConfigDataMissionInfo(item4.m_id) == null)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item4.m_id);
			}
			else
			{
				ILBGamePlayerProcessingMissionBase item = _0024oIe(item4);
				m_lbProcessingMissions.Add(item);
			}
		}
		if (list != null)
		{
			foreach (int item5 in list)
			{
				m_dcBase._0024mdE(item5);
			}
		}
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			list.Add(lbProcessingMission._0024Hje());
		}
		foreach (int item in list)
		{
			_0024oyD(item)?._0024lje();
		}
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission2 in m_lbProcessingMissions)
		{
			if (!lbProcessingMission2._0024ije())
			{
				m_compEventPipeBase._0024RtD(lbProcessingMission2 as LBGamePlayerProcessingMissionBase);
			}
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024Ybc();
			foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024WJb(activateMission.MissionType))
				{
					_0024VYD(activateMission.ID, out var _, out var _);
				}
			}
			m_dcBase._0024UdE(m_compBasicCtxBase._0024wjD());
			m_dcBase._0024EDE(0);
			m_dcBase._0024gDE();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int p1) =>
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item2 in activateMissionListByAcceptCondType)
				{
					_0024VYD(item2.ID, out var _, out var _);
				}
			}
			_0024JBc();
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item3 in activateMissionListByAcceptCondType)
				{
					_0024VYD(item3.ID, out var _, out var _);
				}
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_MonthCardValid);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item4 in activateMissionListByAcceptCondType)
				{
					_0024VYD(item4.ID, out var _, out var _);
				}
			}
		};
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			_0024zbc();
			foreach (ConfigDataMissionInfo activateMission2 in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024xJb(activateMission2.MissionType))
				{
					_0024VYD(activateMission2.ID, out var _, out var _);
				}
			}
		};
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		m_compBasicCtxBase._0024PUd();
		_0024eBc();
		_0024EBc();
		_0024fBc();
		_0024Obc();
		_0024kNb.Clear();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission._0024kje())
			{
				_0024kNb.Add(lbProcessingMission._0024Hje());
			}
		}
		foreach (int item in _0024kNb)
		{
			_0024oyD(item)?._0024Kje();
		}
	}

	private void _0024Obc()
	{
		foreach (ConfigDataMissionInfo item in _0024pbc())
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	private IEnumerable<ConfigDataMissionInfo> _0024pbc()
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_TimePeriod);
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			yield return item;
		}
		IEnumerable<ConfigDataMissionInfo> timeActivateMissionList = ConfigDataLoader.Instance.GetTimeActivateMissionList();
		foreach (ConfigDataMissionInfo item2 in timeActivateMissionList)
		{
			if (!item2.IsGlobalMission())
			{
				yield return item2;
			}
		}
	}

	public override string GetName()
	{
		return "Mission";
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024MyD()
	{
		return m_lbProcessingMissions;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024nyD(MissionType p1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = null;
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission != null && lbProcessingMission._0024Gje().MissionType == p1)
			{
				if (list == null)
				{
					list = new List<ILBGamePlayerProcessingMissionBase>();
				}
				list.Add(lbProcessingMission);
			}
		}
		if (list != null)
		{
			return list;
		}
		return _0024oNb;
	}

	public IEnumerable<int> _0024NyD()
	{
		return m_dcBase._0024PdE();
	}

	public bool _0024tyD(int p1)
	{
		return m_dcBase._0024pdE(p1);
	}

	public bool _0024TyD(int p1)
	{
		if (_0024tyD(p1))
		{
			return true;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
		{
			return true;
		}
		return false;
	}

	public bool _0024OYD(int p1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Hje() == p1) != null;
	}

	public bool _0024pYD(ILBGamePlayerProcessingMissionBase p1)
	{
		int num = p1?._0024hje() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		foreach (ItemInfo item in DropHelper._0024bHb(num))
		{
			if (m_compBagBase._0024HID(item.ItemType, item.ItemId, item.Count))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024PYD(int p1)
	{
		return m_dcBase._0024rdE(p1);
	}

	public NoviceStageStatus _0024qYD(int p1, int p2)
	{
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(p1);
		if (configDataNoviceMissionRewardInfo == null || p2 >= configDataNoviceMissionRewardInfo.NovicePoints.Count || p2 < 0)
		{
			return NoviceStageStatus.Unreached;
		}
		if (_0024PYD(p1) < configDataNoviceMissionRewardInfo.NovicePoints.get_Item(p2))
		{
			return NoviceStageStatus.Unreached;
		}
		if (m_dcBase._0024RdE(p1, p2))
		{
			return NoviceStageStatus.RewardReceived;
		}
		return NoviceStageStatus.Reached;
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024QYD(int p1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(p1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				list.Add(iLBGamePlayerProcessingMissionBase);
			}
		}
		return list;
	}

	public List<int> _0024rYD(int p1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(p1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			if (_0024tyD(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public DateTime _0024RYD()
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(1);
		return m_compBasicCtxBase._0024eJD().AddSeconds(configDataNoviceMissionInfo.DeactivateTime);
	}

	public bool _0024sYD()
	{
		return m_compBasicCtxBase._0024PUd() > _0024RYD();
	}

	public bool _0024Pbc(int p1)
	{
		int num = -1;
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			if (item.Value.AcceptQuest.Contains(p1))
			{
				num = item.Key;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		if (num > _0024SYD() + 1)
		{
			return false;
		}
		return true;
	}

	public bool _0024qbc(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (iLBOperationalActivityBase == null || configDataMissionInfo == null)
		{
			return false;
		}
		if (configDataMissionInfo.AcceptCondList == null || configDataMissionInfo.AcceptCondList.Count <= 0)
		{
			return false;
		}
		MissionAcceptCondInfo missionAcceptCondInfo = configDataMissionInfo.AcceptCondList.get_Item(0);
		DateTime p2 = iLBOperationalActivityBase._0024Gke();
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		DateTime dateTime = m_compBasicCtxBase._0024FJD(p3);
		DateTime dateTime2 = m_compBasicCtxBase._0024FJD(p2);
		return (dateTime - dateTime2).Days + 1 >= missionAcceptCondInfo.P2;
	}

	public bool _0024RyD(int p1, out int p2)
	{
		if (m_dcBase._0024DDE() < p1)
		{
			p2 = 4618;
			return false;
		}
		if (m_dcBase._0024fDE(p1))
		{
			p2 = 4619;
			return false;
		}
		ConfigDataDailyMissionScoreRewardInfo rewardInfo = ConfigDataDailyMissionScoreRewardInfo.GetRewardInfo(m_dcBase._0024vdE());
		if (rewardInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!rewardInfo.ScoreList.Contains(p1))
		{
			p2 = -33;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024syD(int p1)
	{
		_0024oyD(p1)?._0024lje();
	}

	public bool _0024jIe(int p1)
	{
		if (_0024tyD(p1))
		{
			return _0024MIe(p1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			return _0024nIe(iLBGamePlayerProcessingMissionBase._0024Hje());
		}
		return false;
	}

	public ILBGamePlayerProcessingMissionBase _0024oyD(int p1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Hje() == p1);
	}

	public bool _0024JIe(int p1, out int p2, bool p3 = true)
	{
		p2 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo == null)
		{
			p2 = 4603;
			return false;
		}
		if (_0024tyD(p1))
		{
			p2 = 4600;
			return false;
		}
		if (_0024OYD(p1))
		{
			p2 = 4601;
			return false;
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeDaily || configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeChallenge)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataMissionInfo.RelatedActivityId);
			DateTime p4 = m_compBasicCtxBase._0024PUd();
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p4))
			{
				p2 = 6907;
				return false;
			}
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_BattlePass || configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassDaily || configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassWeekly)
		{
			if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(p1, out var value))
			{
				p2 = 6906;
				return false;
			}
			if (m_compOperationalActivityBase._0024XZD(value) == null)
			{
				p2 = 6907;
				return false;
			}
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_GuildConvene)
		{
			if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(p1, out var value2))
			{
				p2 = 6906;
				return false;
			}
			if (m_compOperationalActivityBase._0024XZD(value2) == null)
			{
				p2 = 6907;
				return false;
			}
		}
		if ((configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationSeason || configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationWeekly) && !_0024INb._0024GMe(out p2))
		{
			return false;
		}
		if (configDataMissionInfo.RelatedActivityId > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024XZD(configDataMissionInfo.RelatedActivityId);
			DateTime p5 = m_compBasicCtxBase._0024PUd();
			if (iLBOperationalActivityBase2 == null || !iLBOperationalActivityBase2._0024ike(p5))
			{
				p2 = 6907;
				return false;
			}
			if (!iLBOperationalActivityBase2._0024nke(p1, out p2))
			{
				return false;
			}
		}
		if (p3)
		{
			return _0024kIe(p1, out p2);
		}
		return true;
	}

	public bool _0024kIe(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo == null)
		{
			p2 = 4603;
			return false;
		}
		if (!_0024Qbc(configDataMissionInfo))
		{
			p2 = 4613;
			return false;
		}
		foreach (MissionAcceptCondInfo acceptCond in configDataMissionInfo.AcceptCondList)
		{
			if (!_0024sbc(acceptCond))
			{
				p2 = 4604;
				return false;
			}
		}
		return true;
	}

	private bool _0024Qbc(ConfigDataMissionInfo p1)
	{
		if (string.IsNullOrEmpty(p1.StartTimeStr) && string.IsNullOrEmpty(p1.EndTimeStr))
		{
			return true;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < p1.StartTime)
		{
			return false;
		}
		if (dateTime >= p1.EndTime)
		{
			return false;
		}
		return true;
	}

	public bool _0024VYD(int p1, out ILBGamePlayerProcessingMissionBase p2, out int p3, bool p4 = true, bool p5 = false)
	{
		p2 = null;
		p3 = 0;
		if (!_0024JIe(p1, out p3, p4))
		{
			return false;
		}
		ProcessingMissionInfo p6 = _0024ubc(p1);
		_0024pIe(p6, out p2, p5);
		_0024tbc(p2);
		_0024OrB("accept mission, missionType={0} MissionId={1}", p2._0024Gje().MissionType, p1);
		return true;
	}

	public bool _0024ryD(int p1, out int p2)
	{
		p2 = 0;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			p2 = 4609;
			return false;
		}
		if (iLBGamePlayerProcessingMissionBase._0024ije())
		{
			p2 = 0;
			return true;
		}
		m_dcBase._0024NdE(iLBGamePlayerProcessingMissionBase._0024Hje(), iLBGamePlayerProcessingMissionBase._0024jje());
		_0024sIe(iLBGamePlayerProcessingMissionBase);
		return true;
	}

	public virtual GameFunctionType _0024Czd(MissionType p1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_None;
		switch (p1)
		{
		case MissionType.MissionType_MajorBattleField:
			result = GameFunctionType.GameFunctionType_MajorBattleField;
			break;
		case MissionType.MissionType_Camp:
			result = GameFunctionType.GameFunctionType_CampProduce;
			break;
		case MissionType.MissionType_DailyMission:
			result = GameFunctionType.GameFunctionType_DailyMission;
			break;
		case MissionType.MissionType_Novice:
			result = GameFunctionType.GameFunctionType_SevenActivity;
			break;
		case MissionType.MissionType_BackFlow:
			result = GameFunctionType.GameFunctionType_BackFlowActivity;
			break;
		case MissionType.MissionType_SBSectReputationSeason:
			result = GameFunctionType.GameFunctionType_SelfBuildSectSeasonMission;
			break;
		case MissionType.MissionType_SBSectReputationWeekly:
			result = GameFunctionType.GameFunctionType_SelfBuildSect;
			break;
		case MissionType.MissionType_Fengshen:
			result = GameFunctionType.GameFunctionType_FengShen;
			break;
		}
		return result;
	}

	public IEnumerable<ConfigDataMissionInfo> _0024KIe()
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024MyD())
		{
			if (item._0024ije() && MissionHelper._0024yJb(item._0024Gje().MissionType))
			{
				yield return item._0024Gje();
			}
		}
	}

	public bool _0024lIe(out int p1)
	{
		if (!_0024GNb._0024KHD())
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024GNb._0024AiD();
		if (ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(p2) == null)
		{
			p1 = 4603;
			return false;
		}
		_0024Vbc(p2);
		p1 = 0;
		return true;
	}

	public void _0024LIe(MissionType p1, bool p2 = true)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024nyD(p1))
		{
			_0024nIe(item._0024Hje());
		}
		if (!p2)
		{
			return;
		}
		List<int> list = null;
		foreach (int item2 in _0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == p1)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item2);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item3 in list)
		{
			_0024MIe(item3);
		}
	}

	public void _0024mIe(int p1, int p2, string p3)
	{
		m_dcBase._0024QdE(p1, p2);
		m_operateLog.OutputActivityFreshProgressStatusOperateLog(p1, p2, m_dcBase._0024rdE(p1), GameFunctionType.GameFunctionType_SevenActivity, p3);
	}

	public void _0024rbc(int p1)
	{
		m_compOperationalActivityBase._0024RKe(p1);
	}

	public void _0024Rbc(int p1, int p2)
	{
		_0024NrB()._0024srd()?._0024oDE(p1, p2);
	}

	public bool _0024sbc(MissionAcceptCondInfo p1)
	{
		switch (p1.CondType)
		{
		case MissionAcceptCondType.MissionAcceptCondType_PlayerLevel:
			return m_compBasicCtxBase._0024wjD() >= p1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_PreMission:
			return _0024tyD(p1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_TimePeriod:
		{
			DateTime p4 = m_compBasicCtxBase._0024PUd();
			DayOfWeek dayOfWeek = m_compBasicCtxBase._0024fJD();
			if (p1.P1 == 0 || (dayOfWeek == DayOfWeek.Sunday && p1.P1 == 7) || dayOfWeek == (DayOfWeek)p1.P1)
			{
				int num = UnnaturalTimeCalculator._0024cNb(p4);
				if (p1.P2 <= num && p1.P3 > num)
				{
					return true;
				}
			}
			break;
		}
		case MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen:
		{
			int p3;
			return m_compFuncOpenBase._0024dVD((GameFunctionType)p1.P1, out p3);
		}
		case MissionAcceptCondType.MissionAcceptCondType_MonthCardValid:
			return m_compResourceBase._0024CAe(p1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_ArenaSeason:
			return _0024GNb._0024AiD() == p1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_BackFlowEnabled:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
			if (iLBOperationalActivityBase2 != null)
			{
				return iLBOperationalActivityBase2._0024eke() == p1.P1;
			}
			return false;
		}
		case MissionAcceptCondType.MissionAcceptCondType_HasSkin:
		{
			int p5 = p1.P1;
			return _0024HNb._0024END(p5);
		}
		case MissionAcceptCondType.MissionAcceptCondType_ActivityInTime:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1.P1);
			DateTime p2 = m_compBasicCtxBase._0024PUd();
			return iLBOperationalActivityBase?._0024ike(p2) ?? false;
		}
		}
		return false;
	}

	public bool _0024MIe(int p1)
	{
		bool flag = m_dcBase._0024OdE(p1);
		if (flag)
		{
			_0024OrB("RemoveCompletedMission success, missionId={0}", p1);
		}
		else
		{
			_0024PrB("RemoveCompletedMission failed, missionId={0}", p1);
		}
		return flag;
	}

	public bool _0024nIe(int p1)
	{
		if (!m_dcBase._0024mdE(p1))
		{
			_0024PrB("Remove DC Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024qkD(), p1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024Sbc(iLBGamePlayerProcessingMissionBase._0024Gje().MissionType, iLBGamePlayerProcessingMissionBase._0024Hje());
			m_lbProcessingMissions.Remove(iLBGamePlayerProcessingMissionBase);
			m_compEventPipeBase._0024stD(iLBGamePlayerProcessingMissionBase as LBGamePlayerProcessingMissionBase);
			_0024OrB("RemoveProcessingMission success, MissionId={0}", p1);
		}
		else
		{
			_0024PrB("Remove LB Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024qkD(), p1);
		}
		return true;
	}

	public void _0024NIe(int p1)
	{
		m_dcBase._0024EDE(p1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.ArenaSeasonRefresh,
			GameEventIdDefine.CharAddSkin,
			GameEventIdDefine.BuyItemFromGiftStore
		};
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.ArenaSeasonRefresh:
		{
			GameEventDefault gameEventDefault2 = p1 as GameEventDefault;
			_0024Vbc(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.CharAddSkin:
		{
			GameEventDefault obj = p1 as GameEventDefault;
			int p3 = obj.m_p1;
			int p4 = obj.m_p2;
			_0024xbc(p3, p4);
			break;
		}
		case GameEventIdDefine.CharacterAdd:
		{
			int p2 = (p1 as GameEventDefault).m_p1;
			_0024Xbc(p2);
			break;
		}
		case GameEventIdDefine.BuyItemFromGiftStore:
		{
			GameEventDefault gameEventDefault = p1 as GameEventDefault;
			_0024ybc(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024Sbc(MissionType p1, int p2)
	{
		switch (p1)
		{
		case MissionType.MissionType_SpringFestivalPrayer:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalPrayer, p2, ActivityStatusType.ActivityStatusType_Expired);
			break;
		case MissionType.MissionType_SpringFestivalLionDance:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalLionDance, p2, ActivityStatusType.ActivityStatusType_Expired);
			break;
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalMakeMoney, p2, ActivityStatusType.ActivityStatusType_Expired);
			break;
		}
	}

	private void _0024tbc(ILBGamePlayerProcessingMissionBase p1)
	{
		switch (p1._0024Gje().MissionType)
		{
		case MissionType.MissionType_SpringFestivalPrayer:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalPrayer, p1._0024Hje(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalLionDance:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalLionDance, p1._0024Hje(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalMakeMoney, p1._0024Hje(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_GuildConvene:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_GuildConvene, p1._0024Hje(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_BackFlow:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_BackFlow, p1._0024Hje(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		}
	}

	private IEnumerable<int> _0024Tbc()
	{
		foreach (int item in _0024NyD())
		{
			if (ConfigDataLoader.Instance.GetConfigDataMissionInfo(item).MissionType == MissionType.MissionType_SpringFestivalPrayer)
			{
				yield return item;
			}
		}
	}

	private ProcessingMissionInfo _0024ubc(int p1)
	{
		return new ProcessingMissionInfo
		{
			m_id = p1,
			m_progress = 0,
			m_completedWaitConfirm = false,
			m_rewardLockTime = DateTime.MinValue
		};
	}

	protected virtual ILBGamePlayerProcessingMissionBase _0024oIe(ProcessingMissionInfo p1)
	{
		return new LBGamePlayerProcessingMissionBase(p1, this, _0024NrB()._0024AQD());
	}

	protected virtual void _0024OIe(ILBGamePlayerProcessingMissionBase p1)
	{
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		for (int i = 0; i < configDataMissionInfo.PostEventList.Count; i++)
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(i);
			switch (missionPostEventInfo.PostEventType)
			{
			case MissionPostEventType.MissionPostEventType_PushMission:
			{
				_0024VYD(missionPostEventInfo.P1, out var _, out var _);
				break;
			}
			case MissionPostEventType.MissionPostEventType_NoviceAddScore:
				_0024mIe(missionPostEventInfo.P1, missionPostEventInfo.P2, configDataMissionInfo.ID.ToString());
				break;
			case MissionPostEventType.MissionPostEventType_BackFlowAddScore:
				_0024rbc(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_MoziAddScore:
				_0024Rbc(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_BattlePassAddExp:
				_0024hNb._0024uKD(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_NoviceLevelAddScore:
				_0024kBc(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_AddActivityActiveValue:
				_0024KBc(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_DailyMissionAddScore:
				_0024ABc(missionPostEventInfo.P1);
				break;
			}
		}
	}

	protected virtual void _0024pIe(ProcessingMissionInfo p1, out ILBGamePlayerProcessingMissionBase p2, bool p3 = false)
	{
		p2 = _0024oIe(p1);
		m_dcBase._0024LdE(p1);
		m_lbProcessingMissions.Add(p2);
		m_compEventPipeBase._0024RtD(p2 as LBGamePlayerProcessingMissionBase);
		_0024PBc(p2, p3);
		p2._0024lje();
	}

	public int _0024SYD()
	{
		DateTime p = m_compBasicCtxBase._0024eJD();
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		DateTime dateTime = m_compBasicCtxBase._0024FJD(p);
		return (m_compBasicCtxBase._0024FJD(p2) - dateTime).Days;
	}

	public bool _0024tYD(int p1, int p2, out int p3)
	{
		if (_0024sYD())
		{
			p3 = 4608;
			return false;
		}
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(p1);
		if (configDataNoviceMissionRewardInfo == null)
		{
			p3 = -33;
			return false;
		}
		int num = configDataNoviceMissionRewardInfo.ExtraPoints.FindIndex((int num2) => num2 == p2);
		if (num == -1)
		{
			p3 = -33;
			return false;
		}
		if (num >= configDataNoviceMissionRewardInfo.ExtraRewards.Count)
		{
			p3 = -111;
			return false;
		}
		if (_0024PYD(p1) < configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(num))
		{
			p3 = 4606;
			return false;
		}
		if (m_dcBase._0024SdE(p1, p2))
		{
			p3 = 4607;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int _0024TYD()
	{
		return m_dcBase._0024udE();
	}

	public int _0024uYD()
	{
		return m_dcBase._0024vdE();
	}

	public int _0024UYD(int p1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo == null)
		{
			return 0;
		}
		if (configDataMissionInfo.DropReward > 0)
		{
			return configDataMissionInfo.DropReward;
		}
		if (configDataMissionInfo.LevelReward <= 0)
		{
			return 0;
		}
		ConfigDataMissionLevelRewardInfo configDataMissionLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataMissionLevelRewardInfo(configDataMissionInfo.LevelReward);
		if (configDataMissionLevelRewardInfo == null)
		{
			return 0;
		}
		int p2 = _0024uYD();
		if (configDataMissionInfo.MissionType == MissionType.MissionType_NoviceLevelMission)
		{
			p2 = m_compBasicCtxBase._0024wjD();
		}
		return ConfigDataLoader.Instance.GetMissionLevelRewardDropId(configDataMissionLevelRewardInfo, p2);
	}

	public DateTime _0024vYD()
	{
		return m_dcBase._0024VdE();
	}

	public void _0024Ubc()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024VYD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
	}

	public void _0024vbc()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024jIe(item2))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Expired);
				}
			}
		}
	}

	private void _0024Vbc(int p1)
	{
		_0024wbc(p1);
		_0024Wbc(p1);
	}

	private void _0024wbc(int p1)
	{
		List<int> list = new List<int>();
		foreach (int item in _0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024yJb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				if (_0024MIe(item2))
				{
					_0024OrB("RemoveCompletedMission, missionId={0}", item2);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024yJb(lbProcessingMission._0024Gje().MissionType))
			{
				list2.Add(lbProcessingMission._0024Hje());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			if (_0024nIe(item3))
			{
				_0024OrB("RemoveProcessingMissionByConfigId, missionId={0}", item3);
			}
		}
	}

	private void _0024Wbc(int p1)
	{
		List<KeyValuePair<int, int>> arenaSeasonMissionIds = ConfigDataLoader.Instance.GetArenaSeasonMissionIds(p1);
		if (arenaSeasonMissionIds == null)
		{
			return;
		}
		DateTime dateTime = _0024GNb._0024kHD();
		foreach (KeyValuePair<int, int> item in arenaSeasonMissionIds)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(key);
			if (configDataMissionInfo != null && MissionHelper._0024yJb(configDataMissionInfo.MissionType))
			{
				_0024VYD(configDataMissionInfo.ID, out var _, out var _);
				if (configDataMissionInfo.MissionType == MissionType.MissionType_ArenaCopreation && value != 0)
				{
					m_dcBase._0024GDE(key, dateTime.AddDays(value));
				}
			}
		}
	}

	private void _0024xbc(int p1, int p2)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	private void _0024Xbc(int p1)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	private void _0024ybc(int p1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo != null && configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission)
		{
			_0024MBc();
		}
	}

	private void _0024Ybc()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024WJb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024MIe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024WJb(lbProcessingMission._0024Gje().MissionType))
			{
				list2.Add(lbProcessingMission._0024Hje());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024nIe(item3);
		}
	}

	private void _0024zbc()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024xJb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024MIe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024xJb(lbProcessingMission._0024Gje().MissionType))
			{
				list2.Add(lbProcessingMission._0024Hje());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024nIe(item3);
		}
	}

	protected bool _0024Zbc()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		DateTime p = m_compBasicCtxBase._0024PUd();
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Kke(p))
		{
			return !iLBOperationalActivityBase._0024Jke(p);
		}
		return false;
	}

	protected bool _0024aBc(int p1)
	{
		if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(p1, out var value))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(value);
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		return iLBOperationalActivityBase?._0024ike(p2) ?? false;
	}

	private void _0024ABc(int p1)
	{
		int num = m_dcBase._0024DDE();
		m_dcBase._0024eDE(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.DailyMissionScoreChange, p1));
		Dictionary<string, string> p2 = new Dictionary<string, string> { 
		{
			"activenum",
			p1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("dailytask", WebActivityEventId.WebActivityEventId_GetDailyMissionScore, p2);
		int num2 = 100;
		if (num < num2 && num + p1 >= num2)
		{
			m_operateLog.OutputWebActivityOperateLog("dailytask", WebActivityEventId.WebActivityEventId_DailyMissionScoreReachHundred);
		}
	}

	protected void _0024bBc(int p1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024VYD(mission, out var _, out var _);
		}
	}

	protected void _0024BBc(int p1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024jIe(mission);
		}
	}

	private void _0024cBc(int p1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1, out var value))
		{
			_0024bBc(value);
			m_dcBase._0024wdE(_0024dBc());
		}
	}

	private void _0024CBc(int p1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1, out var value))
		{
			_0024BBc(value);
			m_dcBase._0024wdE(_0024dBc());
		}
	}

	protected DateTime _0024dBc()
	{
		DayOfWeek dayOfWeek = DayOfWeek.Wednesday;
		int num = 5;
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			return DateTime.MaxValue;
		}
		DateTime maxValue = DateTime.MaxValue;
		DateTime dateTime = iLBOperationalActivityBase._0024Gke();
		DateTime dateTime2 = iLBOperationalActivityBase._0024hke();
		DateTime dateTime3 = m_compBasicCtxBase._0024PUd();
		DateTime dateTime4 = dateTime.Date.AddDays(0 - dateTime.DayOfWeek).AddDays((double)(7 + dayOfWeek)).AddHours(num);
		if (dateTime3 < dateTime4)
		{
			maxValue = dateTime4;
		}
		else
		{
			DateTime dateTime5 = dateTime3.Date.AddDays(0 - dateTime3.DayOfWeek).AddDays((double)dayOfWeek).AddHours(num);
			maxValue = ((dateTime3 < dateTime5) ? dateTime5 : dateTime5.AddDays(7.0));
		}
		return (maxValue < dateTime2) ? maxValue : DateTime.MaxValue;
	}

	protected void _0024DBc()
	{
		_0024OrB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission userId={0}", m_compBasicCtxBase._0024qkD());
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			m_dcBase._0024wdE(DateTime.MaxValue);
			_0024OrB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission has not battle pass activity. stop refresh mission. userId={0}", m_compBasicCtxBase._0024qkD());
			return;
		}
		int value = 0;
		if (!ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024eke(), out value))
		{
			m_dcBase._0024wdE(DateTime.MaxValue);
			_0024OrB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission config error. stop refresh mission. userId={0}", m_compBasicCtxBase._0024qkD());
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(value).MissionList)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(mission);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassWeekly)
			{
				_0024jIe(mission);
				_0024VYD(mission, out var _, out var _);
			}
		}
		_0024hNb._0024oKD();
	}

	protected void _0024eBc()
	{
		if (m_dcBase._0024VdE() <= m_compBasicCtxBase._0024PUd())
		{
			_0024DBc();
			m_dcBase._0024wdE(_0024dBc());
		}
	}

	private void _0024EBc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (!(dateTime < m_dcBase._0024WdE()))
		{
			List<MissionType> p = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024FBc(null, p);
			ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_WeeklyMissionRefreshDayOfWeek;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
			int p3 = 5;
			DateTime nextWeekTime = TimeCaculate.GetNextWeekTime(dateTime, configDataConfigableConstInt, p3);
			m_dcBase._0024xdE(nextWeekTime);
		}
	}

	private void _0024fBc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (!(dateTime < m_dcBase._0024XdE()))
		{
			List<MissionType> p = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024FBc(p, null);
			DateTime p2 = UnnaturalTimeCalculator._0024dNb(dateTime);
			m_dcBase._0024ydE(p2);
		}
	}

	private void _0024FBc(IEnumerable<MissionType> p1, IEnumerable<MissionType> p2)
	{
		List<int> allWeeklyMissions = ConfigDataLoader.Instance.GetAllWeeklyMissions();
		if (allWeeklyMissions.Count == 0)
		{
			return;
		}
		foreach (int item in allWeeklyMissions)
		{
			if (p1 != null && p1.Count() > 0)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
				if (configDataMissionInfo != null && !p1.Contains(configDataMissionInfo.MissionType))
				{
					continue;
				}
			}
			if (p2 != null && p2.Count() > 0)
			{
				ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
				if (configDataMissionInfo2 != null && p2.Contains(configDataMissionInfo2.MissionType))
				{
					continue;
				}
			}
			_0024jIe(item);
			_0024VYD(item, out var _, out var _);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.RefreshWeeklyMission));
	}

	protected bool _0024gBc(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		if (iLBOperationalActivityBase._0024Kke(p2))
		{
			return !iLBOperationalActivityBase._0024Jke(p2);
		}
		return false;
	}

	private void _0024GBc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalWordsAuspicious))
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	private void _0024hBc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalLionDance))
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	private void _0024HBc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalMakeMoneyInfo))
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024PIe()
	{
		if (!_0024iBc())
		{
			_0024LIe(MissionType.MissionType_SpringFestivalPrayer);
		}
	}

	protected bool _0024iBc()
	{
		return m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival) != null;
	}

	protected void _0024IBc(int p1, bool p2)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo == null)
		{
			return;
		}
		int p3 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		ConfigDataGuildConveneInfo configDataGuildConveneInfo = ConfigDataLoader.Instance.GetConfigDataGuildConveneInfo(p3);
		if (p2)
		{
			ILBGamePlayerProcessingMissionBase lb;
			int errCode;
			configDataGuildConveneInfo.Missions.ForEach((int p4) =>
			{
				_0024VYD(p4, out lb, out errCode);
			});
		}
		else
		{
			configDataGuildConveneInfo.Missions.ForEach((int p4) =>
			{
				_0024jIe(p4);
			});
		}
	}

	protected bool _0024jBc(int p1, out int p2)
	{
		if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(p1, out var value))
		{
			p2 = -33;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(value);
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024Jke(p3))
		{
			p2 = 6915;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024JBc()
	{
		if (m_dcBase._0024YdE() != NoviceLevelMissionStatus.Init)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024wjD();
		int minLevelRequire = ConfigDataNoviceLevelMissionInfo.GetMinLevelRequire();
		if (num < minLevelRequire)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024VYD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_NoviceLevelMission, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
		m_dcBase._0024zdE(NoviceLevelMissionStatus.Opened);
		m_dcBase._0024aDE(m_compBasicCtxBase._0024PUd());
	}

	private void _0024kBc(int p1)
	{
		m_dcBase._0024bDE(p1);
	}

	private void _0024KBc(int p1, int p2)
	{
		long num = _0024iNb._0024OQD(StatisticalDataType.ActivityActiveValue, p1);
		num += p2;
		_0024iNb._0024PQD(StatisticalDataType.ActivityActiveValue, p1, num);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.AddActivityActiveValue, p2);
		m_compEventPipeBase._0024StD(p3);
	}

	public void _0024qIe(int p1, int p2)
	{
		_0024OrB("GMAddActivityActiveValue, activityId={0}, addValue={1}", p1, p2);
		_0024KBc(p1, p2);
	}

	public void _0024QIe()
	{
		ILBGamePlayerProcessingMissionBase p;
		int p2;
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationSeason))
		{
			_0024VYD(item.ID, out p, out p2);
		}
		foreach (ConfigDataMissionInfo item2 in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationWeekly))
		{
			_0024VYD(item2.ID, out p, out p2);
		}
	}

	public DateTime _0024pyD()
	{
		return DateTime.MaxValue;
	}

	protected bool _0024lBc()
	{
		return _0024pyD() <= m_compBasicCtxBase._0024PUd();
	}

	public bool _0024PyD()
	{
		if (m_dcBase._0024YdE() == NoviceLevelMissionStatus.Opened)
		{
			return !_0024lBc();
		}
		return false;
	}

	protected bool _0024LBc(int p1)
	{
		if (!_0024PyD())
		{
			return false;
		}
		int levelByMissionId = ConfigDataNoviceLevelMissionInfo.GetLevelByMissionId(p1);
		if (m_compBasicCtxBase._0024wjD() < levelByMissionId)
		{
			return false;
		}
		return true;
	}

	public bool _0024qyD(int p1, bool p2, out int p3)
	{
		if (!_0024PyD())
		{
			p3 = 4614;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(p1) == null)
		{
			p3 = -33;
			return false;
		}
		if (!p2 && !m_dcBase._0024BDE())
		{
			p3 = 4615;
			return false;
		}
		if (m_dcBase._0024ADE() < p1)
		{
			p3 = 4616;
			return false;
		}
		if (m_dcBase._0024CDE(p1, p2))
		{
			p3 = 4617;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024mBc(int p1, bool p2)
	{
		m_dcBase._0024dDE(p1, p2);
	}

	public bool _0024QyD(out int p1)
	{
		if (!_0024PyD())
		{
			p1 = 7121;
			return false;
		}
		if (m_dcBase._0024BDE())
		{
			p1 = 7122;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024rIe(int p1, out int p2)
	{
		if (!_0024PyD())
		{
			p2 = 4614;
			return false;
		}
		int num = m_dcBase._0024ADE();
		_0024kBc(p1 - num);
		p2 = 0;
		return true;
	}

	public bool _0024RIe(out int p1)
	{
		if (!_0024PyD())
		{
			p1 = 4614;
			return false;
		}
		_0024MBc();
		p1 = 0;
		return true;
	}

	private void _0024MBc()
	{
		m_dcBase._0024cDE();
	}

	public virtual void _0024sIe(ILBGamePlayerProcessingMissionBase p1)
	{
		m_dcBase._0024ndE(p1._0024Hje());
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.MissionWaitForConfirm, p1._0024Hje()));
		m_compEventPipeBase._0024stD(p1 as IGameEventPipeListener);
		_0024OrB("OnMissionCompleteWait, userid={0}, missionId={1}", m_compBasicCtxBase._0024qkD(), p1._0024Hje());
		_0024QBc(p1);
	}

	public virtual void _0024SIe(ILBGamePlayerProcessingMissionBase p1, int p2)
	{
		int num = p1._0024Ije();
		int num2 = p2 - num;
		m_dcBase._0024NdE(p1._0024Hje(), p2);
		_0024rBc(p1, p2, num2);
		_0024OrB("OnMissionCompleteCondProgressUpdate, userid={0}, missionId={1} progress={2} addProgress={3}", m_compBasicCtxBase._0024qkD(), p1._0024Hje(), p2, num2);
	}

	public virtual void _0024tIe(ILBGamePlayerProcessingMissionBase p1)
	{
		_0024OrB("OnMissionFail, id={0}", p1._0024Hje());
		_0024nIe(p1._0024Hje());
		_0024RBc(p1);
	}

	public void _0024TIe(int p1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024uIe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	protected virtual void _0024uIe(ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2)
	{
		_0024nIe(p1._0024Hje());
		m_dcBase._0024odE(p1._0024Hje());
		if (MissionHelper._0024XJb(p1._0024Gje().MissionType))
		{
			m_dcBase._0024TdE(1);
		}
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CompleteMission, p1._0024Hje()));
		_0024sBc(p1, p2);
		_0024OIe(p1);
		_0024OrB("OnMissionCompletedConfirm, userid={0}, missionId={1}", m_compBasicCtxBase._0024qkD(), p1._0024Hje());
	}

	protected virtual void _0024UIe(int p1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
		if (activateMissionListByAcceptCondType != null)
		{
			foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
			{
				_0024VYD(item.ID, out var _, out var _);
			}
		}
		_0024JBc();
	}

	protected virtual void _0024vIe()
	{
		_0024Ybc();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024WJb(activateMission.MissionType))
			{
				_0024VYD(activateMission.ID, out var _, out var _);
			}
		}
		m_dcBase._0024UdE(m_compBasicCtxBase._0024wjD());
		m_dcBase._0024EDE(0);
		m_dcBase._0024gDE();
	}

	protected void _0024nBc(GameFunctionType p1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	protected void _0024NBc(int p1, bool p2)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_MonthCardValid);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024VYD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024VIe(ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2)
	{
	}

	protected virtual void _0024wIe(int p1, int p2)
	{
		m_dcBase._0024sdE(p1, p2);
	}

	protected void _0024oBc(int p1, int p2)
	{
		m_dcBase._0024tdE(p1, p2);
	}

	protected virtual void _0024WIe(ILBOperationalActivityBase p1)
	{
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024cBc(p1._0024eke());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024HBc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024hBc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024GBc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024jNb._0024BvD();
			_0024PIe();
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024IBc(p1._0024eke(), p2: true);
			break;
		}
	}

	private void _0024OBc(ILBOperationalActivityBase p1)
	{
		if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(p1._0024eke(), out var value))
		{
			foreach (int item in value)
			{
				_0024jIe(item);
			}
		}
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024CBc(p1._0024eke());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024PIe();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024LIe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024LIe(MissionType.MissionType_SpringFestivalLionDance);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024LIe(MissionType.MissionType_SpringFestivalWordsAuspicious);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024IBc(p1._0024eke(), p2: true);
			break;
		}
	}

	private void _0024pBc(ILBOperationalActivityBase p1)
	{
		if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(p1._0024eke(), out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
			{
				_0024VYD(item, out var _, out var _);
			}
		}
	}

	protected virtual void _0024xIe()
	{
		_0024zbc();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024xJb(activateMission.MissionType))
			{
				_0024VYD(activateMission.ID, out var _, out var _);
			}
		}
	}

	protected void _0024PBc(ILBGamePlayerProcessingMissionBase p1, bool p2 = false)
	{
		if (_0024lNb != null)
		{
			_0024lNb(p1, p2);
		}
	}

	protected void _0024qBc()
	{
		if (_0024LNb != null)
		{
			_0024LNb();
		}
	}

	protected void _0024QBc(ILBGamePlayerProcessingMissionBase p1)
	{
		if (_0024mNb != null)
		{
			_0024mNb(p1);
		}
	}

	protected void _0024rBc(ILBGamePlayerProcessingMissionBase p1, int p2, int p3)
	{
		if (_0024NNb != null)
		{
			_0024NNb(p1, p2, p3);
		}
	}

	protected void _0024RBc(ILBGamePlayerProcessingMissionBase p1)
	{
		if (_0024nNb != null)
		{
			_0024nNb(p1);
		}
	}

	protected void _0024sBc(ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2)
	{
		if (_0024MNb != null)
		{
			_0024MNb(p1, p2);
		}
	}

	protected void _0024SBc(int p1, int p2)
	{
		if (_0024KNb != null)
		{
			_0024KNb(p1, p2);
		}
	}

	public void _0024OyD(IEnumerable<GlobalMissionInfo> p1)
	{
		foreach (GlobalMissionInfo item in p1)
		{
			if (_0024tyD(item.Id))
			{
				continue;
			}
			ILBGamePlayerProcessingMissionBase p2 = _0024oyD(item.Id);
			if (p2 == null || !p2._0024ije())
			{
				if (p2 == null && !_0024VYD(item.Id, out p2, out var p3, p4: false))
				{
					_0024PrB("AcceptMission global failed, id={0} erreCode={1}", item.Id, p3);
				}
				if (p2 != null && p2._0024Ije() < item.Progress)
				{
					m_dcBase._0024NdE(p2._0024Hje(), item.Progress);
					_0024OrB("global mission update progress, id={0} progress={1}", p2._0024Hje(), p2._0024Ije());
					p2._0024lje();
				}
			}
		}
		foreach (ConfigDataMissionInfo config in ConfigDataLoader.Instance.GetAllGlobalMissionConfigs())
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(config.ID);
			if (iLBGamePlayerProcessingMissionBase != null && p1.FirstOrDefault((GlobalMissionInfo globalMissionInfo) => globalMissionInfo.Id == config.ID) == null)
			{
				_0024nIe(iLBGamePlayerProcessingMissionBase._0024Hje());
			}
		}
	}

	protected int _0024tBc(int p1)
	{
		int num = m_compBasicCtxBase._0024wjD();
		ConfigDataLostExpRetrievalInfo configDataLostExpRetrievalInfo = null;
		foreach (KeyValuePair<int, ConfigDataLostExpRetrievalInfo> item in ConfigDataLoader.Instance.GetAllConfigDataLostExpRetrievalInfo())
		{
			ConfigDataLostExpRetrievalInfo value = item.Value;
			if (value.MinLevel <= num && num <= value.MaxLevel)
			{
				configDataLostExpRetrievalInfo = value;
				break;
			}
		}
		int result = 0;
		if (configDataLostExpRetrievalInfo != null)
		{
			int count = configDataLostExpRetrievalInfo.EachLostDayExpRewardDropId.Count;
			if (count > 0)
			{
				result = ((p1 <= count) ? configDataLostExpRetrievalInfo.EachLostDayExpRewardDropId.get_Item(p1 - 1) : configDataLostExpRetrievalInfo.EachLostDayExpRewardDropId.get_Item(count - 1));
			}
		}
		return result;
	}
}

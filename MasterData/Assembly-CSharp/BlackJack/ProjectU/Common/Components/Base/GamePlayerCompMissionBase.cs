using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMissionBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompMissionBase, IGamePlayerMissionBase, IGamePlayerComp, IGameEventPipeListener
{
	protected IMissionDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompArenaBase _0024IKb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompBattlePassBase _0024jKb;

	private IGamePlayerCompCharacterBase _0024JKb;

	private IGamePlayerCompDataStatisticsBase _0024kKb;

	private IGamePlayerCompSelfBuildSectBase _0024KKb;

	private IGamePlayerCompFishBase _0024lKb;

	protected IOperateLog m_operateLog;

	private Func<int> _0024LKb;

	protected List<ILBGamePlayerProcessingMissionBase> m_lbProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> _0024mKb = new List<int>();

	[CompilerGenerated]
	private Action<int, int> _0024MKb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, bool> _0024nKb;

	[CompilerGenerated]
	private Action _0024NKb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024oKb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _0024OKb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024pKb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, int, int> _0024PKb;

	private static readonly List<ILBGamePlayerProcessingMissionBase> _0024qKb = new List<ILBGamePlayerProcessingMissionBase>();

	public event Action<int, int> EventOnAcceptPrayerMission
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024MKb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024MKb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, bool> EventOnAcceptMission
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024nKb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024nKb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnRemoveDailyMission
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024NKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024NKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionCompleteWait
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024oKb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024oKb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024OKb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024OKb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionFailed
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024pKb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024pKb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pKb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, int, int> EventOnMissionCompleteCondProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024PKb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024PKb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PKb, value2, action2);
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
		m_dcBase = _0024kPB()._0024Zld();
		_0024LKb = m_dcBase._0024rve();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024ZMD(this);
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024IKb = _0024kPB()._0024ikD<IGamePlayerCompArenaBase>("Arena");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024jKb = _0024kPB()._0024ikD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024JKb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		_0024kKb = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024KKb = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024lKb = _0024kPB()._0024ikD<IGamePlayerCompFishBase>("Fish");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			switch (iLBOperationalActivityBase._0024eCe())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024pyB(iLBOperationalActivityBase._0024dCe());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024UyB();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024uyB();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024TyB();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024lKb._0024JOD();
				_0024Obe();
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024VyB(iLBOperationalActivityBase._0024dCe(), _1: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
			{
				foreach (int item2 in value)
				{
					_0024ibe(item2);
				}
			}
			switch (iLBOperationalActivityBase._0024eCe())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024PyB(iLBOperationalActivityBase._0024dCe());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024Obe();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024Kbe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024Kbe(MissionType.MissionType_SpringFestivalLionDance);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024Kbe(MissionType.MissionType_SpringFestivalWordsAuspicious);
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024VyB(iLBOperationalActivityBase._0024dCe(), _1: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
			{
				return;
			}
			foreach (int item3 in value)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item3);
				if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
				{
					_0024cSD(item3, out var _, out var _);
				}
			}
		};
		List<int> list = null;
		foreach (ProcessingMissionInfo item4 in m_dcBase._0024Nve())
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
				ILBGamePlayerProcessingMissionBase item = _0024nbe(item4);
				m_lbProcessingMissions.Add(item);
			}
		}
		if (list != null)
		{
			foreach (int item5 in list)
			{
				m_dcBase._0024nve(item5);
			}
		}
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			list.Add(lbProcessingMission._0024GBe());
		}
		foreach (int item in list)
		{
			_0024URD(item)?._0024kBe();
		}
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission2 in m_lbProcessingMissions)
		{
			if (!lbProcessingMission2._0024hBe())
			{
				m_compEventPipeBase._0024ZMD(lbProcessingMission2 as LBGamePlayerProcessingMissionBase);
			}
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024LyB();
			foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024njb(activateMission.MissionType))
				{
					_0024cSD(activateMission.ID, out var _, out var _);
				}
			}
			m_dcBase._0024Vve(m_compBasicCtxBase._0024VdD());
			m_dcBase._0024FVe(0);
			m_dcBase._0024hVe();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += delegate
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item2 in activateMissionListByAcceptCondType)
				{
					_0024cSD(item2.ID, out var _, out var _);
				}
			}
			_0024WyB();
		};
		m_compFuncOpenBase.EventGameFuncOpen += delegate
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item3 in activateMissionListByAcceptCondType)
				{
					_0024cSD(item3.ID, out var _, out var _);
				}
			}
		};
		m_compResourceBase.MonthCardValidEvent += delegate
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_MonthCardValid);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item4 in activateMissionListByAcceptCondType)
				{
					_0024cSD(item4.ID, out var _, out var _);
				}
			}
		};
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			_0024myB();
			foreach (ConfigDataMissionInfo activateMission2 in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024Njb(activateMission2.MissionType))
				{
					_0024cSD(activateMission2.ID, out var _, out var _);
				}
			}
		};
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		m_compBasicCtxBase._0024Jpd();
		_0024ryB();
		_0024RyB();
		_0024syB();
		_0024ByB();
		_0024mKb.Clear();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission._0024jBe())
			{
				_0024mKb.Add(lbProcessingMission._0024GBe());
			}
		}
		foreach (int item in _0024mKb)
		{
			_0024URD(item)?._0024JBe();
		}
	}

	private void _0024ByB()
	{
		foreach (ConfigDataMissionInfo item in _0024cyB())
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	private IEnumerable<ConfigDataMissionInfo> _0024cyB()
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

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024tRD()
	{
		return m_lbProcessingMissions;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024TRD(MissionType _1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = null;
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission != null && lbProcessingMission._0024FBe().MissionType == _1)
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
		return _0024qKb;
	}

	public IEnumerable<int> _0024uRD()
	{
		return m_dcBase._0024Qve();
	}

	public bool _0024ZRD(int _1)
	{
		return m_dcBase._0024qve(_1);
	}

	public bool _0024asD(int _1)
	{
		if (_0024ZRD(_1))
		{
			return true;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			return true;
		}
		return false;
	}

	public bool _0024vsD(int _1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024GBe() == _1) != null;
	}

	public bool _0024VsD(ILBGamePlayerProcessingMissionBase _1)
	{
		int num = _1?._0024gBe() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		foreach (ItemInfo item in DropHelper._0024SGb(num))
		{
			if (m_compBagBase._0024hCD(item.ItemType, item.ItemId, item.Count))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024wsD(int _1)
	{
		return m_dcBase._0024sve(_1);
	}

	public NoviceStageStatus _0024WsD(int _1, int _1)
	{
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(_1);
		if (configDataNoviceMissionRewardInfo == null || _1 >= configDataNoviceMissionRewardInfo.NovicePoints.Count || _1 < 0)
		{
			return NoviceStageStatus.Unreached;
		}
		if (_0024wsD(_1) < configDataNoviceMissionRewardInfo.NovicePoints.get_Item(_1))
		{
			return NoviceStageStatus.Unreached;
		}
		if (m_dcBase._0024Sve(_1, _1))
		{
			return NoviceStageStatus.RewardReceived;
		}
		return NoviceStageStatus.Reached;
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024xsD(int _1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				list.Add(iLBGamePlayerProcessingMissionBase);
			}
		}
		return list;
	}

	public List<int> _0024XsD(int _1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			if (_0024ZRD(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public DateTime _0024ysD()
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(1);
		return m_compBasicCtxBase._0024DDD().AddSeconds(configDataNoviceMissionInfo.DeactivateTime);
	}

	public bool _0024YsD()
	{
		return m_compBasicCtxBase._0024Jpd() > _0024ysD();
	}

	public bool _0024CyB(int _1)
	{
		int num = -1;
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			if (item.Value.AcceptQuest.Contains(_1))
			{
				num = item.Key;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		if (num > _0024zsD() + 1)
		{
			return false;
		}
		return true;
	}

	public bool _0024dyB(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (iLBOperationalActivityBase == null || configDataMissionInfo == null)
		{
			return false;
		}
		if (configDataMissionInfo.AcceptCondList == null || configDataMissionInfo.AcceptCondList.Count <= 0)
		{
			return false;
		}
		MissionAcceptCondInfo missionAcceptCondInfo = configDataMissionInfo.AcceptCondList.get_Item(0);
		DateTime dateTime = iLBOperationalActivityBase._0024FCe();
		DateTime dateTime2 = m_compBasicCtxBase._0024Jpd();
		DateTime dateTime3 = m_compBasicCtxBase._0024fDD(dateTime2);
		DateTime dateTime4 = m_compBasicCtxBase._0024fDD(dateTime);
		return (dateTime3 - dateTime4).Days + 1 >= missionAcceptCondInfo.P2;
	}

	public bool _0024yRD(int _1, out int _1)
	{
		if (m_dcBase._0024EVe() < _1)
		{
			_1 = 4618;
			return false;
		}
		if (m_dcBase._0024gVe(_1))
		{
			_1 = 4619;
			return false;
		}
		ConfigDataDailyMissionScoreRewardInfo rewardInfo = ConfigDataDailyMissionScoreRewardInfo.GetRewardInfo(m_dcBase._0024wve());
		if (rewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!rewardInfo.ScoreList.Contains(_1))
		{
			_1 = -33;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024YRD(int _1)
	{
		_0024URD(_1)?._0024kBe();
	}

	public bool _0024ibe(int _1)
	{
		if (_0024ZRD(_1))
		{
			return _0024Lbe(_1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			return _0024mbe(iLBGamePlayerProcessingMissionBase._0024GBe());
		}
		return false;
	}

	public ILBGamePlayerProcessingMissionBase _0024URD(int _1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024GBe() == _1);
	}

	public bool _0024Ibe(int _1, out int _1, bool _1 = true)
	{
		_1 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo == null)
		{
			_1 = 4603;
			return false;
		}
		if (_0024ZRD(_1))
		{
			_1 = 4600;
			return false;
		}
		if (_0024vsD(_1))
		{
			_1 = 4601;
			return false;
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeDaily || configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeChallenge)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataMissionInfo.RelatedActivityId);
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
			{
				_1 = 6907;
				return false;
			}
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_BattlePass || configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassDaily || configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassWeekly)
		{
			if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(_1, out var value))
			{
				_1 = 6906;
				return false;
			}
			if (m_compOperationalActivityBase._0024eTD(value) == null)
			{
				_1 = 6907;
				return false;
			}
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_GuildConvene)
		{
			if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(_1, out var value2))
			{
				_1 = 6906;
				return false;
			}
			if (m_compOperationalActivityBase._0024eTD(value2) == null)
			{
				_1 = 6907;
				return false;
			}
		}
		if ((configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationSeason || configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationWeekly) && !_0024KKb._0024Ffe(out _1))
		{
			return false;
		}
		if (configDataMissionInfo.RelatedActivityId > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024eTD(configDataMissionInfo.RelatedActivityId);
			DateTime dateTime2 = m_compBasicCtxBase._0024Jpd();
			if (iLBOperationalActivityBase2 == null || !iLBOperationalActivityBase2._0024hCe(dateTime2))
			{
				_1 = 6907;
				return false;
			}
			if (!iLBOperationalActivityBase2._0024mCe(_1, out _1))
			{
				return false;
			}
		}
		if (_1)
		{
			return _0024jbe(_1, out _1);
		}
		return true;
	}

	public bool _0024jbe(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo == null)
		{
			_1 = 4603;
			return false;
		}
		if (!_0024DyB(configDataMissionInfo))
		{
			_1 = 4613;
			return false;
		}
		foreach (MissionAcceptCondInfo acceptCond in configDataMissionInfo.AcceptCondList)
		{
			if (!_0024fyB(acceptCond))
			{
				_1 = 4604;
				return false;
			}
		}
		return true;
	}

	private bool _0024DyB(ConfigDataMissionInfo _1)
	{
		if (string.IsNullOrEmpty(_1.StartTimeStr) && string.IsNullOrEmpty(_1.EndTimeStr))
		{
			return true;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < _1.StartTime)
		{
			return false;
		}
		if (dateTime >= _1.EndTime)
		{
			return false;
		}
		return true;
	}

	public bool _0024cSD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false)
	{
		_1 = null;
		_1 = 0;
		if (!_0024Ibe(_1, out _1, _1))
		{
			return false;
		}
		ProcessingMissionInfo processingMissionInfo = _0024hyB(_1);
		_0024obe(processingMissionInfo, out _1, _1);
		_0024gyB(_1);
		_0024lPB("accept mission, missionType={0} MissionId={1}", _1._0024FBe().MissionType, _1);
		return true;
	}

	public bool _0024XRD(int _1, out int _1)
	{
		_1 = 0;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			_1 = 4609;
			return false;
		}
		if (iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			_1 = 0;
			return true;
		}
		m_dcBase._0024Ove(iLBGamePlayerProcessingMissionBase._0024GBe(), iLBGamePlayerProcessingMissionBase._0024iBe());
		_0024rbe(iLBGamePlayerProcessingMissionBase);
		return true;
	}

	public virtual GameFunctionType _0024Qtd(MissionType _1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_None;
		switch (_1)
		{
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

	public IEnumerable<ConfigDataMissionInfo> _0024Jbe()
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024tRD())
		{
			if (item._0024hBe() && MissionHelper._0024Ojb(item._0024FBe().MissionType))
			{
				yield return item._0024FBe();
			}
		}
	}

	public bool _0024kbe(out int _1)
	{
		if (!_0024IKb._0024kBD())
		{
			_1 = 4002;
			return false;
		}
		int num = _0024IKb._0024acD();
		if (ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(num) == null)
		{
			_1 = 4603;
			return false;
		}
		_0024IyB(num);
		_1 = 0;
		return true;
	}

	public void _0024Kbe(MissionType _1, bool _1 = true)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024TRD(_1))
		{
			_0024mbe(item._0024GBe());
		}
		if (!_1)
		{
			return;
		}
		List<int> list = null;
		foreach (int item2 in _0024uRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == _1)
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
			_0024Lbe(item3);
		}
	}

	public void _0024lbe(int _1, int _1, string _1)
	{
		m_dcBase._0024Rve(_1, _1);
		m_operateLog.OutputActivityFreshProgressStatusOperateLog(_1, _1, m_dcBase._0024sve(_1), GameFunctionType.GameFunctionType_SevenActivity, _1);
	}

	public void _0024eyB(int _1)
	{
		m_compOperationalActivityBase._0024Qde(_1);
	}

	public void _0024EyB(int _1, int _1)
	{
		_0024kPB()._0024nLd()?._0024pVe(_1, _1);
	}

	public bool _0024fyB(MissionAcceptCondInfo _1)
	{
		switch (_1.CondType)
		{
		case MissionAcceptCondType.MissionAcceptCondType_PlayerLevel:
			return m_compBasicCtxBase._0024VdD() >= _1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_PreMission:
			return _0024ZRD(_1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_TimePeriod:
		{
			DateTime dateTime2 = m_compBasicCtxBase._0024Jpd();
			DayOfWeek dayOfWeek = m_compBasicCtxBase._0024EDD();
			if (_1.P1 == 0 || (dayOfWeek == DayOfWeek.Sunday && _1.P1 == 7) || dayOfWeek == (DayOfWeek)_1.P1)
			{
				int num = UnnaturalTimeCalculator._0024SMb(dateTime2);
				if (_1.P2 <= num && _1.P3 > num)
				{
					return true;
				}
			}
			break;
		}
		case MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen:
		{
			int _2;
			return m_compFuncOpenBase._0024lpD((GameFunctionType)_1.P1, out _2);
		}
		case MissionAcceptCondType.MissionAcceptCondType_MonthCardValid:
			return m_compResourceBase._0024juD(_1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_ArenaSeason:
			return _0024IKb._0024acD() == _1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_BackFlowEnabled:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
			if (iLBOperationalActivityBase2 != null)
			{
				return iLBOperationalActivityBase2._0024dCe() == _1.P1;
			}
			return false;
		}
		case MissionAcceptCondType.MissionAcceptCondType_HasSkin:
		{
			int p = _1.P1;
			return _0024JKb._0024MhD(p);
		}
		case MissionAcceptCondType.MissionAcceptCondType_ActivityInTime:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1.P1);
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			return iLBOperationalActivityBase?._0024hCe(dateTime) ?? false;
		}
		}
		return false;
	}

	public bool _0024Lbe(int _1)
	{
		bool flag = m_dcBase._0024Pve(_1);
		if (flag)
		{
			_0024lPB("RemoveCompletedMission success, missionId={0}", _1);
		}
		else
		{
			_0024mPB("RemoveCompletedMission failed, missionId={0}", _1);
		}
		return flag;
	}

	public bool _0024mbe(int _1)
	{
		if (!m_dcBase._0024nve(_1))
		{
			_0024mPB("Remove DC Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024PeD(), _1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024FyB(iLBGamePlayerProcessingMissionBase._0024FBe().MissionType, iLBGamePlayerProcessingMissionBase._0024GBe());
			m_lbProcessingMissions.Remove(iLBGamePlayerProcessingMissionBase);
			m_compEventPipeBase._0024anD(iLBGamePlayerProcessingMissionBase as LBGamePlayerProcessingMissionBase);
			_0024lPB("RemoveProcessingMission success, MissionId={0}", _1);
		}
		else
		{
			_0024mPB("Remove LB Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024PeD(), _1);
		}
		return true;
	}

	public void _0024Mbe(int _1)
	{
		m_dcBase._0024FVe(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.ArenaSeasonRefresh:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			_0024IyB(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.CharAddSkin:
		{
			GameEventDefault obj = _1 as GameEventDefault;
			int p2 = obj.m_p1;
			int p3 = obj.m_p2;
			_0024kyB(p2, p3);
			break;
		}
		case GameEventIdDefine.CharacterAdd:
		{
			int p = (_1 as GameEventDefault).m_p1;
			_0024KyB(p);
			break;
		}
		case GameEventIdDefine.BuyItemFromGiftStore:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024lyB(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024FyB(MissionType _1, int _1)
	{
		switch (_1)
		{
		case MissionType.MissionType_SpringFestivalPrayer:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalPrayer, _1, ActivityStatusType.ActivityStatusType_Expired);
			break;
		case MissionType.MissionType_SpringFestivalLionDance:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalLionDance, _1, ActivityStatusType.ActivityStatusType_Expired);
			break;
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalMakeMoney, _1, ActivityStatusType.ActivityStatusType_Expired);
			break;
		}
	}

	private void _0024gyB(ILBGamePlayerProcessingMissionBase _1)
	{
		switch (_1._0024FBe().MissionType)
		{
		case MissionType.MissionType_SpringFestivalPrayer:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalPrayer, _1._0024GBe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalLionDance:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalLionDance, _1._0024GBe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalMakeMoney, _1._0024GBe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_GuildConvene:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_GuildConvene, _1._0024GBe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_BackFlow:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_BackFlow, _1._0024GBe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		}
	}

	private IEnumerable<int> _0024GyB()
	{
		foreach (int item in _0024uRD())
		{
			if (ConfigDataLoader.Instance.GetConfigDataMissionInfo(item).MissionType == MissionType.MissionType_SpringFestivalPrayer)
			{
				yield return item;
			}
		}
	}

	private ProcessingMissionInfo _0024hyB(int _1)
	{
		return new ProcessingMissionInfo
		{
			m_id = _1,
			m_progress = 0,
			m_completedWaitConfirm = false,
			m_rewardLockTime = DateTime.MinValue
		};
	}

	protected virtual ILBGamePlayerProcessingMissionBase _0024nbe(ProcessingMissionInfo _1)
	{
		return new LBGamePlayerProcessingMissionBase(_1, this, _0024kPB()._0024IkD());
	}

	protected virtual void _0024Nbe(ILBGamePlayerProcessingMissionBase _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = _1._0024FBe();
		for (int i = 0; i < configDataMissionInfo.PostEventList.Count; i++)
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(i);
			switch (missionPostEventInfo.PostEventType)
			{
			case MissionPostEventType.MissionPostEventType_PushMission:
			{
				_0024cSD(missionPostEventInfo.P1, out var _, out var _);
				break;
			}
			case MissionPostEventType.MissionPostEventType_NoviceAddScore:
				_0024lbe(missionPostEventInfo.P1, missionPostEventInfo.P2, configDataMissionInfo.ID.ToString());
				break;
			case MissionPostEventType.MissionPostEventType_BackFlowAddScore:
				_0024eyB(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_MoziAddScore:
				_0024EyB(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_BattlePassAddExp:
				_0024jKb._0024TED(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_NoviceLevelAddScore:
				_0024xyB(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_AddActivityActiveValue:
				_0024XyB(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_DailyMissionAddScore:
				_0024NyB(missionPostEventInfo.P1);
				break;
			}
		}
	}

	protected virtual void _0024obe(ProcessingMissionInfo _1, out ILBGamePlayerProcessingMissionBase _1, bool _1 = false)
	{
		_1 = _0024nbe(_1);
		m_dcBase._0024Mve(_1);
		m_lbProcessingMissions.Add(_1);
		m_compEventPipeBase._0024ZMD(_1 as LBGamePlayerProcessingMissionBase);
		_0024CYB(_1, _1);
		_1._0024kBe();
	}

	public int _0024zsD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024DDD();
		DateTime dateTime2 = m_compBasicCtxBase._0024Jpd();
		DateTime dateTime3 = m_compBasicCtxBase._0024fDD(dateTime);
		return (m_compBasicCtxBase._0024fDD(dateTime2) - dateTime3).Days;
	}

	public bool _0024ZsD(int _1, int _1, out int _1)
	{
		if (_0024YsD())
		{
			_1 = 4608;
			return false;
		}
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(_1);
		if (configDataNoviceMissionRewardInfo == null)
		{
			_1 = -33;
			return false;
		}
		int num = configDataNoviceMissionRewardInfo.ExtraPoints.FindIndex((int num2) => num2 == _1);
		if (num == -1)
		{
			_1 = -33;
			return false;
		}
		if (num >= configDataNoviceMissionRewardInfo.ExtraRewards.Count)
		{
			_1 = -111;
			return false;
		}
		if (_0024wsD(_1) < configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(num))
		{
			_1 = 4606;
			return false;
		}
		if (m_dcBase._0024Tve(_1, _1))
		{
			_1 = 4607;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024aSD()
	{
		return m_dcBase._0024vve();
	}

	public int _0024ASD()
	{
		return m_dcBase._0024wve();
	}

	public int _0024bSD(int _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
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
		int num = _0024ASD();
		if (configDataMissionInfo.MissionType == MissionType.MissionType_NoviceLevelMission)
		{
			num = m_compBasicCtxBase._0024VdD();
		}
		return ConfigDataLoader.Instance.GetMissionLevelRewardDropId(configDataMissionLevelRewardInfo, num);
	}

	public DateTime _0024BSD()
	{
		return m_dcBase._0024Wve();
	}

	public void _0024HyB()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024cSD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
	}

	public void _0024iyB()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024ibe(item2))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Expired);
				}
			}
		}
	}

	private void _0024IyB(int _1)
	{
		_0024jyB(_1);
		_0024JyB(_1);
	}

	private void _0024jyB(int _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _0024uRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024Ojb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				if (_0024Lbe(item2))
				{
					_0024lPB("RemoveCompletedMission, missionId={0}", item2);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024Ojb(lbProcessingMission._0024FBe().MissionType))
			{
				list2.Add(lbProcessingMission._0024GBe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			if (_0024mbe(item3))
			{
				_0024lPB("RemoveProcessingMissionByConfigId, missionId={0}", item3);
			}
		}
	}

	private void _0024JyB(int _1)
	{
		List<KeyValuePair<int, int>> arenaSeasonMissionIds = ConfigDataLoader.Instance.GetArenaSeasonMissionIds(_1);
		if (arenaSeasonMissionIds == null)
		{
			return;
		}
		DateTime dateTime = _0024IKb._0024JBD();
		foreach (KeyValuePair<int, int> item in arenaSeasonMissionIds)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(key);
			if (configDataMissionInfo != null && MissionHelper._0024Ojb(configDataMissionInfo.MissionType))
			{
				_0024cSD(configDataMissionInfo.ID, out var _, out var _);
				if (configDataMissionInfo.MissionType == MissionType.MissionType_ArenaCopreation && value != 0)
				{
					m_dcBase._0024HVe(key, dateTime.AddDays(value));
				}
			}
		}
	}

	private void _0024kyB(int _1, int _1)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	private void _0024KyB(int _1)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	private void _0024lyB(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo != null && configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission)
		{
			_0024ZyB();
		}
	}

	private void _0024LyB()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024uRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024njb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024Lbe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024njb(lbProcessingMission._0024FBe().MissionType))
			{
				list2.Add(lbProcessingMission._0024GBe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024mbe(item3);
		}
	}

	private void _0024myB()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024uRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024Njb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024Lbe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024Njb(lbProcessingMission._0024FBe().MissionType))
			{
				list2.Add(lbProcessingMission._0024GBe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024mbe(item3);
		}
	}

	protected bool _0024MyB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024JCe(dateTime))
		{
			return !iLBOperationalActivityBase._0024ICe(dateTime);
		}
		return false;
	}

	protected bool _0024nyB(int _1)
	{
		if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(_1, out var value))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(value);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		return iLBOperationalActivityBase?._0024hCe(dateTime) ?? false;
	}

	private void _0024NyB(int _1)
	{
		int num = m_dcBase._0024EVe();
		m_dcBase._0024fVe(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.DailyMissionScoreChange, _1));
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"activenum",
			_1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("dailytask", WebActivityEventId.WebActivityEventId_GetDailyMissionScore, dictionary);
		int num2 = 100;
		if (num < num2 && num + _1 >= num2)
		{
			m_operateLog.OutputWebActivityOperateLog("dailytask", WebActivityEventId.WebActivityEventId_DailyMissionScoreReachHundred);
		}
	}

	protected void _0024oyB(int _1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024cSD(mission, out var _, out var _);
		}
	}

	protected void _0024OyB(int _1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024ibe(mission);
		}
	}

	private void _0024pyB(int _1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1, out var value))
		{
			_0024oyB(value);
			m_dcBase._0024xve(_0024qyB());
		}
	}

	private void _0024PyB(int _1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1, out var value))
		{
			_0024OyB(value);
			m_dcBase._0024xve(_0024qyB());
		}
	}

	protected DateTime _0024qyB()
	{
		DayOfWeek dayOfWeek = DayOfWeek.Wednesday;
		int num = 5;
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			return DateTime.MaxValue;
		}
		DateTime maxValue = DateTime.MaxValue;
		DateTime dateTime = iLBOperationalActivityBase._0024FCe();
		DateTime dateTime2 = iLBOperationalActivityBase._0024gCe();
		DateTime dateTime3 = m_compBasicCtxBase._0024Jpd();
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

	protected void _0024QyB()
	{
		_0024lPB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission userId={0}", m_compBasicCtxBase._0024PeD());
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			m_dcBase._0024xve(DateTime.MaxValue);
			_0024lPB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission has not battle pass activity. stop refresh mission. userId={0}", m_compBasicCtxBase._0024PeD());
			return;
		}
		int value = 0;
		if (!ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024dCe(), out value))
		{
			m_dcBase._0024xve(DateTime.MaxValue);
			_0024lPB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission config error. stop refresh mission. userId={0}", m_compBasicCtxBase._0024PeD());
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(value).MissionList)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(mission);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassWeekly)
			{
				_0024ibe(mission);
				_0024cSD(mission, out var _, out var _);
			}
		}
		_0024jKb._0024NED();
	}

	protected void _0024ryB()
	{
		if (m_dcBase._0024Wve() <= m_compBasicCtxBase._0024Jpd())
		{
			_0024QyB();
			m_dcBase._0024xve(_0024qyB());
		}
	}

	private void _0024RyB()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!(dateTime < m_dcBase._0024Xve()))
		{
			List<MissionType> list = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024SyB(null, list);
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_WeeklyMissionRefreshDayOfWeek;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			int num = 5;
			DateTime nextWeekTime = TimeCaculate.GetNextWeekTime(dateTime, configDataConfigableConstInt, num);
			m_dcBase._0024yve(nextWeekTime);
		}
	}

	private void _0024syB()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!(dateTime < m_dcBase._0024Yve()))
		{
			List<MissionType> list = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024SyB(list, null);
			DateTime dateTime2 = UnnaturalTimeCalculator._0024TMb(dateTime);
			m_dcBase._0024zve(dateTime2);
		}
	}

	private void _0024SyB(IEnumerable<MissionType> _1, IEnumerable<MissionType> _1)
	{
		List<int> allWeeklyMissions = ConfigDataLoader.Instance.GetAllWeeklyMissions();
		if (allWeeklyMissions.Count == 0)
		{
			return;
		}
		foreach (int item in allWeeklyMissions)
		{
			if (_1 != null && _1.Count() > 0)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
				if (configDataMissionInfo != null && !_1.Contains(configDataMissionInfo.MissionType))
				{
					continue;
				}
			}
			if (_1 != null && _1.Count() > 0)
			{
				ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
				if (configDataMissionInfo2 != null && _1.Contains(configDataMissionInfo2.MissionType))
				{
					continue;
				}
			}
			_0024ibe(item);
			_0024cSD(item, out var _, out var _);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.RefreshWeeklyMission));
	}

	protected bool _0024tyB(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBOperationalActivityBase._0024JCe(dateTime))
		{
			return !iLBOperationalActivityBase._0024ICe(dateTime);
		}
		return false;
	}

	private void _0024TyB()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalWordsAuspicious))
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	private void _0024uyB()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalLionDance))
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	private void _0024UyB()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalMakeMoneyInfo))
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024Obe()
	{
		if (!_0024vyB())
		{
			_0024Kbe(MissionType.MissionType_SpringFestivalPrayer);
		}
	}

	protected bool _0024vyB()
	{
		return m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival) != null;
	}

	protected void _0024VyB(int _1, bool _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo == null)
		{
			return;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		ConfigDataGuildConveneInfo configDataGuildConveneInfo = ConfigDataLoader.Instance.GetConfigDataGuildConveneInfo(p);
		if (_1)
		{
			ILBGamePlayerProcessingMissionBase lb;
			int errCode;
			configDataGuildConveneInfo.Missions.ForEach((int num) =>
			{
				_0024cSD(num, out lb, out errCode);
			});
		}
		else
		{
			configDataGuildConveneInfo.Missions.ForEach((int num) =>
			{
				_0024ibe(num);
			});
		}
	}

	protected bool _0024wyB(int _1, out int _1)
	{
		if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(_1, out var value))
		{
			_1 = -33;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(value);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024ICe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024WyB()
	{
		if (m_dcBase._0024Zve() != NoviceLevelMissionStatus.Init)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024VdD();
		int minLevelRequire = ConfigDataNoviceLevelMissionInfo.GetMinLevelRequire();
		if (num < minLevelRequire)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024cSD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_NoviceLevelMission, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
		m_dcBase._0024aVe(NoviceLevelMissionStatus.Opened);
		m_dcBase._0024bVe(m_compBasicCtxBase._0024Jpd());
	}

	private void _0024xyB(int _1)
	{
		m_dcBase._0024cVe(_1);
	}

	private void _0024XyB(int _1, int _1)
	{
		long num = _0024kKb._0024WkD(StatisticalDataType.ActivityActiveValue, _1);
		num += _1;
		_0024kKb._0024XkD(StatisticalDataType.ActivityActiveValue, _1, num);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AddActivityActiveValue, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public void _0024pbe(int _1, int _1)
	{
		_0024lPB("GMAddActivityActiveValue, activityId={0}, addValue={1}", _1, _1);
		_0024XyB(_1, _1);
	}

	public void _0024Pbe()
	{
		ILBGamePlayerProcessingMissionBase ;
		int _2;
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationSeason))
		{
			_0024cSD(item.ID, out , out _2);
		}
		foreach (ConfigDataMissionInfo item2 in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationWeekly))
		{
			_0024cSD(item2.ID, out , out _2);
		}
	}

	public DateTime _0024VRD()
	{
		return DateTime.MaxValue;
	}

	protected bool _0024yyB()
	{
		return _0024VRD() <= m_compBasicCtxBase._0024Jpd();
	}

	public bool _0024wRD()
	{
		if (m_dcBase._0024Zve() == NoviceLevelMissionStatus.Opened)
		{
			return !_0024yyB();
		}
		return false;
	}

	protected bool _0024YyB(int _1)
	{
		if (!_0024wRD())
		{
			return false;
		}
		int levelByMissionId = ConfigDataNoviceLevelMissionInfo.GetLevelByMissionId(_1);
		if (m_compBasicCtxBase._0024VdD() < levelByMissionId)
		{
			return false;
		}
		return true;
	}

	public bool _0024WRD(int _1, bool _1, out int _1)
	{
		if (!_0024wRD())
		{
			_1 = 4614;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_1 && !m_dcBase._0024CVe())
		{
			_1 = 4615;
			return false;
		}
		if (m_dcBase._0024BVe() < _1)
		{
			_1 = 4616;
			return false;
		}
		if (m_dcBase._0024DVe(_1, _1))
		{
			_1 = 4617;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024zyB(int _1, bool _1)
	{
		m_dcBase._0024eVe(_1, _1);
	}

	public bool _0024xRD(out int _1)
	{
		if (!_0024wRD())
		{
			_1 = 7121;
			return false;
		}
		if (m_dcBase._0024CVe())
		{
			_1 = 7122;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024qbe(int _1, out int _1)
	{
		if (!_0024wRD())
		{
			_1 = 4614;
			return false;
		}
		int num = m_dcBase._0024BVe();
		_0024xyB(_1 - num);
		_1 = 0;
		return true;
	}

	public bool _0024Qbe(out int _1)
	{
		if (!_0024wRD())
		{
			_1 = 4614;
			return false;
		}
		_0024ZyB();
		_1 = 0;
		return true;
	}

	private void _0024ZyB()
	{
		m_dcBase._0024dVe();
	}

	public virtual void _0024rbe(ILBGamePlayerProcessingMissionBase _1)
	{
		m_dcBase._0024ove(_1._0024GBe());
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.MissionWaitForConfirm, _1._0024GBe()));
		m_compEventPipeBase._0024anD(_1 as IGameEventPipeListener);
		_0024lPB("OnMissionCompleteWait, userid={0}, missionId={1}", m_compBasicCtxBase._0024PeD(), _1._0024GBe());
		_0024DYB(_1);
	}

	public virtual void _0024Rbe(ILBGamePlayerProcessingMissionBase _1, int _1)
	{
		int num = _1._0024HBe();
		int num2 = _1 - num;
		m_dcBase._0024Ove(_1._0024GBe(), _1);
		_0024eYB(_1, _1, num2);
		_0024lPB("OnMissionCompleteCondProgressUpdate, userid={0}, missionId={1} progress={2} addProgress={3}", m_compBasicCtxBase._0024PeD(), _1._0024GBe(), _1, num2);
	}

	public virtual void _0024sbe(ILBGamePlayerProcessingMissionBase _1)
	{
		_0024lPB("OnMissionFail, id={0}", _1._0024GBe());
		_0024mbe(_1._0024GBe());
		_0024EYB(_1);
	}

	public void _0024Sbe(int _1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024tbe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	protected virtual void _0024tbe(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		_0024mbe(_1._0024GBe());
		m_dcBase._0024pve(_1._0024GBe());
		if (MissionHelper._0024ojb(_1._0024FBe().MissionType))
		{
			m_dcBase._0024Uve(1);
		}
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CompleteMission, _1._0024GBe()));
		_0024fYB(_1, _1);
		_0024Nbe(_1);
		_0024lPB("OnMissionCompletedConfirm, userid={0}, missionId={1}", m_compBasicCtxBase._0024PeD(), _1._0024GBe());
	}

	protected virtual void _0024Tbe(int _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
		if (activateMissionListByAcceptCondType != null)
		{
			foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
			{
				_0024cSD(item.ID, out var _, out var _);
			}
		}
		_0024WyB();
	}

	protected virtual void _0024ube()
	{
		_0024LyB();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024njb(activateMission.MissionType))
			{
				_0024cSD(activateMission.ID, out var _, out var _);
			}
		}
		m_dcBase._0024Vve(m_compBasicCtxBase._0024VdD());
		m_dcBase._0024FVe(0);
		m_dcBase._0024hVe();
	}

	protected void _0024aYB(GameFunctionType _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	protected void _0024AYB(int _1, bool _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_MonthCardValid);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024cSD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024Ube(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
	}

	protected virtual void _0024vbe(int _1, int _1)
	{
		m_dcBase._0024tve(_1, _1);
	}

	protected void _0024bYB(int _1, int _1)
	{
		m_dcBase._0024uve(_1, _1);
	}

	protected virtual void _0024Vbe(ILBOperationalActivityBase _1)
	{
		switch (_1._0024eCe())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024pyB(_1._0024dCe());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024UyB();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024uyB();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024TyB();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024lKb._0024JOD();
			_0024Obe();
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024VyB(_1._0024dCe(), _1: true);
			break;
		}
	}

	private void _0024BYB(ILBOperationalActivityBase _1)
	{
		if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(_1._0024dCe(), out var value))
		{
			foreach (int item in value)
			{
				_0024ibe(item);
			}
		}
		switch (_1._0024eCe())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024PyB(_1._0024dCe());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024Obe();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024Kbe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024Kbe(MissionType.MissionType_SpringFestivalLionDance);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024Kbe(MissionType.MissionType_SpringFestivalWordsAuspicious);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024VyB(_1._0024dCe(), _1: true);
			break;
		}
	}

	private void _0024cYB(ILBOperationalActivityBase _1)
	{
		if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(_1._0024dCe(), out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
			{
				_0024cSD(item, out var _, out var _);
			}
		}
	}

	protected virtual void _0024wbe()
	{
		_0024myB();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024Njb(activateMission.MissionType))
			{
				_0024cSD(activateMission.ID, out var _, out var _);
			}
		}
	}

	protected void _0024CYB(ILBGamePlayerProcessingMissionBase _1, bool _1 = false)
	{
		if (_0024nKb != null)
		{
			_0024nKb(_1, _1);
		}
	}

	protected void _0024dYB()
	{
		if (_0024NKb != null)
		{
			_0024NKb();
		}
	}

	protected void _0024DYB(ILBGamePlayerProcessingMissionBase _1)
	{
		if (_0024oKb != null)
		{
			_0024oKb(_1);
		}
	}

	protected void _0024eYB(ILBGamePlayerProcessingMissionBase _1, int _1, int _1)
	{
		if (_0024PKb != null)
		{
			_0024PKb(_1, _1, _1);
		}
	}

	protected void _0024EYB(ILBGamePlayerProcessingMissionBase _1)
	{
		if (_0024pKb != null)
		{
			_0024pKb(_1);
		}
	}

	protected void _0024fYB(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		if (_0024OKb != null)
		{
			_0024OKb(_1, _1);
		}
	}

	protected void _0024FYB(int _1, int _1)
	{
		if (_0024MKb != null)
		{
			_0024MKb(_1, _1);
		}
	}

	public void _0024vRD(IEnumerable<GlobalMissionInfo> _1)
	{
		foreach (GlobalMissionInfo item in _1)
		{
			if (_0024ZRD(item.Id))
			{
				continue;
			}
			ILBGamePlayerProcessingMissionBase _2 = _0024URD(item.Id);
			if (_2 == null || !_2._0024hBe())
			{
				if (_2 == null && !_0024cSD(item.Id, out _2, out var _3, _1: false))
				{
					_0024mPB("AcceptMission global failed, id={0} erreCode={1}", item.Id, _3);
				}
				if (_2 != null && _2._0024HBe() < item.Progress)
				{
					m_dcBase._0024Ove(_2._0024GBe(), item.Progress);
					_0024lPB("global mission update progress, id={0} progress={1}", _2._0024GBe(), _2._0024HBe());
					_2._0024kBe();
				}
			}
		}
		foreach (ConfigDataMissionInfo config in ConfigDataLoader.Instance.GetAllGlobalMissionConfigs())
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(config.ID);
			if (iLBGamePlayerProcessingMissionBase != null && _1.FirstOrDefault((GlobalMissionInfo globalMissionInfo) => globalMissionInfo.Id == config.ID) == null)
			{
				_0024mbe(iLBGamePlayerProcessingMissionBase._0024GBe());
			}
		}
	}

	protected int _0024gYB(int _1)
	{
		int num = m_compBasicCtxBase._0024VdD();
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
				result = ((_1 <= count) ? configDataLostExpRetrievalInfo.EachLostDayExpRewardDropId.get_Item(_1 - 1) : configDataLostExpRetrievalInfo.EachLostDayExpRewardDropId.get_Item(count - 1));
			}
		}
		return result;
	}
}

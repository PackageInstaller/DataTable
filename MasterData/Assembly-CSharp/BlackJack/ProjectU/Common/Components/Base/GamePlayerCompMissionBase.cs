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

	private IGamePlayerCompArenaBase _0024jnb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompBattlePassBase _0024Jnb;

	private IGamePlayerCompCharacterBase _0024knb;

	private IGamePlayerCompDataStatisticsBase _0024Knb;

	private IGamePlayerCompSelfBuildSectBase _0024lnb;

	private IGamePlayerCompFishBase _0024Lnb;

	protected IOperateLog m_operateLog;

	private Func<int> _0024mnb;

	protected List<ILBGamePlayerProcessingMissionBase> m_lbProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> _0024Mnb = new List<int>();

	[CompilerGenerated]
	private Action<int, int> _0024nnb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, bool> _0024Nnb;

	[CompilerGenerated]
	private Action _0024onb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024Onb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _0024pnb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase> _0024Pnb;

	[CompilerGenerated]
	private Action<ILBGamePlayerProcessingMissionBase, int, int> _0024qnb;

	private static readonly List<ILBGamePlayerProcessingMissionBase> _0024Qnb = new List<ILBGamePlayerProcessingMissionBase>();

	public event Action<int, int> EventOnAcceptPrayerMission
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024nnb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024nnb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nnb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, bool> EventOnAcceptMission
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024Nnb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, bool> action = _0024Nnb;
			Action<ILBGamePlayerProcessingMissionBase, bool> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, bool> value2 = (Action<ILBGamePlayerProcessingMissionBase, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nnb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnRemoveDailyMission
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024onb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024onb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024onb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024onb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionCompleteWait
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024Onb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Onb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024Onb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Onb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024pnb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action = _0024pnb;
			Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> value2 = (Action<ILBGamePlayerProcessingMissionBase, List<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pnb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnMissionFailed
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024Pnb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase> action = _0024Pnb;
			Action<ILBGamePlayerProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase> value2 = (Action<ILBGamePlayerProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pnb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase, int, int> EventOnMissionCompleteCondProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024qnb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGamePlayerProcessingMissionBase, int, int> action = _0024qnb;
			Action<ILBGamePlayerProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGamePlayerProcessingMissionBase, int, int> value2 = (Action<ILBGamePlayerProcessingMissionBase, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qnb, value2, action2);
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
		m_dcBase = _0024fQB()._0024Cqd();
		_0024mnb = m_dcBase._0024ZBE();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024PsD(this);
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024jnb = _0024fQB()._0024ypD<IGamePlayerCompArenaBase>("Arena");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Jnb = _0024fQB()._0024ypD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024knb = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		_0024Knb = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024lnb = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024Lnb = _0024fQB()._0024ypD<IGamePlayerCompFishBase>("Fish");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			switch (iLBOperationalActivityBase._0024qIe())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024oAc(iLBOperationalActivityBase._0024pIe());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024TAc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024tAc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024SAc();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024Lnb._0024ZTD();
				_0024AHe();
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024UAc(iLBOperationalActivityBase._0024pIe(), _1: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
			{
				foreach (int item2 in value)
				{
					_0024uhe(item2);
				}
			}
			switch (iLBOperationalActivityBase._0024qIe())
			{
			case OperationalActivityType.OperationalActivityType_BattlePass:
				_0024OAc(iLBOperationalActivityBase._0024pIe());
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestival:
				_0024AHe();
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
				_0024Whe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
				_0024Whe(MissionType.MissionType_SpringFestivalLionDance);
				break;
			case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
				_0024Whe(MissionType.MissionType_SpringFestivalWordsAuspicious);
				break;
			case OperationalActivityType.OperationalActivityType_GuildConvene:
				_0024UAc(iLBOperationalActivityBase._0024pIe(), _1: true);
				break;
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
			{
				return;
			}
			foreach (int item3 in value)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item3);
				if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
				{
					_0024TXD(item3, out var _, out var _);
				}
			}
		};
		List<int> list = null;
		foreach (ProcessingMissionInfo item4 in m_dcBase._0024wBE())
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
				ILBGamePlayerProcessingMissionBase item = _0024zhe(item4);
				m_lbProcessingMissions.Add(item);
			}
		}
		if (list != null)
		{
			foreach (int item5 in list)
			{
				m_dcBase._0024VBE(item5);
			}
		}
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			list.Add(lbProcessingMission._0024SHe());
		}
		foreach (int item in list)
		{
			_0024mxD(item)?._0024wHe();
		}
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission2 in m_lbProcessingMissions)
		{
			if (!lbProcessingMission2._0024tHe())
			{
				m_compEventPipeBase._0024PsD(lbProcessingMission2 as LBGamePlayerProcessingMissionBase);
			}
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024KAc();
			foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024Qjb(activateMission.MissionType))
				{
					_0024TXD(activateMission.ID, out var _, out var _);
				}
			}
			m_dcBase._0024ecE(m_compBasicCtxBase._0024uiD());
			m_dcBase._0024ocE(0);
			m_dcBase._0024PcE();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += delegate
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item2 in activateMissionListByAcceptCondType)
				{
					_0024TXD(item2.ID, out var _, out var _);
				}
			}
			_0024VAc();
		};
		m_compFuncOpenBase.EventGameFuncOpen += delegate
		{
			List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
			if (activateMissionListByAcceptCondType != null)
			{
				foreach (ConfigDataMissionInfo item3 in activateMissionListByAcceptCondType)
				{
					_0024TXD(item3.ID, out var _, out var _);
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
					_0024TXD(item4.ID, out var _, out var _);
				}
			}
		};
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			_0024lAc();
			foreach (ConfigDataMissionInfo activateMission2 in ConfigDataLoader.Instance.GetActivateMissionList())
			{
				if (MissionHelper._0024rjb(activateMission2.MissionType))
				{
					_0024TXD(activateMission2.ID, out var _, out var _);
				}
			}
		};
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		m_compBasicCtxBase._0024NTd();
		_0024qAc();
		_0024QAc();
		_0024rAc();
		_0024AAc();
		_0024Mnb.Clear();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission._0024vHe())
			{
				_0024Mnb.Add(lbProcessingMission._0024SHe());
			}
		}
		foreach (int item in _0024Mnb)
		{
			_0024mxD(item)?._0024VHe();
		}
	}

	private void _0024AAc()
	{
		foreach (ConfigDataMissionInfo item in _0024bAc())
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	private IEnumerable<ConfigDataMissionInfo> _0024bAc()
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

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024KxD()
	{
		return m_lbProcessingMissions;
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024lxD(MissionType _1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = null;
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (lbProcessingMission != null && lbProcessingMission._0024RHe().MissionType == _1)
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
		return _0024Qnb;
	}

	public IEnumerable<int> _0024LxD()
	{
		return m_dcBase._0024zBE();
	}

	public bool _0024rxD(int _1)
	{
		return m_dcBase._0024YBE(_1);
	}

	public bool _0024RxD(int _1)
	{
		if (_0024rxD(_1))
		{
			return true;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
		{
			return true;
		}
		return false;
	}

	public bool _0024MXD(int _1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024SHe() == _1) != null;
	}

	public bool _0024nXD(ILBGamePlayerProcessingMissionBase _1)
	{
		int num = _1?._0024sHe() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		foreach (ItemInfo item in DropHelper._0024vGb(num))
		{
			if (m_compBagBase._0024FHD(item.ItemType, item.ItemId, item.Count))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024NXD(int _1)
	{
		return m_dcBase._0024AcE(_1);
	}

	public NoviceStageStatus _0024oXD(int _1, int _1)
	{
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(_1);
		if (configDataNoviceMissionRewardInfo == null || _1 >= configDataNoviceMissionRewardInfo.NovicePoints.Count || _1 < 0)
		{
			return NoviceStageStatus.Unreached;
		}
		if (_0024NXD(_1) < configDataNoviceMissionRewardInfo.NovicePoints.get_Item(_1))
		{
			return NoviceStageStatus.Unreached;
		}
		if (m_dcBase._0024bcE(_1, _1))
		{
			return NoviceStageStatus.RewardReceived;
		}
		return NoviceStageStatus.Reached;
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024OXD(int _1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				list.Add(iLBGamePlayerProcessingMissionBase);
			}
		}
		return list;
	}

	public List<int> _0024pXD(int _1)
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1);
		if (configDataNoviceMissionInfo == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in configDataNoviceMissionInfo.AcceptQuest)
		{
			if (_0024rxD(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public DateTime _0024PXD()
	{
		ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(1);
		return m_compBasicCtxBase._0024cID().AddSeconds(configDataNoviceMissionInfo.DeactivateTime);
	}

	public bool _0024qXD()
	{
		return m_compBasicCtxBase._0024NTd() > _0024PXD();
	}

	public bool _0024BAc(int _1)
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
		if (num > _0024QXD() + 1)
		{
			return false;
		}
		return true;
	}

	public bool _0024cAc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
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
		DateTime dateTime = iLBOperationalActivityBase._0024RIe();
		DateTime dateTime2 = m_compBasicCtxBase._0024NTd();
		DateTime dateTime3 = m_compBasicCtxBase._0024DID(dateTime2);
		DateTime dateTime4 = m_compBasicCtxBase._0024DID(dateTime);
		return (dateTime3 - dateTime4).Days + 1 >= missionAcceptCondInfo.P2;
	}

	public bool _0024PxD(int _1, out int _1)
	{
		if (m_dcBase._0024ncE() < _1)
		{
			_1 = 4618;
			return false;
		}
		if (m_dcBase._0024OcE(_1))
		{
			_1 = 4619;
			return false;
		}
		ConfigDataDailyMissionScoreRewardInfo rewardInfo = ConfigDataDailyMissionScoreRewardInfo.GetRewardInfo(m_dcBase._0024EcE());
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

	public void _0024qxD(int _1)
	{
		_0024mxD(_1)?._0024wHe();
	}

	public bool _0024uhe(int _1)
	{
		if (_0024rxD(_1))
		{
			return _0024Xhe(_1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			return _0024yhe(iLBGamePlayerProcessingMissionBase._0024SHe());
		}
		return false;
	}

	public ILBGamePlayerProcessingMissionBase _0024mxD(int _1)
	{
		return m_lbProcessingMissions.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024SHe() == _1);
	}

	public bool _0024Uhe(int _1, out int _1, bool _1 = true)
	{
		_1 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo == null)
		{
			_1 = 4603;
			return false;
		}
		if (_0024rxD(_1))
		{
			_1 = 4600;
			return false;
		}
		if (_0024MXD(_1))
		{
			_1 = 4601;
			return false;
		}
		if (configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeDaily || configDataMissionInfo.MissionType == MissionType.MissionType_StrangeMazeChallenge)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataMissionInfo.RelatedActivityId);
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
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
			if (m_compOperationalActivityBase._0024VYD(value) == null)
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
			if (m_compOperationalActivityBase._0024VYD(value2) == null)
			{
				_1 = 6907;
				return false;
			}
		}
		if ((configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationSeason || configDataMissionInfo.MissionType == MissionType.MissionType_SBSectReputationWeekly) && !_0024lnb._0024Rle(out _1))
		{
			return false;
		}
		if (configDataMissionInfo.RelatedActivityId > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024VYD(configDataMissionInfo.RelatedActivityId);
			DateTime dateTime2 = m_compBasicCtxBase._0024NTd();
			if (iLBOperationalActivityBase2 == null || !iLBOperationalActivityBase2._0024tIe(dateTime2))
			{
				_1 = 6907;
				return false;
			}
			if (!iLBOperationalActivityBase2._0024yIe(_1, out _1))
			{
				return false;
			}
		}
		if (_1)
		{
			return _0024vhe(_1, out _1);
		}
		return true;
	}

	public bool _0024vhe(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo == null)
		{
			_1 = 4603;
			return false;
		}
		if (!_0024CAc(configDataMissionInfo))
		{
			_1 = 4613;
			return false;
		}
		foreach (MissionAcceptCondInfo acceptCond in configDataMissionInfo.AcceptCondList)
		{
			if (!_0024eAc(acceptCond))
			{
				_1 = 4604;
				return false;
			}
		}
		return true;
	}

	private bool _0024CAc(ConfigDataMissionInfo _1)
	{
		if (string.IsNullOrEmpty(_1.StartTimeStr) && string.IsNullOrEmpty(_1.EndTimeStr))
		{
			return true;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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

	public bool _0024TXD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false)
	{
		_1 = null;
		_1 = 0;
		if (!_0024Uhe(_1, out _1, _1))
		{
			return false;
		}
		ProcessingMissionInfo processingMissionInfo = _0024gAc(_1);
		_0024aHe(processingMissionInfo, out _1, _1);
		_0024fAc(_1);
		_0024gQB("accept mission, missionType={0} MissionId={1}", _1._0024RHe().MissionType, _1);
		return true;
	}

	public bool _0024pxD(int _1, out int _1)
	{
		_1 = 0;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			_1 = 4609;
			return false;
		}
		if (iLBGamePlayerProcessingMissionBase._0024tHe())
		{
			_1 = 0;
			return true;
		}
		m_dcBase._0024xBE(iLBGamePlayerProcessingMissionBase._0024SHe(), iLBGamePlayerProcessingMissionBase._0024uHe());
		_0024dHe(iLBGamePlayerProcessingMissionBase);
		return true;
	}

	public virtual GameFunctionType _0024Ayd(MissionType _1)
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

	public IEnumerable<ConfigDataMissionInfo> _0024Vhe()
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024KxD())
		{
			if (item._0024tHe() && MissionHelper._0024sjb(item._0024RHe().MissionType))
			{
				yield return item._0024RHe();
			}
		}
	}

	public bool _0024whe(out int _1)
	{
		if (!_0024jnb._0024IGD())
		{
			_1 = 4002;
			return false;
		}
		int num = _0024jnb._0024YGD();
		if (ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(num) == null)
		{
			_1 = 4603;
			return false;
		}
		_0024HAc(num);
		_1 = 0;
		return true;
	}

	public void _0024Whe(MissionType _1, bool _1 = true)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _0024lxD(_1))
		{
			_0024yhe(item._0024SHe());
		}
		if (!_1)
		{
			return;
		}
		List<int> list = null;
		foreach (int item2 in _0024LxD())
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
			_0024Xhe(item3);
		}
	}

	public void _0024xhe(int _1, int _1, string _1)
	{
		m_dcBase._0024acE(_1, _1);
		m_operateLog.OutputActivityFreshProgressStatusOperateLog(_1, _1, m_dcBase._0024AcE(_1), GameFunctionType.GameFunctionType_SevenActivity, _1);
	}

	public void _0024dAc(int _1)
	{
		m_compOperationalActivityBase._0024CJe(_1);
	}

	public void _0024DAc(int _1, int _1)
	{
		_0024fQB()._0024qqd()?._0024XcE(_1, _1);
	}

	public bool _0024eAc(MissionAcceptCondInfo _1)
	{
		switch (_1.CondType)
		{
		case MissionAcceptCondType.MissionAcceptCondType_PlayerLevel:
			return m_compBasicCtxBase._0024uiD() >= _1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_PreMission:
			return _0024rxD(_1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_TimePeriod:
		{
			DateTime dateTime2 = m_compBasicCtxBase._0024NTd();
			DayOfWeek dayOfWeek = m_compBasicCtxBase._0024dID();
			if (_1.P1 == 0 || (dayOfWeek == DayOfWeek.Sunday && _1.P1 == 7) || dayOfWeek == (DayOfWeek)_1.P1)
			{
				int num = UnnaturalTimeCalculator._0024wMb(dateTime2);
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
			return m_compFuncOpenBase._0024bUD((GameFunctionType)_1.P1, out _2);
		}
		case MissionAcceptCondType.MissionAcceptCondType_MonthCardValid:
			return m_compResourceBase._0024AZD(_1.P1);
		case MissionAcceptCondType.MissionAcceptCondType_ArenaSeason:
			return _0024jnb._0024YGD() == _1.P1;
		case MissionAcceptCondType.MissionAcceptCondType_BackFlowEnabled:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
			if (iLBOperationalActivityBase2 != null)
			{
				return iLBOperationalActivityBase2._0024pIe() == _1.P1;
			}
			return false;
		}
		case MissionAcceptCondType.MissionAcceptCondType_HasSkin:
		{
			int p = _1.P1;
			return _0024knb._0024CMD(p);
		}
		case MissionAcceptCondType.MissionAcceptCondType_ActivityInTime:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1.P1);
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			return iLBOperationalActivityBase?._0024tIe(dateTime) ?? false;
		}
		}
		return false;
	}

	public bool _0024Xhe(int _1)
	{
		bool flag = m_dcBase._0024yBE(_1);
		if (flag)
		{
			_0024gQB("RemoveCompletedMission success, missionId={0}", _1);
		}
		else
		{
			_0024hQB("RemoveCompletedMission failed, missionId={0}", _1);
		}
		return flag;
	}

	public bool _0024yhe(int _1)
	{
		if (!m_dcBase._0024VBE(_1))
		{
			_0024hQB("Remove DC Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024ojD(), _1);
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024EAc(iLBGamePlayerProcessingMissionBase._0024RHe().MissionType, iLBGamePlayerProcessingMissionBase._0024SHe());
			m_lbProcessingMissions.Remove(iLBGamePlayerProcessingMissionBase);
			m_compEventPipeBase._0024qsD(iLBGamePlayerProcessingMissionBase as LBGamePlayerProcessingMissionBase);
			_0024gQB("RemoveProcessingMission success, MissionId={0}", _1);
		}
		else
		{
			_0024hQB("Remove LB Processing Mission Failed, UserId:{0} ConfigId:{1}", m_compBasicCtxBase._0024ojD(), _1);
		}
		return true;
	}

	public void _0024Yhe(int _1)
	{
		m_dcBase._0024ocE(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
			_0024HAc(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.CharAddSkin:
		{
			GameEventDefault obj = _1 as GameEventDefault;
			int p2 = obj.m_p1;
			int p3 = obj.m_p2;
			_0024jAc(p2, p3);
			break;
		}
		case GameEventIdDefine.CharacterAdd:
		{
			int p = (_1 as GameEventDefault).m_p1;
			_0024JAc(p);
			break;
		}
		case GameEventIdDefine.BuyItemFromGiftStore:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024kAc(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024EAc(MissionType _1, int _1)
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

	private void _0024fAc(ILBGamePlayerProcessingMissionBase _1)
	{
		switch (_1._0024RHe().MissionType)
		{
		case MissionType.MissionType_SpringFestivalPrayer:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalPrayer, _1._0024SHe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalLionDance:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalLionDance, _1._0024SHe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_SpringFestivalMakeMoney, _1._0024SHe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_GuildConvene:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_GuildConvene, _1._0024SHe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		case MissionType.MissionType_BackFlow:
			m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_BackFlow, _1._0024SHe(), ActivityStatusType.ActivityStatusType_Accept);
			break;
		}
	}

	private IEnumerable<int> _0024FAc()
	{
		foreach (int item in _0024LxD())
		{
			if (ConfigDataLoader.Instance.GetConfigDataMissionInfo(item).MissionType == MissionType.MissionType_SpringFestivalPrayer)
			{
				yield return item;
			}
		}
	}

	private ProcessingMissionInfo _0024gAc(int _1)
	{
		return new ProcessingMissionInfo
		{
			m_id = _1,
			m_progress = 0,
			m_completedWaitConfirm = false,
			m_rewardLockTime = DateTime.MinValue
		};
	}

	protected virtual ILBGamePlayerProcessingMissionBase _0024zhe(ProcessingMissionInfo _1)
	{
		return new LBGamePlayerProcessingMissionBase(_1, this, _0024fQB()._0024YpD());
	}

	protected virtual void _0024Zhe(ILBGamePlayerProcessingMissionBase _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = _1._0024RHe();
		for (int i = 0; i < configDataMissionInfo.PostEventList.Count; i++)
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(i);
			switch (missionPostEventInfo.PostEventType)
			{
			case MissionPostEventType.MissionPostEventType_PushMission:
			{
				_0024TXD(missionPostEventInfo.P1, out var _, out var _);
				break;
			}
			case MissionPostEventType.MissionPostEventType_NoviceAddScore:
				_0024xhe(missionPostEventInfo.P1, missionPostEventInfo.P2, configDataMissionInfo.ID.ToString());
				break;
			case MissionPostEventType.MissionPostEventType_BackFlowAddScore:
				_0024dAc(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_MoziAddScore:
				_0024DAc(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_BattlePassAddExp:
				_0024Jnb._0024sJD(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_NoviceLevelAddScore:
				_0024wAc(missionPostEventInfo.P1);
				break;
			case MissionPostEventType.MissionPostEventType_AddActivityActiveValue:
				_0024WAc(missionPostEventInfo.P1, missionPostEventInfo.P2);
				break;
			case MissionPostEventType.MissionPostEventType_DailyMissionAddScore:
				_0024MAc(missionPostEventInfo.P1);
				break;
			}
		}
	}

	protected virtual void _0024aHe(ProcessingMissionInfo _1, out ILBGamePlayerProcessingMissionBase _1, bool _1 = false)
	{
		_1 = _0024zhe(_1);
		m_dcBase._0024vBE(_1);
		m_lbProcessingMissions.Add(_1);
		m_compEventPipeBase._0024PsD(_1 as LBGamePlayerProcessingMissionBase);
		_0024Bbc(_1, _1);
		_1._0024wHe();
	}

	public int _0024QXD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024cID();
		DateTime dateTime2 = m_compBasicCtxBase._0024NTd();
		DateTime dateTime3 = m_compBasicCtxBase._0024DID(dateTime);
		return (m_compBasicCtxBase._0024DID(dateTime2) - dateTime3).Days;
	}

	public bool _0024rXD(int _1, int _1, out int _1)
	{
		if (_0024qXD())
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
		if (_0024NXD(_1) < configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(num))
		{
			_1 = 4606;
			return false;
		}
		if (m_dcBase._0024ccE(_1, _1))
		{
			_1 = 4607;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024RXD()
	{
		return m_dcBase._0024DcE();
	}

	public int _0024sXD()
	{
		return m_dcBase._0024EcE();
	}

	public int _0024SXD(int _1)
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
		int num = _0024sXD();
		if (configDataMissionInfo.MissionType == MissionType.MissionType_NoviceLevelMission)
		{
			num = m_compBasicCtxBase._0024uiD();
		}
		return ConfigDataLoader.Instance.GetMissionLevelRewardDropId(configDataMissionLevelRewardInfo, num);
	}

	public DateTime _0024tXD()
	{
		return m_dcBase._0024fcE();
	}

	public void _0024GAc()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024TXD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
	}

	public void _0024hAc()
	{
		foreach (KeyValuePair<int, ConfigDataNoviceMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024uhe(item2))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_Fresh, item2, ActivityStatusType.ActivityStatusType_Expired);
				}
			}
		}
	}

	private void _0024HAc(int _1)
	{
		_0024iAc(_1);
		_0024IAc(_1);
	}

	private void _0024iAc(int _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024sjb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				if (_0024Xhe(item2))
				{
					_0024gQB("RemoveCompletedMission, missionId={0}", item2);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024sjb(lbProcessingMission._0024RHe().MissionType))
			{
				list2.Add(lbProcessingMission._0024SHe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			if (_0024yhe(item3))
			{
				_0024gQB("RemoveProcessingMissionByConfigId, missionId={0}", item3);
			}
		}
	}

	private void _0024IAc(int _1)
	{
		List<KeyValuePair<int, int>> arenaSeasonMissionIds = ConfigDataLoader.Instance.GetArenaSeasonMissionIds(_1);
		if (arenaSeasonMissionIds == null)
		{
			return;
		}
		DateTime dateTime = _0024jnb._0024iGD();
		foreach (KeyValuePair<int, int> item in arenaSeasonMissionIds)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(key);
			if (configDataMissionInfo != null && MissionHelper._0024sjb(configDataMissionInfo.MissionType))
			{
				_0024TXD(configDataMissionInfo.ID, out var _, out var _);
				if (configDataMissionInfo.MissionType == MissionType.MissionType_ArenaCopreation && value != 0)
				{
					m_dcBase._0024qcE(key, dateTime.AddDays(value));
				}
			}
		}
	}

	private void _0024jAc(int _1, int _1)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	private void _0024JAc(int _1)
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_HasSkin))
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	private void _0024kAc(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo != null && configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission)
		{
			_0024YAc();
		}
	}

	private void _0024KAc()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024Qjb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024Xhe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024Qjb(lbProcessingMission._0024RHe().MissionType))
			{
				list2.Add(lbProcessingMission._0024SHe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024yhe(item3);
		}
	}

	private void _0024lAc()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && MissionHelper._0024rjb(configDataMissionInfo.MissionType))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				_0024Xhe(item2);
			}
		}
		List<int> list2 = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase lbProcessingMission in m_lbProcessingMissions)
		{
			if (MissionHelper._0024rjb(lbProcessingMission._0024RHe().MissionType))
			{
				list2.Add(lbProcessingMission._0024SHe());
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (int item3 in list2)
		{
			_0024yhe(item3);
		}
	}

	protected bool _0024LAc()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024VIe(dateTime))
		{
			return !iLBOperationalActivityBase._0024UIe(dateTime);
		}
		return false;
	}

	protected bool _0024mAc(int _1)
	{
		if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(_1, out var value))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(value);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		return iLBOperationalActivityBase?._0024tIe(dateTime) ?? false;
	}

	private void _0024MAc(int _1)
	{
		int num = m_dcBase._0024ncE();
		m_dcBase._0024NcE(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.DailyMissionScoreChange, _1));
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

	protected void _0024nAc(int _1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024TXD(mission, out var _, out var _);
		}
	}

	protected void _0024NAc(int _1)
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
		if (configDataBattlePassInfo == null)
		{
			return;
		}
		foreach (int mission in configDataBattlePassInfo.MissionList)
		{
			_0024uhe(mission);
		}
	}

	private void _0024oAc(int _1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1, out var value))
		{
			_0024nAc(value);
			m_dcBase._0024FcE(_0024pAc());
		}
	}

	private void _0024OAc(int _1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1, out var value))
		{
			_0024NAc(value);
			m_dcBase._0024FcE(_0024pAc());
		}
	}

	protected DateTime _0024pAc()
	{
		DayOfWeek dayOfWeek = DayOfWeek.Wednesday;
		int num = 5;
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			return DateTime.MaxValue;
		}
		DateTime maxValue = DateTime.MaxValue;
		DateTime dateTime = iLBOperationalActivityBase._0024RIe();
		DateTime dateTime2 = iLBOperationalActivityBase._0024sIe();
		DateTime dateTime3 = m_compBasicCtxBase._0024NTd();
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

	protected void _0024PAc()
	{
		_0024gQB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission userId={0}", m_compBasicCtxBase._0024ojD());
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BattlePass);
		if (iLBOperationalActivityBase == null)
		{
			m_dcBase._0024FcE(DateTime.MaxValue);
			_0024gQB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission has not battle pass activity. stop refresh mission. userId={0}", m_compBasicCtxBase._0024ojD());
			return;
		}
		int value = 0;
		if (!ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024pIe(), out value))
		{
			m_dcBase._0024FcE(DateTime.MaxValue);
			_0024gQB("GamePlayerCompMissionBase::RefreshBattlePassWeeklyMission config error. stop refresh mission. userId={0}", m_compBasicCtxBase._0024ojD());
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(value).MissionList)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(mission);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_BattlePassWeekly)
			{
				_0024uhe(mission);
				_0024TXD(mission, out var _, out var _);
			}
		}
		_0024Jnb._0024mJD();
	}

	protected void _0024qAc()
	{
		if (m_dcBase._0024fcE() <= m_compBasicCtxBase._0024NTd())
		{
			_0024PAc();
			m_dcBase._0024FcE(_0024pAc());
		}
	}

	private void _0024QAc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!(dateTime < m_dcBase._0024gcE()))
		{
			List<MissionType> list = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024RAc(null, list);
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_WeeklyMissionRefreshDayOfWeek;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			int num = 5;
			DateTime nextWeekTime = TimeCaculate.GetNextWeekTime(dateTime, configDataConfigableConstInt, num);
			m_dcBase._0024GcE(nextWeekTime);
		}
	}

	private void _0024rAc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!(dateTime < m_dcBase._0024hcE()))
		{
			List<MissionType> list = new List<MissionType> { MissionType.MissionType_SBSectReputationWeekly };
			_0024RAc(list, null);
			DateTime dateTime2 = UnnaturalTimeCalculator._0024xMb(dateTime);
			m_dcBase._0024HcE(dateTime2);
		}
	}

	private void _0024RAc(IEnumerable<MissionType> _1, IEnumerable<MissionType> _1)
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
			_0024uhe(item);
			_0024TXD(item, out var _, out var _);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.RefreshWeeklyMission));
	}

	protected bool _0024sAc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBOperationalActivityBase._0024VIe(dateTime))
		{
			return !iLBOperationalActivityBase._0024UIe(dateTime);
		}
		return false;
	}

	private void _0024SAc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalWordsAuspicious))
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	private void _0024tAc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalLionDance))
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	private void _0024TAc()
	{
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SpringFestivalMakeMoneyInfo))
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024AHe()
	{
		if (!_0024uAc())
		{
			_0024Whe(MissionType.MissionType_SpringFestivalPrayer);
		}
	}

	protected bool _0024uAc()
	{
		return m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival) != null;
	}

	protected void _0024UAc(int _1, bool _1)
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
				_0024TXD(num, out lb, out errCode);
			});
		}
		else
		{
			configDataGuildConveneInfo.Missions.ForEach((int num) =>
			{
				_0024uhe(num);
			});
		}
	}

	protected bool _0024vAc(int _1, out int _1)
	{
		if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(_1, out var value))
		{
			_1 = -33;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(value);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024UIe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024VAc()
	{
		if (m_dcBase._0024icE() != NoviceLevelMissionStatus.Init)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024uiD();
		int minLevelRequire = ConfigDataNoviceLevelMissionInfo.GetMinLevelRequire();
		if (num < minLevelRequire)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo())
		{
			foreach (int item2 in item.Value.AcceptQuest)
			{
				if (_0024TXD(item2, out var _, out var _))
				{
					m_operateLog.OutputActivityOperateLog(ActivityType.ActivityType_NoviceLevelMission, item2, ActivityStatusType.ActivityStatusType_Accept);
				}
			}
		}
		m_dcBase._0024IcE(NoviceLevelMissionStatus.Opened);
		m_dcBase._0024JcE(m_compBasicCtxBase._0024NTd());
	}

	private void _0024wAc(int _1)
	{
		m_dcBase._0024KcE(_1);
	}

	private void _0024WAc(int _1, int _1)
	{
		long num = _0024Knb._0024MPD(StatisticalDataType.ActivityActiveValue, _1);
		num += _1;
		_0024Knb._0024NPD(StatisticalDataType.ActivityActiveValue, _1, num);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AddActivityActiveValue, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public void _0024bHe(int _1, int _1)
	{
		_0024gQB("GMAddActivityActiveValue, activityId={0}, addValue={1}", _1, _1);
		_0024WAc(_1, _1);
	}

	public void _0024BHe()
	{
		ILBGamePlayerProcessingMissionBase ;
		int _2;
		foreach (ConfigDataMissionInfo item in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationSeason))
		{
			_0024TXD(item.ID, out , out _2);
		}
		foreach (ConfigDataMissionInfo item2 in ConfigDataLoader.Instance.GetAllMissionListByMissionType(MissionType.MissionType_SBSectReputationWeekly))
		{
			_0024TXD(item2.ID, out , out _2);
		}
	}

	public DateTime _0024nxD()
	{
		return DateTime.MaxValue;
	}

	protected bool _0024xAc()
	{
		return _0024nxD() <= m_compBasicCtxBase._0024NTd();
	}

	public bool _0024NxD()
	{
		if (m_dcBase._0024icE() == NoviceLevelMissionStatus.Opened)
		{
			return !_0024xAc();
		}
		return false;
	}

	protected bool _0024XAc(int _1)
	{
		if (!_0024NxD())
		{
			return false;
		}
		int levelByMissionId = ConfigDataNoviceLevelMissionInfo.GetLevelByMissionId(_1);
		if (m_compBasicCtxBase._0024uiD() < levelByMissionId)
		{
			return false;
		}
		return true;
	}

	public bool _0024oxD(int _1, bool _1, out int _1)
	{
		if (!_0024NxD())
		{
			_1 = 4614;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_1 && !m_dcBase._0024lcE())
		{
			_1 = 4615;
			return false;
		}
		if (m_dcBase._0024kcE() < _1)
		{
			_1 = 4616;
			return false;
		}
		if (m_dcBase._0024mcE(_1, _1))
		{
			_1 = 4617;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024yAc(int _1, bool _1)
	{
		m_dcBase._0024McE(_1, _1);
	}

	public bool _0024OxD(out int _1)
	{
		if (!_0024NxD())
		{
			_1 = 7121;
			return false;
		}
		if (m_dcBase._0024lcE())
		{
			_1 = 7122;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cHe(int _1, out int _1)
	{
		if (!_0024NxD())
		{
			_1 = 4614;
			return false;
		}
		int num = m_dcBase._0024kcE();
		_0024wAc(_1 - num);
		_1 = 0;
		return true;
	}

	public bool _0024CHe(out int _1)
	{
		if (!_0024NxD())
		{
			_1 = 4614;
			return false;
		}
		_0024YAc();
		_1 = 0;
		return true;
	}

	private void _0024YAc()
	{
		m_dcBase._0024LcE();
	}

	public virtual void _0024dHe(ILBGamePlayerProcessingMissionBase _1)
	{
		m_dcBase._0024WBE(_1._0024SHe());
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.MissionWaitForConfirm, _1._0024SHe()));
		m_compEventPipeBase._0024qsD(_1 as IGameEventPipeListener);
		_0024gQB("OnMissionCompleteWait, userid={0}, missionId={1}", m_compBasicCtxBase._0024ojD(), _1._0024SHe());
		_0024Cbc(_1);
	}

	public virtual void _0024DHe(ILBGamePlayerProcessingMissionBase _1, int _1)
	{
		int num = _1._0024THe();
		int num2 = _1 - num;
		m_dcBase._0024xBE(_1._0024SHe(), _1);
		_0024dbc(_1, _1, num2);
		_0024gQB("OnMissionCompleteCondProgressUpdate, userid={0}, missionId={1} progress={2} addProgress={3}", m_compBasicCtxBase._0024ojD(), _1._0024SHe(), _1, num2);
	}

	public virtual void _0024eHe(ILBGamePlayerProcessingMissionBase _1)
	{
		_0024gQB("OnMissionFail, id={0}", _1._0024SHe());
		_0024yhe(_1._0024SHe());
		_0024Dbc(_1);
	}

	public void _0024EHe(int _1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024fHe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	protected virtual void _0024fHe(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		_0024yhe(_1._0024SHe());
		m_dcBase._0024XBE(_1._0024SHe());
		if (MissionHelper._0024Rjb(_1._0024RHe().MissionType))
		{
			m_dcBase._0024dcE(1);
		}
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CompleteMission, _1._0024SHe()));
		_0024ebc(_1, _1);
		_0024Zhe(_1);
		_0024gQB("OnMissionCompletedConfirm, userid={0}, missionId={1}", m_compBasicCtxBase._0024ojD(), _1._0024SHe());
	}

	protected virtual void _0024FHe(int _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_PlayerLevel);
		if (activateMissionListByAcceptCondType != null)
		{
			foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
			{
				_0024TXD(item.ID, out var _, out var _);
			}
		}
		_0024VAc();
	}

	protected virtual void _0024gHe()
	{
		_0024KAc();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024Qjb(activateMission.MissionType))
			{
				_0024TXD(activateMission.ID, out var _, out var _);
			}
		}
		m_dcBase._0024ecE(m_compBasicCtxBase._0024uiD());
		m_dcBase._0024ocE(0);
		m_dcBase._0024PcE();
	}

	protected void _0024zAc(GameFunctionType _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_GameFunctionOpen);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	protected void _0024ZAc(int _1, bool _1)
	{
		List<ConfigDataMissionInfo> activateMissionListByAcceptCondType = ConfigDataLoader.Instance.GetActivateMissionListByAcceptCondType(MissionAcceptCondType.MissionAcceptCondType_MonthCardValid);
		if (activateMissionListByAcceptCondType == null)
		{
			return;
		}
		foreach (ConfigDataMissionInfo item in activateMissionListByAcceptCondType)
		{
			_0024TXD(item.ID, out var _, out var _);
		}
	}

	protected virtual void _0024GHe(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
	}

	protected virtual void _0024hHe(int _1, int _1)
	{
		m_dcBase._0024BcE(_1, _1);
	}

	protected void _0024abc(int _1, int _1)
	{
		m_dcBase._0024CcE(_1, _1);
	}

	protected virtual void _0024HHe(ILBOperationalActivityBase _1)
	{
		switch (_1._0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024oAc(_1._0024pIe());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024TAc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024tAc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024SAc();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024Lnb._0024ZTD();
			_0024AHe();
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024UAc(_1._0024pIe(), _1: true);
			break;
		}
	}

	private void _0024Abc(ILBOperationalActivityBase _1)
	{
		if (ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(_1._0024pIe(), out var value))
		{
			foreach (int item in value)
			{
				_0024uhe(item);
			}
		}
		switch (_1._0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_BattlePass:
			_0024OAc(_1._0024pIe());
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			_0024AHe();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			_0024Whe(MissionType.MissionType_SpringFestivalMakeMoneyInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			_0024Whe(MissionType.MissionType_SpringFestivalLionDance);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			_0024Whe(MissionType.MissionType_SpringFestivalWordsAuspicious);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			_0024UAc(_1._0024pIe(), _1: true);
			break;
		}
	}

	private void _0024bbc(ILBOperationalActivityBase _1)
	{
		if (!ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(_1._0024pIe(), out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && configDataMissionInfo.IsActivate != 0)
			{
				_0024TXD(item, out var _, out var _);
			}
		}
	}

	protected virtual void _0024iHe()
	{
		_0024lAc();
		foreach (ConfigDataMissionInfo activateMission in ConfigDataLoader.Instance.GetActivateMissionList())
		{
			if (MissionHelper._0024rjb(activateMission.MissionType))
			{
				_0024TXD(activateMission.ID, out var _, out var _);
			}
		}
	}

	protected void _0024Bbc(ILBGamePlayerProcessingMissionBase _1, bool _1 = false)
	{
		if (_0024Nnb != null)
		{
			_0024Nnb(_1, _1);
		}
	}

	protected void _0024cbc()
	{
		if (_0024onb != null)
		{
			_0024onb();
		}
	}

	protected void _0024Cbc(ILBGamePlayerProcessingMissionBase _1)
	{
		if (_0024Onb != null)
		{
			_0024Onb(_1);
		}
	}

	protected void _0024dbc(ILBGamePlayerProcessingMissionBase _1, int _1, int _1)
	{
		if (_0024qnb != null)
		{
			_0024qnb(_1, _1, _1);
		}
	}

	protected void _0024Dbc(ILBGamePlayerProcessingMissionBase _1)
	{
		if (_0024Pnb != null)
		{
			_0024Pnb(_1);
		}
	}

	protected void _0024ebc(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		if (_0024pnb != null)
		{
			_0024pnb(_1, _1);
		}
	}

	protected void _0024Ebc(int _1, int _1)
	{
		if (_0024nnb != null)
		{
			_0024nnb(_1, _1);
		}
	}

	public void _0024MxD(IEnumerable<GlobalMissionInfo> _1)
	{
		foreach (GlobalMissionInfo item in _1)
		{
			if (_0024rxD(item.Id))
			{
				continue;
			}
			ILBGamePlayerProcessingMissionBase _2 = _0024mxD(item.Id);
			if (_2 == null || !_2._0024tHe())
			{
				if (_2 == null && !_0024TXD(item.Id, out _2, out var _3, _1: false))
				{
					_0024hQB("AcceptMission global failed, id={0} erreCode={1}", item.Id, _3);
				}
				if (_2 != null && _2._0024THe() < item.Progress)
				{
					m_dcBase._0024xBE(_2._0024SHe(), item.Progress);
					_0024gQB("global mission update progress, id={0} progress={1}", _2._0024SHe(), _2._0024THe());
					_2._0024wHe();
				}
			}
		}
		foreach (ConfigDataMissionInfo config in ConfigDataLoader.Instance.GetAllGlobalMissionConfigs())
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(config.ID);
			if (iLBGamePlayerProcessingMissionBase != null && _1.FirstOrDefault((GlobalMissionInfo globalMissionInfo) => globalMissionInfo.Id == config.ID) == null)
			{
				_0024yhe(iLBGamePlayerProcessingMissionBase._0024SHe());
			}
		}
	}

	protected int _0024fbc(int _1)
	{
		int num = m_compBasicCtxBase._0024uiD();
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

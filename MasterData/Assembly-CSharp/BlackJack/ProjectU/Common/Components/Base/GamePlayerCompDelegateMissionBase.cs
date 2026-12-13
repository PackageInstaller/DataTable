using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompDelegateMissionBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompDelegateMissionBase, IGamePlayerComp, IGamePlayerDelegateMissionBase, IGameEventPipeListener
{
	private int _0024cHb;

	protected List<ILBProcessingDelegateMissionBase> m_lbProcessingDelegateMissions = new List<ILBProcessingDelegateMissionBase>();

	protected IDelegateMissionDataContainerBase m_dcBase;

	protected IGamePlayerCompOldWorldClassicBase m_compOldWorldClassicBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompPrestigeBase m_compPrestigeBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IGamePlayerCompChasmBase m_compChasmBase;

	protected IGamePlayerCompJiuruTowerBase m_compJiuruTowerBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	private IGamePlayerCompWorldMapBase _0024CHb;

	protected IOperateLog m_operateLog;

	private static HashSet<GameEventIdDefine> _0024dHb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.DailyArenaWin,
		GameEventIdDefine.DailyDelegate,
		GameEventIdDefine.DailyRiftWin,
		GameEventIdDefine.DailyEnergyConsume,
		GameEventIdDefine.DailySecretsVictory,
		GameEventIdDefine.CompleteMission,
		GameEventIdDefine.CompleteBattleAchievement,
		GameEventIdDefine.CompleteWayPointEvent,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.AccWayPointEventTimes,
		GameEventIdDefine.ChasmGlobalEventListUpdate,
		GameEventIdDefine.JiuruTowerVictory,
		GameEventIdDefine.JiuruTowerSweepFinished
	};

	private static List<DelegateUnlockType> _0024DHb = new List<DelegateUnlockType>
	{
		DelegateUnlockType.DelegateUnlockType_CompleteRiftSection,
		DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent,
		DelegateUnlockType.DelegateUnlockType_MissionComplete,
		DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete
	};

	[CompilerGenerated]
	private Action<int> _0024eHb;

	[CompilerGenerated]
	private Action _0024EHb;

	[CompilerGenerated]
	private Action<ILBProcessingDelegateMissionBase> _0024fHb;

	public event Action<int> EventOnAddNewUnlockDelegateMission
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024eHb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024eHb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eHb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDelegateMissionSlotUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024EHb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024EHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024EHb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024EHb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBProcessingDelegateMissionBase> EventOnDelegateMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024fHb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024fHb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fHb, value2, action2);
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
		m_lbProcessingDelegateMissions.Clear();
		m_dcBase = _0024kPB()._0024Wld();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compPrestigeBase = _0024kPB()._0024ikD<IGamePlayerCompPrestigeBase>("Prestige");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_compChasmBase = _0024kPB()._0024ikD<IGamePlayerCompChasmBase>("Chasm");
		m_compJiuruTowerBase = _0024kPB()._0024ikD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		_0024CHb = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compOldWorldClassicBase = _0024kPB()._0024ikD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compEventPipeBase._0024ZMD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024RQe();
			m_dcBase._0024tQe();
			_0024yKD();
			_0024YKD();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int num) =>
		{
			_0024eQB();
			_0024dQB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
			_0024dQB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
			foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
			{
				if (num >= item.Level)
				{
					int num2 = m_dcBase._0024hQe();
					if (item.Slot > num2)
					{
						_0024FKD(item.Slot);
						_0024lPB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024PeD(), num, item.Slot);
					}
					break;
				}
			}
		};
		m_compPrestigeBase.EventOnPrestigeLevelUp += delegate
		{
			_0024dQB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
		};
		m_compPrestigeBase.EventOnDistrictOpen += (DistrictType districtType) =>
		{
			List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(districtType);
			if (delegateMissionIdsByDistrict == null)
			{
				return;
			}
			foreach (int item2 in delegateMissionIdsByDistrict)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
				_0024CQB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
			}
		};
		m_compPrestigeBase.EventOnDistrictClosed += (DistrictType districtType) =>
		{
			_0024lPB("OnDistrictClosed, districtType={0}", districtType);
			List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(districtType);
			if (delegateMissionIdsByDistrict == null)
			{
				return;
			}
			foreach (int item3 in delegateMissionIdsByDistrict)
			{
				if (_0024GKD(item3) != null)
				{
					_0024IKD(item3);
				}
				if (_0024hKD(item3) != null)
				{
					_0024rqB(item3);
				}
				if (_0024jKD(item3))
				{
					ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item3);
					if (configDataDelegateMissionInfo != null)
					{
						_0024lPB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
					}
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += delegate
		{
			_0024dQB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += delegate
		{
			_0024eQB();
		};
		_0024vqB();
		_0024eQB();
		_0024VqB();
		_0024wqB();
		return true;
	}

	private void _0024qqB()
	{
		if (m_dcBase._0024yqe() <= 0)
		{
			return;
		}
		int num = 0;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (ILBProcessingDelegateMissionBase item in _0024gKD())
		{
			if (item._0024ElD().Type != DelegateType.DelegateType_Assist && !item._0024HlD() && !(item._0024FlD() <= dateTime))
			{
				num++;
			}
		}
		if (num >= m_dcBase._0024hQe())
		{
			return;
		}
		int num2 = m_dcBase._0024hQe() - num;
		int num3 = 0;
		while (num3 < num2)
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024Xqe();
			if (pendingDelegateMissionInfo != null)
			{
				ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024QqB(dateTime);
				if (iLBProcessingDelegateMissionBase != null)
				{
					ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase2 = _0024TqB(pendingDelegateMissionInfo, iLBProcessingDelegateMissionBase._0024FlD(), iLBProcessingDelegateMissionBase);
					if (!iLBProcessingDelegateMissionBase2._0024HlD() && !(iLBProcessingDelegateMissionBase2._0024FlD() <= dateTime))
					{
						num3++;
					}
					continue;
				}
				break;
			}
			break;
		}
	}

	public override string GetName()
	{
		return "DelegateMission";
	}

	public override bool _0024GQd()
	{
		for (int i = 1; i <= 18; i++)
		{
			_0024dQB((DelegateUnlockType)i);
		}
		_0024qqB();
		return true;
	}

	public int _0024EKD()
	{
		return m_dcBase._0024hQe();
	}

	public int _0024fKD()
	{
		return m_dcBase._0024hQe() + _0024kPB()._0024HkD(RectificationFunctionType.AddDelegateSlotCount);
	}

	public virtual void _0024FKD(int _1)
	{
		m_dcBase._0024GQe(_1);
		_0024jQB();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024gKD()
	{
		return m_lbProcessingDelegateMissions;
	}

	public ILBProcessingDelegateMissionBase _0024GKD(int _1)
	{
		return m_lbProcessingDelegateMissions.Find((ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase) => iLBProcessingDelegateMissionBase._0024elD() == _1);
	}

	public ILBProcessingDelegateMissionBase _0024QqB(DateTime _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = null;
		foreach (ILBProcessingDelegateMissionBase item in _0024gKD())
		{
			if (item._0024ElD().Type != DelegateType.DelegateType_Assist && !(item._0024FlD() > _1) && !item._0024JlD())
			{
				if (iLBProcessingDelegateMissionBase == null)
				{
					iLBProcessingDelegateMissionBase = item;
				}
				else if (iLBProcessingDelegateMissionBase._0024FlD() > item._0024FlD())
				{
					iLBProcessingDelegateMissionBase = item;
				}
			}
		}
		return iLBProcessingDelegateMissionBase;
	}

	public PendingDelegateMissionInfo _0024hKD(int _1)
	{
		return m_dcBase._0024Yqe(_1);
	}

	public IEnumerable<int> _0024HKD()
	{
		return m_dcBase._0024HQe();
	}

	public virtual void _0024iKD(int _1)
	{
		m_dcBase._0024DQe(_1);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, _1, FinishTaskResult.FinishTaskResult_CanGetReward, iLBProcessingDelegateMissionBase._0024flD());
		_0024JQB(iLBProcessingDelegateMissionBase);
		_0024uqB(iLBProcessingDelegateMissionBase);
	}

	public bool _0024IKD(int _1)
	{
		if (!(_0024GKD(_1) is LBProcessingDelegateMissionBase item))
		{
			_0024MPB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", _1);
			return false;
		}
		m_dcBase._0024cQe(_1);
		m_lbProcessingDelegateMissions.Remove(item);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024lPB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when RemoveProcessingDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		}
		return true;
	}

	public void _0024rqB(int _1)
	{
		if (_0024hKD(_1) == null)
		{
			_0024MPB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", _1);
			return;
		}
		m_dcBase._0024BQe(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024lPB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		}
	}

	public virtual bool _0024jKD(int _1, bool _1 = false)
	{
		if (m_dcBase._0024eQe(_1))
		{
			m_dcBase._0024fQe(_1);
			return true;
		}
		return false;
	}

	public bool _0024JKD(int _1)
	{
		return m_dcBase._0024FQe(_1);
	}

	public List<int> _0024kKD(int _1)
	{
		return m_dcBase._0024wQe(_1);
	}

	public bool _0024KKD(int _1)
	{
		return m_dcBase._0024eQe(_1);
	}

	public void _0024lKD(int _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_0024MPB("GamePlayerCompDelegateMissionBase::OnDelegateMissionGetReward, Invalid InstanceId={0}", _1);
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = iLBProcessingDelegateMissionBase._0024ElD();
		if (!m_dcBase._0024FQe(_1))
		{
			m_dcBase._0024gQe(_1);
			_0024lPB("[DelegateMission] Set delegate mission complete Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		}
		if (configDataDelegateMissionInfo.Prestige > 0)
		{
			m_compPrestigeBase._0024Jee(configDataDelegateMissionInfo.District, configDataDelegateMissionInfo.Prestige, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		}
		if (configDataDelegateMissionInfo.CharacterExp > 0)
		{
			int characterExp = configDataDelegateMissionInfo.CharacterExp;
			foreach (int item in iLBProcessingDelegateMissionBase._0024flD())
			{
				m_compCharacterBase._0024chD(item, characterExp, GameFunctionType.GameFunctionType_DelegateMission);
			}
		}
		if (configDataDelegateMissionInfo.Gold > 0)
		{
			int gold = configDataDelegateMissionInfo.Gold;
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Gold, gold, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		}
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.DelegateMissionCompleted, iLBProcessingDelegateMissionBase._0024elD(), 0, 0, 0, 0, 0, iLBProcessingDelegateMissionBase._0024flD()));
		_0024IKD(_1);
	}

	public bool _0024LKD(ConfigDataDelegateMissionInfo _1)
	{
		if (_0024KKD(_1.ID))
		{
			return false;
		}
		if (_1.Type == DelegateType.DelegateType_Assist)
		{
			_0024cHb++;
		}
		m_dcBase._0024EQe(_1.ID);
		_0024lPB("[DelegateMission] Add Unlock delegate Mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", _1.Type, _1.ID, _0024cHb);
		_0024IQB(_1.ID);
		return true;
	}

	public bool _0024mKD(int _1)
	{
		foreach (ILBProcessingDelegateMissionBase item in _0024gKD())
		{
			foreach (int item2 in item._0024flD())
			{
				if (item2 == _1)
				{
					return true;
				}
			}
		}
		foreach (WaitCooperateDelegateMissionInfo item3 in m_dcBase._0024mQe())
		{
			if (item3.m_characters.Contains(_1))
			{
				return true;
			}
		}
		foreach (PendingDelegateMissionInfo item4 in m_dcBase._0024iQe())
		{
			foreach (int character in item4.Characters)
			{
				if (character == _1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual bool _0024MKD(int _1, bool _1, List<int> _1, out bool _1, out int _1)
	{
		_1 = 0;
		_1 = false;
		if (!_0024nKD(_1, out _1))
		{
			return false;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (Enumerable.Count(_1) > configDataDelegateMissionInfo.CharacterCountLimit)
		{
			_1 = 4216;
			return false;
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (m_dcBase._0024mQe().Count > 0)
			{
				_1 = 4211;
				return false;
			}
			foreach (ILBProcessingDelegateMissionBase item in _0024gKD())
			{
				if (item._0024ElD().Type == DelegateType.DelegateType_Assist)
				{
					_1 = 4211;
					return false;
				}
			}
		}
		else
		{
			int num2;
			int num = (num2 = m_dcBase._0024yqe());
			foreach (ILBProcessingDelegateMissionBase item2 in _0024gKD())
			{
				if (item2._0024ElD().Type != DelegateType.DelegateType_Assist)
				{
					num2++;
					if (!item2._0024HlD())
					{
						num++;
					}
				}
			}
			if (num >= _0024fKD())
			{
				_1 = 4208;
				return false;
			}
			if (num2 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MaxDelegateMissionRewardCount))
			{
				_1 = 4228;
				return false;
			}
			if (num >= m_dcBase._0024hQe())
			{
				_1 = true;
			}
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024RRD(configDataDelegateMissionInfo.District))
		{
			_1 = 4209;
			return false;
		}
		foreach (int item3 in _1)
		{
			if (!_0024RqB(configDataDelegateMissionInfo, item3, out _1))
			{
				return false;
			}
		}
		if (configDataDelegateMissionInfo.AcceptCondList.Count != 0 && !_0024pKD(configDataDelegateMissionInfo.AcceptCondList, _1))
		{
			_1 = 4206;
			return false;
		}
		if (_1 && !_0024OKD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024nKD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = 4203;
			return false;
		}
		if (!_0024KKD(_1))
		{
			_1 = 4202;
			return false;
		}
		if (_0024GKD(_1) != null)
		{
			_1 = 4204;
			return false;
		}
		if (_0024hKD(_1) != null)
		{
			_1 = 4229;
			return false;
		}
		if (configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024SQe(_1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			_1 = 4205;
			return false;
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (!m_compGuildBase._0024YSD())
			{
				_1 = 6105;
				return false;
			}
			int num = m_dcBase._0024uQe();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishCooperateDelegateMissionCount);
			if (num >= configDataConfigableConstInt)
			{
				_1 = 4212;
				return false;
			}
		}
		if (configDataDelegateMissionInfo.OperationalConnectID > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataDelegateMissionInfo.OperationalConnectID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
			{
				_1 = 6915;
				return false;
			}
		}
		return true;
	}

	public List<int> _0024NKD(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			return list;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			if (_0024RqB(configDataDelegateMissionInfo, item._0024QeC(), out var _))
			{
				list.Add(item._0024QeC());
			}
		}
		return list;
	}

	protected bool _0024RqB(ConfigDataDelegateMissionInfo _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (staticActor._0024IbC() < _1.CharacterRarityLimit)
		{
			_1 = 4215;
			return false;
		}
		if (_0024mKD(_1))
		{
			_1 = 4213;
			return false;
		}
		if (_1.CharacterFregment > 0)
		{
			if (ComponentConstDefine.Character.LeadingRole.Contains(_1))
			{
				_1 = 4219;
				return false;
			}
			if (m_dcBase._0024rQe().Contains(_1))
			{
				_1 = 4218;
				return false;
			}
		}
		return true;
	}

	public bool _0024oKD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = -33;
			return false;
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024GKD(_1) as LBProcessingDelegateMissionBase;
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (_0024qKD(_1) == null && lBProcessingDelegateMissionBase == null)
			{
				_1 = 4200;
				return false;
			}
		}
		else
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
			if (lBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
			{
				_1 = 4200;
				return false;
			}
		}
		if (lBProcessingDelegateMissionBase != null && lBProcessingDelegateMissionBase._0024HlD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024OKD(int _1, out int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		_1 = 0;
		if (!m_compGuildBase._0024YSD())
		{
			_1 = 6105;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishSharedAssistDelegateMissionCount);
		if (m_dcBase._0024vQe() >= configDataConfigableConstInt)
		{
			_1 = 4210;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionLimitTime);
		if (configDataDelegateMissionInfo.CompleteTime < configDataConfigableConstInt2)
		{
			_1 = 4214;
			return false;
		}
		return true;
	}

	public bool _0024pKD(List<DelegateAcceptCondInfo> _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			DelegateAcceptCondInfo delegateAcceptCondInfo = _1.get_Item(i);
			if (!_0024sqB(delegateAcceptCondInfo, _1))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024sqB(DelegateAcceptCondInfo _1, List<int> _1)
	{
		switch (_1.Type)
		{
		case DelegateCondType.DelegateCondType_CharacterLevel:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024fbC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterGender:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024HbC() == (ActorGender)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterCareer:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024ibC() == (CareerType)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterActorSign:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024gbC() == (ActorSign)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterRarity:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024IbC() == (Rarity)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterFight:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024GfC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterClique:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024hbC().Contains((CliqueType)_1.P1)) >= _1.Count;
		case DelegateCondType.DelegateCondType_ParticularCharacter:
			return m_compCharacterBase._0024ahD(_1.P1) != null;
		case DelegateCondType.DelegateCondType_CharacterStar:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024FbC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_AssignCharacterLevel:
		{
			IStaticActor staticActor3 = m_compCharacterBase._0024bhD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024QeC() == _1.P1);
			if (staticActor3 != null)
			{
				return staticActor3._0024fbC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterFight:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024bhD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024QeC() == _1.P1);
			if (staticActor2 != null)
			{
				return staticActor2._0024GfC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024bhD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024QeC() == _1.P1);
			if (staticActor != null)
			{
				return staticActor._0024FbC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_CharacterTotalFight:
		{
			int num = 0;
			foreach (IStaticActor item in m_compCharacterBase._0024bhD(_1))
			{
				num += item._0024GfC();
			}
			return num >= _1.P1;
		}
		case DelegateCondType.DelegateCondType_CharacterUseCount:
			return _1.Count == _1.P1;
		case DelegateCondType.DelegateCondType_CharacterWeaponLevel:
			return m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor4) => staticActor4._0024vDC() >= _1.P1) >= _1.Count;
		default:
			return false;
		}
	}

	public List<WaitCooperateDelegateMissionInfo> _0024PKD()
	{
		return m_dcBase._0024mQe();
	}

	public WaitCooperateDelegateMissionInfo _0024qKD(int _1)
	{
		return m_dcBase._0024MQe(_1);
	}

	public bool _0024QKD(int _1, out int _1)
	{
		if (_1 < 0 || _1 >= m_dcBase._0024yqe())
		{
			_1 = 4227;
			return false;
		}
		if (_1 == 0)
		{
			_1 = 4226;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024rKD(int _1, out int _1)
	{
		if (!_0024QKD(_1, out _1))
		{
			return false;
		}
		_0024RKD(_1);
		return true;
	}

	public void _0024RKD(int _1)
	{
		m_dcBase._0024xqe(_1);
	}

	public bool _0024sKD(string _1, int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
		if ((iLBProcessingDelegateMissionBase == null || iLBProcessingDelegateMissionBase._0024IlD() == null) && (pendingDelegateMissionInfo == null || pendingDelegateMissionInfo.GuildSharedInfo == null))
		{
			_1 = 4201;
			return false;
		}
		m_dcBase._0024OQe(_1, _1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
		if (iLBProcessingDelegateMissionBase != null)
		{
			_0024SqB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt * 60);
		}
		else
		{
			m_dcBase._0024CQe(_1, configDataConfigableConstInt * 60);
		}
		return true;
	}

	public bool _0024SKD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
		if (iLBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
		{
			_1 = 4201;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = ((iLBProcessingDelegateMissionBase != null) ? iLBProcessingDelegateMissionBase._0024IlD() : pendingDelegateMissionInfo.GuildSharedInfo);
		if (delegateMissionGuildSharedInfo == null)
		{
			if (!_0024OKD(_1, out _1))
			{
				return false;
			}
		}
		else
		{
			if (delegateMissionGuildSharedInfo._0024RGb() >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount))
			{
				_1 = 4221;
				return false;
			}
			if (m_compBasicCtxBase._0024Jpd() < delegateMissionGuildSharedInfo.NextAskSharedTime)
			{
				_1 = 4222;
				return false;
			}
		}
		return true;
	}

	public void _0024tKD(int _1, ulong _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskSharedTimePeriond);
		DateTime dateTime2 = dateTime.AddSeconds(configDataConfigableConstInt);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			if (iLBProcessingDelegateMissionBase._0024IlD() == null)
			{
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1));
			}
			m_dcBase._0024pQe(_1, dateTime2, _1);
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
		if (pendingDelegateMissionInfo != null)
		{
			if (pendingDelegateMissionInfo.GuildSharedInfo == null)
			{
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1));
			}
			m_dcBase._0024pQe(_1, dateTime2, _1);
		}
	}

	public bool _0024TKD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024qKD(_1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			_1 = 4223;
			return false;
		}
		if (m_compBasicCtxBase._0024Jpd() < waitCooperateDelegateMissionInfo.m_nextAskCooperateTime)
		{
			_1 = 4222;
			return false;
		}
		return true;
	}

	public void _0024uKD(int _1, ulong _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskCooperateTimePeriond);
		DateTime dateTime2 = dateTime.AddSeconds(configDataConfigableConstInt);
		m_dcBase._0024PQe(_1, dateTime2, _1);
	}

	public bool _0024UKD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		if (!m_compBasicCtxBase._0024reD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt))
		{
			_1 = (_1 = 2008);
			return false;
		}
		if (_0024wKD() >= _0024VKD())
		{
			_1 = 4224;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBProcessingDelegateMissionBase._0024HlD())
		{
			_1 = 4201;
			return false;
		}
		if (dateTime >= iLBProcessingDelegateMissionBase._0024FlD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024vKD(int _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTime);
		_0024SqB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt2, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.BuyDecreaseMissionTime, _1));
		return true;
	}

	public int _0024VKD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecDailyLimit);
	}

	public int _0024wKD()
	{
		return (int)m_compDataStatisticsBase._0024ykD(StatisticalDataType.BuyDecreaseMissionTime);
	}

	public bool _0024WKD(int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBProcessingDelegateMissionBase._0024HlD() || dateTime >= iLBProcessingDelegateMissionBase._0024FlD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024xKD(int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4200;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = iLBProcessingDelegateMissionBase._0024IlD();
		if (delegateMissionGuildSharedInfo == null)
		{
			_1 = 4200;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		m_dcBase._0024pQe(_1, dateTime, delegateMissionGuildSharedInfo.Seq);
		return true;
	}

	public bool _0024XKD(int _1, out int _1)
	{
		_1 = 0;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024qKD(_1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			_1 = 4200;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		m_dcBase._0024PQe(_1, dateTime, waitCooperateDelegateMissionInfo.m_guildSeq);
		return true;
	}

	public void _0024yKD()
	{
		int num = m_dcBase._0024uQe();
		m_dcBase._0024TQe(-num);
	}

	public void _0024YKD()
	{
		int num = m_dcBase._0024vQe();
		m_dcBase._0024UQe(-num);
	}

	public bool _0024zKD(int _1, out int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		bool flag = configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist && m_compOldWorldClassicBase._0024lxD();
		if (!flag && configDataDelegateMissionInfo.IsActivate != 1)
		{
			_1 = 4230;
			return false;
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024RRD(configDataDelegateMissionInfo.District))
		{
			_1 = 4209;
			return false;
		}
		if (_0024KKD(_1))
		{
			_1 = 4231;
			return false;
		}
		if (_0024GKD(_1) != null)
		{
			_1 = 4204;
			return false;
		}
		if (_0024hKD(_1) != null)
		{
			_1 = 4229;
			return false;
		}
		if (!flag && configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024SQe(_1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			_1 = 4205;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ZKD(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		_0024LKD(configDataDelegateMissionInfo);
	}

	public bool _0024alD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (iLBProcessingDelegateMissionBase._0024HlD() || dateTime >= iLBProcessingDelegateMissionBase._0024FlD())
		{
			_1 = 4201;
			return false;
		}
		_0024SqB(iLBProcessingDelegateMissionBase, _1);
		return true;
	}

	public int _0024AlD(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		int num = _1.CharacterFregment;
		if (_1.BonusCond1.Count > 0 && _0024pKD(_1.BonusCond1, _1))
		{
			num += _1.BonusCharacterFregment1;
		}
		if (_1.BonusCond2.Count > 0 && _0024pKD(_1.BonusCond2, _1))
		{
			num += _1.BonusCharacterFregment2;
		}
		if (_1.BonusCond3.Count > 0 && _0024pKD(_1.BonusCond3, _1))
		{
			num += _1.BonusCharacterFregment3;
		}
		return num;
	}

	protected bool _0024SqB(ILBProcessingDelegateMissionBase _1, int _1)
	{
		DateTime dateTime = _1._0024FlD().AddSeconds(-_1);
		m_dcBase._0024dQe(_1._0024elD(), dateTime);
		_0024lPB("[DelegateMission] update processing delegate ID:{0} startTime:{1} endTime:{2}", _1._0024elD(), _1._0024glD(), dateTime);
		return true;
	}

	protected ProcessingDelegateMissionInfo _0024tqB(ConfigDataDelegateMissionInfo _1, IEnumerable<int> _1, DateTime? _1 = null)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = new ProcessingDelegateMissionInfo();
		processingDelegateMissionInfo.m_id = _1.ID;
		if (!_1.HasValue)
		{
			processingDelegateMissionInfo.m_startTime = m_compBasicCtxBase._0024Jpd();
		}
		else
		{
			processingDelegateMissionInfo.m_startTime = _1.Value;
		}
		processingDelegateMissionInfo.m_isCompleted = false;
		processingDelegateMissionInfo.m_characters.AddRange(_1);
		processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(_1.CompleteTime * 60);
		int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_DelegateReduceTime);
		if (num > 0 && num <= 100)
		{
			int num2 = (10000 - num * 100) * _1.CompleteTime * 60 / 10000;
			processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(num2);
		}
		_0024lPB("[DelegateMission] create processing delegate ID:{0} startTime:{1} endTime:{2}", processingDelegateMissionInfo.m_id, processingDelegateMissionInfo.m_startTime, processingDelegateMissionInfo.m_endTime);
		return processingDelegateMissionInfo;
	}

	private ILBProcessingDelegateMissionBase _0024TqB(PendingDelegateMissionInfo _1, DateTime _1, ILBProcessingDelegateMissionBase _1 = null)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.Id);
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024tqB(configDataDelegateMissionInfo, _1.Characters, _1);
		processingDelegateMissionInfo.m_guildSharedInfo = _1.GuildSharedInfo;
		m_dcBase._0024bQe(processingDelegateMissionInfo);
		if (_1 != null)
		{
			m_dcBase._0024AQe(_1._0024elD());
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024blD(processingDelegateMissionInfo);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024lPB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when DoPendingTransformToProcessing", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		if (_1.ReduceTimeSecond != 0)
		{
			_0024SqB(lBProcessingDelegateMissionBase, _1.ReduceTimeSecond);
		}
		_0024rqB(configDataDelegateMissionInfo.ID);
		GetDelegateMissionDetail value = new GetDelegateMissionDetail(1, lBProcessingDelegateMissionBase._0024hlD(m_compBasicCtxBase._0024Jpd()), _1.Characters, m_compCharacterBase);
		m_operateLog.OutputGetTaskOperateLog(GetTaskType.GetTaskType_Delegate, configDataDelegateMissionInfo.ID, GetTaskResult.GetTaskResult_Succ, JsonConvert.SerializeObject(value));
		return lBProcessingDelegateMissionBase;
	}

	private void _0024uqB(ILBProcessingDelegateMissionBase _1 = null)
	{
		int num = _0024EKD();
		int num2 = 0;
		foreach (ILBProcessingDelegateMissionBase item in _0024gKD())
		{
			if (item._0024ElD().Type == DelegateType.DelegateType_Normal && !item._0024HlD())
			{
				num2++;
			}
		}
		if (num2 >= num)
		{
			_0024mPB("TryPendingTransformToProcessing, normal mission is full, can not add pending mission");
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024Xqe();
		if (pendingDelegateMissionInfo == null)
		{
			if (_1 != null)
			{
				m_dcBase._0024AQe(_1._0024elD());
			}
		}
		else
		{
			_0024TqB(pendingDelegateMissionInfo, m_compBasicCtxBase._0024Jpd(), _1);
		}
	}

	public void _0024UqB(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (_0024YqB(configDataDelegateMissionInfo))
		{
			_0024LKD(configDataDelegateMissionInfo);
		}
		List<int> list = null;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024qKD(_1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			list = waitCooperateDelegateMissionInfo.m_characters;
			m_dcBase._0024NQe(_1);
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024GKD(_1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			list = iLBProcessingDelegateMissionBase._0024flD();
			if (_0024IKD(iLBProcessingDelegateMissionBase._0024elD()))
			{
				_0024uqB();
			}
			if (iLBProcessingDelegateMissionBase._0024IlD() != null)
			{
				m_dcBase._0024UQe(-1);
			}
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
		if (pendingDelegateMissionInfo != null)
		{
			list = pendingDelegateMissionInfo.Characters;
			_0024rqB(pendingDelegateMissionInfo.Id);
			if (pendingDelegateMissionInfo.GuildSharedInfo != null)
			{
				m_dcBase._0024UQe(-1);
			}
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024TQe(-1);
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0 && list != null)
		{
			foreach (int item in list)
			{
				m_dcBase._0024QQe(item);
			}
		}
		m_dcBase._0024sQe(_1, -1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024dHb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024BlD(_1.m_eventId))
		{
			DelegateUnlockType? delegateUnlockType = null;
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.DailyRiftWin:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyRiftSection;
				break;
			case GameEventIdDefine.DailyDelegate:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyDeletegate;
				break;
			case GameEventIdDefine.DailyArenaWin:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyArena;
				break;
			case GameEventIdDefine.DailySecretsVictory:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailySecretSection;
				break;
			case GameEventIdDefine.DailyEnergyConsume:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyEnergy;
				break;
			case GameEventIdDefine.CompleteMission:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_MissionComplete;
				_0024AQB(_1);
				break;
			case GameEventIdDefine.CompleteBattleAchievement:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete;
				_0024bQB(_1);
				break;
			case GameEventIdDefine.AccWayPointEventTimes:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous;
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent;
				_0024BQB(_1);
				break;
			case GameEventIdDefine.RiftSectionPass:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteRiftSection;
				_0024cQB(_1);
				break;
			case GameEventIdDefine.ChasmGlobalEventListUpdate:
				_0024eQB();
				_0024dQB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose);
				_0024dQB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly);
				break;
			case GameEventIdDefine.JiuruTowerVictory:
			case GameEventIdDefine.JiuruTowerSweepFinished:
				_0024eQB();
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete;
				break;
			}
			if (delegateUnlockType.HasValue)
			{
				_0024dQB(delegateUnlockType.Value);
			}
		}
	}

	protected void _0024vqB()
	{
		List<int> list = null;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024kQe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id) == null)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.Id);
			}
		}
		if (list != null)
		{
			foreach (int item2 in list)
			{
				m_dcBase._0024lQe(item2);
				_0024lPB("[DelegateMission] Remove wait unlock delegate mission ID:{0} when some err, not config", item2);
			}
		}
		List<ConfigDataDelegateMissionInfo> list2 = new List<ConfigDataDelegateMissionInfo>();
		foreach (DelegateUnlockType item3 in _0024DHb)
		{
			List<ConfigDataDelegateMissionInfo> unlockDelegateMission = ConfigDataLoader.Instance.GetUnlockDelegateMission(item3);
			if (unlockDelegateMission != null)
			{
				list2.AddRange(unlockDelegateMission);
			}
		}
		foreach (ConfigDataDelegateMissionInfo item4 in list2)
		{
			if (m_dcBase._0024jQe(item4.ID) == null)
			{
				m_dcBase._0024KQe(item4.ID, item4.UnlockConditions.Count);
				_0024lPB("[DelegateMission] Add wait unlock delegate mission Type:{0} ID:{1} when InitializeWaitUnlockDelegateMission", item4.Type, item4.ID);
			}
		}
	}

	protected void _0024VqB()
	{
		List<int> list = null;
		foreach (ProcessingDelegateMissionInfo item in m_dcBase._0024IQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.m_id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024RRD(configDataDelegateMissionInfo.District))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_id);
			}
			else
			{
				m_lbProcessingDelegateMissions.Add(_0024blD(item));
				_0024lPB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024cQe(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024lPB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cHb);
			}
		}
	}

	protected void _0024wqB()
	{
		List<int> list = null;
		foreach (PendingDelegateMissionInfo item in m_dcBase._0024iQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024RRD(configDataDelegateMissionInfo.District))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.Id);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024BQe(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024lPB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializePendingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cHb);
			}
		}
	}

	protected virtual LBProcessingDelegateMissionBase _0024blD(ProcessingDelegateMissionInfo _1)
	{
		return new LBProcessingDelegateMissionBase(_1);
	}

	protected void _0024WqB(PendingDelegateMissionInfo _1)
	{
		m_dcBase._0024aQe(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.Id);
		_0024lPB("[DelegateMission] Add pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		_0024yqB(configDataDelegateMissionInfo, _1.Characters);
		if (_1.GuildSharedInfo != null)
		{
			m_dcBase._0024UQe(1);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1.Id));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024xqB(ProcessingDelegateMissionInfo _1, out ILBProcessingDelegateMissionBase _1)
	{
		m_dcBase._0024bQe(_1);
		_1 = _0024blD(_1);
		m_lbProcessingDelegateMissions.Add(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = _1._0024ElD();
		_0024lPB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024NQe(_1._0024elD());
		}
		else
		{
			_0024yqB(configDataDelegateMissionInfo, _1._0024flD());
		}
		if (_1._0024IlD() != null)
		{
			m_dcBase._0024UQe(1);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1._0024elD()));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024XqB(WaitCooperateDelegateMissionInfo _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_id);
		_0024cHb--;
		m_dcBase._0024nQe(_1);
		m_dcBase._0024TQe(1);
		_0024yqB(configDataDelegateMissionInfo, _1.m_characters);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PublishCooperateDelegateMission, _1.m_id));
	}

	protected void _0024yqB(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		if (_0024YqB(_1))
		{
			if (_0024jKD(_1.ID))
			{
				_0024lPB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptCommon", _1.Type, _1.ID, _0024cHb);
			}
		}
		else
		{
			m_dcBase._0024VQe(_1.ID, _1);
		}
		if (_1.CharacterFregment > 0)
		{
			foreach (int item in _1)
			{
				m_dcBase._0024qQe(item);
			}
		}
		m_dcBase._0024sQe(_1.ID, 1);
		_0024lPB("[DelegateMission] AddDailyAcceptTimes 1 Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", _1.Type, _1.ID, _0024cHb);
	}

	private bool _0024YqB(ConfigDataDelegateMissionInfo _1)
	{
		if (_1.IsDisposable || _1.Type == DelegateType.DelegateType_Assist)
		{
			return true;
		}
		foreach (DelegateUnlockCondInfo unlockCondition in _1.UnlockConditions)
		{
			if (unlockCondition.ConditionType == DelegateUnlockType.DelegateUnlockType_UseItem)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024BlD(GameEventIdDefine _1)
	{
		return _0024dHb.Contains(_1);
	}

	public bool _0024zqB(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024RRD(configDataDelegateMissionInfo.District))
		{
			return false;
		}
		for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
		{
			DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
			if (!_0024aQB(_1, i, delegateUnlockCondInfo))
			{
				return false;
			}
		}
		return true;
	}

	public int _0024clD()
	{
		return m_dcBase._0024yqe();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024ClD()
	{
		return m_dcBase._0024iQe();
	}

	protected ILBProcessingDelegateMissionBase _0024ZqB(int _1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024hKD(_1);
		if (pendingDelegateMissionInfo == null)
		{
			return null;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			return null;
		}
		if (pendingDelegateMissionInfo.ReduceTimeSecond < configDataDelegateMissionInfo.CompleteTime * 60)
		{
			return null;
		}
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024tqB(configDataDelegateMissionInfo, pendingDelegateMissionInfo.Characters);
		processingDelegateMissionInfo.m_guildSharedInfo = pendingDelegateMissionInfo.GuildSharedInfo;
		processingDelegateMissionInfo.m_isPendingTransformed = true;
		processingDelegateMissionInfo.m_isCompleted = true;
		m_dcBase._0024bQe(processingDelegateMissionInfo);
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024blD(processingDelegateMissionInfo);
		_0024SqB(lBProcessingDelegateMissionBase, pendingDelegateMissionInfo.ReduceTimeSecond);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024lPB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckPendingDelegateMissionCompleted", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
		_0024rqB(_1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, _1, FinishTaskResult.FinishTaskResult_CanGetReward, lBProcessingDelegateMissionBase._0024flD());
		return lBProcessingDelegateMissionBase;
	}

	protected bool _0024aQB(int _1, int _1, DelegateUnlockCondInfo _1)
	{
		switch (_1.ConditionType)
		{
		case DelegateUnlockType.DelegateUnlockType_PlayerLevel:
			return m_compBasicCtxBase._0024VdD() >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_PrestigeLevel:
			return (int)m_compPrestigeBase._0024rRD((DistrictType)_1.P1) >= _1.P2;
		case DelegateUnlockType.DelegateUnlockType_DailyRiftSection:
			return m_compDataStatisticsBase._0024YkD(StatisticalDataType.RiftWin, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailySecretSection:
			return m_compDataStatisticsBase._0024YkD(StatisticalDataType.SecretsVictory, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous:
			return m_compDataStatisticsBase._0024YkD(StatisticalDataType.WayPointEvent, 3) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyDeletegate:
			return m_compDataStatisticsBase._0024YkD(StatisticalDataType.DelegateMission, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyArena:
			return m_compDataStatisticsBase._0024ykD(StatisticalDataType.ArenaWin) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyEnergy:
			return m_compDataStatisticsBase._0024ykD(StatisticalDataType.EnergyConsume) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
			if (m_compBasicCtxBase._0024VdD() >= _1.P1)
			{
				return m_compBasicCtxBase._0024VdD() <= _1.P2;
			}
			return false;
		case DelegateUnlockType.DelegateUnlockType_MissionComplete:
		case DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete:
		case DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent:
		case DelegateUnlockType.DelegateUnlockType_CompleteRiftSection:
		{
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024jQe(_1);
			if (waitUnlockDelegateMissionInfo != null && waitUnlockDelegateMissionInfo.UnlockCondProgress.get_Item(_1) == 1)
			{
				return true;
			}
			if (_1.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent)
			{
				return _0024CHb._0024LrD(_1.P1);
			}
			if (_1.ConditionType == DelegateUnlockType.DelegateUnlockType_MissionComplete)
			{
				return m_compMissionBase._0024asD(_1.P1);
			}
			return false;
		}
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
			return m_compChasmBase._0024TPd().Contains(_1.P1);
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
			return _0024EQB(_1.P1);
		case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
			return _0024fQB(_1.P1, _1.P2, _1.P3);
		case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
			return _0024FQB(_1.P1);
		default:
			return false;
		}
	}

	protected void _0024AQB(GameEvent _1)
	{
		GameEventDefault gameEventDefault = _1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024kQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null)
			{
				continue;
			}
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_MissionComplete && delegateUnlockCondInfo.P1 == gameEventDefault.m_p1)
				{
					m_dcBase._0024JQe(item, i, 1);
					_0024lPB("OnMissionComplete::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} missionId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024bQB(GameEvent _1)
	{
		GameEventDefault gameEventDefault = _1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024kQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null)
			{
				continue;
			}
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete && delegateUnlockCondInfo.P1 == gameEventDefault.m_p1)
				{
					m_dcBase._0024JQe(item, i, 1);
					_0024lPB("OnCompleteBattleAchievement::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} BattleAchievementId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024BQB(GameEvent _1)
	{
		EnumableGameEvent enumableGameEvent = _1 as EnumableGameEvent;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAssistUpperLimit);
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024kQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null)
			{
				continue;
			}
			string text = null;
			if (configDataDelegateMissionInfo.Type != DelegateType.DelegateType_Assist)
			{
				goto IL_00e5;
			}
			if (m_dcBase._0024eQe(item.Id))
			{
				text = "delegateMission already unlock";
			}
			else if (m_dcBase._0024MQe(item.Id) != null)
			{
				text = "already in wait cooperatemission";
			}
			else if (m_dcBase._0024Zqe(item.Id) != null)
			{
				text = "already in process";
			}
			else
			{
				if (_0024cHb < configDataConfigableConstInt)
				{
					goto IL_00e5;
				}
				text = $"m_currentUnlockAssistNum:{_0024cHb} >= assistUpperLimit:{configDataConfigableConstInt}";
			}
			goto IL_017a;
			IL_00e5:
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent && delegateUnlockCondInfo.P1 == enumableGameEvent.m_p1)
				{
					text = "Done";
					m_dcBase._0024JQe(item, i, 1);
					_0024lPB("OnCompleteWayPointEvent::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} WayPointEventId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
			goto IL_017a;
			IL_017a:
			if (text != null)
			{
				_0024lPB("[DelegateMission] Recv CompleteWayPointEvent eventId:{0} to Unlock delegate mission:{1} result:{2}, info=> Type:{3} ID:{4} CurrentUnlockAssistNum:{5}", enumableGameEvent.m_p1, configDataDelegateMissionInfo.ID, text, configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
			}
		}
	}

	protected void _0024cQB(GameEvent _1)
	{
		EnumableGameEvent enumableGameEvent = _1 as EnumableGameEvent;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024kQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null)
			{
				continue;
			}
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteRiftSection && delegateUnlockCondInfo.P1 == enumableGameEvent.m_p1)
				{
					m_dcBase._0024JQe(item, i, 1);
					_0024lPB("OnRiftSectionPass::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} RiftSectionId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
		}
	}

	private void _0024CQB(ConfigDataDelegateMissionInfo _1, DelegateUnlockType _1)
	{
		int iD = _1.ID;
		if (!_0024KKD(iD) && (!_1.IsDisposable || (!_0024JKD(iD) && _0024GKD(iD) == null && _0024hKD(iD) == null)) && _0024zqB(iD))
		{
			_0024LKD(_1);
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024jQe(iD);
			if (waitUnlockDelegateMissionInfo != null)
			{
				m_dcBase._0024LQe(waitUnlockDelegateMissionInfo);
				_0024lPB("[DelegateMission] clear unlock progress condition Type:{0} ID:{1} CurrentUnlockAssistNum:{2} after add unlock delegate mission", _1.Type, _1.ID, _0024cHb);
			}
		}
	}

	protected void _0024dQB(DelegateUnlockType _1)
	{
		foreach (ConfigDataDelegateMissionInfo item in ConfigDataLoader.Instance.GetUnlockDelegateMission(_1))
		{
			_0024CQB(item, _1);
		}
	}

	private bool _0024DQB(ConfigDataDelegateMissionInfo _1)
	{
		foreach (DelegateUnlockCondInfo unlockCondition in _1.UnlockConditions)
		{
			switch (unlockCondition.ConditionType)
			{
			case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
				if (unlockCondition.P1 > m_compBasicCtxBase._0024VdD() || m_compBasicCtxBase._0024VdD() > unlockCondition.P2)
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
				if (!m_compChasmBase._0024TPd().Contains(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
				if (!_0024EQB(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
				if (!_0024fQB(unlockCondition.P1, unlockCondition.P2, unlockCondition.P3))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
				if (!_0024FQB(unlockCondition.P1))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private void _0024eQB()
	{
		List<int> list = null;
		_0024cHb = 0;
		foreach (int item in m_dcBase._0024HQe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo == null || _0024DQB(configDataDelegateMissionInfo))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item);
				_0024lPB("DelegateMission invalid, id={0}", item);
			}
			else if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
			{
				_0024cHb++;
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			if (_0024jKD(item2))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
				if (configDataDelegateMissionInfo2 != null)
				{
					_0024lPB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckAllUnlockDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cHb);
				}
			}
		}
	}

	private bool _0024EQB(int _1)
	{
		foreach (int item in m_compChasmBase._0024TPd())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == GlobalEventEffectType.GlobalEventEffectType_DelegateMission && item >= _1)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024fQB(int _1, int _1, int _1)
	{
		int num = m_compJiuruTowerBase._0024OvD((JiuruTowerType)_1);
		if (_1 <= num)
		{
			return num < _1;
		}
		return false;
	}

	private bool _0024FQB(int _1)
	{
		return m_compOperationalActivityBase._0024eTD(_1) != null;
	}

	public void _0024gQB()
	{
		m_dcBase._0024RQe();
		m_dcBase._0024tQe();
		_0024yKD();
		_0024YKD();
	}

	protected virtual void _0024dlD(int _1)
	{
		_0024eQB();
		_0024dQB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
		_0024dQB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
		foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
		{
			if (_1 >= item.Level)
			{
				int num = m_dcBase._0024hQe();
				if (item.Slot > num)
				{
					_0024FKD(item.Slot);
					_0024lPB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024PeD(), _1, item.Slot);
				}
				break;
			}
		}
	}

	protected virtual void _0024DlD(DistrictType _1, PrestigeLevel _1)
	{
		_0024dQB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
	}

	private void _0024GQB(DistrictType _1)
	{
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(_1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			_0024CQB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
		}
	}

	private void _0024hQB(DistrictType _1)
	{
		_0024lPB("OnDistrictClosed, districtType={0}", _1);
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(_1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			if (_0024GKD(item) != null)
			{
				_0024IKD(item);
			}
			if (_0024hKD(item) != null)
			{
				_0024rqB(item);
			}
			if (_0024jKD(item))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
				if (configDataDelegateMissionInfo != null)
				{
					_0024lPB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cHb);
				}
			}
		}
	}

	private void _0024HQB(ILBOperationalActivityBase _1)
	{
		_0024dQB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
	}

	private void _0024iQB(ILBOperationalActivityBase _1)
	{
		_0024eQB();
	}

	protected void _0024IQB(int _1)
	{
		if (_0024eHb != null)
		{
			_0024eHb(_1);
		}
	}

	protected void _0024jQB()
	{
		if (_0024EHb != null)
		{
			_0024EHb();
		}
	}

	protected void _0024JQB(ILBProcessingDelegateMissionBase _1)
	{
		if (_0024fHb != null)
		{
			_0024fHb(_1);
		}
	}
}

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
	private int _0024cJb;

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

	private IGamePlayerCompWorldMapBase _0024CJb;

	protected IOperateLog m_operateLog;

	private static HashSet<GameEventIdDefine> _0024dJb = new HashSet<GameEventIdDefine>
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

	private static List<DelegateUnlockType> _0024DJb = new List<DelegateUnlockType>
	{
		DelegateUnlockType.DelegateUnlockType_CompleteRiftSection,
		DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent,
		DelegateUnlockType.DelegateUnlockType_MissionComplete,
		DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete
	};

	[CompilerGenerated]
	private Action<int> _0024eJb;

	[CompilerGenerated]
	private Action _0024EJb;

	[CompilerGenerated]
	private Action<ILBProcessingDelegateMissionBase> _0024fJb;

	public event Action<int> EventOnAddNewUnlockDelegateMission
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024eJb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eJb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024eJb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eJb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDelegateMissionSlotUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024EJb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024EJb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024EJb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024EJb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBProcessingDelegateMissionBase> EventOnDelegateMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024fJb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fJb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024fJb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fJb, value2, action2);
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
		m_dcBase = _0024fQB()._0024ZPd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compPrestigeBase = _0024fQB()._0024ypD<IGamePlayerCompPrestigeBase>("Prestige");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_compChasmBase = _0024fQB()._0024ypD<IGamePlayerCompChasmBase>("Chasm");
		m_compJiuruTowerBase = _0024fQB()._0024ypD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		_0024CJb = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compOldWorldClassicBase = _0024fQB()._0024ypD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compEventPipeBase._0024PsD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024Lxe();
			m_dcBase._0024nxe();
			_0024oqD();
			_0024OqD();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int num) =>
		{
			_0024zrB();
			_0024yrB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
			_0024yrB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
			foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
			{
				if (num >= item.Level)
				{
					int num2 = m_dcBase._0024bxe();
					if (item.Slot > num2)
					{
						_0024VPD(item.Slot);
						_0024gQB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024ojD(), num, item.Slot);
					}
					break;
				}
			}
		};
		m_compPrestigeBase.EventOnPrestigeLevelUp += delegate
		{
			_0024yrB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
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
				_0024XrB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
			}
		};
		m_compPrestigeBase.EventOnDistrictClosed += (DistrictType districtType) =>
		{
			_0024gQB("OnDistrictClosed, districtType={0}", districtType);
			List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(districtType);
			if (delegateMissionIdsByDistrict == null)
			{
				return;
			}
			foreach (int item3 in delegateMissionIdsByDistrict)
			{
				if (_0024WPD(item3) != null)
				{
					_0024YPD(item3);
				}
				if (_0024xPD(item3) != null)
				{
					_0024mrB(item3);
				}
				if (_0024zPD(item3))
				{
					ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item3);
					if (configDataDelegateMissionInfo != null)
					{
						_0024gQB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
					}
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += delegate
		{
			_0024yrB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += delegate
		{
			_0024zrB();
		};
		_0024qrB();
		_0024zrB();
		_0024QrB();
		_0024rrB();
		return true;
	}

	private void _0024lrB()
	{
		if (m_dcBase._0024sWe() <= 0)
		{
			return;
		}
		int num = 0;
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (ILBProcessingDelegateMissionBase item in _0024wPD())
		{
			if (item._0024UqD().Type != DelegateType.DelegateType_Assist && !item._0024XqD() && !(item._0024VqD() <= dateTime))
			{
				num++;
			}
		}
		if (num >= m_dcBase._0024bxe())
		{
			return;
		}
		int num2 = m_dcBase._0024bxe() - num;
		int num3 = 0;
		while (num3 < num2)
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024RWe();
			if (pendingDelegateMissionInfo != null)
			{
				ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024LrB(dateTime);
				if (iLBProcessingDelegateMissionBase != null)
				{
					ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase2 = _0024OrB(pendingDelegateMissionInfo, iLBProcessingDelegateMissionBase._0024VqD(), iLBProcessingDelegateMissionBase);
					if (!iLBProcessingDelegateMissionBase2._0024XqD() && !(iLBProcessingDelegateMissionBase2._0024VqD() <= dateTime))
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

	public override bool _0024Kvd()
	{
		for (int i = 1; i <= 18; i++)
		{
			_0024yrB((DelegateUnlockType)i);
		}
		_0024lrB();
		return true;
	}

	public int _0024UPD()
	{
		return m_dcBase._0024bxe();
	}

	public int _0024vPD()
	{
		return m_dcBase._0024bxe() + _0024fQB()._0024XpD(RectificationFunctionType.AddDelegateSlotCount);
	}

	public virtual void _0024VPD(int _1)
	{
		m_dcBase._0024Axe(_1);
		_0024eRB();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024wPD()
	{
		return m_lbProcessingDelegateMissions;
	}

	public ILBProcessingDelegateMissionBase _0024WPD(int _1)
	{
		return m_lbProcessingDelegateMissions.Find((ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase) => iLBProcessingDelegateMissionBase._0024uqD() == _1);
	}

	public ILBProcessingDelegateMissionBase _0024LrB(DateTime _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = null;
		foreach (ILBProcessingDelegateMissionBase item in _0024wPD())
		{
			if (item._0024UqD().Type != DelegateType.DelegateType_Assist && !(item._0024VqD() > _1) && !item._0024ZqD())
			{
				if (iLBProcessingDelegateMissionBase == null)
				{
					iLBProcessingDelegateMissionBase = item;
				}
				else if (iLBProcessingDelegateMissionBase._0024VqD() > item._0024VqD())
				{
					iLBProcessingDelegateMissionBase = item;
				}
			}
		}
		return iLBProcessingDelegateMissionBase;
	}

	public PendingDelegateMissionInfo _0024xPD(int _1)
	{
		return m_dcBase._0024SWe(_1);
	}

	public IEnumerable<int> _0024XPD()
	{
		return m_dcBase._0024Bxe();
	}

	public virtual void _0024yPD(int _1)
	{
		m_dcBase._0024XWe(_1);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, _1, FinishTaskResult.FinishTaskResult_CanGetReward, iLBProcessingDelegateMissionBase._0024vqD());
		_0024ERB(iLBProcessingDelegateMissionBase);
		_0024prB(iLBProcessingDelegateMissionBase);
	}

	public bool _0024YPD(int _1)
	{
		if (!(_0024WPD(_1) is LBProcessingDelegateMissionBase item))
		{
			_0024HQB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", _1);
			return false;
		}
		m_dcBase._0024wWe(_1);
		m_lbProcessingDelegateMissions.Remove(item);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024gQB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when RemoveProcessingDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		}
		return true;
	}

	public void _0024mrB(int _1)
	{
		if (_0024xPD(_1) == null)
		{
			_0024HQB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", _1);
			return;
		}
		m_dcBase._0024VWe(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024gQB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		}
	}

	public virtual bool _0024zPD(int _1, bool _1 = false)
	{
		if (m_dcBase._0024yWe(_1))
		{
			m_dcBase._0024zWe(_1);
			return true;
		}
		return false;
	}

	public bool _0024ZPD(int _1)
	{
		return m_dcBase._0024ZWe(_1);
	}

	public List<int> _0024aqD(int _1)
	{
		return m_dcBase._0024qxe(_1);
	}

	public bool _0024AqD(int _1)
	{
		return m_dcBase._0024yWe(_1);
	}

	public void _0024bqD(int _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_0024HQB("GamePlayerCompDelegateMissionBase::OnDelegateMissionGetReward, Invalid InstanceId={0}", _1);
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = iLBProcessingDelegateMissionBase._0024UqD();
		if (!m_dcBase._0024ZWe(_1))
		{
			m_dcBase._0024axe(_1);
			_0024gQB("[DelegateMission] Set delegate mission complete Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		}
		if (configDataDelegateMissionInfo.Prestige > 0)
		{
			m_compPrestigeBase._0024Vke(configDataDelegateMissionInfo.District, configDataDelegateMissionInfo.Prestige, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		}
		if (configDataDelegateMissionInfo.CharacterExp > 0)
		{
			int characterExp = configDataDelegateMissionInfo.CharacterExp;
			foreach (int item in iLBProcessingDelegateMissionBase._0024vqD())
			{
				m_compCharacterBase._0024smD(item, characterExp, GameFunctionType.GameFunctionType_DelegateMission);
			}
		}
		if (configDataDelegateMissionInfo.Gold > 0)
		{
			int gold = configDataDelegateMissionInfo.Gold;
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Gold, gold, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		}
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.DelegateMissionCompleted, iLBProcessingDelegateMissionBase._0024uqD(), 0, 0, 0, 0, 0, iLBProcessingDelegateMissionBase._0024vqD()));
		_0024YPD(_1);
	}

	public bool _0024BqD(ConfigDataDelegateMissionInfo _1)
	{
		if (_0024AqD(_1.ID))
		{
			return false;
		}
		if (_1.Type == DelegateType.DelegateType_Assist)
		{
			_0024cJb++;
		}
		m_dcBase._0024YWe(_1.ID);
		_0024gQB("[DelegateMission] Add Unlock delegate Mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", _1.Type, _1.ID, _0024cJb);
		_0024DRB(_1.ID);
		return true;
	}

	public bool _0024cqD(int _1)
	{
		foreach (ILBProcessingDelegateMissionBase item in _0024wPD())
		{
			foreach (int item2 in item._0024vqD())
			{
				if (item2 == _1)
				{
					return true;
				}
			}
		}
		foreach (WaitCooperateDelegateMissionInfo item3 in m_dcBase._0024gxe())
		{
			if (item3.m_characters.Contains(_1))
			{
				return true;
			}
		}
		foreach (PendingDelegateMissionInfo item4 in m_dcBase._0024cxe())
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

	public virtual bool _0024CqD(int _1, bool _1, List<int> _1, out bool _1, out int _1)
	{
		_1 = 0;
		_1 = false;
		if (!_0024dqD(_1, out _1))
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
			if (m_dcBase._0024gxe().Count > 0)
			{
				_1 = 4211;
				return false;
			}
			foreach (ILBProcessingDelegateMissionBase item in _0024wPD())
			{
				if (item._0024UqD().Type == DelegateType.DelegateType_Assist)
				{
					_1 = 4211;
					return false;
				}
			}
		}
		else
		{
			int num2;
			int num = (num2 = m_dcBase._0024sWe());
			foreach (ILBProcessingDelegateMissionBase item2 in _0024wPD())
			{
				if (item2._0024UqD().Type != DelegateType.DelegateType_Assist)
				{
					num2++;
					if (!item2._0024XqD())
					{
						num++;
					}
				}
			}
			if (num >= _0024vPD())
			{
				_1 = 4208;
				return false;
			}
			if (num2 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MaxDelegateMissionRewardCount))
			{
				_1 = 4228;
				return false;
			}
			if (num >= m_dcBase._0024bxe())
			{
				_1 = true;
			}
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024jxD(configDataDelegateMissionInfo.District))
		{
			_1 = 4209;
			return false;
		}
		foreach (int item3 in _1)
		{
			if (!_0024MrB(configDataDelegateMissionInfo, item3, out _1))
			{
				return false;
			}
		}
		if (configDataDelegateMissionInfo.AcceptCondList.Count != 0 && !_0024fqD(configDataDelegateMissionInfo.AcceptCondList, _1))
		{
			_1 = 4206;
			return false;
		}
		if (_1 && !_0024EqD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024dqD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = 4203;
			return false;
		}
		if (!_0024AqD(_1))
		{
			_1 = 4202;
			return false;
		}
		if (_0024WPD(_1) != null)
		{
			_1 = 4204;
			return false;
		}
		if (_0024xPD(_1) != null)
		{
			_1 = 4229;
			return false;
		}
		if (configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024Mxe(_1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			_1 = 4205;
			return false;
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (!m_compGuildBase._0024qyD())
			{
				_1 = 6105;
				return false;
			}
			int num = m_dcBase._0024oxe();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishCooperateDelegateMissionCount);
			if (num >= configDataConfigableConstInt)
			{
				_1 = 4212;
				return false;
			}
		}
		if (configDataDelegateMissionInfo.OperationalConnectID > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataDelegateMissionInfo.OperationalConnectID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
			{
				_1 = 6915;
				return false;
			}
		}
		return true;
	}

	public List<int> _0024DqD(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			return list;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			if (_0024MrB(configDataDelegateMissionInfo, item._0024MIC(), out var _))
			{
				list.Add(item._0024MIC());
			}
		}
		return list;
	}

	protected bool _0024MrB(ConfigDataDelegateMissionInfo _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (staticActor._0024EFC() < _1.CharacterRarityLimit)
		{
			_1 = 4215;
			return false;
		}
		if (_0024cqD(_1))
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
			if (m_dcBase._0024lxe().Contains(_1))
			{
				_1 = 4218;
				return false;
			}
		}
		return true;
	}

	public bool _0024eqD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = -33;
			return false;
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024WPD(_1) as LBProcessingDelegateMissionBase;
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (_0024gqD(_1) == null && lBProcessingDelegateMissionBase == null)
			{
				_1 = 4200;
				return false;
			}
		}
		else
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
			if (lBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
			{
				_1 = 4200;
				return false;
			}
		}
		if (lBProcessingDelegateMissionBase != null && lBProcessingDelegateMissionBase._0024XqD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024EqD(int _1, out int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		_1 = 0;
		if (!m_compGuildBase._0024qyD())
		{
			_1 = 6105;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishSharedAssistDelegateMissionCount);
		if (m_dcBase._0024pxe() >= configDataConfigableConstInt)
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

	public bool _0024fqD(List<DelegateAcceptCondInfo> _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			DelegateAcceptCondInfo delegateAcceptCondInfo = _1.get_Item(i);
			if (!_0024nrB(delegateAcceptCondInfo, _1))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024nrB(DelegateAcceptCondInfo _1, List<int> _1)
	{
		switch (_1.Type)
		{
		case DelegateCondType.DelegateCondType_CharacterLevel:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024bFC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterGender:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024DFC() == (ActorGender)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterCareer:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024eFC() == (CareerType)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterActorSign:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024cFC() == (ActorSign)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterRarity:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024EFC() == (Rarity)_1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterFight:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024dJC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_CharacterClique:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024dFC().Contains((CliqueType)_1.P1)) >= _1.Count;
		case DelegateCondType.DelegateCondType_ParticularCharacter:
			return m_compCharacterBase._0024qmD(_1.P1) != null;
		case DelegateCondType.DelegateCondType_CharacterStar:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024BFC() >= _1.P1) >= _1.Count;
		case DelegateCondType.DelegateCondType_AssignCharacterLevel:
		{
			IStaticActor staticActor3 = m_compCharacterBase._0024rmD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024MIC() == _1.P1);
			if (staticActor3 != null)
			{
				return staticActor3._0024bFC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterFight:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024rmD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024MIC() == _1.P1);
			if (staticActor2 != null)
			{
				return staticActor2._0024dJC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024rmD(_1).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024MIC() == _1.P1);
			if (staticActor != null)
			{
				return staticActor._0024BFC() >= _1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_CharacterTotalFight:
		{
			int num = 0;
			foreach (IStaticActor item in m_compCharacterBase._0024rmD(_1))
			{
				num += item._0024dJC();
			}
			return num >= _1.P1;
		}
		case DelegateCondType.DelegateCondType_CharacterUseCount:
			return _1.Count == _1.P1;
		case DelegateCondType.DelegateCondType_CharacterWeaponLevel:
			return m_compCharacterBase._0024rmD(_1).Count((IStaticActor staticActor4) => staticActor4._0024QiC() >= _1.P1) >= _1.Count;
		default:
			return false;
		}
	}

	public List<WaitCooperateDelegateMissionInfo> _0024FqD()
	{
		return m_dcBase._0024gxe();
	}

	public WaitCooperateDelegateMissionInfo _0024gqD(int _1)
	{
		return m_dcBase._0024Gxe(_1);
	}

	public bool _0024GqD(int _1, out int _1)
	{
		if (_1 < 0 || _1 >= m_dcBase._0024sWe())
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

	public bool _0024hqD(int _1, out int _1)
	{
		if (!_0024GqD(_1, out _1))
		{
			return false;
		}
		_0024HqD(_1);
		return true;
	}

	public void _0024HqD(int _1)
	{
		m_dcBase._0024rWe(_1);
	}

	public bool _0024iqD(string _1, int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
		if ((iLBProcessingDelegateMissionBase == null || iLBProcessingDelegateMissionBase._0024YqD() == null) && (pendingDelegateMissionInfo == null || pendingDelegateMissionInfo.GuildSharedInfo == null))
		{
			_1 = 4201;
			return false;
		}
		m_dcBase._0024Ixe(_1, _1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
		if (iLBProcessingDelegateMissionBase != null)
		{
			_0024NrB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt * 60);
		}
		else
		{
			m_dcBase._0024WWe(_1, configDataConfigableConstInt * 60);
		}
		return true;
	}

	public bool _0024IqD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
		if (iLBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
		{
			_1 = 4201;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = ((iLBProcessingDelegateMissionBase != null) ? iLBProcessingDelegateMissionBase._0024YqD() : pendingDelegateMissionInfo.GuildSharedInfo);
		if (delegateMissionGuildSharedInfo == null)
		{
			if (!_0024EqD(_1, out _1))
			{
				return false;
			}
		}
		else
		{
			if (delegateMissionGuildSharedInfo._0024uGb() >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount))
			{
				_1 = 4221;
				return false;
			}
			if (m_compBasicCtxBase._0024NTd() < delegateMissionGuildSharedInfo.NextAskSharedTime)
			{
				_1 = 4222;
				return false;
			}
		}
		return true;
	}

	public void _0024jqD(int _1, ulong _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskSharedTimePeriond);
		DateTime dateTime2 = dateTime.AddSeconds(configDataConfigableConstInt);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			if (iLBProcessingDelegateMissionBase._0024YqD() == null)
			{
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1));
			}
			m_dcBase._0024jxe(_1, dateTime2, _1);
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
		if (pendingDelegateMissionInfo != null)
		{
			if (pendingDelegateMissionInfo.GuildSharedInfo == null)
			{
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1));
			}
			m_dcBase._0024jxe(_1, dateTime2, _1);
		}
	}

	public bool _0024JqD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024gqD(_1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			_1 = 4223;
			return false;
		}
		if (m_compBasicCtxBase._0024NTd() < waitCooperateDelegateMissionInfo.m_nextAskCooperateTime)
		{
			_1 = 4222;
			return false;
		}
		return true;
	}

	public void _0024kqD(int _1, ulong _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskCooperateTimePeriond);
		DateTime dateTime2 = dateTime.AddSeconds(configDataConfigableConstInt);
		m_dcBase._0024Jxe(_1, dateTime2, _1);
	}

	public bool _0024KqD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		if (!m_compBasicCtxBase._0024PjD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt))
		{
			_1 = (_1 = 2008);
			return false;
		}
		if (_0024mqD() >= _0024LqD())
		{
			_1 = 4224;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBProcessingDelegateMissionBase._0024XqD())
		{
			_1 = 4201;
			return false;
		}
		if (dateTime >= iLBProcessingDelegateMissionBase._0024VqD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024lqD(int _1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTime);
		_0024NrB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt2, GameFunctionType.GameFunctionType_DelegateMission, _1.ToString());
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BuyDecreaseMissionTime, _1));
		return true;
	}

	public int _0024LqD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecDailyLimit);
	}

	public int _0024mqD()
	{
		return (int)m_compDataStatisticsBase._0024oPD(StatisticalDataType.BuyDecreaseMissionTime);
	}

	public bool _0024MqD(int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBProcessingDelegateMissionBase._0024XqD() || dateTime >= iLBProcessingDelegateMissionBase._0024VqD())
		{
			_1 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024nqD(int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4200;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = iLBProcessingDelegateMissionBase._0024YqD();
		if (delegateMissionGuildSharedInfo == null)
		{
			_1 = 4200;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		m_dcBase._0024jxe(_1, dateTime, delegateMissionGuildSharedInfo.Seq);
		return true;
	}

	public bool _0024NqD(int _1, out int _1)
	{
		_1 = 0;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024gqD(_1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			_1 = 4200;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		m_dcBase._0024Jxe(_1, dateTime, waitCooperateDelegateMissionInfo.m_guildSeq);
		return true;
	}

	public void _0024oqD()
	{
		int num = m_dcBase._0024oxe();
		m_dcBase._0024Nxe(-num);
	}

	public void _0024OqD()
	{
		int num = m_dcBase._0024pxe();
		m_dcBase._0024Oxe(-num);
	}

	public bool _0024pqD(int _1, out int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		bool flag = configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist && m_compOldWorldClassicBase._0024jCe();
		if (!flag && configDataDelegateMissionInfo.IsActivate != 1)
		{
			_1 = 4230;
			return false;
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024jxD(configDataDelegateMissionInfo.District))
		{
			_1 = 4209;
			return false;
		}
		if (_0024AqD(_1))
		{
			_1 = 4231;
			return false;
		}
		if (_0024WPD(_1) != null)
		{
			_1 = 4204;
			return false;
		}
		if (_0024xPD(_1) != null)
		{
			_1 = 4229;
			return false;
		}
		if (!flag && configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024Mxe(_1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			_1 = 4205;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024PqD(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		_0024BqD(configDataDelegateMissionInfo);
	}

	public bool _0024qqD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_1 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (iLBProcessingDelegateMissionBase._0024XqD() || dateTime >= iLBProcessingDelegateMissionBase._0024VqD())
		{
			_1 = 4201;
			return false;
		}
		_0024NrB(iLBProcessingDelegateMissionBase, _1);
		return true;
	}

	public int _0024QqD(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		int num = _1.CharacterFregment;
		if (_1.BonusCond1.Count > 0 && _0024fqD(_1.BonusCond1, _1))
		{
			num += _1.BonusCharacterFregment1;
		}
		if (_1.BonusCond2.Count > 0 && _0024fqD(_1.BonusCond2, _1))
		{
			num += _1.BonusCharacterFregment2;
		}
		if (_1.BonusCond3.Count > 0 && _0024fqD(_1.BonusCond3, _1))
		{
			num += _1.BonusCharacterFregment3;
		}
		return num;
	}

	protected bool _0024NrB(ILBProcessingDelegateMissionBase _1, int _1)
	{
		DateTime dateTime = _1._0024VqD().AddSeconds(-_1);
		m_dcBase._0024xWe(_1._0024uqD(), dateTime);
		_0024gQB("[DelegateMission] update processing delegate ID:{0} startTime:{1} endTime:{2}", _1._0024uqD(), _1._0024wqD(), dateTime);
		return true;
	}

	protected ProcessingDelegateMissionInfo _0024orB(ConfigDataDelegateMissionInfo _1, IEnumerable<int> _1, DateTime? _1 = null)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = new ProcessingDelegateMissionInfo();
		processingDelegateMissionInfo.m_id = _1.ID;
		if (!_1.HasValue)
		{
			processingDelegateMissionInfo.m_startTime = m_compBasicCtxBase._0024NTd();
		}
		else
		{
			processingDelegateMissionInfo.m_startTime = _1.Value;
		}
		processingDelegateMissionInfo.m_isCompleted = false;
		processingDelegateMissionInfo.m_characters.AddRange(_1);
		processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(_1.CompleteTime * 60);
		int num = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_DelegateReduceTime);
		if (num > 0 && num <= 100)
		{
			int num2 = (10000 - num * 100) * _1.CompleteTime * 60 / 10000;
			processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(num2);
		}
		_0024gQB("[DelegateMission] create processing delegate ID:{0} startTime:{1} endTime:{2}", processingDelegateMissionInfo.m_id, processingDelegateMissionInfo.m_startTime, processingDelegateMissionInfo.m_endTime);
		return processingDelegateMissionInfo;
	}

	private ILBProcessingDelegateMissionBase _0024OrB(PendingDelegateMissionInfo _1, DateTime _1, ILBProcessingDelegateMissionBase _1 = null)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.Id);
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024orB(configDataDelegateMissionInfo, _1.Characters, _1);
		processingDelegateMissionInfo.m_guildSharedInfo = _1.GuildSharedInfo;
		m_dcBase._0024vWe(processingDelegateMissionInfo);
		if (_1 != null)
		{
			m_dcBase._0024UWe(_1._0024uqD());
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024rqD(processingDelegateMissionInfo);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024gQB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when DoPendingTransformToProcessing", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		if (_1.ReduceTimeSecond != 0)
		{
			_0024NrB(lBProcessingDelegateMissionBase, _1.ReduceTimeSecond);
		}
		_0024mrB(configDataDelegateMissionInfo.ID);
		GetDelegateMissionDetail value = new GetDelegateMissionDetail(1, lBProcessingDelegateMissionBase._0024xqD(m_compBasicCtxBase._0024NTd()), _1.Characters, m_compCharacterBase);
		m_operateLog.OutputGetTaskOperateLog(GetTaskType.GetTaskType_Delegate, configDataDelegateMissionInfo.ID, GetTaskResult.GetTaskResult_Succ, JsonConvert.SerializeObject(value));
		return lBProcessingDelegateMissionBase;
	}

	private void _0024prB(ILBProcessingDelegateMissionBase _1 = null)
	{
		int num = _0024UPD();
		int num2 = 0;
		foreach (ILBProcessingDelegateMissionBase item in _0024wPD())
		{
			if (item._0024UqD().Type == DelegateType.DelegateType_Normal && !item._0024XqD())
			{
				num2++;
			}
		}
		if (num2 >= num)
		{
			_0024hQB("TryPendingTransformToProcessing, normal mission is full, can not add pending mission");
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024RWe();
		if (pendingDelegateMissionInfo == null)
		{
			if (_1 != null)
			{
				m_dcBase._0024UWe(_1._0024uqD());
			}
		}
		else
		{
			_0024OrB(pendingDelegateMissionInfo, m_compBasicCtxBase._0024NTd(), _1);
		}
	}

	public void _0024PrB(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (_0024TrB(configDataDelegateMissionInfo))
		{
			_0024BqD(configDataDelegateMissionInfo);
		}
		List<int> list = null;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024gqD(_1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			list = waitCooperateDelegateMissionInfo.m_characters;
			m_dcBase._0024Hxe(_1);
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024WPD(_1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			list = iLBProcessingDelegateMissionBase._0024vqD();
			if (_0024YPD(iLBProcessingDelegateMissionBase._0024uqD()))
			{
				_0024prB();
			}
			if (iLBProcessingDelegateMissionBase._0024YqD() != null)
			{
				m_dcBase._0024Oxe(-1);
			}
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
		if (pendingDelegateMissionInfo != null)
		{
			list = pendingDelegateMissionInfo.Characters;
			_0024mrB(pendingDelegateMissionInfo.Id);
			if (pendingDelegateMissionInfo.GuildSharedInfo != null)
			{
				m_dcBase._0024Oxe(-1);
			}
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024Nxe(-1);
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0 && list != null)
		{
			foreach (int item in list)
			{
				m_dcBase._0024Kxe(item);
			}
		}
		m_dcBase._0024mxe(_1, -1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024dJb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024RqD(_1.m_eventId))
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
				_0024VrB(_1);
				break;
			case GameEventIdDefine.CompleteBattleAchievement:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete;
				_0024wrB(_1);
				break;
			case GameEventIdDefine.AccWayPointEventTimes:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous;
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent;
				_0024WrB(_1);
				break;
			case GameEventIdDefine.RiftSectionPass:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteRiftSection;
				_0024xrB(_1);
				break;
			case GameEventIdDefine.ChasmGlobalEventListUpdate:
				_0024zrB();
				_0024yrB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose);
				_0024yrB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly);
				break;
			case GameEventIdDefine.JiuruTowerVictory:
			case GameEventIdDefine.JiuruTowerSweepFinished:
				_0024zrB();
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete;
				break;
			}
			if (delegateUnlockType.HasValue)
			{
				_0024yrB(delegateUnlockType.Value);
			}
		}
	}

	protected void _0024qrB()
	{
		List<int> list = null;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024exe())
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
				m_dcBase._0024fxe(item2);
				_0024gQB("[DelegateMission] Remove wait unlock delegate mission ID:{0} when some err, not config", item2);
			}
		}
		List<ConfigDataDelegateMissionInfo> list2 = new List<ConfigDataDelegateMissionInfo>();
		foreach (DelegateUnlockType item3 in _0024DJb)
		{
			List<ConfigDataDelegateMissionInfo> unlockDelegateMission = ConfigDataLoader.Instance.GetUnlockDelegateMission(item3);
			if (unlockDelegateMission != null)
			{
				list2.AddRange(unlockDelegateMission);
			}
		}
		foreach (ConfigDataDelegateMissionInfo item4 in list2)
		{
			if (m_dcBase._0024dxe(item4.ID) == null)
			{
				m_dcBase._0024Exe(item4.ID, item4.UnlockConditions.Count);
				_0024gQB("[DelegateMission] Add wait unlock delegate mission Type:{0} ID:{1} when InitializeWaitUnlockDelegateMission", item4.Type, item4.ID);
			}
		}
	}

	protected void _0024QrB()
	{
		List<int> list = null;
		foreach (ProcessingDelegateMissionInfo item in m_dcBase._0024Cxe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.m_id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024jxD(configDataDelegateMissionInfo.District))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_id);
			}
			else
			{
				m_lbProcessingDelegateMissions.Add(_0024rqD(item));
				_0024gQB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024wWe(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024gQB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cJb);
			}
		}
	}

	protected void _0024rrB()
	{
		List<int> list = null;
		foreach (PendingDelegateMissionInfo item in m_dcBase._0024cxe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024jxD(configDataDelegateMissionInfo.District))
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
			m_dcBase._0024VWe(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024gQB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializePendingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cJb);
			}
		}
	}

	protected virtual LBProcessingDelegateMissionBase _0024rqD(ProcessingDelegateMissionInfo _1)
	{
		return new LBProcessingDelegateMissionBase(_1);
	}

	protected void _0024RrB(PendingDelegateMissionInfo _1)
	{
		m_dcBase._0024uWe(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.Id);
		_0024gQB("[DelegateMission] Add pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		_0024trB(configDataDelegateMissionInfo, _1.Characters);
		if (_1.GuildSharedInfo != null)
		{
			m_dcBase._0024Oxe(1);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1.Id));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024srB(ProcessingDelegateMissionInfo _1, out ILBProcessingDelegateMissionBase _1)
	{
		m_dcBase._0024vWe(_1);
		_1 = _0024rqD(_1);
		m_lbProcessingDelegateMissions.Add(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = _1._0024UqD();
		_0024gQB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024Hxe(_1._0024uqD());
		}
		else
		{
			_0024trB(configDataDelegateMissionInfo, _1._0024vqD());
		}
		if (_1._0024YqD() != null)
		{
			m_dcBase._0024Oxe(1);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, _1._0024uqD()));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024SrB(WaitCooperateDelegateMissionInfo _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_id);
		_0024cJb--;
		m_dcBase._0024hxe(_1);
		m_dcBase._0024Nxe(1);
		_0024trB(configDataDelegateMissionInfo, _1.m_characters);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.PublishCooperateDelegateMission, _1.m_id));
	}

	protected void _0024trB(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		if (_0024TrB(_1))
		{
			if (_0024zPD(_1.ID))
			{
				_0024gQB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptCommon", _1.Type, _1.ID, _0024cJb);
			}
		}
		else
		{
			m_dcBase._0024Pxe(_1.ID, _1);
		}
		if (_1.CharacterFregment > 0)
		{
			foreach (int item in _1)
			{
				m_dcBase._0024kxe(item);
			}
		}
		m_dcBase._0024mxe(_1.ID, 1);
		_0024gQB("[DelegateMission] AddDailyAcceptTimes 1 Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", _1.Type, _1.ID, _0024cJb);
	}

	private bool _0024TrB(ConfigDataDelegateMissionInfo _1)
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

	protected virtual bool _0024RqD(GameEventIdDefine _1)
	{
		return _0024dJb.Contains(_1);
	}

	public bool _0024urB(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024jxD(configDataDelegateMissionInfo.District))
		{
			return false;
		}
		for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
		{
			DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
			if (!_0024vrB(_1, i, delegateUnlockCondInfo))
			{
				return false;
			}
		}
		return true;
	}

	public int _0024sqD()
	{
		return m_dcBase._0024sWe();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024SqD()
	{
		return m_dcBase._0024cxe();
	}

	protected ILBProcessingDelegateMissionBase _0024UrB(int _1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024xPD(_1);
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
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024orB(configDataDelegateMissionInfo, pendingDelegateMissionInfo.Characters);
		processingDelegateMissionInfo.m_guildSharedInfo = pendingDelegateMissionInfo.GuildSharedInfo;
		processingDelegateMissionInfo.m_isPendingTransformed = true;
		processingDelegateMissionInfo.m_isCompleted = true;
		m_dcBase._0024vWe(processingDelegateMissionInfo);
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024rqD(processingDelegateMissionInfo);
		_0024NrB(lBProcessingDelegateMissionBase, pendingDelegateMissionInfo.ReduceTimeSecond);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024gQB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckPendingDelegateMissionCompleted", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
		_0024mrB(_1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, _1, FinishTaskResult.FinishTaskResult_CanGetReward, lBProcessingDelegateMissionBase._0024vqD());
		return lBProcessingDelegateMissionBase;
	}

	protected bool _0024vrB(int _1, int _1, DelegateUnlockCondInfo _1)
	{
		switch (_1.ConditionType)
		{
		case DelegateUnlockType.DelegateUnlockType_PlayerLevel:
			return m_compBasicCtxBase._0024uiD() >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_PrestigeLevel:
			return (int)m_compPrestigeBase._0024IxD((DistrictType)_1.P1) >= _1.P2;
		case DelegateUnlockType.DelegateUnlockType_DailyRiftSection:
			return m_compDataStatisticsBase._0024OPD(StatisticalDataType.RiftWin, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailySecretSection:
			return m_compDataStatisticsBase._0024OPD(StatisticalDataType.SecretsVictory, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous:
			return m_compDataStatisticsBase._0024OPD(StatisticalDataType.WayPointEvent, 3) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyDeletegate:
			return m_compDataStatisticsBase._0024OPD(StatisticalDataType.DelegateMission, -1) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyArena:
			return m_compDataStatisticsBase._0024oPD(StatisticalDataType.ArenaWin) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyEnergy:
			return m_compDataStatisticsBase._0024oPD(StatisticalDataType.EnergyConsume) >= _1.P1;
		case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
			if (m_compBasicCtxBase._0024uiD() >= _1.P1)
			{
				return m_compBasicCtxBase._0024uiD() <= _1.P2;
			}
			return false;
		case DelegateUnlockType.DelegateUnlockType_MissionComplete:
		case DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete:
		case DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent:
		case DelegateUnlockType.DelegateUnlockType_CompleteRiftSection:
		{
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024dxe(_1);
			if (waitUnlockDelegateMissionInfo != null && waitUnlockDelegateMissionInfo.UnlockCondProgress.get_Item(_1) == 1)
			{
				return true;
			}
			if (_1.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent)
			{
				return _0024CJb._0024dWD(_1.P1);
			}
			if (_1.ConditionType == DelegateUnlockType.DelegateUnlockType_MissionComplete)
			{
				return m_compMissionBase._0024RxD(_1.P1);
			}
			return false;
		}
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
			return m_compChasmBase._0024Xud().Contains(_1.P1);
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
			return _0024ZrB(_1.P1);
		case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
			return _0024aRB(_1.P1, _1.P2, _1.P3);
		case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
			return _0024ARB(_1.P1);
		default:
			return false;
		}
	}

	protected void _0024VrB(GameEvent _1)
	{
		GameEventDefault gameEventDefault = _1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024exe())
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
					m_dcBase._0024Dxe(item, i, 1);
					_0024gQB("OnMissionComplete::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} missionId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024wrB(GameEvent _1)
	{
		GameEventDefault gameEventDefault = _1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024exe())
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
					m_dcBase._0024Dxe(item, i, 1);
					_0024gQB("OnCompleteBattleAchievement::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} BattleAchievementId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024WrB(GameEvent _1)
	{
		EnumableGameEvent enumableGameEvent = _1 as EnumableGameEvent;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAssistUpperLimit);
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024exe())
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
			if (m_dcBase._0024yWe(item.Id))
			{
				text = "delegateMission already unlock";
			}
			else if (m_dcBase._0024Gxe(item.Id) != null)
			{
				text = "already in wait cooperatemission";
			}
			else if (m_dcBase._0024TWe(item.Id) != null)
			{
				text = "already in process";
			}
			else
			{
				if (_0024cJb < configDataConfigableConstInt)
				{
					goto IL_00e5;
				}
				text = $"m_currentUnlockAssistNum:{_0024cJb} >= assistUpperLimit:{configDataConfigableConstInt}";
			}
			goto IL_017a;
			IL_00e5:
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent && delegateUnlockCondInfo.P1 == enumableGameEvent.m_p1)
				{
					text = "Done";
					m_dcBase._0024Dxe(item, i, 1);
					_0024gQB("OnCompleteWayPointEvent::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} WayPointEventId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
			goto IL_017a;
			IL_017a:
			if (text != null)
			{
				_0024gQB("[DelegateMission] Recv CompleteWayPointEvent eventId:{0} to Unlock delegate mission:{1} result:{2}, info=> Type:{3} ID:{4} CurrentUnlockAssistNum:{5}", enumableGameEvent.m_p1, configDataDelegateMissionInfo.ID, text, configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
			}
		}
	}

	protected void _0024xrB(GameEvent _1)
	{
		EnumableGameEvent enumableGameEvent = _1 as EnumableGameEvent;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024exe())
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
					m_dcBase._0024Dxe(item, i, 1);
					_0024gQB("OnRiftSectionPass::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} RiftSectionId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
		}
	}

	private void _0024XrB(ConfigDataDelegateMissionInfo _1, DelegateUnlockType _1)
	{
		int iD = _1.ID;
		if (!_0024AqD(iD) && (!_1.IsDisposable || (!_0024ZPD(iD) && _0024WPD(iD) == null && _0024xPD(iD) == null)) && _0024urB(iD))
		{
			_0024BqD(_1);
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024dxe(iD);
			if (waitUnlockDelegateMissionInfo != null)
			{
				m_dcBase._0024Fxe(waitUnlockDelegateMissionInfo);
				_0024gQB("[DelegateMission] clear unlock progress condition Type:{0} ID:{1} CurrentUnlockAssistNum:{2} after add unlock delegate mission", _1.Type, _1.ID, _0024cJb);
			}
		}
	}

	protected void _0024yrB(DelegateUnlockType _1)
	{
		foreach (ConfigDataDelegateMissionInfo item in ConfigDataLoader.Instance.GetUnlockDelegateMission(_1))
		{
			_0024XrB(item, _1);
		}
	}

	private bool _0024YrB(ConfigDataDelegateMissionInfo _1)
	{
		foreach (DelegateUnlockCondInfo unlockCondition in _1.UnlockConditions)
		{
			switch (unlockCondition.ConditionType)
			{
			case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
				if (unlockCondition.P1 > m_compBasicCtxBase._0024uiD() || m_compBasicCtxBase._0024uiD() > unlockCondition.P2)
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
				if (!m_compChasmBase._0024Xud().Contains(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
				if (!_0024ZrB(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
				if (!_0024aRB(unlockCondition.P1, unlockCondition.P2, unlockCondition.P3))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
				if (!_0024ARB(unlockCondition.P1))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private void _0024zrB()
	{
		List<int> list = null;
		_0024cJb = 0;
		foreach (int item in m_dcBase._0024Bxe())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo == null || _0024YrB(configDataDelegateMissionInfo))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item);
				_0024gQB("DelegateMission invalid, id={0}", item);
			}
			else if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
			{
				_0024cJb++;
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			if (_0024zPD(item2))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
				if (configDataDelegateMissionInfo2 != null)
				{
					_0024gQB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckAllUnlockDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024cJb);
				}
			}
		}
	}

	private bool _0024ZrB(int _1)
	{
		foreach (int item in m_compChasmBase._0024Xud())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == GlobalEventEffectType.GlobalEventEffectType_DelegateMission && item >= _1)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024aRB(int _1, int _1, int _1)
	{
		int num = m_compJiuruTowerBase._0024gAe((JiuruTowerType)_1);
		if (_1 <= num)
		{
			return num < _1;
		}
		return false;
	}

	private bool _0024ARB(int _1)
	{
		return m_compOperationalActivityBase._0024VYD(_1) != null;
	}

	public void _0024bRB()
	{
		m_dcBase._0024Lxe();
		m_dcBase._0024nxe();
		_0024oqD();
		_0024OqD();
	}

	protected virtual void _0024tqD(int _1)
	{
		_0024zrB();
		_0024yrB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
		_0024yrB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
		foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
		{
			if (_1 >= item.Level)
			{
				int num = m_dcBase._0024bxe();
				if (item.Slot > num)
				{
					_0024VPD(item.Slot);
					_0024gQB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024ojD(), _1, item.Slot);
				}
				break;
			}
		}
	}

	protected virtual void _0024TqD(DistrictType _1, PrestigeLevel _1)
	{
		_0024yrB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
	}

	private void _0024BRB(DistrictType _1)
	{
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(_1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			_0024XrB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
		}
	}

	private void _0024cRB(DistrictType _1)
	{
		_0024gQB("OnDistrictClosed, districtType={0}", _1);
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(_1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			if (_0024WPD(item) != null)
			{
				_0024YPD(item);
			}
			if (_0024xPD(item) != null)
			{
				_0024mrB(item);
			}
			if (_0024zPD(item))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
				if (configDataDelegateMissionInfo != null)
				{
					_0024gQB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024cJb);
				}
			}
		}
	}

	private void _0024CRB(ILBOperationalActivityBase _1)
	{
		_0024yrB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
	}

	private void _0024dRB(ILBOperationalActivityBase _1)
	{
		_0024zrB();
	}

	protected void _0024DRB(int _1)
	{
		if (_0024eJb != null)
		{
			_0024eJb(_1);
		}
	}

	protected void _0024eRB()
	{
		if (_0024EJb != null)
		{
			_0024EJb();
		}
	}

	protected void _0024ERB(ILBProcessingDelegateMissionBase _1)
	{
		if (_0024fJb != null)
		{
			_0024fJb(_1);
		}
	}
}

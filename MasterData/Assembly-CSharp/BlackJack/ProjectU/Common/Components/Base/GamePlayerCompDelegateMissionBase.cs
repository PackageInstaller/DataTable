using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompDelegateMissionBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompDelegateMissionBase, IGamePlayerComp, IGamePlayerDelegateMissionBase, IGameEventPipeListener
{
	private int _0024ZJb;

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

	private IGamePlayerCompWorldMapBase _0024akb;

	protected IOperateLog m_operateLog;

	private static HashSet<GameEventIdDefine> _0024Akb = new HashSet<GameEventIdDefine>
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

	private static List<DelegateUnlockType> _0024bkb = new List<DelegateUnlockType>
	{
		DelegateUnlockType.DelegateUnlockType_CompleteRiftSection,
		DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent,
		DelegateUnlockType.DelegateUnlockType_MissionComplete,
		DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete
	};

	[CompilerGenerated]
	private Action<int> _0024Bkb;

	[CompilerGenerated]
	private Action _0024ckb;

	[CompilerGenerated]
	private Action<ILBProcessingDelegateMissionBase> _0024Ckb;

	public event Action<int> EventOnAddNewUnlockDelegateMission
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Bkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Bkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDelegateMissionSlotUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024ckb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ckb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024ckb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ckb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBProcessingDelegateMissionBase> EventOnDelegateMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024Ckb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ckb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBProcessingDelegateMissionBase> action = _0024Ckb;
			Action<ILBProcessingDelegateMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBProcessingDelegateMissionBase> value2 = (Action<ILBProcessingDelegateMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ckb, value2, action2);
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
		m_dcBase = _0024NrB()._0024Brd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compPrestigeBase = _0024NrB()._0024aQD<IGamePlayerCompPrestigeBase>("Prestige");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_compChasmBase = _0024NrB()._0024aQD<IGamePlayerCompChasmBase>("Chasm");
		m_compJiuruTowerBase = _0024NrB()._0024aQD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		_0024akb = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compOldWorldClassicBase = _0024NrB()._0024aQD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compEventPipeBase._0024RtD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024AYe();
			m_dcBase._0024cYe();
			_0024qrD();
			_0024QrD();
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int p1) =>
		{
			_0024HsB();
			_0024GsB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
			_0024GsB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
			foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
			{
				if (p1 >= item.Level)
				{
					int num = m_dcBase._0024qye();
					if (item.Slot > num)
					{
						_0024XQD(item.Slot);
						_0024OrB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024qkD(), p1, item.Slot);
					}
					break;
				}
			}
		};
		m_compPrestigeBase.EventOnPrestigeLevelUp += (DistrictType p1, PrestigeLevel p2) =>
		{
			_0024GsB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
		};
		m_compPrestigeBase.EventOnDistrictOpen += (DistrictType p1) =>
		{
			List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(p1);
			if (delegateMissionIdsByDistrict == null)
			{
				return;
			}
			foreach (int item2 in delegateMissionIdsByDistrict)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
				_0024gsB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
			}
		};
		m_compPrestigeBase.EventOnDistrictClosed += (DistrictType p1) =>
		{
			_0024OrB("OnDistrictClosed, districtType={0}", p1);
			List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(p1);
			if (delegateMissionIdsByDistrict == null)
			{
				return;
			}
			foreach (int item3 in delegateMissionIdsByDistrict)
			{
				if (_0024YQD(item3) != null)
				{
					_0024ArD(item3);
				}
				if (_0024zQD(item3) != null)
				{
					_0024URB(item3);
				}
				if (_0024brD(item3))
				{
					ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item3);
					if (configDataDelegateMissionInfo != null)
					{
						_0024OrB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
					}
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			_0024GsB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			_0024HsB();
		};
		_0024YRB();
		_0024HsB();
		_0024zRB();
		_0024ZRB();
		return true;
	}

	private void _0024TRB()
	{
		if (m_dcBase._0024hye() <= 0)
		{
			return;
		}
		int num = 0;
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (ILBProcessingDelegateMissionBase item in _0024yQD())
		{
			if (item._0024WrD().Type != DelegateType.DelegateType_Assist && !item._0024ZrD() && !(item._0024XrD() <= dateTime))
			{
				num++;
			}
		}
		if (num >= m_dcBase._0024qye())
		{
			return;
		}
		int num2 = m_dcBase._0024qye() - num;
		int num3 = 0;
		while (num3 < num2)
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024Gye();
			if (pendingDelegateMissionInfo != null)
			{
				ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024uRB(dateTime);
				if (iLBProcessingDelegateMissionBase != null)
				{
					ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase2 = _0024xRB(pendingDelegateMissionInfo, iLBProcessingDelegateMissionBase._0024XrD(), iLBProcessingDelegateMissionBase);
					if (!iLBProcessingDelegateMissionBase2._0024ZrD() && !(iLBProcessingDelegateMissionBase2._0024XrD() <= dateTime))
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

	public override bool _0024Mwd()
	{
		for (int i = 1; i <= 18; i++)
		{
			_0024GsB((DelegateUnlockType)i);
		}
		_0024TRB();
		return true;
	}

	public int _0024WQD()
	{
		return m_dcBase._0024qye();
	}

	public int _0024xQD()
	{
		return m_dcBase._0024qye() + _0024NrB()._0024ZqD(RectificationFunctionType.AddDelegateSlotCount);
	}

	public virtual void _0024XQD(int p1)
	{
		m_dcBase._0024Pye(p1);
		_0024MsB();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024yQD()
	{
		return m_lbProcessingDelegateMissions;
	}

	public ILBProcessingDelegateMissionBase _0024YQD(int p1)
	{
		return m_lbProcessingDelegateMissions.Find((ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase) => iLBProcessingDelegateMissionBase._0024wrD() == p1);
	}

	public ILBProcessingDelegateMissionBase _0024uRB(DateTime p1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = null;
		foreach (ILBProcessingDelegateMissionBase item in _0024yQD())
		{
			if (item._0024WrD().Type != DelegateType.DelegateType_Assist && !(item._0024XrD() > p1) && !item._0024BRD())
			{
				if (iLBProcessingDelegateMissionBase == null)
				{
					iLBProcessingDelegateMissionBase = item;
				}
				else if (iLBProcessingDelegateMissionBase._0024XrD() > item._0024XrD())
				{
					iLBProcessingDelegateMissionBase = item;
				}
			}
		}
		return iLBProcessingDelegateMissionBase;
	}

	public PendingDelegateMissionInfo _0024zQD(int p1)
	{
		return m_dcBase._0024Hye(p1);
	}

	public IEnumerable<int> _0024ZQD()
	{
		return m_dcBase._0024Qye();
	}

	public virtual void _0024arD(int p1)
	{
		m_dcBase._0024Mye(p1);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, p1, FinishTaskResult.FinishTaskResult_CanGetReward, iLBProcessingDelegateMissionBase._0024xrD());
		_0024nsB(iLBProcessingDelegateMissionBase);
		_0024XRB(iLBProcessingDelegateMissionBase);
	}

	public bool _0024ArD(int p1)
	{
		if (!(_0024YQD(p1) is LBProcessingDelegateMissionBase item))
		{
			_0024qrB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", p1);
			return false;
		}
		m_dcBase._0024lye(p1);
		m_lbProcessingDelegateMissions.Remove(item);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024OrB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when RemoveProcessingDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		}
		return true;
	}

	public void _0024URB(int p1)
	{
		if (_0024zQD(p1) == null)
		{
			_0024qrB("GamePlayerCompDelegateMission::RemoveProcessingDelegateMission, Processing Not Found,InstanceId={0}", p1);
			return;
		}
		m_dcBase._0024Kye(p1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo != null)
		{
			_0024OrB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		}
	}

	public virtual bool _0024brD(int p1, bool p2 = false)
	{
		if (m_dcBase._0024nye(p1))
		{
			m_dcBase._0024oye(p1);
			return true;
		}
		return false;
	}

	public bool _0024BrD(int p1)
	{
		return m_dcBase._0024Oye(p1);
	}

	public List<int> _0024crD(int p1)
	{
		return m_dcBase._0024fYe(p1);
	}

	public bool _0024CrD(int p1)
	{
		return m_dcBase._0024nye(p1);
	}

	public void _0024drD(int p1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			_0024qrB("GamePlayerCompDelegateMissionBase::OnDelegateMissionGetReward, Invalid InstanceId={0}", p1);
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = iLBProcessingDelegateMissionBase._0024WrD();
		if (!m_dcBase._0024Oye(p1))
		{
			m_dcBase._0024pye(p1);
			_0024OrB("[DelegateMission] Set delegate mission complete Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		}
		if (configDataDelegateMissionInfo.Prestige > 0)
		{
			m_compPrestigeBase._0024KLe(configDataDelegateMissionInfo.District, configDataDelegateMissionInfo.Prestige, GameFunctionType.GameFunctionType_DelegateMission, p1.ToString());
		}
		if (configDataDelegateMissionInfo.CharacterExp > 0)
		{
			int characterExp = configDataDelegateMissionInfo.CharacterExp;
			foreach (int item in iLBProcessingDelegateMissionBase._0024xrD())
			{
				m_compCharacterBase._0024unD(item, characterExp, GameFunctionType.GameFunctionType_DelegateMission);
			}
		}
		if (configDataDelegateMissionInfo.Gold > 0)
		{
			int gold = configDataDelegateMissionInfo.Gold;
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Gold, gold, GameFunctionType.GameFunctionType_DelegateMission, p1.ToString());
		}
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.DelegateMissionCompleted, iLBProcessingDelegateMissionBase._0024wrD(), 0, 0, 0, 0, 0, iLBProcessingDelegateMissionBase._0024xrD()));
		_0024ArD(p1);
	}

	public bool _0024DrD(ConfigDataDelegateMissionInfo p1)
	{
		if (_0024CrD(p1.ID))
		{
			return false;
		}
		if (p1.Type == DelegateType.DelegateType_Assist)
		{
			_0024ZJb++;
		}
		m_dcBase._0024Nye(p1.ID);
		_0024OrB("[DelegateMission] Add Unlock delegate Mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", p1.Type, p1.ID, _0024ZJb);
		_0024msB(p1.ID);
		return true;
	}

	public bool _0024erD(int p1)
	{
		foreach (ILBProcessingDelegateMissionBase item in _0024yQD())
		{
			foreach (int item2 in item._0024xrD())
			{
				if (item2 == p1)
				{
					return true;
				}
			}
		}
		foreach (WaitCooperateDelegateMissionInfo item3 in m_dcBase._0024vye())
		{
			if (item3.m_characters.Contains(p1))
			{
				return true;
			}
		}
		foreach (PendingDelegateMissionInfo item4 in m_dcBase._0024rye())
		{
			foreach (int character in item4.Characters)
			{
				if (character == p1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual bool _0024ErD(int p1, bool p2, List<int> p3, out bool p4, out int p5)
	{
		p5 = 0;
		p4 = false;
		if (!_0024frD(p1, out p5))
		{
			return false;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (Enumerable.Count(p3) > configDataDelegateMissionInfo.CharacterCountLimit)
		{
			p5 = 4216;
			return false;
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (m_dcBase._0024vye().Count > 0)
			{
				p5 = 4211;
				return false;
			}
			foreach (ILBProcessingDelegateMissionBase item in _0024yQD())
			{
				if (item._0024WrD().Type == DelegateType.DelegateType_Assist)
				{
					p5 = 4211;
					return false;
				}
			}
		}
		else
		{
			int num2;
			int num = (num2 = m_dcBase._0024hye());
			foreach (ILBProcessingDelegateMissionBase item2 in _0024yQD())
			{
				if (item2._0024WrD().Type != DelegateType.DelegateType_Assist)
				{
					num2++;
					if (!item2._0024ZrD())
					{
						num++;
					}
				}
			}
			if (num >= _0024xQD())
			{
				p5 = 4208;
				return false;
			}
			if (num2 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MaxDelegateMissionRewardCount))
			{
				p5 = 4228;
				return false;
			}
			if (num >= m_dcBase._0024qye())
			{
				p4 = true;
			}
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024lyD(configDataDelegateMissionInfo.District))
		{
			p5 = 4209;
			return false;
		}
		foreach (int item3 in p3)
		{
			if (!_0024vRB(configDataDelegateMissionInfo, item3, out p5))
			{
				return false;
			}
		}
		if (configDataDelegateMissionInfo.AcceptCondList.Count != 0 && !_0024hrD(configDataDelegateMissionInfo.AcceptCondList, p3))
		{
			p5 = 4206;
			return false;
		}
		if (p2 && !_0024GrD(p1, out p5))
		{
			return false;
		}
		return true;
	}

	public bool _0024frD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			p2 = 4203;
			return false;
		}
		if (!_0024CrD(p1))
		{
			p2 = 4202;
			return false;
		}
		if (_0024YQD(p1) != null)
		{
			p2 = 4204;
			return false;
		}
		if (_0024zQD(p1) != null)
		{
			p2 = 4229;
			return false;
		}
		if (configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024BYe(p1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			p2 = 4205;
			return false;
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (!m_compGuildBase._0024szD())
			{
				p2 = 6105;
				return false;
			}
			int num = m_dcBase._0024dYe();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishCooperateDelegateMissionCount);
			if (num >= configDataConfigableConstInt)
			{
				p2 = 4212;
				return false;
			}
		}
		if (configDataDelegateMissionInfo.OperationalConnectID > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataDelegateMissionInfo.OperationalConnectID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
			{
				p2 = 6915;
				return false;
			}
		}
		return true;
	}

	public List<int> _0024FrD(int p1)
	{
		List<int> list = new List<int>();
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			return list;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			if (_0024vRB(configDataDelegateMissionInfo, item._0024IJC(), out var _))
			{
				list.Add(item._0024IJC());
			}
		}
		return list;
	}

	protected bool _0024vRB(ConfigDataDelegateMissionInfo p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = m_compCharacterBase._0024snD(p2);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (staticActor._0024aGC() < p1.CharacterRarityLimit)
		{
			p3 = 4215;
			return false;
		}
		if (_0024erD(p2))
		{
			p3 = 4213;
			return false;
		}
		if (p1.CharacterFregment > 0)
		{
			if (ComponentConstDefine.Character.LeadingRole.Contains(p2))
			{
				p3 = 4219;
				return false;
			}
			if (m_dcBase._0024aYe().Contains(p2))
			{
				p3 = 4218;
				return false;
			}
		}
		return true;
	}

	public bool _0024grD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			p2 = -33;
			return false;
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024YQD(p1) as LBProcessingDelegateMissionBase;
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			if (_0024irD(p1) == null && lBProcessingDelegateMissionBase == null)
			{
				p2 = 4200;
				return false;
			}
		}
		else
		{
			PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p1);
			if (lBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
			{
				p2 = 4200;
				return false;
			}
		}
		if (lBProcessingDelegateMissionBase != null && lBProcessingDelegateMissionBase._0024ZrD())
		{
			p2 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024GrD(int p1, out int p2)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		p2 = 0;
		if (!m_compGuildBase._0024szD())
		{
			p2 = 6105;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildPublishSharedAssistDelegateMissionCount);
		if (m_dcBase._0024eYe() >= configDataConfigableConstInt)
		{
			p2 = 4210;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionLimitTime);
		if (configDataDelegateMissionInfo.CompleteTime < configDataConfigableConstInt2)
		{
			p2 = 4214;
			return false;
		}
		return true;
	}

	public bool _0024hrD(List<DelegateAcceptCondInfo> p1, List<int> p2)
	{
		if (p1.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			DelegateAcceptCondInfo p3 = p1.get_Item(i);
			if (!_0024VRB(p3, p2))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024VRB(DelegateAcceptCondInfo p1, List<int> p2)
	{
		switch (p1.Type)
		{
		case DelegateCondType.DelegateCondType_CharacterLevel:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024WgC() >= p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterGender:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024zgC() == (ActorGender)p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterCareer:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024ZgC() == (CareerType)p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterActorSign:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024XgC() == (ActorSign)p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterRarity:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024aGC() == (Rarity)p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterFight:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024AKC() >= p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_CharacterClique:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024YgC().Contains((CliqueType)p1.P1)) >= p1.Count;
		case DelegateCondType.DelegateCondType_ParticularCharacter:
			return m_compCharacterBase._0024snD(p1.P1) != null;
		case DelegateCondType.DelegateCondType_CharacterStar:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024xgC() >= p1.P1) >= p1.Count;
		case DelegateCondType.DelegateCondType_AssignCharacterLevel:
		{
			IStaticActor staticActor3 = m_compCharacterBase._0024tnD(p2).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024IJC() == p1.P1);
			if (staticActor3 != null)
			{
				return staticActor3._0024WgC() >= p1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterFight:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024tnD(p2).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024IJC() == p1.P1);
			if (staticActor2 != null)
			{
				return staticActor2._0024AKC() >= p1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_AssignCharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024tnD(p2).FirstOrDefault((IStaticActor staticActor4) => staticActor4._0024IJC() == p1.P1);
			if (staticActor != null)
			{
				return staticActor._0024xgC() >= p1.P2;
			}
			return false;
		}
		case DelegateCondType.DelegateCondType_CharacterTotalFight:
		{
			int num = 0;
			foreach (IStaticActor item in m_compCharacterBase._0024tnD(p2))
			{
				num += item._0024AKC();
			}
			return num >= p1.P1;
		}
		case DelegateCondType.DelegateCondType_CharacterUseCount:
			return p2.Count == p1.P1;
		case DelegateCondType.DelegateCondType_CharacterWeaponLevel:
			return m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor4) => staticActor4._0024MjC() >= p1.P1) >= p1.Count;
		default:
			return false;
		}
	}

	public List<WaitCooperateDelegateMissionInfo> _0024HrD()
	{
		return m_dcBase._0024vye();
	}

	public WaitCooperateDelegateMissionInfo _0024irD(int p1)
	{
		return m_dcBase._0024Vye(p1);
	}

	public bool _0024IrD(int p1, out int p2)
	{
		if (p1 < 0 || p1 >= m_dcBase._0024hye())
		{
			p2 = 4227;
			return false;
		}
		if (p1 == 0)
		{
			p2 = 4226;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024jrD(int p1, out int p2)
	{
		if (!_0024IrD(p1, out p2))
		{
			return false;
		}
		_0024JrD(p1);
		return true;
	}

	public void _0024JrD(int p1)
	{
		m_dcBase._0024gye(p1);
	}

	public bool _0024krD(string p1, int p2, out int p3)
	{
		p3 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p2);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p2);
		if ((iLBProcessingDelegateMissionBase == null || iLBProcessingDelegateMissionBase._0024ARD() == null) && (pendingDelegateMissionInfo == null || pendingDelegateMissionInfo.GuildSharedInfo == null))
		{
			p3 = 4201;
			return false;
		}
		m_dcBase._0024Xye(p2, p1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
		if (iLBProcessingDelegateMissionBase != null)
		{
			_0024wRB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt * 60);
		}
		else
		{
			m_dcBase._0024Lye(p2, configDataConfigableConstInt * 60);
		}
		return true;
	}

	public bool _0024KrD(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1) == null)
		{
			p2 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p1);
		if (iLBProcessingDelegateMissionBase == null && pendingDelegateMissionInfo == null)
		{
			p2 = 4201;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = ((iLBProcessingDelegateMissionBase != null) ? iLBProcessingDelegateMissionBase._0024ARD() : pendingDelegateMissionInfo.GuildSharedInfo);
		if (delegateMissionGuildSharedInfo == null)
		{
			if (!_0024GrD(p1, out p2))
			{
				return false;
			}
		}
		else
		{
			if (delegateMissionGuildSharedInfo._0024aHb() >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount))
			{
				p2 = 4221;
				return false;
			}
			if (m_compBasicCtxBase._0024PUd() < delegateMissionGuildSharedInfo.NextAskSharedTime)
			{
				p2 = 4222;
				return false;
			}
		}
		return true;
	}

	public void _0024lrD(int p1, ulong p2)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskSharedTimePeriond);
		DateTime p3 = dateTime.AddSeconds(configDataConfigableConstInt);
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			if (iLBProcessingDelegateMissionBase._0024ARD() == null)
			{
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, p1));
			}
			m_dcBase._0024yye(p1, p3, p2);
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p1);
		if (pendingDelegateMissionInfo != null)
		{
			if (pendingDelegateMissionInfo.GuildSharedInfo == null)
			{
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, p1));
			}
			m_dcBase._0024yye(p1, p3, p2);
		}
	}

	public bool _0024LrD(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1) == null)
		{
			p2 = -33;
			return false;
		}
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024irD(p1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			p2 = 4223;
			return false;
		}
		if (m_compBasicCtxBase._0024PUd() < waitCooperateDelegateMissionInfo.m_nextAskCooperateTime)
		{
			p2 = 4222;
			return false;
		}
		return true;
	}

	public void _0024mrD(int p1, ulong p2)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAskCooperateTimePeriond);
		DateTime p3 = dateTime.AddSeconds(configDataConfigableConstInt);
		m_dcBase._0024Yye(p1, p3, p2);
	}

	public bool _0024MrD(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1) == null)
		{
			p2 = -33;
			return false;
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			p2 = 4201;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		if (!m_compBasicCtxBase._0024RkD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt))
		{
			p2 = (p2 = 2008);
			return false;
		}
		if (_0024orD() >= _0024NrD())
		{
			p2 = 4224;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (iLBProcessingDelegateMissionBase._0024ZrD())
		{
			p2 = 4201;
			return false;
		}
		if (dateTime >= iLBProcessingDelegateMissionBase._0024XrD())
		{
			p2 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024nrD(int p1)
	{
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTime);
		_0024wRB(iLBProcessingDelegateMissionBase, configDataConfigableConstInt);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecTimeCost);
		m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt2, GameFunctionType.GameFunctionType_DelegateMission, p1.ToString());
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BuyDecreaseMissionTime, p1));
		return true;
	}

	public int _0024NrD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionBuyDecDailyLimit);
	}

	public int _0024orD()
	{
		return (int)m_compDataStatisticsBase._0024qQD(StatisticalDataType.BuyDecreaseMissionTime);
	}

	public bool _0024OrD(int p1, out int p2)
	{
		p2 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			p2 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (iLBProcessingDelegateMissionBase._0024ZrD() || dateTime >= iLBProcessingDelegateMissionBase._0024XrD())
		{
			p2 = 4201;
			return false;
		}
		return true;
	}

	public bool _0024prD(int p1, out int p2)
	{
		p2 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			p2 = 4200;
			return false;
		}
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = iLBProcessingDelegateMissionBase._0024ARD();
		if (delegateMissionGuildSharedInfo == null)
		{
			p2 = 4200;
			return false;
		}
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		m_dcBase._0024yye(p1, p3, delegateMissionGuildSharedInfo.Seq);
		return true;
	}

	public bool _0024PrD(int p1, out int p2)
	{
		p2 = 0;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024irD(p1);
		if (waitCooperateDelegateMissionInfo == null)
		{
			p2 = 4200;
			return false;
		}
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		m_dcBase._0024Yye(p1, p3, waitCooperateDelegateMissionInfo.m_guildSeq);
		return true;
	}

	public void _0024qrD()
	{
		int num = m_dcBase._0024dYe();
		m_dcBase._0024CYe(-num);
	}

	public void _0024QrD()
	{
		int num = m_dcBase._0024eYe();
		m_dcBase._0024DYe(-num);
	}

	public bool _0024rrD(int p1, out int p2)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		bool flag = configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist && m_compOldWorldClassicBase._0024RDe();
		if (!flag && configDataDelegateMissionInfo.IsActivate != 1)
		{
			p2 = 4230;
			return false;
		}
		if (configDataDelegateMissionInfo.District != DistrictType.DistrictType_None && !m_compPrestigeBase._0024lyD(configDataDelegateMissionInfo.District))
		{
			p2 = 4209;
			return false;
		}
		if (_0024CrD(p1))
		{
			p2 = 4231;
			return false;
		}
		if (_0024YQD(p1) != null)
		{
			p2 = 4204;
			return false;
		}
		if (_0024zQD(p1) != null)
		{
			p2 = 4229;
			return false;
		}
		if (!flag && configDataDelegateMissionInfo.DailyLimit > 0 && m_dcBase._0024BYe(p1) >= configDataDelegateMissionInfo.DailyLimit)
		{
			p2 = 4205;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024RrD(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		_0024DrD(configDataDelegateMissionInfo);
	}

	public bool _0024srD(int p1, int p2, out int p3)
	{
		p3 = 0;
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase == null)
		{
			p3 = 4201;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (iLBProcessingDelegateMissionBase._0024ZrD() || dateTime >= iLBProcessingDelegateMissionBase._0024XrD())
		{
			p3 = 4201;
			return false;
		}
		_0024wRB(iLBProcessingDelegateMissionBase, p2);
		return true;
	}

	public int _0024SrD(ConfigDataDelegateMissionInfo p1, List<int> p2)
	{
		int num = p1.CharacterFregment;
		if (p1.BonusCond1.Count > 0 && _0024hrD(p1.BonusCond1, p2))
		{
			num += p1.BonusCharacterFregment1;
		}
		if (p1.BonusCond2.Count > 0 && _0024hrD(p1.BonusCond2, p2))
		{
			num += p1.BonusCharacterFregment2;
		}
		if (p1.BonusCond3.Count > 0 && _0024hrD(p1.BonusCond3, p2))
		{
			num += p1.BonusCharacterFregment3;
		}
		return num;
	}

	protected bool _0024wRB(ILBProcessingDelegateMissionBase p1, int p2)
	{
		DateTime dateTime = p1._0024XrD().AddSeconds(-p2);
		m_dcBase._0024mye(p1._0024wrD(), dateTime);
		_0024OrB("[DelegateMission] update processing delegate ID:{0} startTime:{1} endTime:{2}", p1._0024wrD(), p1._0024yrD(), dateTime);
		return true;
	}

	protected ProcessingDelegateMissionInfo _0024WRB(ConfigDataDelegateMissionInfo p1, IEnumerable<int> p2, DateTime? p3 = null)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = new ProcessingDelegateMissionInfo();
		processingDelegateMissionInfo.m_id = p1.ID;
		if (!p3.HasValue)
		{
			processingDelegateMissionInfo.m_startTime = m_compBasicCtxBase._0024PUd();
		}
		else
		{
			processingDelegateMissionInfo.m_startTime = p3.Value;
		}
		processingDelegateMissionInfo.m_isCompleted = false;
		processingDelegateMissionInfo.m_characters.AddRange(p2);
		processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(p1.CompleteTime * 60);
		int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_DelegateReduceTime);
		if (num > 0 && num <= 100)
		{
			int num2 = (10000 - num * 100) * p1.CompleteTime * 60 / 10000;
			processingDelegateMissionInfo.m_endTime = processingDelegateMissionInfo.m_startTime.AddSeconds(num2);
		}
		_0024OrB("[DelegateMission] create processing delegate ID:{0} startTime:{1} endTime:{2}", processingDelegateMissionInfo.m_id, processingDelegateMissionInfo.m_startTime, processingDelegateMissionInfo.m_endTime);
		return processingDelegateMissionInfo;
	}

	private ILBProcessingDelegateMissionBase _0024xRB(PendingDelegateMissionInfo p1, DateTime p2, ILBProcessingDelegateMissionBase p3 = null)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.Id);
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024WRB(configDataDelegateMissionInfo, p1.Characters, p2);
		processingDelegateMissionInfo.m_guildSharedInfo = p1.GuildSharedInfo;
		m_dcBase._0024kye(processingDelegateMissionInfo);
		if (p3 != null)
		{
			m_dcBase._0024Jye(p3._0024wrD());
		}
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024trD(processingDelegateMissionInfo);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024OrB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when DoPendingTransformToProcessing", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		if (p1.ReduceTimeSecond != 0)
		{
			_0024wRB(lBProcessingDelegateMissionBase, p1.ReduceTimeSecond);
		}
		_0024URB(configDataDelegateMissionInfo.ID);
		GetDelegateMissionDetail value = new GetDelegateMissionDetail(1, lBProcessingDelegateMissionBase._0024zrD(m_compBasicCtxBase._0024PUd()), p1.Characters, m_compCharacterBase);
		m_operateLog.OutputGetTaskOperateLog(GetTaskType.GetTaskType_Delegate, configDataDelegateMissionInfo.ID, GetTaskResult.GetTaskResult_Succ, JsonConvert.SerializeObject(value));
		return lBProcessingDelegateMissionBase;
	}

	private void _0024XRB(ILBProcessingDelegateMissionBase p1 = null)
	{
		int num = _0024WQD();
		int num2 = 0;
		foreach (ILBProcessingDelegateMissionBase item in _0024yQD())
		{
			if (item._0024WrD().Type == DelegateType.DelegateType_Normal && !item._0024ZrD())
			{
				num2++;
			}
		}
		if (num2 >= num)
		{
			_0024PrB("TryPendingTransformToProcessing, normal mission is full, can not add pending mission");
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = m_dcBase._0024Gye();
		if (pendingDelegateMissionInfo == null)
		{
			if (p1 != null)
			{
				m_dcBase._0024Jye(p1._0024wrD());
			}
		}
		else
		{
			_0024xRB(pendingDelegateMissionInfo, m_compBasicCtxBase._0024PUd(), p1);
		}
	}

	public void _0024yRB(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (_0024csB(configDataDelegateMissionInfo))
		{
			_0024DrD(configDataDelegateMissionInfo);
		}
		List<int> list = null;
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024irD(p1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			list = waitCooperateDelegateMissionInfo.m_characters;
			m_dcBase._0024Wye(p1);
		}
		ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = _0024YQD(p1);
		if (iLBProcessingDelegateMissionBase != null)
		{
			list = iLBProcessingDelegateMissionBase._0024xrD();
			if (_0024ArD(iLBProcessingDelegateMissionBase._0024wrD()))
			{
				_0024XRB();
			}
			if (iLBProcessingDelegateMissionBase._0024ARD() != null)
			{
				m_dcBase._0024DYe(-1);
			}
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p1);
		if (pendingDelegateMissionInfo != null)
		{
			list = pendingDelegateMissionInfo.Characters;
			_0024URB(pendingDelegateMissionInfo.Id);
			if (pendingDelegateMissionInfo.GuildSharedInfo != null)
			{
				m_dcBase._0024DYe(-1);
			}
		}
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024CYe(-1);
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0 && list != null)
		{
			foreach (int item in list)
			{
				m_dcBase._0024Zye(item);
			}
		}
		m_dcBase._0024bYe(p1, -1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Akb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (_0024TrD(p1.m_eventId))
		{
			DelegateUnlockType? delegateUnlockType = null;
			switch (p1.m_eventId)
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
				_0024esB(p1);
				break;
			case GameEventIdDefine.CompleteBattleAchievement:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete;
				_0024EsB(p1);
				break;
			case GameEventIdDefine.AccWayPointEventTimes:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous;
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent;
				_0024fsB(p1);
				break;
			case GameEventIdDefine.RiftSectionPass:
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_CompleteRiftSection;
				_0024FsB(p1);
				break;
			case GameEventIdDefine.ChasmGlobalEventListUpdate:
				_0024HsB();
				_0024GsB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose);
				_0024GsB(DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly);
				break;
			case GameEventIdDefine.JiuruTowerVictory:
			case GameEventIdDefine.JiuruTowerSweepFinished:
				_0024HsB();
				delegateUnlockType = DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete;
				break;
			}
			if (delegateUnlockType.HasValue)
			{
				_0024GsB(delegateUnlockType.Value);
			}
		}
	}

	protected void _0024YRB()
	{
		List<int> list = null;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024tye())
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
				m_dcBase._0024uye(item2);
				_0024OrB("[DelegateMission] Remove wait unlock delegate mission ID:{0} when some err, not config", item2);
			}
		}
		List<ConfigDataDelegateMissionInfo> list2 = new List<ConfigDataDelegateMissionInfo>();
		foreach (DelegateUnlockType item3 in _0024bkb)
		{
			List<ConfigDataDelegateMissionInfo> unlockDelegateMission = ConfigDataLoader.Instance.GetUnlockDelegateMission(item3);
			if (unlockDelegateMission != null)
			{
				list2.AddRange(unlockDelegateMission);
			}
		}
		foreach (ConfigDataDelegateMissionInfo item4 in list2)
		{
			if (m_dcBase._0024sye(item4.ID) == null)
			{
				m_dcBase._0024Tye(item4.ID, item4.UnlockConditions.Count);
				_0024OrB("[DelegateMission] Add wait unlock delegate mission Type:{0} ID:{1} when InitializeWaitUnlockDelegateMission", item4.Type, item4.ID);
			}
		}
	}

	protected void _0024zRB()
	{
		List<int> list = null;
		foreach (ProcessingDelegateMissionInfo item in m_dcBase._0024Rye())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.m_id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024lyD(configDataDelegateMissionInfo.District))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_id);
			}
			else
			{
				m_lbProcessingDelegateMissions.Add(_0024trD(item));
				_0024OrB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024lye(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024OrB("[DelegateMission] Remove processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializeProcessingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024ZJb);
			}
		}
	}

	protected void _0024ZRB()
	{
		List<int> list = null;
		foreach (PendingDelegateMissionInfo item in m_dcBase._0024rye())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item.Id);
			if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024lyD(configDataDelegateMissionInfo.District))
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
			m_dcBase._0024Kye(item2);
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
			if (configDataDelegateMissionInfo2 != null)
			{
				_0024OrB("[DelegateMission] Remove pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when InitializePendingDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024ZJb);
			}
		}
	}

	protected virtual LBProcessingDelegateMissionBase _0024trD(ProcessingDelegateMissionInfo p1)
	{
		return new LBProcessingDelegateMissionBase(p1);
	}

	protected void _0024asB(PendingDelegateMissionInfo p1)
	{
		m_dcBase._0024jye(p1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.Id);
		_0024OrB("[DelegateMission] Add pending delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		_0024BsB(configDataDelegateMissionInfo, p1.Characters);
		if (p1.GuildSharedInfo != null)
		{
			m_dcBase._0024DYe(1);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, p1.Id));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024AsB(ProcessingDelegateMissionInfo p1, out ILBProcessingDelegateMissionBase p2)
	{
		m_dcBase._0024kye(p1);
		p2 = _0024trD(p1);
		m_lbProcessingDelegateMissions.Add(p2);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = p2._0024WrD();
		_0024OrB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptDelegateMission", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
		{
			m_dcBase._0024Wye(p2._0024wrD());
		}
		else
		{
			_0024BsB(configDataDelegateMissionInfo, p2._0024xrD());
		}
		if (p2._0024ARD() != null)
		{
			m_dcBase._0024DYe(1);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PublishSharedDelegateMission, p2._0024wrD()));
		}
		if (configDataDelegateMissionInfo.CharacterFregment > 0)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AcceptCharacterDelegateMission, 1));
		}
	}

	protected void _0024bsB(WaitCooperateDelegateMissionInfo p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_id);
		_0024ZJb--;
		m_dcBase._0024wye(p1);
		m_dcBase._0024CYe(1);
		_0024BsB(configDataDelegateMissionInfo, p1.m_characters);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PublishCooperateDelegateMission, p1.m_id));
	}

	protected void _0024BsB(ConfigDataDelegateMissionInfo p1, List<int> p2)
	{
		if (_0024csB(p1))
		{
			if (_0024brD(p1.ID))
			{
				_0024OrB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnAcceptCommon", p1.Type, p1.ID, _0024ZJb);
			}
		}
		else
		{
			m_dcBase._0024EYe(p1.ID, p2);
		}
		if (p1.CharacterFregment > 0)
		{
			foreach (int item in p2)
			{
				m_dcBase._0024zye(item);
			}
		}
		m_dcBase._0024bYe(p1.ID, 1);
		_0024OrB("[DelegateMission] AddDailyAcceptTimes 1 Type:{0} ID:{1} CurrentUnlockAssistNum:{2}", p1.Type, p1.ID, _0024ZJb);
	}

	private bool _0024csB(ConfigDataDelegateMissionInfo p1)
	{
		if (p1.IsDisposable || p1.Type == DelegateType.DelegateType_Assist)
		{
			return true;
		}
		foreach (DelegateUnlockCondInfo unlockCondition in p1.UnlockConditions)
		{
			if (unlockCondition.ConditionType == DelegateUnlockType.DelegateUnlockType_UseItem)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024TrD(GameEventIdDefine p1)
	{
		return _0024Akb.Contains(p1);
	}

	public bool _0024CsB(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null || !m_compPrestigeBase._0024lyD(configDataDelegateMissionInfo.District))
		{
			return false;
		}
		for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
		{
			DelegateUnlockCondInfo p2 = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
			if (!_0024DsB(p1, i, p2))
			{
				return false;
			}
		}
		return true;
	}

	public int _0024urD()
	{
		return m_dcBase._0024hye();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024UrD()
	{
		return m_dcBase._0024rye();
	}

	protected ILBProcessingDelegateMissionBase _0024dsB(int p1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024zQD(p1);
		if (pendingDelegateMissionInfo == null)
		{
			return null;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			return null;
		}
		if (pendingDelegateMissionInfo.ReduceTimeSecond < configDataDelegateMissionInfo.CompleteTime * 60)
		{
			return null;
		}
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024WRB(configDataDelegateMissionInfo, pendingDelegateMissionInfo.Characters);
		processingDelegateMissionInfo.m_guildSharedInfo = pendingDelegateMissionInfo.GuildSharedInfo;
		processingDelegateMissionInfo.m_isPendingTransformed = true;
		processingDelegateMissionInfo.m_isCompleted = true;
		m_dcBase._0024kye(processingDelegateMissionInfo);
		LBProcessingDelegateMissionBase lBProcessingDelegateMissionBase = _0024trD(processingDelegateMissionInfo);
		_0024wRB(lBProcessingDelegateMissionBase, pendingDelegateMissionInfo.ReduceTimeSecond);
		m_lbProcessingDelegateMissions.Add(lBProcessingDelegateMissionBase);
		_0024OrB("[DelegateMission] Add processing delegate mission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckPendingDelegateMissionCompleted", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
		_0024URB(p1);
		m_operateLog.OutputFinishTaskOperateLog(FinishTaskType.FinishTaskType_Delegate, p1, FinishTaskResult.FinishTaskResult_CanGetReward, lBProcessingDelegateMissionBase._0024xrD());
		return lBProcessingDelegateMissionBase;
	}

	protected bool _0024DsB(int p1, int p2, DelegateUnlockCondInfo p3)
	{
		switch (p3.ConditionType)
		{
		case DelegateUnlockType.DelegateUnlockType_PlayerLevel:
			return m_compBasicCtxBase._0024wjD() >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_PrestigeLevel:
			return (int)m_compPrestigeBase._0024KyD((DistrictType)p3.P1) >= p3.P2;
		case DelegateUnlockType.DelegateUnlockType_DailyRiftSection:
			return m_compDataStatisticsBase._0024QQD(StatisticalDataType.RiftWin, -1) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_DailySecretSection:
			return m_compDataStatisticsBase._0024QQD(StatisticalDataType.SecretsVictory, -1) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyWayPointEventFortuitous:
			return m_compDataStatisticsBase._0024QQD(StatisticalDataType.WayPointEvent, 3) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyDeletegate:
			return m_compDataStatisticsBase._0024QQD(StatisticalDataType.DelegateMission, -1) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyArena:
			return m_compDataStatisticsBase._0024qQD(StatisticalDataType.ArenaWin) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_DailyEnergy:
			return m_compDataStatisticsBase._0024qQD(StatisticalDataType.EnergyConsume) >= p3.P1;
		case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
			if (m_compBasicCtxBase._0024wjD() >= p3.P1)
			{
				return m_compBasicCtxBase._0024wjD() <= p3.P2;
			}
			return false;
		case DelegateUnlockType.DelegateUnlockType_MissionComplete:
		case DelegateUnlockType.DelegateUnlockType_BattleAchievementComplete:
		case DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent:
		case DelegateUnlockType.DelegateUnlockType_CompleteRiftSection:
		{
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024sye(p1);
			if (waitUnlockDelegateMissionInfo != null && waitUnlockDelegateMissionInfo.UnlockCondProgress.get_Item(p2) == 1)
			{
				return true;
			}
			if (p3.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent)
			{
				return _0024akb._0024fXD(p3.P1);
			}
			if (p3.ConditionType == DelegateUnlockType.DelegateUnlockType_MissionComplete)
			{
				return m_compMissionBase._0024TyD(p3.P1);
			}
			return false;
		}
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
			return m_compChasmBase._0024Zvd().Contains(p3.P1);
		case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
			return _0024isB(p3.P1);
		case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
			return _0024IsB(p3.P1, p3.P2, p3.P3);
		case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
			return _0024jsB(p3.P1);
		default:
			return false;
		}
	}

	protected void _0024esB(GameEvent p1)
	{
		GameEventDefault gameEventDefault = p1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024tye())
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
					m_dcBase._0024Sye(item, i, 1);
					_0024OrB("OnMissionComplete::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} missionId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024EsB(GameEvent p1)
	{
		GameEventDefault gameEventDefault = p1 as GameEventDefault;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024tye())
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
					m_dcBase._0024Sye(item, i, 1);
					_0024OrB("OnCompleteBattleAchievement::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} BattleAchievementId={2}", item.Id, i, gameEventDefault.m_p1);
				}
			}
		}
	}

	protected void _0024fsB(GameEvent p1)
	{
		EnumableGameEvent enumableGameEvent = p1 as EnumableGameEvent;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DelegateMissionAssistUpperLimit);
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024tye())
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
			if (m_dcBase._0024nye(item.Id))
			{
				text = "delegateMission already unlock";
			}
			else if (m_dcBase._0024Vye(item.Id) != null)
			{
				text = "already in wait cooperatemission";
			}
			else if (m_dcBase._0024Iye(item.Id) != null)
			{
				text = "already in process";
			}
			else
			{
				if (_0024ZJb < configDataConfigableConstInt)
				{
					goto IL_00e5;
				}
				text = $"m_currentUnlockAssistNum:{_0024ZJb} >= assistUpperLimit:{configDataConfigableConstInt}";
			}
			goto IL_017a;
			IL_00e5:
			for (int i = 0; i < Enumerable.Count(configDataDelegateMissionInfo.UnlockConditions); i++)
			{
				DelegateUnlockCondInfo delegateUnlockCondInfo = configDataDelegateMissionInfo.UnlockConditions.get_Item(i);
				if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_CompleteWayPointEvent && delegateUnlockCondInfo.P1 == enumableGameEvent.m_p1)
				{
					text = "Done";
					m_dcBase._0024Sye(item, i, 1);
					_0024OrB("OnCompleteWayPointEvent::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} WayPointEventId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
			goto IL_017a;
			IL_017a:
			if (text != null)
			{
				_0024OrB("[DelegateMission] Recv CompleteWayPointEvent eventId:{0} to Unlock delegate mission:{1} result:{2}, info=> Type:{3} ID:{4} CurrentUnlockAssistNum:{5}", enumableGameEvent.m_p1, configDataDelegateMissionInfo.ID, text, configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
			}
		}
	}

	protected void _0024FsB(GameEvent p1)
	{
		EnumableGameEvent enumableGameEvent = p1 as EnumableGameEvent;
		foreach (WaitUnlockDelegateMissionInfo item in m_dcBase._0024tye())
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
					m_dcBase._0024Sye(item, i, 1);
					_0024OrB("OnRiftSectionPass::SetWaitUnlockDelegateMissionInfo, delegateMissionId={0} index={1} RiftSectionId={2}", item.Id, i, enumableGameEvent.m_p1);
				}
			}
		}
	}

	private void _0024gsB(ConfigDataDelegateMissionInfo p1, DelegateUnlockType p2)
	{
		int iD = p1.ID;
		if (!_0024CrD(iD) && (!p1.IsDisposable || (!_0024BrD(iD) && _0024YQD(iD) == null && _0024zQD(iD) == null)) && _0024CsB(iD))
		{
			_0024DrD(p1);
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = m_dcBase._0024sye(iD);
			if (waitUnlockDelegateMissionInfo != null)
			{
				m_dcBase._0024Uye(waitUnlockDelegateMissionInfo);
				_0024OrB("[DelegateMission] clear unlock progress condition Type:{0} ID:{1} CurrentUnlockAssistNum:{2} after add unlock delegate mission", p1.Type, p1.ID, _0024ZJb);
			}
		}
	}

	protected void _0024GsB(DelegateUnlockType p1)
	{
		foreach (ConfigDataDelegateMissionInfo item in ConfigDataLoader.Instance.GetUnlockDelegateMission(p1))
		{
			_0024gsB(item, p1);
		}
	}

	private bool _0024hsB(ConfigDataDelegateMissionInfo p1)
	{
		foreach (DelegateUnlockCondInfo unlockCondition in p1.UnlockConditions)
		{
			switch (unlockCondition.ConditionType)
			{
			case DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod:
				if (unlockCondition.P1 > m_compBasicCtxBase._0024wjD() || m_compBasicCtxBase._0024wjD() > unlockCondition.P2)
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenClose:
				if (!m_compChasmBase._0024Zvd().Contains(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_ChasmInfoOpenOnly:
				if (!_0024isB(unlockCondition.P1))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_JiuRuTowerComplete:
				if (!_0024IsB(unlockCondition.P1, unlockCondition.P2, unlockCondition.P3))
				{
					return true;
				}
				break;
			case DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen:
				if (!_0024jsB(unlockCondition.P1))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private void _0024HsB()
	{
		List<int> list = null;
		_0024ZJb = 0;
		foreach (int item in m_dcBase._0024Qye())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo == null || _0024hsB(configDataDelegateMissionInfo))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item);
				_0024OrB("DelegateMission invalid, id={0}", item);
			}
			else if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
			{
				_0024ZJb++;
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			if (_0024brD(item2))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2);
				if (configDataDelegateMissionInfo2 != null)
				{
					_0024OrB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when CheckAllUnlockDelegateMissions", configDataDelegateMissionInfo2.Type, configDataDelegateMissionInfo2.ID, _0024ZJb);
				}
			}
		}
	}

	private bool _0024isB(int p1)
	{
		foreach (int item in m_compChasmBase._0024Zvd())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == GlobalEventEffectType.GlobalEventEffectType_DelegateMission && item >= p1)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024IsB(int p1, int p2, int p3)
	{
		int num = m_compJiuruTowerBase._0024iBe((JiuruTowerType)p1);
		if (p2 <= num)
		{
			return num < p3;
		}
		return false;
	}

	private bool _0024jsB(int p1)
	{
		return m_compOperationalActivityBase._0024XZD(p1) != null;
	}

	public void _0024JsB()
	{
		m_dcBase._0024AYe();
		m_dcBase._0024cYe();
		_0024qrD();
		_0024QrD();
	}

	protected virtual void _0024vrD(int p1)
	{
		_0024HsB();
		_0024GsB(DelegateUnlockType.DelegateUnlockType_PlayerLevel);
		_0024GsB(DelegateUnlockType.DelegateUnlockType_PlayerLevelPeriod);
		foreach (ConfigDataDelegateMissionSlotInfo item in ConfigDataLoader.Instance.GetDelegateMissionSlotInfo())
		{
			if (p1 >= item.Level)
			{
				int num = m_dcBase._0024qye();
				if (item.Slot > num)
				{
					_0024XQD(item.Slot);
					_0024OrB("userid:{0} level:{1} slot:{2}", m_compBasicCtxBase._0024qkD(), p1, item.Slot);
				}
				break;
			}
		}
	}

	protected virtual void _0024VrD(DistrictType p1, PrestigeLevel p2)
	{
		_0024GsB(DelegateUnlockType.DelegateUnlockType_PrestigeLevel);
	}

	private void _0024ksB(DistrictType p1)
	{
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(p1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			_0024gsB(configDataDelegateMissionInfo, DelegateUnlockType.DelegateUnlockType_None);
		}
	}

	private void _0024KsB(DistrictType p1)
	{
		_0024OrB("OnDistrictClosed, districtType={0}", p1);
		List<int> delegateMissionIdsByDistrict = ConfigDataLoader.Instance.GetDelegateMissionIdsByDistrict(p1);
		if (delegateMissionIdsByDistrict == null)
		{
			return;
		}
		foreach (int item in delegateMissionIdsByDistrict)
		{
			if (_0024YQD(item) != null)
			{
				_0024ArD(item);
			}
			if (_0024zQD(item) != null)
			{
				_0024URB(item);
			}
			if (_0024brD(item))
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
				if (configDataDelegateMissionInfo != null)
				{
					_0024OrB("[DelegateMission] Remove Unlock delegateMission Type:{0} ID:{1} CurrentUnlockAssistNum:{2} when OnDistrictClosed", configDataDelegateMissionInfo.Type, configDataDelegateMissionInfo.ID, _0024ZJb);
				}
			}
		}
	}

	private void _0024lsB(ILBOperationalActivityBase p1)
	{
		_0024GsB(DelegateUnlockType.DelegateUnlockType_OperationalActivityOpen);
	}

	private void _0024LsB(ILBOperationalActivityBase p1)
	{
		_0024HsB();
	}

	protected void _0024msB(int p1)
	{
		if (_0024Bkb != null)
		{
			_0024Bkb(p1);
		}
	}

	protected void _0024MsB()
	{
		if (_0024ckb != null)
		{
			_0024ckb();
		}
	}

	protected void _0024nsB(ILBProcessingDelegateMissionBase p1)
	{
		if (_0024Ckb != null)
		{
			_0024Ckb(p1);
		}
	}
}

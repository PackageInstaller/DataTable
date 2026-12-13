using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompClimbTowerBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompClimbTowerBase, IGamePlayerComp, IGamePlayerClimbTowerBase, ICustomizedProviderForBattle
{
	private class ClimbTowerFightOperateLogCustom
	{
		[CompilerGenerated]
		private List<int> _0024hjb;

		[CompilerGenerated]
		private List<int> _0024Hjb;

		public List<int> limiter
		{
			[CompilerGenerated]
			get
			{
				return _0024hjb;
			}
			[CompilerGenerated]
			set
			{
				_0024hjb = value;
			}
		}

		public List<int> talent
		{
			[CompilerGenerated]
			get
			{
				return _0024Hjb;
			}
			[CompilerGenerated]
			set
			{
				_0024Hjb = value;
			}
		}

		public ClimbTowerFightOperateLogCustom()
		{
			limiter = new List<int>();
			talent = new List<int>();
		}
	}

	protected IClimbTowerDataContainerBase m_dcBase;

	protected List<IClimbTowerGame> m_climbTowers = new List<IClimbTowerGame>();

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	public override string GetName()
	{
		return "ClimbTower";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024Vqd();
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024rPB();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024rPB();
			}
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			int num = m_dcBase._0024vve();
			if (num > 0)
			{
				foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
				{
					_0024mPB(item);
				}
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		if (_0024LPB() != 0)
		{
			_0024JPB();
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	private void _0024JPB()
	{
		m_climbTowers.Clear();
		List<int> list = new List<int>();
		foreach (ClimbTowerSingleGameInfo item in m_dcBase._0024Wve())
		{
			if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(item.TowerId) == null)
			{
				_0024HQB("invalid towerid={0}", item.TowerId);
				list.Add(item.TowerId);
				continue;
			}
			IClimbTowerGame climbTowerGame = _0024kPB(item);
			if (climbTowerGame != null)
			{
				m_climbTowers.Add(climbTowerGame);
			}
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024Xve(item2);
		}
	}

	protected IClimbTowerGame _0024kPB(ClimbTowerSingleGameInfo _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1.TowerId);
		IClimbTowerGame climbTowerGame = new ClimbTowerGame(_1.TowerId, m_dcBase);
		_0024gQB("BuildClimbTowerGame, TowerId={0} PlayType={1}", _1.TowerId, configDataClimbTowerGameInfo.PlayType);
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(configDataClimbTowerGameInfo.ActorPool);
		if (configDataStaticActorPoolInfo != null)
		{
			foreach (int formationCharId in _1.FormationCharIds)
			{
				IStaticActor staticActor = _0024oPB(formationCharId, configDataStaticActorPoolInfo.Param1);
				if (staticActor != null)
				{
					climbTowerGame.AddStaticActor(staticActor);
				}
			}
		}
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in _1.TreasureCardInfos)
		{
			climbTowerGame.OnAddGameTreasureCard(treasureCardInfo.TreasureId, treasureCardInfo.TreasureCount);
		}
		return climbTowerGame;
	}

	public IEnumerable<int> _0024DoD()
	{
		int num = _0024LPB();
		if (num == 0)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataClimbTowerTreasureCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTreasureCardInfo())
		{
			if (item.Value.ActivityId == num && _0024KPB(item.Value))
			{
				yield return item.Key;
			}
		}
	}

	private bool _0024KPB(ConfigDataClimbTowerTreasureCardInfo _1)
	{
		if (_1.UnlockConds.Count == 0)
		{
			return true;
		}
		foreach (int unlockCond in _1.UnlockConds)
		{
			ConfigDataClimbTowerTreasureCardUnlockCondInfo configDataClimbTowerTreasureCardUnlockCondInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardUnlockCondInfo(unlockCond);
			if (configDataClimbTowerTreasureCardUnlockCondInfo == null)
			{
				return false;
			}
			switch (configDataClimbTowerTreasureCardUnlockCondInfo.UnlockCondType)
			{
			case ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_ClimbTowerCompleted:
				if (!_0024moD(configDataClimbTowerTreasureCardUnlockCondInfo.P1, configDataClimbTowerTreasureCardUnlockCondInfo.P2))
				{
					return false;
				}
				break;
			case ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_TalentUnlocked:
				if (!m_dcBase._0024sVe(configDataClimbTowerTreasureCardUnlockCondInfo.P1))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public bool _0024eoD(int _1)
	{
		foreach (int item in _0024DoD())
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	private List<ParticularBufInfo> _0024lPB()
	{
		List<ParticularBufInfo> list = new List<ParticularBufInfo>();
		foreach (IClimbTowerGame climbTower in m_climbTowers)
		{
			foreach (KeyValuePair<int, int> gameTreasureCard in climbTower.GetGameTreasureCards())
			{
				ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(gameTreasureCard.Key);
				if (configDataClimbTowerTreasureCardInfo == null || configDataClimbTowerTreasureCardInfo.TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Buff)
				{
					continue;
				}
				foreach (int item2 in configDataClimbTowerTreasureCardInfo.CharId)
				{
					if (climbTower.GetStaticActor(item2) != null)
					{
						for (int i = 0; i < gameTreasureCard.Value; i++)
						{
							ParticularBufInfo item = new ParticularBufInfo
							{
								BufId = configDataClimbTowerTreasureCardInfo.P1,
								BufSrcType = BufSrcType.ClimbTower,
								CharId = item2
							};
							list.Add(item);
						}
					}
				}
			}
		}
		return list;
	}

	public IClimbTowerGame _0024EoD(int _1)
	{
		return m_climbTowers.Find((IClimbTowerGame climbTowerGame) => climbTowerGame.GetTowerId() == _1);
	}

	public IEnumerable<IClimbTowerGame> _0024foD()
	{
		return m_climbTowers;
	}

	public bool _0024FoD(int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024tYD())
		{
			if (item._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower && item._0024tIe(dateTime))
			{
				int p = item._0024QIe().OperationalActivityParms.get_Item(0).P1;
				ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(p);
				if (configDataClimbTowerActivityInfo != null && configDataClimbTowerActivityInfo.TowerID.Contains(_1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int _0024LPB()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024tYD())
		{
			if (item._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				return item._0024QIe().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return 0;
	}

	public bool _0024goD(int _1, List<int> _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024FoD(_1))
		{
			_1 = 10020;
			return false;
		}
		if (_0024EoD(_1) != null)
		{
			_1 = 10003;
			return false;
		}
		int actorPool = configDataClimbTowerGameInfo.ActorPool;
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool);
		if (configDataStaticActorPoolInfo == null || configDataStaticActorPoolInfo.PoolType != StaticActorPoolType.StaticActorPoolType_ClimbTower)
		{
			_1 = 10004;
			return false;
		}
		if (_1.Count == 0 || _1.Count > configDataClimbTowerGameInfo.ActorNumber)
		{
			_1 = 10024;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		int num = m_dcBase._0024nVe(_1);
		foreach (int charId in _1)
		{
			if (!configDataStaticActorPoolInfo.FilterParams.Contains(charId))
			{
				_1 = 10024;
				return false;
			}
			ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition = configDataClimbTowerGameInfo.ActorUnlockCondition.Find((ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition2) => climbTowerActorUnlockCondition2.ActorId == charId);
			if (climbTowerActorUnlockCondition != null && climbTowerActorUnlockCondition.FinishCount > num)
			{
				_1 = 10060;
				return false;
			}
		}
		if (_0024NoD(_1) <= 0)
		{
			_1 = 10030;
			return false;
		}
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(_1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024ooD(_1) < _1)
		{
			_1 = 10050;
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		if (!configDataClimbTowerDifficultyInfo.OpenLimitator)
		{
			_1 = 10055;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ClimbTowerMaxLimitatorsCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_1.Count > configDataConfigableConstInt)
		{
			_1 = 10056;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 10057;
			return false;
		}
		foreach (int item in _1)
		{
			if (!configDataClimbTowerGameInfo.Limitators.Contains(item))
			{
				_1 = 10058;
				return false;
			}
		}
		return true;
	}

	public void _0024GoD(ClimbTowerSingleGameInfo _1)
	{
		m_dcBase._0024xve(_1);
		IClimbTowerGame climbTowerGame = _0024kPB(_1);
		m_climbTowers.Add(climbTowerGame);
		_0024SoD(climbTowerGame);
		_0024toD(climbTowerGame);
		_0024ToD(climbTowerGame.GetTowerId());
		_0024NPB(climbTowerGame.GetTowerId(), 1);
		_0024gQB("OnStartTowerGame, TowerId={0}", climbTowerGame.GetTowerId());
	}

	public bool _0024hoD(int _1, out int _1)
	{
		_1 = 0;
		if (_0024EoD(_1) == null)
		{
			_1 = 10005;
			return false;
		}
		return true;
	}

	public void _0024HoD(int _1)
	{
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_0024HQB("OnQuitClimbTowerGame, tower not found, id={0}", _1);
			return;
		}
		_0024vPB(climbTowerGame);
		_0024uPB(climbTowerGame);
		_0024gQB("QuitClimbTowerGame, towerId={0}", _1);
	}

	public bool _0024ioD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1);
		if (configDataClimbTowerWayPointInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024FoD(_1))
		{
			_1 = 10020;
			return false;
		}
		if (!m_compBasicCtxBase._0024ZiD(configDataClimbTowerWayPointInfo.Energy))
		{
			_1 = 2005;
			return false;
		}
		if (!climbTowerGame.CanMoveToNextWayPoint(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public void _0024IoD(int _1, int _1, ClimbTowerEventInfo _1)
	{
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1);
		_0024EoD(_1).OnEnterWayPoint(_1, _1);
		m_compBasicCtxBase._0024BjD(-configDataClimbTowerWayPointInfo.Energy, GameFunctionType.GameFunctionType_ClimbTower, _1: true, _1.ToString());
		_0024gQB("OnEnterTowerWayPoint, towerId={0} moveWayPointId={1} eventId={2}", _1, _1, _1.EventId);
	}

	public bool _0024joD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != _1)
		{
			_1 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo.BattleConfig == null)
		{
			_1 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			_1 = 10010;
			return false;
		}
		ConfigDataClimbTowerBattleEventInfo battleConfig = configDataClimbTowerEventInfo.BattleConfig;
		if (battleConfig.EnergySuccess > 0 && !m_compBasicCtxBase._0024ZiD(battleConfig.EnergySuccess))
		{
			_1 = 10011;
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
		return true;
	}

	public void _0024JoD(int _1, int _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		int battleSceneId = configDataClimbTowerEventInfo.BattleConfig.BattleSceneId;
		int iD = configDataClimbTowerEventInfo.BattleConfig.ID;
		m_compBattleBase._0024JJd(BattleType.BattleType_ClimbTower, iD, battleSceneId, _1, _1);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		_0024gQB("OnClimbTowerBattleStart, towerId={0} eventId={1} battleLevelId={2} battleSceneId={3}", _1, _1, iD, battleSceneId);
	}

	public bool _0024koD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != _1)
		{
			_1 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo.TreasureCardStoreConfig == null)
		{
			_1 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			_1 = 10010;
			return false;
		}
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(_1);
		if (configDataClimbTowerTreasureCardItemInfo == null || configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig == null)
		{
			_1 = 10004;
			return false;
		}
		if (!configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.Contains(_1))
		{
			_1 = 10012;
			return false;
		}
		if (!currEventInfo.TreasureCardStoreItemsForSale.Contains(_1))
		{
			_1 = 10012;
			return false;
		}
		if (currEventInfo.TreasureCardStoreItems.Contains(_1))
		{
			_1 = 10015;
			return false;
		}
		_ = configDataClimbTowerTreasureCardItemInfo.TreasureCardId;
		ConfigDataClimbTowerTreasureCardInfo treasureCardConfig = configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig;
		if (!_0024RPB(climbTowerGame, treasureCardConfig, out _1))
		{
			return false;
		}
		int num = ClimbTowerDifficultyHelper._0024LGb(climbTowerGame.GetDifficulty(), _1, configDataClimbTowerTreasureCardItemInfo.NormalPrice);
		if (climbTowerGame.GetGameCurrencyCount(configDataClimbTowerTreasureCardItemInfo.CurrencyType) < num)
		{
			_1 = 10016;
			return false;
		}
		return true;
	}

	public void _0024KoD(int _1, int _1, int _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.TreasureCardStoreConfig != null)
		{
			ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(_1);
			if (configDataClimbTowerTreasureCardItemInfo != null && configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig != null)
			{
				_0024EoD(_1)?.OnBuyTreasureCardStoreItem(_1);
			}
		}
	}

	public bool _0024loD(int _1, int _1, out int _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != _1)
		{
			_1 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null)
		{
			_1 = 10004;
			return false;
		}
		if (configDataClimbTowerEventInfo.TreasureCardDropConfig == null)
		{
			_1 = -33;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			_1 = 10010;
			return false;
		}
		if (climbTowerGame.GetTreasureCardDropRefreshCount() <= 0)
		{
			_1 = 10061;
			return false;
		}
		foreach (CurrencyCost item in configDataClimbTowerGameInfo.TreasureCardDropRefreshCost)
		{
			if (climbTowerGame.GetGameCurrencyCount(item.CurrencyType) < item.Count)
			{
				_1 = 10062;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024LoD(int _1, int _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != _1)
		{
			_1 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null)
		{
			_1 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			_1 = 10010;
			return false;
		}
		switch (configDataClimbTowerEventInfo.EventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			if (!_0024TPB(climbTowerGame, configDataClimbTowerEventInfo, _1, out _1))
			{
				return false;
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (_1.TreasureCardDropEventParam == null)
			{
				_1 = -33;
				return false;
			}
			if (_1.TreasureCardDropEventParam.TreasureCardId > 0 && !currEventInfo.TreasureCardDropCards.Contains(_1.TreasureCardDropEventParam.TreasureCardId))
			{
				_1 = 10017;
				return false;
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			if (!_0024tPB(climbTowerGame, configDataClimbTowerEventInfo, _1, out _1))
			{
				return false;
			}
			break;
		default:
			_1 = -33;
			return false;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore:
		case ClimbTowerEventType.ClimbTowerEventType_Dialog:
		case ClimbTowerEventType.ClimbTowerEventType_TreaureBox:
			break;
		}
		return true;
	}

	public virtual void _0024OUd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_0024HQB("GetClimbTowerGame failed, towerId={0} eventId={1}", _1, _1);
			return;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null)
		{
			return;
		}
		bool flag = true;
		switch (configDataClimbTowerEventInfo.EventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			flag = _1.BattleEventResult.IsWin;
			_0024OPB(climbTowerGame, _1, _1.BattleEventResult);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (_1.TreasureCardDropEventResult.TreasureCardId > 0)
			{
				climbTowerGame.AddGameTreasureCard(_1.TreasureCardDropEventResult.TreasureCardId);
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			_0024pPB(climbTowerGame, configDataClimbTowerEventInfo, _1.ChooseEventResult);
			break;
		}
		if (flag)
		{
			climbTowerGame.OnCompletedWayPointEvent();
			m_dcBase._0024FVe(_1, _1, 1);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ClimbTowerEventCompleted, _1, _1));
			int currWayPointId = climbTowerGame.GetCurrWayPointId();
			bool flag2 = climbTowerGame.GetTowerConfig().EndPoint.Contains(currWayPointId);
			if (_1.NextFloorWayPointInitInfos != null)
			{
				climbTowerGame.SetNextFloorWayPointInitInfos(_1.NextFloorWayPointInitInfos);
			}
			if (_1.NewEventInfo != null)
			{
				_0024gQB("Post new Event, wayPointId={0} newEventId={1}", climbTowerGame.GetCurrWayPointId(), _1.NewEventInfo.EventId);
				climbTowerGame.SetCurrEventInfo(_1.NewEventInfo);
			}
			try
			{
				m_operateLog.OutputClimbTowerCompleteEventOperateLog(climbTowerGame, climbTowerGame.GetCurrWayPointId(), _1, _1);
			}
			catch (Exception ex)
			{
				_0024HQB("OutputClimbTowerCompleteEventOperateLog failed:" + ex);
			}
			if (flag2 && _1.NewEventInfo == null)
			{
				_0024UPB(climbTowerGame);
			}
		}
	}

	public bool _0024moD(int _1, int _1)
	{
		return m_dcBase._0024gVe(_1, _1) > 0;
	}

	public bool _0024MoD(int _1, out int _1)
	{
		_1 = 0;
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		if (!climbTowerGame.GetDeadCharIds().Any())
		{
			_1 = 10029;
			return false;
		}
		return true;
	}

	public void _0024noD(int _1, int _1)
	{
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_0024HQB("OnClimbTowerReviveCharacter tower null");
		}
		else
		{
			climbTowerGame.ReviveDeadCharId(_1, _1: true);
		}
	}

	public int _0024NoD(int _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo != null)
		{
			return configDataClimbTowerGameInfo.DailyChallengeCout - m_dcBase._0024hVe(_1);
		}
		return 0;
	}

	public int _0024ooD(int _1)
	{
		return m_dcBase._0024fVe(_1);
	}

	public bool _0024OoD(int _1, out int _1)
	{
		if (m_dcBase._0024sVe(_1))
		{
			_1 = 10054;
			return false;
		}
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(_1);
		if (configDataClimbTowerTalentInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (configDataClimbTowerTalentInfo.PreID != 0 && !m_dcBase._0024sVe(configDataClimbTowerTalentInfo.PreID))
		{
			_1 = 10052;
			return false;
		}
		if (m_dcBase._0024qVe() < configDataClimbTowerTalentInfo.UsedTalentPoints)
		{
			_1 = 10051;
			return false;
		}
		if (m_dcBase._0024OVe() < configDataClimbTowerTalentInfo.NeedTalentPoints)
		{
			_1 = 10053;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024poD(int _1)
	{
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(_1);
		if (configDataClimbTowerTalentInfo != null)
		{
			m_dcBase._0024SVe(configDataClimbTowerTalentInfo.PreID, _1);
			int needTalentPoints = configDataClimbTowerTalentInfo.NeedTalentPoints;
			m_dcBase._0024PVe(-needTalentPoints);
			m_dcBase._0024QVe(needTalentPoints);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, -needTalentPoints, m_dcBase._0024OVe(), GameFunctionType.GameFunctionType_ClimbTower, _1.ToString());
		}
	}

	protected void _0024mPB(int _1)
	{
		int num = m_dcBase._0024hVe(_1);
		if (num > 0)
		{
			_0024NPB(_1, -num);
		}
		_0024gQB("ClearClimbTowerDailyChallengeCount, towerId={0} dailyChallengeCount={1}", _1, num);
	}

	public void _0024PoD(int _1, int _1)
	{
		if (_1 >= 0)
		{
			int num = m_dcBase._0024hVe(_1);
			int num2 = _1 - num;
			m_dcBase._0024GVe(_1, num2);
		}
	}

	public bool _0024qoD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			_1 = 10005;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1) == null)
		{
			_1 = 4002;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null)
		{
			_1 = 4002;
			return false;
		}
		ClimbTowerEventInfo climbTowerEventInfo = new ClimbTowerEventInfo
		{
			EventId = _1,
			IsCompleted = false
		};
		if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop)
		{
			int num = ClimbTowerDifficultyHelper._0024KGb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardDropConfig.ProduceCount);
			for (int i = 0; i < num && i < configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.Count; i++)
			{
				int num2 = configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.get_Item(i);
				ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(num2);
				if (_0024RPB(climbTowerGame, configDataClimbTowerTreasureCardInfo, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num2);
				}
			}
		}
		else if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore)
		{
			int num3 = ClimbTowerDifficultyHelper._0024lGb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardStoreConfig.Count);
			for (int j = 0; j < num3 && j < configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.Count; j++)
			{
				int num4 = configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.get_Item(j);
				ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(num4);
				if (_0024RPB(climbTowerGame, configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num4);
				}
			}
		}
		climbTowerGame.OnEnterWayPoint(_1, climbTowerEventInfo);
		return true;
	}

	public bool _0024QoD(int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(_1) == null)
		{
			_1 = 4002;
			return false;
		}
		m_dcBase._0024EVe(_1, _1);
		_1 = 0;
		return true;
	}

	public void _0024roD(int _1)
	{
		m_dcBase._0024pVe(_1);
	}

	public void _0024RoD()
	{
		m_dcBase._0024tVe();
	}

	public bool _0024soD(int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = 4002;
			return false;
		}
		m_dcBase._0024oVe(_1, _1);
		_1 = 0;
		return true;
	}

	private IEnumerable<int> _0024MPB(int _1, int _1)
	{
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		IEnumerable<int> collection = _0024sPB(climbTowerGame, _1);
		list.AddRange(collection);
		collection = _0024SPB(_1);
		list.AddRange(collection);
		return list;
	}

	private void _0024nPB(int _1, ref List<int> _1, ref List<int> _1)
	{
		IClimbTowerGame climbTowerGame = _0024EoD(_1);
		if (climbTowerGame == null)
		{
			return;
		}
		foreach (int usedLimitator in climbTowerGame.GetUsedLimitators())
		{
			ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(usedLimitator);
			if (configDataClimbTowerLimitatorInfo != null)
			{
				switch (configDataClimbTowerLimitatorInfo.EffectType)
				{
				case ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Both:
					_1.Add(configDataClimbTowerLimitatorInfo.Param);
					_1.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				case ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Our:
					_1.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				default:
					_1.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				}
			}
		}
	}

	public void _0024NPB(int _1, int _1)
	{
		_0024gQB("AddClimbTowerDailyChallengeCount, towerId={0} count={1}", _1, _1);
		m_dcBase._0024GVe(_1, _1);
	}

	protected IStaticActor _0024oPB(int _1, int _1)
	{
		return StaticActor.Builder._0024OoB(_1, _1, StaticActorSourceFromType.ClimbTower);
	}

	protected void _0024OPB(IClimbTowerGame _1, int _1, ClimbTowerBattleEventResult _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		BattleRecord record = _1.Record;
		BattleResultStatInfo statInfo = _1.StatInfo;
		bool isWin = _1.IsWin;
		BattleStatisticsInfo battleStatisticsInfo = statInfo._0024MEb();
		ConfigDataClimbTowerBattleEventInfo battleConfig = configDataClimbTowerEventInfo.BattleConfig;
		int iD = battleConfig.ID;
		if (isWin)
		{
			m_compBasicCtxBase._0024bjD(battleConfig.PlayerExpReward, GameFunctionType.GameFunctionType_ClimbTower, iD.ToString());
			if (statInfo.m_deadAttackerCharIds.Count > 0)
			{
				_1.AddDeadCharIds(statInfo.m_deadAttackerCharIds);
			}
			_1.AddBattleCount();
			m_compBattleBase._0024Ckd(BattleType.BattleType_ClimbTower, record, battleStatisticsInfo);
		}
		if (_1.IsWin)
		{
			m_compBasicCtxBase._0024BjD(-battleConfig.EnergySuccess, GameFunctionType.GameFunctionType_ClimbTower, _1: true, iD.ToString());
		}
		m_compBattleBase._0024pJd();
		ClimbTowerFightOperateLogCustom climbTowerFightOperateLogCustom = new ClimbTowerFightOperateLogCustom();
		climbTowerFightOperateLogCustom.limiter.AddRange(_1.GetUsedLimitators());
		climbTowerFightOperateLogCustom.talent.AddRange(m_dcBase._0024RVe());
		string text = JsonConvert.SerializeObject(climbTowerFightOperateLogCustom);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, record.m_controlTypes.get_Item(0), isWin ? BattleResult.Win : BattleResult.Fail, record, battleStatisticsInfo, null, null, text);
	}

	protected void _0024pPB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerChooseEventResult _1)
	{
		int optionIndex = _1.OptionIndex;
		ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(_1.ChooseConfig.ChooseEffectList.get_Item(optionIndex));
		if (configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency)
		{
			_1.AddGameCurrencyCount((CurrencyType)configDataClimbTowerChooseEffectInfo.P1, -configDataClimbTowerChooseEffectInfo.P2);
		}
		else if (configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_ReviveCharacter)
		{
			_1.ReviveDeadCharId(_1.ReviveCharId, _1: false);
		}
	}

	protected void _0024PPB()
	{
		int num = m_dcBase._0024vve();
		if (num <= 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
		{
			_0024mPB(item);
		}
	}

	protected void _0024qPB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024rPB();
		}
	}

	protected void _0024QPB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024rPB();
		}
	}

	protected void _0024rPB()
	{
		int num = m_dcBase._0024vve();
		int num2 = _0024LPB();
		if (num == num2)
		{
			_0024hQB("activity match, can't reset climbtower data, activityId={0} currActivity={1}", num, num2);
			return;
		}
		if (num > 0)
		{
			ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num);
			if (configDataClimbTowerActivityInfo != null)
			{
				foreach (int mission in configDataClimbTowerActivityInfo.MissionList)
				{
					m_compMissionBase._0024uhe(mission);
				}
			}
			m_climbTowers.Clear();
			m_dcBase._0024wve();
		}
		m_dcBase._0024Vve(num2);
		if (num2 > 0)
		{
			foreach (int mission2 in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num2).MissionList)
			{
				if (!m_compMissionBase._0024TXD(mission2, out var _, out var _2))
				{
					_0024hQB("AcceptMission failed, missionId={0} errCode={1}", mission2, _2);
				}
			}
		}
		_0024gQB("ResetClimbTowerActivityData, oldActivityId={0} currActivityId={1}", num, num2);
	}

	protected bool _0024RPB(IClimbTowerGame _1, ConfigDataClimbTowerTreasureCardInfo _1, out int _1)
	{
		int iD = _1.ID;
		if (!_0024eoD(iD))
		{
			_1 = 10014;
			return false;
		}
		if (!_1.CanGetTreasureCard(_1, out _1))
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024SoD(IClimbTowerGame _1)
	{
	}

	protected virtual void _0024toD(IClimbTowerGame _1)
	{
	}

	protected virtual void _0024ToD(int _1)
	{
	}

	protected IEnumerable<int> _0024sPB(IClimbTowerGame _1, int _1)
	{
		int difficulty = _1.GetDifficulty();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(difficulty);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!configDataClimbTowerDifficultyInfo.m_battleLevel2Triggers.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value;
	}

	protected IEnumerable<int> _0024SPB(int _1)
	{
		List<ConfigDataClimbTowerTalentInfo> talentByType = ConfigDataClimbTowerTalentInfo.GetTalentByType(ClimbTowerTalentType.ClimbTowerTalentType_Trigger);
		if (talentByType == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataClimbTowerTalentInfo item in talentByType)
		{
			if (m_dcBase._0024sVe(item.ID) && item.m_battleLevel2Triggers.TryGetValue(_1, out var value))
			{
				list.AddRange(value);
			}
		}
		return list;
	}

	protected bool _0024tPB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		_1 = 0;
		if (_1.ChooseEventParam == null)
		{
			_1 = -33;
			return false;
		}
		if (_1.ChooseConfig == null)
		{
			_1 = 10004;
			return false;
		}
		int optionIndex = _1.ChooseEventParam.OptionIndex;
		if (optionIndex < 0 || optionIndex >= _1.ChooseConfig.ChooseEffectList.Count)
		{
			_1 = -33;
			return false;
		}
		int num = _1.ChooseConfig.ChooseEffectList.get_Item(optionIndex);
		ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(num);
		if (configDataClimbTowerChooseEffectInfo == null)
		{
			_1 = 10004;
			return false;
		}
		if (configDataClimbTowerChooseEffectInfo.PreEventId != 0 && !_1.IsEventCompleted(configDataClimbTowerChooseEffectInfo.PreEventId))
		{
			_1 = 10059;
			return false;
		}
		switch (configDataClimbTowerChooseEffectInfo.Type)
		{
		case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency:
			if (_1.GetGameCurrencyCount((CurrencyType)configDataClimbTowerChooseEffectInfo.P1) < configDataClimbTowerChooseEffectInfo.P2)
			{
				_1 = 10018;
				return false;
			}
			break;
		case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_ReviveCharacter:
			if (!_1.GetDeadCharIds().Any())
			{
				_1 = 10028;
				return false;
			}
			break;
		}
		return true;
	}

	protected bool _0024TPB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		_1 = 0;
		if (_1.BattleEventParam == null)
		{
			_1 = -33;
			return false;
		}
		if (_1.BattleConfig == null)
		{
			_1 = 10004;
			return false;
		}
		if (_1.BattleEventParam.BattleReport == null || _1.BattleEventParam.StatisticsInfo == null)
		{
			_1 = -33;
			return false;
		}
		int difficulty = _1.GetDifficulty();
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(difficulty) == null)
		{
			_1 = 10004;
			return false;
		}
		return true;
	}

	protected void _0024uPB(IClimbTowerGame _1)
	{
		m_dcBase._0024Xve(_1.GetTowerId());
		m_climbTowers.Remove(_1);
	}

	protected void _0024UPB(IClimbTowerGame _1)
	{
		_0024gQB("OnClimbTowerGameFinish, towerId={0}", _1.GetTowerId());
		_0024vPB(_1);
		_1.UpdateUnlockedDifficulty();
		m_dcBase._0024NVe(_1.GetTowerId());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ClimbTowerFinish, 3);
		objectGameEvent._0024chb(0, _1.GetTowerId());
		objectGameEvent._0024chb(1, new List<int>(_1.GetFormationCharIds()));
		objectGameEvent._0024chb(2, _1.GetDifficulty());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		_0024uPB(_1);
	}

	private void _0024vPB(IClimbTowerGame _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ClimbTowerTotalTalentPoints;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024rVe();
		if (num >= configDataConfigableConstInt)
		{
			return;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_ClimbTowerBattleGotTalentPoints;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (configDataConfigableConstInt2 <= 0)
		{
			return;
		}
		int battleCount = _1.GetBattleCount();
		if (battleCount > 0)
		{
			double num2 = 0.0;
			int difficulty = _1.GetDifficulty();
			ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(difficulty);
			if (configDataClimbTowerDifficultyInfo != null)
			{
				num2 = configDataClimbTowerDifficultyInfo.TalentPointAddition;
			}
			int num3 = (int)Math.Floor((double)(battleCount * configDataConfigableConstInt2) * (1.0 + num2 / 10000.0));
			if (num + num3 > configDataConfigableConstInt)
			{
				num3 = configDataConfigableConstInt - num;
			}
			m_dcBase._0024PVe(num3);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, num3, m_dcBase._0024OVe(), GameFunctionType.GameFunctionType_ClimbTower, null);
		}
	}

	private IEnumerable<BattleType> _0024uoD()
	{
		return new List<BattleType> { BattleType.BattleType_ClimbTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uoD
		return this._0024uoD();
	}

	private bool _0024UoD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UoD
		return this._0024UoD(_1, out _1);
	}

	private IEnumerable<int> _0024voD(BattleType _1)
	{
		m_compBattleBase._0024IJd(0);
		m_compBattleBase._0024IJd(1);
		int num = m_compBattleBase._0024IJd(2);
		return _0024EoD(num)?.GetDeadCharIds();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $voD
		return this._0024voD(_1);
	}

	private BattleBase _0024VoD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VoD
		return this._0024VoD(_1, _1);
	}

	private void _0024woD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $woD
		this._0024woD(_1);
	}

	private void _0024WoD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WoD
		this._0024WoD(_1, out _1);
	}

	private BattleCamp _0024xoD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xoD
		return this._0024xoD(_1);
	}

	private bool _0024XoD(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XoD
		return this._0024XoD(_1);
	}

	private bool _0024yoD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		m_compBattleBase._0024IJd(0);
		int num = m_compBattleBase._0024IJd(2);
		IClimbTowerGame climbTowerGame = _0024EoD(num);
		foreach (PlayerTeamBattleFormationInfo.Item item in _1)
		{
			IStaticActor staticActor = climbTowerGame.GetStaticActor(item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				_1 = 10024;
				return false;
			}
			if (climbTowerGame.GetDeadCharIds().Contains(item.m_charIntanceInfo.m_charId))
			{
				_1 = 10024;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024hQB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024ojD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yoD
		return this._0024yoD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024YoD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YoD
		this._0024YoD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024zoD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zoD
		this._0024zoD(_1, ref _1, ref _1, _1);
	}

	private void _0024ZoD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null)
		{
			List<ParticularBufInfo> list = _0024lPB();
			if (list != null && list.Count > 0)
			{
				_1.AddRange(list);
			}
		}
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZoD
		this._0024ZoD(_1, _1, ref _1, ref _1);
	}

	private void _0024aOD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(2);
		_0024nPB(num, ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aOD
		this._0024aOD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024AOD(BattleType _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array == null || array.Length < 3)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		int num = array[2];
		int num2 = array[0];
		return _0024MPB(num, num2);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AOD
		return this._0024AOD(_1);
	}
}

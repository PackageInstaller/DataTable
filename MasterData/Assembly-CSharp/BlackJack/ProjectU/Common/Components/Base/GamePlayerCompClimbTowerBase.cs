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
		private List<int> _0024hhb;

		[CompilerGenerated]
		private List<int> _0024Hhb;

		public List<int> limiter
		{
			[CompilerGenerated]
			get
			{
				return _0024hhb;
			}
			[CompilerGenerated]
			set
			{
				_0024hhb = value;
			}
		}

		public List<int> talent
		{
			[CompilerGenerated]
			get
			{
				return _0024Hhb;
			}
			[CompilerGenerated]
			set
			{
				_0024Hhb = value;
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
		m_dcBase = _0024kPB()._0024SLd();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024wOB();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024wOB();
			}
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			int num = m_dcBase._0024bpe();
			if (num > 0)
			{
				foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
				{
					_0024rOB(item);
				}
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		if (_0024QOB() != 0)
		{
			_0024OOB();
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	private void _0024OOB()
	{
		m_climbTowers.Clear();
		List<int> list = new List<int>();
		foreach (ClimbTowerSingleGameInfo item in m_dcBase._0024Cpe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(item.TowerId) == null)
			{
				_0024MPB("invalid towerid={0}", item.TowerId);
				list.Add(item.TowerId);
				continue;
			}
			IClimbTowerGame climbTowerGame = _0024pOB(item);
			if (climbTowerGame != null)
			{
				m_climbTowers.Add(climbTowerGame);
			}
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024Dpe(item2);
		}
	}

	protected IClimbTowerGame _0024pOB(ClimbTowerSingleGameInfo _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1.TowerId);
		IClimbTowerGame climbTowerGame = new ClimbTowerGame(_1.TowerId, m_dcBase);
		_0024lPB("BuildClimbTowerGame, TowerId={0} PlayType={1}", _1.TowerId, configDataClimbTowerGameInfo.PlayType);
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(configDataClimbTowerGameInfo.ActorPool);
		if (configDataStaticActorPoolInfo != null)
		{
			foreach (int formationCharId in _1.FormationCharIds)
			{
				IStaticActor staticActor = _0024tOB(formationCharId, configDataStaticActorPoolInfo.Param1);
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

	public IEnumerable<int> _0024NID()
	{
		int num = _0024QOB();
		if (num == 0)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataClimbTowerTreasureCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTreasureCardInfo())
		{
			if (item.Value.ActivityId == num && _0024POB(item.Value))
			{
				yield return item.Key;
			}
		}
	}

	private bool _0024POB(ConfigDataClimbTowerTreasureCardInfo _1)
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
				if (!_0024wID(configDataClimbTowerTreasureCardUnlockCondInfo.P1, configDataClimbTowerTreasureCardUnlockCondInfo.P2))
				{
					return false;
				}
				break;
			case ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_TalentUnlocked:
				if (!m_dcBase._0024ype(configDataClimbTowerTreasureCardUnlockCondInfo.P1))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public bool _0024oID(int _1)
	{
		foreach (int item in _0024NID())
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	private List<ParticularBufInfo> _0024qOB()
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

	public IClimbTowerGame _0024OID(int _1)
	{
		return m_climbTowers.Find((IClimbTowerGame climbTowerGame) => climbTowerGame.GetTowerId() == _1);
	}

	public IEnumerable<IClimbTowerGame> _0024pID()
	{
		return m_climbTowers;
	}

	public bool _0024PID(int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024BTD())
		{
			if (item._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower && item._0024hCe(dateTime))
			{
				int p = item._0024ECe().OperationalActivityParms.get_Item(0).P1;
				ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(p);
				if (configDataClimbTowerActivityInfo != null && configDataClimbTowerActivityInfo.TowerID.Contains(_1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int _0024QOB()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024BTD())
		{
			if (item._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				return item._0024ECe().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return 0;
	}

	public bool _0024qID(int _1, List<int> _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024PID(_1))
		{
			_1 = 10020;
			return false;
		}
		if (_0024OID(_1) != null)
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
		int num = m_dcBase._0024tpe(_1);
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
		if (_0024XID(_1) <= 0)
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
		if (_0024yID(_1) < _1)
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

	public void _0024QID(ClimbTowerSingleGameInfo _1)
	{
		m_dcBase._0024dpe(_1);
		IClimbTowerGame climbTowerGame = _0024pOB(_1);
		m_climbTowers.Add(climbTowerGame);
		_0024CjD(climbTowerGame);
		_0024djD(climbTowerGame);
		_0024DjD(climbTowerGame.GetTowerId());
		_0024SOB(climbTowerGame.GetTowerId(), 1);
		_0024lPB("OnStartTowerGame, TowerId={0}", climbTowerGame.GetTowerId());
	}

	public bool _0024rID(int _1, out int _1)
	{
		_1 = 0;
		if (_0024OID(_1) == null)
		{
			_1 = 10005;
			return false;
		}
		return true;
	}

	public void _0024RID(int _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame == null)
		{
			_0024MPB("OnQuitClimbTowerGame, tower not found, id={0}", _1);
			return;
		}
		_0024apB(climbTowerGame);
		_0024zOB(climbTowerGame);
		_0024lPB("QuitClimbTowerGame, towerId={0}", _1);
	}

	public bool _0024sID(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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
		if (!_0024PID(_1))
		{
			_1 = 10020;
			return false;
		}
		if (!m_compBasicCtxBase._0024bDD(configDataClimbTowerWayPointInfo.Energy))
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

	public void _0024SID(int _1, int _1, ClimbTowerEventInfo _1)
	{
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1);
		_0024OID(_1).OnEnterWayPoint(_1, _1);
		m_compBasicCtxBase._0024deD(-configDataClimbTowerWayPointInfo.Energy, GameFunctionType.GameFunctionType_ClimbTower, _1: true, _1.ToString());
		_0024lPB("OnEnterTowerWayPoint, towerId={0} moveWayPointId={1} eventId={2}", _1, _1, _1.EventId);
	}

	public bool _0024tID(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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
		if (battleConfig.EnergySuccess > 0 && !m_compBasicCtxBase._0024bDD(battleConfig.EnergySuccess))
		{
			_1 = 10011;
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
		return true;
	}

	public void _0024TID(int _1, int _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		int battleSceneId = configDataClimbTowerEventInfo.BattleConfig.BattleSceneId;
		int iD = configDataClimbTowerEventInfo.BattleConfig.ID;
		m_compBattleBase._0024Hfd(BattleType.BattleType_ClimbTower, iD, battleSceneId, _1, _1);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		_0024lPB("OnClimbTowerBattleStart, towerId={0} eventId={1} battleLevelId={2} battleSceneId={3}", _1, _1, iD, battleSceneId);
	}

	public bool _0024uID(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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
		if (!_0024WOB(climbTowerGame, treasureCardConfig, out _1))
		{
			return false;
		}
		int num = ClimbTowerDifficultyHelper._0024jGb(climbTowerGame.GetDifficulty(), _1, configDataClimbTowerTreasureCardItemInfo.NormalPrice);
		if (climbTowerGame.GetGameCurrencyCount(configDataClimbTowerTreasureCardItemInfo.CurrencyType) < num)
		{
			_1 = 10016;
			return false;
		}
		return true;
	}

	public void _0024UID(int _1, int _1, int _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.TreasureCardStoreConfig != null)
		{
			ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(_1);
			if (configDataClimbTowerTreasureCardItemInfo != null && configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig != null)
			{
				_0024OID(_1)?.OnBuyTreasureCardStoreItem(_1);
			}
		}
	}

	public bool _0024vID(int _1, int _1, out int _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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

	public bool _0024VID(int _1, int _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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
			if (!_0024YOB(climbTowerGame, configDataClimbTowerEventInfo, _1, out _1))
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
			if (!_0024yOB(climbTowerGame, configDataClimbTowerEventInfo, _1, out _1))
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

	public virtual void _0024Kqd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame == null)
		{
			_0024MPB("GetClimbTowerGame failed, towerId={0} eventId={1}", _1, _1);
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
			_0024TOB(climbTowerGame, _1, _1.BattleEventResult);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (_1.TreasureCardDropEventResult.TreasureCardId > 0)
			{
				climbTowerGame.AddGameTreasureCard(_1.TreasureCardDropEventResult.TreasureCardId);
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			_0024uOB(climbTowerGame, configDataClimbTowerEventInfo, _1.ChooseEventResult);
			break;
		}
		if (flag)
		{
			climbTowerGame.OnCompletedWayPointEvent();
			m_dcBase._0024Lpe(_1, _1, 1);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ClimbTowerEventCompleted, _1, _1));
			int currWayPointId = climbTowerGame.GetCurrWayPointId();
			bool flag2 = climbTowerGame.GetTowerConfig().EndPoint.Contains(currWayPointId);
			if (_1.NextFloorWayPointInitInfos != null)
			{
				climbTowerGame.SetNextFloorWayPointInitInfos(_1.NextFloorWayPointInitInfos);
			}
			if (_1.NewEventInfo != null)
			{
				_0024lPB("Post new Event, wayPointId={0} newEventId={1}", climbTowerGame.GetCurrWayPointId(), _1.NewEventInfo.EventId);
				climbTowerGame.SetCurrEventInfo(_1.NewEventInfo);
			}
			try
			{
				m_operateLog.OutputClimbTowerCompleteEventOperateLog(climbTowerGame, climbTowerGame.GetCurrWayPointId(), _1, _1);
			}
			catch (Exception ex)
			{
				_0024MPB("OutputClimbTowerCompleteEventOperateLog failed:" + ex);
			}
			if (flag2 && _1.NewEventInfo == null)
			{
				_0024ZOB(climbTowerGame);
			}
		}
	}

	public bool _0024wID(int _1, int _1)
	{
		return m_dcBase._0024mpe(_1, _1) > 0;
	}

	public bool _0024WID(int _1, out int _1)
	{
		_1 = 0;
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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

	public void _0024xID(int _1, int _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame == null)
		{
			_0024MPB("OnClimbTowerReviveCharacter tower null");
		}
		else
		{
			climbTowerGame.ReviveDeadCharId(_1, _1: true);
		}
	}

	public int _0024XID(int _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo != null)
		{
			return configDataClimbTowerGameInfo.DailyChallengeCout - m_dcBase._0024npe(_1);
		}
		return 0;
	}

	public int _0024yID(int _1)
	{
		return m_dcBase._0024lpe(_1);
	}

	public bool _0024YID(int _1, out int _1)
	{
		if (m_dcBase._0024ype(_1))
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
		if (configDataClimbTowerTalentInfo.PreID != 0 && !m_dcBase._0024ype(configDataClimbTowerTalentInfo.PreID))
		{
			_1 = 10052;
			return false;
		}
		if (m_dcBase._0024wpe() < configDataClimbTowerTalentInfo.UsedTalentPoints)
		{
			_1 = 10051;
			return false;
		}
		if (m_dcBase._0024Upe() < configDataClimbTowerTalentInfo.NeedTalentPoints)
		{
			_1 = 10053;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024zID(int _1)
	{
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(_1);
		if (configDataClimbTowerTalentInfo != null)
		{
			m_dcBase._0024Ype(configDataClimbTowerTalentInfo.PreID, _1);
			int needTalentPoints = configDataClimbTowerTalentInfo.NeedTalentPoints;
			m_dcBase._0024Vpe(-needTalentPoints);
			m_dcBase._0024Wpe(needTalentPoints);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, -needTalentPoints, m_dcBase._0024Upe(), GameFunctionType.GameFunctionType_ClimbTower, _1.ToString());
		}
	}

	protected void _0024rOB(int _1)
	{
		int num = m_dcBase._0024npe(_1);
		if (num > 0)
		{
			_0024SOB(_1, -num);
		}
		_0024lPB("ClearClimbTowerDailyChallengeCount, towerId={0} dailyChallengeCount={1}", _1, num);
	}

	public void _0024ZID(int _1, int _1)
	{
		if (_1 >= 0)
		{
			int num = m_dcBase._0024npe(_1);
			int num2 = _1 - num;
			m_dcBase._0024Mpe(_1, num2);
		}
	}

	public bool _0024ajD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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
			int num = ClimbTowerDifficultyHelper._0024iGb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardDropConfig.ProduceCount);
			for (int i = 0; i < num && i < configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.Count; i++)
			{
				int num2 = configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.get_Item(i);
				ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(num2);
				if (_0024WOB(climbTowerGame, configDataClimbTowerTreasureCardInfo, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num2);
				}
			}
		}
		else if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore)
		{
			int num3 = ClimbTowerDifficultyHelper._0024IGb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardStoreConfig.Count);
			for (int j = 0; j < num3 && j < configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.Count; j++)
			{
				int num4 = configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.get_Item(j);
				ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(num4);
				if (_0024WOB(climbTowerGame, configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num4);
				}
			}
		}
		climbTowerGame.OnEnterWayPoint(_1, climbTowerEventInfo);
		return true;
	}

	public bool _0024AjD(int _1, int _1, out int _1)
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
		m_dcBase._0024Kpe(_1, _1);
		_1 = 0;
		return true;
	}

	public void _0024bjD(int _1)
	{
		m_dcBase._0024vpe(_1);
	}

	public void _0024BjD()
	{
		m_dcBase._0024zpe();
	}

	public bool _0024cjD(int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1) == null)
		{
			_1 = 4002;
			return false;
		}
		m_dcBase._0024upe(_1, _1);
		_1 = 0;
		return true;
	}

	private IEnumerable<int> _0024ROB(int _1, int _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		IEnumerable<int> collection = _0024xOB(climbTowerGame, _1);
		list.AddRange(collection);
		collection = _0024XOB(_1);
		list.AddRange(collection);
		return list;
	}

	private void _0024sOB(int _1, ref List<int> _1, ref List<int> _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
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

	public void _0024SOB(int _1, int _1)
	{
		_0024lPB("AddClimbTowerDailyChallengeCount, towerId={0} count={1}", _1, _1);
		m_dcBase._0024Mpe(_1, _1);
	}

	protected IStaticActor _0024tOB(int _1, int _1)
	{
		return StaticActor.Builder._0024TnB(_1, _1, StaticActorSourceFromType.ClimbTower);
	}

	protected void _0024TOB(IClimbTowerGame _1, int _1, ClimbTowerBattleEventResult _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		BattleRecord record = _1.Record;
		BattleResultStatInfo statInfo = _1.StatInfo;
		bool isWin = _1.IsWin;
		BattleStatisticsInfo battleStatisticsInfo = statInfo._0024lEb();
		ConfigDataClimbTowerBattleEventInfo battleConfig = configDataClimbTowerEventInfo.BattleConfig;
		int iD = battleConfig.ID;
		if (isWin)
		{
			m_compBasicCtxBase._0024CeD(battleConfig.PlayerExpReward, GameFunctionType.GameFunctionType_ClimbTower, iD.ToString());
			if (statInfo.m_deadAttackerCharIds.Count > 0)
			{
				_1.AddDeadCharIds(statInfo.m_deadAttackerCharIds);
			}
			_1.AddBattleCount();
			m_compBattleBase._0024aFd(BattleType.BattleType_ClimbTower, record, battleStatisticsInfo);
		}
		if (_1.IsWin)
		{
			m_compBasicCtxBase._0024deD(-battleConfig.EnergySuccess, GameFunctionType.GameFunctionType_ClimbTower, _1: true, iD.ToString());
		}
		m_compBattleBase._0024nfd();
		ClimbTowerFightOperateLogCustom climbTowerFightOperateLogCustom = new ClimbTowerFightOperateLogCustom();
		climbTowerFightOperateLogCustom.limiter.AddRange(_1.GetUsedLimitators());
		climbTowerFightOperateLogCustom.talent.AddRange(m_dcBase._0024Xpe());
		string text = JsonConvert.SerializeObject(climbTowerFightOperateLogCustom);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, record.m_controlTypes.get_Item(0), isWin ? BattleResult.Win : BattleResult.Fail, record, battleStatisticsInfo, null, null, text);
	}

	protected void _0024uOB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerChooseEventResult _1)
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

	protected void _0024UOB()
	{
		int num = m_dcBase._0024bpe();
		if (num <= 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
		{
			_0024rOB(item);
		}
	}

	protected void _0024vOB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024wOB();
		}
	}

	protected void _0024VOB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024wOB();
		}
	}

	protected void _0024wOB()
	{
		int num = m_dcBase._0024bpe();
		int num2 = _0024QOB();
		if (num == num2)
		{
			_0024mPB("activity match, can't reset climbtower data, activityId={0} currActivity={1}", num, num2);
			return;
		}
		if (num > 0)
		{
			ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num);
			if (configDataClimbTowerActivityInfo != null)
			{
				foreach (int mission in configDataClimbTowerActivityInfo.MissionList)
				{
					m_compMissionBase._0024ibe(mission);
				}
			}
			m_climbTowers.Clear();
			m_dcBase._0024cpe();
		}
		m_dcBase._0024Bpe(num2);
		if (num2 > 0)
		{
			foreach (int mission2 in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num2).MissionList)
			{
				if (!m_compMissionBase._0024cSD(mission2, out var _, out var _2))
				{
					_0024mPB("AcceptMission failed, missionId={0} errCode={1}", mission2, _2);
				}
			}
		}
		_0024lPB("ResetClimbTowerActivityData, oldActivityId={0} currActivityId={1}", num, num2);
	}

	protected bool _0024WOB(IClimbTowerGame _1, ConfigDataClimbTowerTreasureCardInfo _1, out int _1)
	{
		int iD = _1.ID;
		if (!_0024oID(iD))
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

	protected virtual void _0024CjD(IClimbTowerGame _1)
	{
	}

	protected virtual void _0024djD(IClimbTowerGame _1)
	{
	}

	protected virtual void _0024DjD(int _1)
	{
	}

	protected IEnumerable<int> _0024xOB(IClimbTowerGame _1, int _1)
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

	protected IEnumerable<int> _0024XOB(int _1)
	{
		List<ConfigDataClimbTowerTalentInfo> talentByType = ConfigDataClimbTowerTalentInfo.GetTalentByType(ClimbTowerTalentType.ClimbTowerTalentType_Trigger);
		if (talentByType == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataClimbTowerTalentInfo item in talentByType)
		{
			if (m_dcBase._0024ype(item.ID) && item.m_battleLevel2Triggers.TryGetValue(_1, out var value))
			{
				list.AddRange(value);
			}
		}
		return list;
	}

	protected bool _0024yOB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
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

	protected bool _0024YOB(IClimbTowerGame _1, ConfigDataClimbTowerEventInfo _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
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

	protected void _0024zOB(IClimbTowerGame _1)
	{
		m_dcBase._0024Dpe(_1.GetTowerId());
		m_climbTowers.Remove(_1);
	}

	protected void _0024ZOB(IClimbTowerGame _1)
	{
		_0024lPB("OnClimbTowerGameFinish, towerId={0}", _1.GetTowerId());
		_0024apB(_1);
		_1.UpdateUnlockedDifficulty();
		m_dcBase._0024Tpe(_1.GetTowerId());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ClimbTowerFinish, 3);
		objectGameEvent._0024ZGb(0, _1.GetTowerId());
		objectGameEvent._0024ZGb(1, new List<int>(_1.GetFormationCharIds()));
		objectGameEvent._0024ZGb(2, _1.GetDifficulty());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		_0024zOB(_1);
	}

	private void _0024apB(IClimbTowerGame _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ClimbTowerTotalTalentPoints;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024xpe();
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
			m_dcBase._0024Vpe(num3);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, num3, m_dcBase._0024Upe(), GameFunctionType.GameFunctionType_ClimbTower, null);
		}
	}

	private IEnumerable<BattleType> _0024ejD()
	{
		return new List<BattleType> { BattleType.BattleType_ClimbTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ejD
		return this._0024ejD();
	}

	private bool _0024EjD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EjD
		return this._0024EjD(_1, out _1);
	}

	private IEnumerable<int> _0024fjD(BattleType _1)
	{
		m_compBattleBase._0024Gfd(0);
		m_compBattleBase._0024Gfd(1);
		int num = m_compBattleBase._0024Gfd(2);
		return _0024OID(num)?.GetDeadCharIds();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fjD
		return this._0024fjD(_1);
	}

	private BattleBase _0024FjD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FjD
		return this._0024FjD(_1, _1);
	}

	private void _0024gjD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gjD
		this._0024gjD(_1);
	}

	private void _0024GjD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GjD
		this._0024GjD(_1, out _1);
	}

	private BattleCamp _0024hjD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hjD
		return this._0024hjD(_1);
	}

	private bool _0024HjD(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HjD
		return this._0024HjD(_1);
	}

	private bool _0024ijD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		m_compBattleBase._0024Gfd(0);
		int num = m_compBattleBase._0024Gfd(2);
		IClimbTowerGame climbTowerGame = _0024OID(num);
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
			CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024mPB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024PeD(), charInstanceInfo.m_charId);
				_1 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ijD
		return this._0024ijD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024IjD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IjD
		this._0024IjD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024jjD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jjD
		this._0024jjD(_1, ref _1, ref _1, _1);
	}

	private void _0024JjD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null)
		{
			List<ParticularBufInfo> list = _0024qOB();
			if (list != null && list.Count > 0)
			{
				_1.AddRange(list);
			}
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JjD
		this._0024JjD(_1, _1, ref _1, ref _1);
	}

	private void _0024kjD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(2);
		_0024sOB(num, ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kjD
		this._0024kjD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024KjD(BattleType _1)
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array == null || array.Length < 3)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		int num = array[2];
		int num2 = array[0];
		return _0024ROB(num, num2);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KjD
		return this._0024KjD(_1);
	}
}

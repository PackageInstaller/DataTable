using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompClimbTowerBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompClimbTowerBase, IGamePlayerComp, IGamePlayerClimbTowerBase, ICustomizedProviderForBattle
{
	private class ClimbTowerFightOperateLogCustom
	{
		[CompilerGenerated]
		private List<int> _0024EJb;

		[CompilerGenerated]
		private List<int> _0024fJb;

		public List<int> limiter
		{
			[CompilerGenerated]
			get
			{
				return _0024EJb;
			}
			[CompilerGenerated]
			set
			{
				_0024EJb = value;
			}
		}

		public List<int> talent
		{
			[CompilerGenerated]
			get
			{
				return _0024fJb;
			}
			[CompilerGenerated]
			set
			{
				_0024fJb = value;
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
		m_dcBase = _0024NrB()._0024Xrd();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024ZqB();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				_0024ZqB();
			}
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			int num = m_dcBase._0024kWe();
			if (num > 0)
			{
				foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
				{
					_0024UqB(item);
				}
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		if (_0024uqB() != 0)
		{
			_0024sqB();
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	private void _0024sqB()
	{
		m_climbTowers.Clear();
		List<int> list = new List<int>();
		foreach (ClimbTowerSingleGameInfo item in m_dcBase._0024LWe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(item.TowerId) == null)
			{
				_0024qrB("invalid towerid={0}", item.TowerId);
				list.Add(item.TowerId);
				continue;
			}
			IClimbTowerGame climbTowerGame = _0024SqB(item);
			if (climbTowerGame != null)
			{
				m_climbTowers.Add(climbTowerGame);
			}
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024MWe(item2);
		}
	}

	protected IClimbTowerGame _0024SqB(ClimbTowerSingleGameInfo p1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1.TowerId);
		IClimbTowerGame climbTowerGame = new ClimbTowerGame(p1.TowerId, m_dcBase);
		_0024OrB("BuildClimbTowerGame, TowerId={0} PlayType={1}", p1.TowerId, configDataClimbTowerGameInfo.PlayType);
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(configDataClimbTowerGameInfo.ActorPool);
		if (configDataStaticActorPoolInfo != null)
		{
			foreach (int formationCharId in p1.FormationCharIds)
			{
				IStaticActor staticActor = _0024WqB(formationCharId, configDataStaticActorPoolInfo.Param1);
				if (staticActor != null)
				{
					climbTowerGame.AddStaticActor(staticActor);
				}
			}
		}
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in p1.TreasureCardInfos)
		{
			climbTowerGame.OnAddGameTreasureCard(treasureCardInfo.TreasureId, treasureCardInfo.TreasureCount);
		}
		return climbTowerGame;
	}

	public IEnumerable<int> _0024FpD()
	{
		int num = _0024uqB();
		if (num == 0)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataClimbTowerTreasureCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataClimbTowerTreasureCardInfo())
		{
			if (item.Value.ActivityId == num && _0024tqB(item.Value))
			{
				yield return item.Key;
			}
		}
	}

	private bool _0024tqB(ConfigDataClimbTowerTreasureCardInfo p1)
	{
		if (p1.UnlockConds.Count == 0)
		{
			return true;
		}
		foreach (int unlockCond in p1.UnlockConds)
		{
			ConfigDataClimbTowerTreasureCardUnlockCondInfo configDataClimbTowerTreasureCardUnlockCondInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardUnlockCondInfo(unlockCond);
			if (configDataClimbTowerTreasureCardUnlockCondInfo == null)
			{
				return false;
			}
			switch (configDataClimbTowerTreasureCardUnlockCondInfo.UnlockCondType)
			{
			case ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_ClimbTowerCompleted:
				if (!_0024opD(configDataClimbTowerTreasureCardUnlockCondInfo.P1, configDataClimbTowerTreasureCardUnlockCondInfo.P2))
				{
					return false;
				}
				break;
			case ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_TalentUnlocked:
				if (!m_dcBase._0024hxe(configDataClimbTowerTreasureCardUnlockCondInfo.P1))
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public bool _0024gpD(int p1)
	{
		foreach (int item in _0024FpD())
		{
			if (item == p1)
			{
				return true;
			}
		}
		return false;
	}

	private List<ParticularBufInfo> _0024TqB()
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

	public IClimbTowerGame _0024GpD(int p1)
	{
		return m_climbTowers.Find((IClimbTowerGame climbTowerGame) => climbTowerGame.GetTowerId() == p1);
	}

	public IEnumerable<IClimbTowerGame> _0024hpD()
	{
		return m_climbTowers;
	}

	public bool _0024HpD(int p1)
	{
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024vZD())
		{
			if (item._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower && item._0024ike(p2))
			{
				int p3 = item._0024Fke().OperationalActivityParms.get_Item(0).P1;
				ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(p3);
				if (configDataClimbTowerActivityInfo != null && configDataClimbTowerActivityInfo.TowerID.Contains(p1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int _0024uqB()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024vZD())
		{
			if (item._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower)
			{
				return item._0024Fke().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return 0;
	}

	public bool _0024ipD(int p1, List<int> p2, int p3, List<int> p4, out int p5)
	{
		p5 = 0;
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo == null)
		{
			p5 = -33;
			return false;
		}
		if (!_0024HpD(p1))
		{
			p5 = 10020;
			return false;
		}
		if (_0024GpD(p1) != null)
		{
			p5 = 10003;
			return false;
		}
		int actorPool = configDataClimbTowerGameInfo.ActorPool;
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool);
		if (configDataStaticActorPoolInfo == null || configDataStaticActorPoolInfo.PoolType != StaticActorPoolType.StaticActorPoolType_ClimbTower)
		{
			p5 = 10004;
			return false;
		}
		if (p2.Count == 0 || p2.Count > configDataClimbTowerGameInfo.ActorNumber)
		{
			p5 = 10024;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p5 = 1088;
			return false;
		}
		int num = m_dcBase._0024cxe(p1);
		foreach (int charId in p2)
		{
			if (!configDataStaticActorPoolInfo.FilterParams.Contains(charId))
			{
				p5 = 10024;
				return false;
			}
			ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition = configDataClimbTowerGameInfo.ActorUnlockCondition.Find((ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition2) => climbTowerActorUnlockCondition2.ActorId == charId);
			if (climbTowerActorUnlockCondition != null && climbTowerActorUnlockCondition.FinishCount > num)
			{
				p5 = 10060;
				return false;
			}
		}
		if (_0024PpD(p1) <= 0)
		{
			p5 = 10030;
			return false;
		}
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(p3);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			p5 = -33;
			return false;
		}
		if (_0024qpD(p1) < p3)
		{
			p5 = 10050;
			return false;
		}
		if (p4 == null || p4.Count == 0)
		{
			return true;
		}
		if (!configDataClimbTowerDifficultyInfo.OpenLimitator)
		{
			p5 = 10055;
			return false;
		}
		ConfigableConstId p6 = ConfigableConstId.ConfigableConstId_ClimbTowerMaxLimitatorsCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p6);
		if (p4.Count > configDataConfigableConstInt)
		{
			p5 = 10056;
			return false;
		}
		if (p4.Distinct().Count() != p4.Count)
		{
			p5 = 10057;
			return false;
		}
		foreach (int item in p4)
		{
			if (!configDataClimbTowerGameInfo.Limitators.Contains(item))
			{
				p5 = 10058;
				return false;
			}
		}
		return true;
	}

	public void _0024IpD(ClimbTowerSingleGameInfo p1)
	{
		m_dcBase._0024mWe(p1);
		IClimbTowerGame climbTowerGame = _0024SqB(p1);
		m_climbTowers.Add(climbTowerGame);
		_0024UpD(climbTowerGame);
		_0024vpD(climbTowerGame);
		_0024VpD(climbTowerGame.GetTowerId());
		_0024wqB(climbTowerGame.GetTowerId(), 1);
		_0024OrB("OnStartTowerGame, TowerId={0}", climbTowerGame.GetTowerId());
	}

	public bool _0024jpD(int p1, out int p2)
	{
		p2 = 0;
		if (_0024GpD(p1) == null)
		{
			p2 = 10005;
			return false;
		}
		return true;
	}

	public void _0024JpD(int p1)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			_0024qrB("OnQuitClimbTowerGame, tower not found, id={0}", p1);
			return;
		}
		_0024DQB(climbTowerGame);
		_0024CQB(climbTowerGame);
		_0024OrB("QuitClimbTowerGame, towerId={0}", p1);
	}

	public bool _0024kpD(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p3 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p3 = 10005;
			return false;
		}
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(p2);
		if (configDataClimbTowerWayPointInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (!_0024HpD(p1))
		{
			p3 = 10020;
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(configDataClimbTowerWayPointInfo.Energy))
		{
			p3 = 2005;
			return false;
		}
		if (!climbTowerGame.CanMoveToNextWayPoint(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public void _0024KpD(int p1, int p2, ClimbTowerEventInfo p3)
	{
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(p2);
		_0024GpD(p1).OnEnterWayPoint(p2, p3);
		m_compBasicCtxBase._0024DkD(-configDataClimbTowerWayPointInfo.Energy, GameFunctionType.GameFunctionType_ClimbTower, p3: true, p2.ToString());
		_0024OrB("OnEnterTowerWayPoint, towerId={0} moveWayPointId={1} eventId={2}", p1, p2, p3.EventId);
	}

	public bool _0024lpD(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p3 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p3 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != p2)
		{
			p3 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo.BattleConfig == null)
		{
			p3 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			p3 = 10010;
			return false;
		}
		ConfigDataClimbTowerBattleEventInfo battleConfig = configDataClimbTowerEventInfo.BattleConfig;
		if (battleConfig.EnergySuccess > 0 && !m_compBasicCtxBase._0024BJD(battleConfig.EnergySuccess))
		{
			p3 = 10011;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		return true;
	}

	public void _0024LpD(int p1, int p2)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		int battleSceneId = configDataClimbTowerEventInfo.BattleConfig.BattleSceneId;
		int iD = configDataClimbTowerEventInfo.BattleConfig.ID;
		m_compBattleBase._0024LKd(BattleType.BattleType_ClimbTower, iD, battleSceneId, p1, p2);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		_0024OrB("OnClimbTowerBattleStart, towerId={0} eventId={1} battleLevelId={2} battleSceneId={3}", p1, p2, iD, battleSceneId);
	}

	public bool _0024mpD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p4 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p4 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != p2)
		{
			p4 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo == null || configDataClimbTowerEventInfo.TreasureCardStoreConfig == null)
		{
			p4 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			p4 = 10010;
			return false;
		}
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(p3);
		if (configDataClimbTowerTreasureCardItemInfo == null || configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig == null)
		{
			p4 = 10004;
			return false;
		}
		if (!configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.Contains(p3))
		{
			p4 = 10012;
			return false;
		}
		if (!currEventInfo.TreasureCardStoreItemsForSale.Contains(p3))
		{
			p4 = 10012;
			return false;
		}
		if (currEventInfo.TreasureCardStoreItems.Contains(p3))
		{
			p4 = 10015;
			return false;
		}
		_ = configDataClimbTowerTreasureCardItemInfo.TreasureCardId;
		ConfigDataClimbTowerTreasureCardInfo treasureCardConfig = configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig;
		if (!_0024aQB(climbTowerGame, treasureCardConfig, out p4))
		{
			return false;
		}
		int num = ClimbTowerDifficultyHelper._0024Rhb(climbTowerGame.GetDifficulty(), p2, configDataClimbTowerTreasureCardItemInfo.NormalPrice);
		if (climbTowerGame.GetGameCurrencyCount(configDataClimbTowerTreasureCardItemInfo.CurrencyType) < num)
		{
			p4 = 10016;
			return false;
		}
		return true;
	}

	public void _0024MpD(int p1, int p2, int p3)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.TreasureCardStoreConfig != null)
		{
			ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(p3);
			if (configDataClimbTowerTreasureCardItemInfo != null && configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig != null)
			{
				_0024GpD(p1)?.OnBuyTreasureCardStoreItem(p3);
			}
		}
	}

	public bool _0024npD(int p1, int p2, out int p3)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo == null)
		{
			p3 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p3 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != p2)
		{
			p3 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo == null)
		{
			p3 = 10004;
			return false;
		}
		if (configDataClimbTowerEventInfo.TreasureCardDropConfig == null)
		{
			p3 = -33;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			p3 = 10010;
			return false;
		}
		if (climbTowerGame.GetTreasureCardDropRefreshCount() <= 0)
		{
			p3 = 10061;
			return false;
		}
		foreach (CurrencyCost item in configDataClimbTowerGameInfo.TreasureCardDropRefreshCost)
		{
			if (climbTowerGame.GetGameCurrencyCount(item.CurrencyType) < item.Count)
			{
				p3 = 10062;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024NpD(int p1, int p2, ClimbTowerCompletedWayPointEventParam p3, out int p4)
	{
		p4 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p4 = -33;
			return false;
		}
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p4 = 10005;
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo.EventId != p2)
		{
			p4 = 10008;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo == null)
		{
			p4 = 10004;
			return false;
		}
		if (currEventInfo.IsCompleted)
		{
			p4 = 10010;
			return false;
		}
		switch (configDataClimbTowerEventInfo.EventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			if (!_0024cQB(climbTowerGame, configDataClimbTowerEventInfo, p3, out p4))
			{
				return false;
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (p3.TreasureCardDropEventParam == null)
			{
				p4 = -33;
				return false;
			}
			if (p3.TreasureCardDropEventParam.TreasureCardId > 0 && !currEventInfo.TreasureCardDropCards.Contains(p3.TreasureCardDropEventParam.TreasureCardId))
			{
				p4 = 10017;
				return false;
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			if (!_0024BQB(climbTowerGame, configDataClimbTowerEventInfo, p3, out p4))
			{
				return false;
			}
			break;
		default:
			p4 = -33;
			return false;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore:
		case ClimbTowerEventType.ClimbTowerEventType_Dialog:
		case ClimbTowerEventType.ClimbTowerEventType_TreaureBox:
			break;
		}
		return true;
	}

	public virtual void _0024QVd(int p1, int p2, ClimbTowerCompletedWayPointEventResult p3)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			_0024qrB("GetClimbTowerGame failed, towerId={0} eventId={1}", p1, p2);
			return;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (configDataClimbTowerEventInfo == null)
		{
			return;
		}
		bool flag = true;
		switch (configDataClimbTowerEventInfo.EventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			flag = p3.BattleEventResult.IsWin;
			_0024xqB(climbTowerGame, p2, p3.BattleEventResult);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (p3.TreasureCardDropEventResult.TreasureCardId > 0)
			{
				climbTowerGame.AddGameTreasureCard(p3.TreasureCardDropEventResult.TreasureCardId);
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			_0024XqB(climbTowerGame, configDataClimbTowerEventInfo, p3.ChooseEventResult);
			break;
		}
		if (flag)
		{
			climbTowerGame.OnCompletedWayPointEvent();
			m_dcBase._0024UWe(p1, p2, 1);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ClimbTowerEventCompleted, p1, p2));
			int currWayPointId = climbTowerGame.GetCurrWayPointId();
			bool flag2 = climbTowerGame.GetTowerConfig().EndPoint.Contains(currWayPointId);
			if (p3.NextFloorWayPointInitInfos != null)
			{
				climbTowerGame.SetNextFloorWayPointInitInfos(p3.NextFloorWayPointInitInfos);
			}
			if (p3.NewEventInfo != null)
			{
				_0024OrB("Post new Event, wayPointId={0} newEventId={1}", climbTowerGame.GetCurrWayPointId(), p3.NewEventInfo.EventId);
				climbTowerGame.SetCurrEventInfo(p3.NewEventInfo);
			}
			try
			{
				m_operateLog.OutputClimbTowerCompleteEventOperateLog(climbTowerGame, climbTowerGame.GetCurrWayPointId(), p2, p3);
			}
			catch (Exception ex)
			{
				_0024qrB("OutputClimbTowerCompleteEventOperateLog failed:" + ex);
			}
			if (flag2 && p3.NewEventInfo == null)
			{
				_0024dQB(climbTowerGame);
			}
		}
	}

	public bool _0024opD(int p1, int p2)
	{
		return m_dcBase._0024vWe(p1, p2) > 0;
	}

	public bool _0024OpD(int p1, out int p2)
	{
		p2 = 0;
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p2 = 10005;
			return false;
		}
		if (!climbTowerGame.GetDeadCharIds().Any())
		{
			p2 = 10029;
			return false;
		}
		return true;
	}

	public void _0024ppD(int p1, int p2)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			_0024qrB("OnClimbTowerReviveCharacter tower null");
		}
		else
		{
			climbTowerGame.ReviveDeadCharId(p2, p2: true);
		}
	}

	public int _0024PpD(int p1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo != null)
		{
			return configDataClimbTowerGameInfo.DailyChallengeCout - m_dcBase._0024wWe(p1);
		}
		return 0;
	}

	public int _0024qpD(int p1)
	{
		return m_dcBase._0024uWe(p1);
	}

	public bool _0024QpD(int p1, out int p2)
	{
		if (m_dcBase._0024hxe(p1))
		{
			p2 = 10054;
			return false;
		}
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(p1);
		if (configDataClimbTowerTalentInfo == null)
		{
			p2 = -33;
			return false;
		}
		if (configDataClimbTowerTalentInfo.PreID != 0 && !m_dcBase._0024hxe(configDataClimbTowerTalentInfo.PreID))
		{
			p2 = 10052;
			return false;
		}
		if (m_dcBase._0024fxe() < configDataClimbTowerTalentInfo.UsedTalentPoints)
		{
			p2 = 10051;
			return false;
		}
		if (m_dcBase._0024Dxe() < configDataClimbTowerTalentInfo.NeedTalentPoints)
		{
			p2 = 10053;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024rpD(int p1)
	{
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(p1);
		if (configDataClimbTowerTalentInfo != null)
		{
			m_dcBase._0024Hxe(configDataClimbTowerTalentInfo.PreID, p1);
			int needTalentPoints = configDataClimbTowerTalentInfo.NeedTalentPoints;
			m_dcBase._0024Exe(-needTalentPoints);
			m_dcBase._0024Fxe(needTalentPoints);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, -needTalentPoints, m_dcBase._0024Dxe(), GameFunctionType.GameFunctionType_ClimbTower, p1.ToString());
		}
	}

	protected void _0024UqB(int p1)
	{
		int num = m_dcBase._0024wWe(p1);
		if (num > 0)
		{
			_0024wqB(p1, -num);
		}
		_0024OrB("ClearClimbTowerDailyChallengeCount, towerId={0} dailyChallengeCount={1}", p1, num);
	}

	public void _0024RpD(int p1, int p2)
	{
		if (p2 >= 0)
		{
			int num = m_dcBase._0024wWe(p1);
			int p3 = p2 - num;
			m_dcBase._0024VWe(p1, p3);
		}
	}

	public bool _0024spD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			p4 = 10005;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(p2) == null)
		{
			p4 = 4002;
			return false;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p3);
		if (configDataClimbTowerEventInfo == null)
		{
			p4 = 4002;
			return false;
		}
		ClimbTowerEventInfo climbTowerEventInfo = new ClimbTowerEventInfo
		{
			EventId = p3,
			IsCompleted = false
		};
		if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop)
		{
			int num = ClimbTowerDifficultyHelper._0024Qhb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardDropConfig.ProduceCount);
			for (int i = 0; i < num && i < configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.Count; i++)
			{
				int num2 = configDataClimbTowerEventInfo.TreasureCardDropConfig.TreasureCardPool.get_Item(i);
				ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(num2);
				if (_0024aQB(climbTowerGame, configDataClimbTowerTreasureCardInfo, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num2);
				}
			}
		}
		else if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore)
		{
			int num3 = ClimbTowerDifficultyHelper._0024rhb(climbTowerGame.GetDifficulty(), climbTowerEventInfo.EventId, configDataClimbTowerEventInfo.TreasureCardStoreConfig.Count);
			for (int j = 0; j < num3 && j < configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.Count; j++)
			{
				int num4 = configDataClimbTowerEventInfo.TreasureCardStoreConfig.StoreItems.get_Item(j);
				ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(num4);
				if (_0024aQB(climbTowerGame, configDataClimbTowerTreasureCardItemInfo.TreasureCardConfig, out var _))
				{
					climbTowerEventInfo.TreasureCardDropCards.Add(num4);
				}
			}
		}
		climbTowerGame.OnEnterWayPoint(p2, climbTowerEventInfo);
		return true;
	}

	public bool _0024SpD(int p1, int p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p3 = 4002;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(p2) == null)
		{
			p3 = 4002;
			return false;
		}
		m_dcBase._0024TWe(p1, p2);
		p3 = 0;
		return true;
	}

	public void _0024tpD(int p1)
	{
		m_dcBase._0024exe(p1);
	}

	public void _0024TpD()
	{
		m_dcBase._0024ixe();
	}

	public bool _0024upD(int p1, int p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1) == null)
		{
			p3 = 4002;
			return false;
		}
		m_dcBase._0024dxe(p1, p2);
		p3 = 0;
		return true;
	}

	private IEnumerable<int> _0024vqB(int p1, int p2)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		IEnumerable<int> collection = _0024AQB(climbTowerGame, p2);
		list.AddRange(collection);
		collection = _0024bQB(p2);
		list.AddRange(collection);
		return list;
	}

	private void _0024VqB(int p1, ref List<int> p2, ref List<int> p3)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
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
					p2.Add(configDataClimbTowerLimitatorInfo.Param);
					p3.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				case ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Our:
					p2.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				default:
					p3.Add(configDataClimbTowerLimitatorInfo.Param);
					break;
				}
			}
		}
	}

	public void _0024wqB(int p1, int p2)
	{
		_0024OrB("AddClimbTowerDailyChallengeCount, towerId={0} count={1}", p1, p2);
		m_dcBase._0024VWe(p1, p2);
	}

	protected IStaticActor _0024WqB(int p1, int p2)
	{
		return StaticActor.Builder._0024xOB(p1, p2, StaticActorSourceFromType.ClimbTower);
	}

	protected void _0024xqB(IClimbTowerGame p1, int p2, ClimbTowerBattleEventResult p3)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		BattleRecord record = p3.Record;
		BattleResultStatInfo statInfo = p3.StatInfo;
		bool isWin = p3.IsWin;
		BattleStatisticsInfo battleStatisticsInfo = statInfo._0024Sfb();
		ConfigDataClimbTowerBattleEventInfo battleConfig = configDataClimbTowerEventInfo.BattleConfig;
		int iD = battleConfig.ID;
		if (isWin)
		{
			m_compBasicCtxBase._0024dkD(battleConfig.PlayerExpReward, GameFunctionType.GameFunctionType_ClimbTower, iD.ToString());
			if (statInfo.m_deadAttackerCharIds.Count > 0)
			{
				p1.AddDeadCharIds(statInfo.m_deadAttackerCharIds);
			}
			p1.AddBattleCount();
			m_compBattleBase._0024Eld(BattleType.BattleType_ClimbTower, record, battleStatisticsInfo);
		}
		if (p3.IsWin)
		{
			m_compBasicCtxBase._0024DkD(-battleConfig.EnergySuccess, GameFunctionType.GameFunctionType_ClimbTower, p3: true, iD.ToString());
		}
		m_compBattleBase._0024rKd();
		ClimbTowerFightOperateLogCustom climbTowerFightOperateLogCustom = new ClimbTowerFightOperateLogCustom();
		climbTowerFightOperateLogCustom.limiter.AddRange(p1.GetUsedLimitators());
		climbTowerFightOperateLogCustom.talent.AddRange(m_dcBase._0024Gxe());
		string p4 = JsonConvert.SerializeObject(climbTowerFightOperateLogCustom);
		m_operateLog.OutputFightOperateLog(iD, BattleType.BattleType_ClimbTower, record.m_controlTypes.get_Item(0), isWin ? BattleResult.Win : BattleResult.Fail, record, battleStatisticsInfo, null, null, p4);
	}

	protected void _0024XqB(IClimbTowerGame p1, ConfigDataClimbTowerEventInfo p2, ClimbTowerChooseEventResult p3)
	{
		int optionIndex = p3.OptionIndex;
		ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(p2.ChooseConfig.ChooseEffectList.get_Item(optionIndex));
		if (configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency)
		{
			p1.AddGameCurrencyCount((CurrencyType)configDataClimbTowerChooseEffectInfo.P1, -configDataClimbTowerChooseEffectInfo.P2);
		}
		else if (configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_ReviveCharacter)
		{
			p1.ReviveDeadCharId(p3.ReviveCharId, p2: false);
		}
	}

	protected void _0024yqB()
	{
		int num = m_dcBase._0024kWe();
		if (num <= 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num).TowerID)
		{
			_0024UqB(item);
		}
	}

	protected void _0024YqB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024ZqB();
		}
	}

	protected void _0024zqB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ClimbTower)
		{
			_0024ZqB();
		}
	}

	protected void _0024ZqB()
	{
		int num = m_dcBase._0024kWe();
		int num2 = _0024uqB();
		if (num == num2)
		{
			_0024PrB("activity match, can't reset climbtower data, activityId={0} currActivity={1}", num, num2);
			return;
		}
		if (num > 0)
		{
			ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num);
			if (configDataClimbTowerActivityInfo != null)
			{
				foreach (int mission in configDataClimbTowerActivityInfo.MissionList)
				{
					m_compMissionBase._0024jIe(mission);
				}
			}
			m_climbTowers.Clear();
			m_dcBase._0024lWe();
		}
		m_dcBase._0024KWe(num2);
		if (num2 > 0)
		{
			foreach (int mission2 in ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num2).MissionList)
			{
				if (!m_compMissionBase._0024VYD(mission2, out var _, out var p2))
				{
					_0024PrB("AcceptMission failed, missionId={0} errCode={1}", mission2, p2);
				}
			}
		}
		_0024OrB("ResetClimbTowerActivityData, oldActivityId={0} currActivityId={1}", num, num2);
	}

	protected bool _0024aQB(IClimbTowerGame p1, ConfigDataClimbTowerTreasureCardInfo p2, out int p3)
	{
		int iD = p2.ID;
		if (!_0024gpD(iD))
		{
			p3 = 10014;
			return false;
		}
		if (!p1.CanGetTreasureCard(p2, out p3))
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024UpD(IClimbTowerGame p1)
	{
	}

	protected virtual void _0024vpD(IClimbTowerGame p1)
	{
	}

	protected virtual void _0024VpD(int p1)
	{
	}

	protected IEnumerable<int> _0024AQB(IClimbTowerGame p1, int p2)
	{
		int difficulty = p1.GetDifficulty();
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(difficulty);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!configDataClimbTowerDifficultyInfo.m_battleLevel2Triggers.TryGetValue(p2, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value;
	}

	protected IEnumerable<int> _0024bQB(int p1)
	{
		List<ConfigDataClimbTowerTalentInfo> talentByType = ConfigDataClimbTowerTalentInfo.GetTalentByType(ClimbTowerTalentType.ClimbTowerTalentType_Trigger);
		if (talentByType == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataClimbTowerTalentInfo item in talentByType)
		{
			if (m_dcBase._0024hxe(item.ID) && item.m_battleLevel2Triggers.TryGetValue(p1, out var value))
			{
				list.AddRange(value);
			}
		}
		return list;
	}

	protected bool _0024BQB(IClimbTowerGame p1, ConfigDataClimbTowerEventInfo p2, ClimbTowerCompletedWayPointEventParam p3, out int p4)
	{
		p4 = 0;
		if (p3.ChooseEventParam == null)
		{
			p4 = -33;
			return false;
		}
		if (p2.ChooseConfig == null)
		{
			p4 = 10004;
			return false;
		}
		int optionIndex = p3.ChooseEventParam.OptionIndex;
		if (optionIndex < 0 || optionIndex >= p2.ChooseConfig.ChooseEffectList.Count)
		{
			p4 = -33;
			return false;
		}
		int p5 = p2.ChooseConfig.ChooseEffectList.get_Item(optionIndex);
		ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(p5);
		if (configDataClimbTowerChooseEffectInfo == null)
		{
			p4 = 10004;
			return false;
		}
		if (configDataClimbTowerChooseEffectInfo.PreEventId != 0 && !p1.IsEventCompleted(configDataClimbTowerChooseEffectInfo.PreEventId))
		{
			p4 = 10059;
			return false;
		}
		switch (configDataClimbTowerChooseEffectInfo.Type)
		{
		case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency:
			if (p1.GetGameCurrencyCount((CurrencyType)configDataClimbTowerChooseEffectInfo.P1) < configDataClimbTowerChooseEffectInfo.P2)
			{
				p4 = 10018;
				return false;
			}
			break;
		case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_ReviveCharacter:
			if (!p1.GetDeadCharIds().Any())
			{
				p4 = 10028;
				return false;
			}
			break;
		}
		return true;
	}

	protected bool _0024cQB(IClimbTowerGame p1, ConfigDataClimbTowerEventInfo p2, ClimbTowerCompletedWayPointEventParam p3, out int p4)
	{
		p4 = 0;
		if (p3.BattleEventParam == null)
		{
			p4 = -33;
			return false;
		}
		if (p2.BattleConfig == null)
		{
			p4 = 10004;
			return false;
		}
		if (p3.BattleEventParam.BattleReport == null || p3.BattleEventParam.StatisticsInfo == null)
		{
			p4 = -33;
			return false;
		}
		int difficulty = p1.GetDifficulty();
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(difficulty) == null)
		{
			p4 = 10004;
			return false;
		}
		return true;
	}

	protected void _0024CQB(IClimbTowerGame p1)
	{
		m_dcBase._0024MWe(p1.GetTowerId());
		m_climbTowers.Remove(p1);
	}

	protected void _0024dQB(IClimbTowerGame p1)
	{
		_0024OrB("OnClimbTowerGameFinish, towerId={0}", p1.GetTowerId());
		_0024DQB(p1);
		p1.UpdateUnlockedDifficulty();
		m_dcBase._0024Cxe(p1.GetTowerId());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ClimbTowerFinish, 3);
		objectGameEvent._0024iHb(0, p1.GetTowerId());
		objectGameEvent._0024iHb(1, new List<int>(p1.GetFormationCharIds()));
		objectGameEvent._0024iHb(2, p1.GetDifficulty());
		m_compEventPipeBase._0024StD(objectGameEvent);
		_0024CQB(p1);
	}

	private void _0024DQB(IClimbTowerGame p1)
	{
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_ClimbTowerTotalTalentPoints;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		int num = m_dcBase._0024gxe();
		if (num >= configDataConfigableConstInt)
		{
			return;
		}
		p2 = ConfigableConstId.ConfigableConstId_ClimbTowerBattleGotTalentPoints;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		if (configDataConfigableConstInt2 <= 0)
		{
			return;
		}
		int battleCount = p1.GetBattleCount();
		if (battleCount > 0)
		{
			double num2 = 0.0;
			int difficulty = p1.GetDifficulty();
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
			m_dcBase._0024Exe(num3);
			m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ClimbTowerTalentPoints, num3, m_dcBase._0024Dxe(), GameFunctionType.GameFunctionType_ClimbTower, null);
		}
	}

	private IEnumerable<BattleType> _0024wpD()
	{
		return new List<BattleType> { BattleType.BattleType_ClimbTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wpD
		return this._0024wpD();
	}

	private bool _0024WpD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WpD
		return this._0024WpD(p1, out p2);
	}

	private IEnumerable<int> _0024xpD(BattleType p1)
	{
		m_compBattleBase._0024KKd(0);
		m_compBattleBase._0024KKd(1);
		int p2 = m_compBattleBase._0024KKd(2);
		return _0024GpD(p2)?.GetDeadCharIds();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xpD
		return this._0024xpD(p1);
	}

	private BattleBase _0024XpD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XpD
		return this._0024XpD(p1, p2);
	}

	private void _0024ypD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ypD
		this._0024ypD(p1);
	}

	private void _0024YpD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YpD
		this._0024YpD(p1, out p2);
	}

	private BattleCamp _0024zpD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zpD
		return this._0024zpD(p1);
	}

	private bool _0024ZpD(BattleType p1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZpD
		return this._0024ZpD(p1);
	}

	private bool _0024aPD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 0;
		m_compBattleBase._0024KKd(0);
		int p4 = m_compBattleBase._0024KKd(2);
		IClimbTowerGame climbTowerGame = _0024GpD(p4);
		foreach (PlayerTeamBattleFormationInfo.Item item in p2)
		{
			IStaticActor staticActor = climbTowerGame.GetStaticActor(item.m_charIntanceInfo.m_charId);
			if (staticActor == null)
			{
				p3 = 10024;
				return false;
			}
			if (climbTowerGame.GetDeadCharIds().Contains(item.m_charIntanceInfo.m_charId))
			{
				p3 = 10024;
				return false;
			}
			CharInstanceInfo charInstanceInfo = staticActor._0024OMD();
			if (!charInstanceInfo.Equals(item.m_charIntanceInfo))
			{
				_0024PrB("charInstanceInfo not match userId:{0} charId:{1}", m_compBasicCtxBase._0024qkD(), charInstanceInfo.m_charId);
				p3 = 1048;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aPD
		return this._0024aPD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024APD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $APD
		this._0024APD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024bPD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bPD
		this._0024bPD(p1, ref p2, ref p3, p4);
	}

	private void _0024BPD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p3 != null)
		{
			List<ParticularBufInfo> list = _0024TqB();
			if (list != null && list.Count > 0)
			{
				p3.AddRange(list);
			}
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BPD
		this._0024BPD(p1, p2, ref p3, ref p4);
	}

	private void _0024cPD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = m_compBattleBase._0024KKd(2);
		_0024VqB(p5, ref p3, ref p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cPD
		this._0024cPD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024CPD(BattleType p1)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array == null || array.Length < 3)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		int p2 = array[2];
		int p3 = array[0];
		return _0024vqB(p2, p3);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CPD
		return this._0024CPD(p1);
	}
}

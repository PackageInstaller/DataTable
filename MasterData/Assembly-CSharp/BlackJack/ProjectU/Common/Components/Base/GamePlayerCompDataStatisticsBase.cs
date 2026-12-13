using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompDataStatisticsBase : GamePlayerCompBase, IGamePlayerCompDataStatisticsBase, IGamePlayerComp, IGamePlayerDataStatisticsBase, IGameEventPipeListener
{
	protected static HashSet<GameEventIdDefine> m_interestEventIds = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.CurrencyChange,
		GameEventIdDefine.SelectCard,
		GameEventIdDefine.EnergyChange,
		GameEventIdDefine.PlayerLoginDay,
		GameEventIdDefine.FriendInvite,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.CharacterUseAddExpItem,
		GameEventIdDefine.ArenaBattle,
		GameEventIdDefine.CharacterBattle,
		GameEventIdDefine.DelegateMissionCompleted,
		GameEventIdDefine.SecretsVictory,
		GameEventIdDefine.ArrestWarrantDefeat,
		GameEventIdDefine.CompleteWayPointEvent,
		GameEventIdDefine.TripodSelect,
		GameEventIdDefine.ComposeSeal,
		GameEventIdDefine.ComposeSpecial,
		GameEventIdDefine.ComposeSoul,
		GameEventIdDefine.DecomposeItemCurrencyCount,
		GameEventIdDefine.CharacterBattleStatistics,
		GameEventIdDefine.AssistSharedDelegateMission,
		GameEventIdDefine.AssistCooperateDelegateMission,
		GameEventIdDefine.JoinGuildExpedition,
		GameEventIdDefine.SoulAddExp,
		GameEventIdDefine.CharacterInnerPowerGradeUp,
		GameEventIdDefine.CharacterWeaponGradeUp,
		GameEventIdDefine.BuyDecreaseMissionTime,
		GameEventIdDefine.RechargeCurrency,
		GameEventIdDefine.OldRegionBattle,
		GameEventIdDefine.HomeCookingComplete,
		GameEventIdDefine.OperationalActivityRemoved
	};

	private IDataStatisticsDataContainerBase _0024Zjb;

	private IGamePlayerCompBasicCtxBase _0024aJb;

	private IGamePlayerCompEventPipeBase _0024AJb;

	private IGamePlayerCompCharacterBase _0024bJb;

	private IOperateLog _0024BJb;

	public GamePlayerCompDataStatisticsBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Zjb = _0024fQB()._0024dqd();
		_0024aJb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024AJb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024bJb = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		_0024BJb = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024AJb._0024PsD(this);
		_0024aJb.EventOnDailyRefresh += () =>
		{
			_0024RPD();
		};
		return true;
	}

	public override string GetName()
	{
		return "DataStatistics";
	}

	public long _0024mPD(StatisticalDataType _1)
	{
		return _0024Zjb._0024IWe(_1);
	}

	public long _0024MPD(StatisticalDataType _1, int _1)
	{
		return _0024Zjb._0024JWe(_1, _1);
	}

	public void _0024nPD(StatisticalDataType _1, long _1)
	{
		_0024Zjb._0024HWe(_1, _1);
	}

	public void _0024NPD(StatisticalDataType _1, int _1, long _1)
	{
		_0024Zjb._0024iWe(_1, _1, _1);
	}

	public long _0024oPD(StatisticalDataType _1)
	{
		return _0024Zjb._0024jWe(_1);
	}

	public long _0024OPD(StatisticalDataType _1, int _1)
	{
		return _0024Zjb._0024kWe(_1, _1);
	}

	public long _0024pPD(int _1, CharStatisticalDataType _1)
	{
		return _0024Zjb._0024oWe(_1, _1);
	}

	public long _0024PPD(int _1, CharStatisticalDataType _1, int _1)
	{
		return _0024Zjb._0024OWe(_1, _1, _1);
	}

	public void _0024qPD(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024Zjb._0024pWe(_1, _1, _1);
	}

	public void _0024QPD(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024Zjb._0024PWe(_1, _1, _1, _1);
	}

	public void _0024rPD(int _1)
	{
		_0024Zjb._0024qWe(_1);
	}

	public void _0024RPD()
	{
		_0024Zjb._0024KWe();
		long num = _0024Zjb._0024jWe(StatisticalDataType.EnergyConsume);
		_0024gQB("[DataStatistics] DailyEnergyConsume:{0}", num);
	}

	public void _0024sPD(StatisticalDataType _1)
	{
		_0024Zjb._0024lWe(_1);
	}

	public void _0024SPD(StatisticalDataType _1, int _1)
	{
		_0024Zjb._0024LWe(_1, _1);
	}

	public void _0024tPD(StatisticalDataType _1)
	{
		_0024Zjb._0024mWe(_1);
	}

	public void _0024TPD(StatisticalDataType _1)
	{
		_0024Zjb._0024MWe(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return m_interestEventIds.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024uPD(_1))
		{
			return;
		}
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CurrencyChange:
			_0024ArB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024CrB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024brB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024BrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
			_0024crB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024drB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024DrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ArenaBattle:
			_0024erB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterBattle:
			_0024ErB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024grB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024frB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.ArrestWarrantDefeat:
			_0024FrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024GrB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
			_0024hrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
		case GameEventIdDefine.ComposeSeal:
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024HrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.DecomposeItemCurrencyCount:
			_0024irB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterBattleStatistics:
			_0024IrB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024Zjb._0024GWe(StatisticalDataType.AssistCooperateDelegateMission, 1);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024Zjb._0024GWe(StatisticalDataType.AssistSharedDelegateMission, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccAssistSharedDelegateMission));
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024Zjb._0024GWe(StatisticalDataType.JoinGuildExpedition, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccJoinGuildExpedition));
			break;
		case GameEventIdDefine.SoulAddExp:
		{
			ObjectGameEvent objectGameEvent = _1 as ObjectGameEvent;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(objectGameEvent._0024Bhb<int>(3));
			if (configDataItemInfo != null)
			{
				if (configDataItemInfo.Rarity != Rarity.Rarity_None)
				{
					_0024Zjb._0024hWe(StatisticalDataType.SoulAddExp, (int)configDataItemInfo.Rarity, 1);
				}
				_0024Zjb._0024hWe(StatisticalDataType.SoulAddExp, 0, 1);
				_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccSoulLevelUp));
			}
			break;
		}
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
		{
			int p3 = (_1 as GameEventDefault).m_p1;
			_0024Zjb._0024nWe(p3, CharStatisticalDataType.InnerGradeUp, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterInnerGradeUp));
			break;
		}
		case GameEventIdDefine.BuyDecreaseMissionTime:
			_0024Zjb._0024GWe(StatisticalDataType.BuyDecreaseMissionTime, 1);
			break;
		case GameEventIdDefine.RechargeCurrency:
			if (_1 is GameEventDefault { m_p1: var p, m_p2: var p2 })
			{
				_0024Zjb._0024hWe(StatisticalDataType.CurrencyRecharge, p, p2);
			}
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024jrB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024JrB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024krB(_1 as GameEventDefault);
			break;
		}
	}

	protected virtual bool _0024uPD(GameEvent _1)
	{
		return m_interestEventIds.Contains(_1.m_eventId);
	}

	private void _0024ArB(GameEventDefault _1)
	{
		if (_1.m_p2 < 0)
		{
			_0024Zjb._0024hWe(StatisticalDataType.CurrencyConsume, _1.m_p1, -_1.m_p2);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCurrencyConsume, _1.m_p1));
		}
		else
		{
			_0024Zjb._0024hWe(StatisticalDataType.CurrencyGot, _1.m_p1, _1.m_p2);
		}
	}

	private void _0024brB(GameEventDefault _1)
	{
		GameFunctionType p = (GameFunctionType)_1.m_p2;
		if (_1.m_p1 < 0)
		{
			_0024Zjb._0024GWe(StatisticalDataType.EnergyConsume, -_1.m_p1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccEnergyConsume, -_1.m_p1));
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.DailyEnergyConsume, -_1.m_p1));
		}
		else if (_1.m_p1 > 0 && p == GameFunctionType.GameFunctionType_BuyEnergy)
		{
			_0024Zjb._0024GWe(StatisticalDataType.EnergyBuy, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCrystalBuyEngeryTimes));
		}
	}

	private void _0024BrB(GameEventDefault _1)
	{
		_0024Zjb._0024GWe(StatisticalDataType.PlayerLoginDay, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccPlayerLoginDay));
	}

	private void _0024crB(GameEventDefault _1)
	{
		_0024Zjb._0024GWe(StatisticalDataType.FriendInvite, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccFriendInvaite));
	}

	private void _0024CrB(EnumableGameEvent _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1.m_p1);
		if (configDataCardPoolInfo == null)
		{
			return;
		}
		if (_1.m_p2 == 0)
		{
			_0024Zjb._0024hWe(StatisticalDataType.SelectTenCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024Zjb._0024hWe(StatisticalDataType.SelectTenCard, -1, 1);
		}
		else
		{
			_0024Zjb._0024hWe(StatisticalDataType.SelectSingleCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024Zjb._0024hWe(StatisticalDataType.SelectSingleCard, -1, 1);
		}
		_0024Zjb._0024hWe(StatisticalDataType.SelectCard, -1, _1.m_p3);
		_0024Zjb._0024hWe(StatisticalDataType.SelectCard, (int)configDataCardPoolInfo.PoolType, _1.m_p3);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccSelectCard));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			if (configDataCharacterInfo != null)
			{
				_0024Zjb._0024hWe(StatisticalDataType.SelectCardCharacter, (int)configDataCharacterInfo.Rarity, 1);
			}
		}
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccSelectCardCharacter));
	}

	private void _0024drB(EnumableGameEvent _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.m_p1);
		if (configDataRiftSectionInfo == null)
		{
			return;
		}
		if (configDataRiftSectionInfo.ChapterInfo != null)
		{
			_0024Zjb._0024hWe(StatisticalDataType.RiftWin, (int)configDataRiftSectionInfo.ChapterInfo.Hard, 1);
		}
		_0024Zjb._0024hWe(StatisticalDataType.RiftWin, -1, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccRiftWin));
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.DailyRiftWin));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zjb._0024nWe(item, CharStatisticalDataType.RiftWin, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterRiftWin, item));
		}
	}

	private void _0024DrB(GameEventDefault _1)
	{
		_0024Zjb._0024GWe(StatisticalDataType.CharacterExpItemUse, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterUseAddExpItem));
	}

	private void _0024erB(EnumableGameEvent _1)
	{
		_0024Zjb._0024GWe(StatisticalDataType.ArenaBattle, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccArenaBattle));
		if (_1.m_p1 == 1)
		{
			_0024Zjb._0024GWe(StatisticalDataType.ArenaWin, 1);
			_0024Zjb._0024GWe(StatisticalDataType.ArenaConsecutiveVictory, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccArenaWin));
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.DailyArenaWin));
		}
		else if (_1.m_p1 == 0)
		{
			_0024Zjb._0024HWe(StatisticalDataType.ArenaConsecutiveVictory, 0L);
		}
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccArenaConsecutiveWin));
		if (_1.m_p1 != 1 || _1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zjb._0024nWe(item, CharStatisticalDataType.ArenaWin, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterArenaWin, item));
		}
	}

	private void _0024ErB(EnumableGameEvent _1)
	{
		if (_1.m_param == null || _1.m_param.Count == 0)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zjb._0024nWe(item, CharStatisticalDataType.JoinBattle, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterBattle, item));
		}
		if (_1.m_p1 != 1)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataCharAssociationInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCharAssociationInfo())
		{
			int key = item2.Key;
			int charA = item2.Value.CharA;
			int charB = item2.Value.CharB;
			if (charA > 0 && charB > 0 && _1.m_param.Contains(charA) && _1.m_param.Contains(charB))
			{
				_0024Zjb._0024hWe(StatisticalDataType.CharAssociationBattleWin, key, 1);
				_0024AJb._0024QsD(new EnumableGameEvent(GameEventIdDefine.AccCharacterAssociationBattleWin, key, 0, 0, 0, 0, 0, new List<int> { charA, charB }));
			}
		}
	}

	private void _0024frB(EnumableGameEvent _1)
	{
		_0024Zjb._0024hWe(StatisticalDataType.SecretsVictory, _1.m_p1, 1);
		_0024Zjb._0024hWe(StatisticalDataType.SecretsVictory, -1, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccSecretsVictory));
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.DailySecretsVictory));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zjb._0024nWe(item, CharStatisticalDataType.SecretsVictory, 1);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterSecretsWin, item));
		}
	}

	private void _0024FrB(GameEventDefault _1)
	{
		long num = _0024Zjb._0024IWe(StatisticalDataType.ArrestWarrantDefeat);
		_0024Zjb._0024GWe(StatisticalDataType.ArrestWarrantDefeat, _1.m_p1);
		long num2 = _0024Zjb._0024IWe(StatisticalDataType.ArrestWarrantDefeat);
		_0024gQB("OnArrestWarrantDefeat oldCount:{0} newCount:{1}", num, num2);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccArrestWarrantDefect));
	}

	private void _0024grB(EnumableGameEvent _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_p1);
		if (configDataDelegateMissionInfo == null)
		{
			return;
		}
		_0024Zjb._0024hWe(StatisticalDataType.DelegateMission, -1, 1);
		_0024Zjb._0024hWe(StatisticalDataType.DelegateMission, _1.m_p1, 1);
		_0024Zjb._0024hWe(StatisticalDataType.QualityDelegateMission, (int)configDataDelegateMissionInfo.Quality, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.DailyDelegate));
		if (_1.m_param != null)
		{
			foreach (int item in _1.m_param)
			{
				_0024Zjb._0024NWe(item, CharStatisticalDataType.DelegateMission, _1.m_p1, 1);
				_0024Zjb._0024NWe(item, CharStatisticalDataType.DelegateMission, 0, 1);
				_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterDelegateMission, item));
			}
		}
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccDelegateMissionNums));
	}

	private void _0024GrB(EnumableGameEvent _1)
	{
		int p = _1.m_p1;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p);
		if (configDataWayPointEventInfo == null)
		{
			return;
		}
		_0024Zjb._0024hWe(StatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
		_0024Zjb._0024hWe(StatisticalDataType.WayPointEvent, 0, 1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccWayPointEventTimes));
		foreach (int item in _1.m_param)
		{
			_0024Zjb._0024NWe(item, CharStatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
			_0024Zjb._0024NWe(item, CharStatisticalDataType.WayPointEvent, 0, 1);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				if (configDataWayPointEventInfo.RandomEventCategoryInfo != null)
				{
					foreach (ConfigDataRandomEventCategoryInfo item2 in configDataWayPointEventInfo.RandomEventCategoryInfo)
					{
						_0024Zjb._0024NWe(item, CharStatisticalDataType.WayPointEventFortuitous, item2.ID, 1);
					}
				}
				_0024Zjb._0024NWe(item, CharStatisticalDataType.WayPointEventFortuitous, 0, 1);
			}
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterWayPointEvent, item));
		}
	}

	private void _0024hrB(GameEventDefault _1)
	{
		_0024Zjb._0024GWe(StatisticalDataType.SelectRecipe, _1.m_p1);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccSelectRecipe));
	}

	private void _0024HrB(GameEventDefault _1)
	{
	}

	private void _0024irB(GameEventDefault _1)
	{
		_0024Zjb._0024hWe(StatisticalDataType.DecomposeItemCurrency, _1.m_p1, _1.m_p2);
		_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccDecomposeItemCurrency));
	}

	private void _0024IrB(ObjectGameEvent _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _1._0024Bhb<CharacterBattleStatistics>(0);
		int charId = characterBattleStatistics.CharId;
		if (characterBattleStatistics.Guard > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.Guard, characterBattleStatistics.Guard);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterGuard, charId));
		}
		if (characterBattleStatistics.DoubleAttack > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.DoubleAttack, characterBattleStatistics.DoubleAttack);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterDoubleAttack, charId));
		}
		if (characterBattleStatistics.ChasingStrike > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.ChasingStrike, characterBattleStatistics.ChasingStrike);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterChasingStrike, charId));
		}
		if (characterBattleStatistics.AttackFast > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.AttackFast, characterBattleStatistics.AttackFast);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterAttackFast, charId));
		}
		if (characterBattleStatistics.Dodge > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.Dodge, characterBattleStatistics.Dodge);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterDodge, charId));
		}
		if (characterBattleStatistics.Critical > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.Critical, characterBattleStatistics.Critical);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterCritical, charId));
		}
		if (characterBattleStatistics.CooperateAttack > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.CooperateAttack, characterBattleStatistics.CooperateAttack);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterCooperateAttack, charId));
		}
		if (characterBattleStatistics.Damage > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.Damage, characterBattleStatistics.Damage);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterDamage, charId));
		}
		if (characterBattleStatistics.BeDamaged > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.BeDamaged, characterBattleStatistics.BeDamaged);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterBeDamaged, charId));
		}
		if (characterBattleStatistics.Heal > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.Heal, characterBattleStatistics.Heal);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterHeal, charId));
		}
		if (characterBattleStatistics.TreasureBoxes > 0)
		{
			_0024Zjb._0024nWe(charId, CharStatisticalDataType.TreasureBoxes, characterBattleStatistics.TreasureBoxes);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterTreasureBoxes, charId));
		}
		foreach (KeyValuePair<int, int> item in characterBattleStatistics.UseSkill)
		{
			_0024Zjb._0024NWe(charId, CharStatisticalDataType.UseSkill, item.Key, item.Value);
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccCharacterUseSkill, charId));
		}
	}

	protected void _0024jrB(EnumableGameEvent _1)
	{
		bool num = _1.m_p1 == 1;
		bool flag = _1.m_p4 == 1;
		OldRegionCopyType p = (OldRegionCopyType)_1.m_p2;
		_ = _1.m_p3;
		if (num)
		{
			_0024Zjb._0024hWe(StatisticalDataType.OldRegionCompletedTimes, (int)p, 1);
			if (flag)
			{
				_0024Zjb._0024hWe(StatisticalDataType.OldRegionDailyFirstCompletedTimes, (int)p, 1);
			}
			_0024AJb._0024QsD(new GameEventDefault(GameEventIdDefine.AccOldRegionBattle));
		}
	}

	private void _0024JrB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p3;
		int p3 = _1.m_p4;
		bool flag = _1.m_p5 == 1;
		bool flag2 = _1.m_p6 == 1;
		_0024Zjb._0024GWe(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount, p2);
		if (p != -1)
		{
			_0024Zjb._0024hWe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p, p3);
		}
		_0024Zjb._0024GWe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p3);
		if (flag)
		{
			_0024Zjb._0024GWe(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount, 1);
		}
		if (flag2)
		{
			_0024Zjb._0024GWe(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount, 1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AccHomeCookingComplete)
		{
			m_p1 = _1.m_p1,
			m_p2 = _1.m_p2,
			m_p3 = _1.m_p3,
			m_p4 = _1.m_p4,
			m_p5 = _1.m_p5,
			m_p6 = _1.m_p6
		};
		_0024AJb._0024QsD(gameEventDefault);
	}

	private void _0024krB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		_0024NPD(StatisticalDataType.ActivityActiveValue, p, 0L);
		_0024gQB("OnActivityRemoved, activityId", p);
	}

	private void _0024KrB()
	{
		_0024RPD();
	}
}

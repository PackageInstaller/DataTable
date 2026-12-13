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

	private IDataStatisticsDataContainerBase _0024Zhb;

	private IGamePlayerCompBasicCtxBase _0024aHb;

	private IGamePlayerCompEventPipeBase _0024AHb;

	private IGamePlayerCompCharacterBase _0024bHb;

	private IOperateLog _0024BHb;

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
		_0024Zhb = _0024kPB()._0024aLd();
		_0024aHb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024AHb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024bHb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		_0024BHb = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024AHb._0024ZMD(this);
		_0024aHb.EventOnDailyRefresh += () =>
		{
			_0024BKD();
		};
		return true;
	}

	public override string GetName()
	{
		return "DataStatistics";
	}

	public long _0024wkD(StatisticalDataType _1)
	{
		return _0024Zhb._0024Oqe(_1);
	}

	public long _0024WkD(StatisticalDataType _1, int _1)
	{
		return _0024Zhb._0024Pqe(_1, _1);
	}

	public void _0024xkD(StatisticalDataType _1, long _1)
	{
		_0024Zhb._0024Nqe(_1, _1);
	}

	public void _0024XkD(StatisticalDataType _1, int _1, long _1)
	{
		_0024Zhb._0024oqe(_1, _1, _1);
	}

	public long _0024ykD(StatisticalDataType _1)
	{
		return _0024Zhb._0024pqe(_1);
	}

	public long _0024YkD(StatisticalDataType _1, int _1)
	{
		return _0024Zhb._0024qqe(_1, _1);
	}

	public long _0024zkD(int _1, CharStatisticalDataType _1)
	{
		return _0024Zhb._0024uqe(_1, _1);
	}

	public long _0024ZkD(int _1, CharStatisticalDataType _1, int _1)
	{
		return _0024Zhb._0024Uqe(_1, _1, _1);
	}

	public void _0024aKD(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024Zhb._0024vqe(_1, _1, _1);
	}

	public void _0024AKD(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024Zhb._0024Vqe(_1, _1, _1, _1);
	}

	public void _0024bKD(int _1)
	{
		_0024Zhb._0024wqe(_1);
	}

	public void _0024BKD()
	{
		_0024Zhb._0024Qqe();
		long num = _0024Zhb._0024pqe(StatisticalDataType.EnergyConsume);
		_0024lPB("[DataStatistics] DailyEnergyConsume:{0}", num);
	}

	public void _0024cKD(StatisticalDataType _1)
	{
		_0024Zhb._0024rqe(_1);
	}

	public void _0024CKD(StatisticalDataType _1, int _1)
	{
		_0024Zhb._0024Rqe(_1, _1);
	}

	public void _0024dKD(StatisticalDataType _1)
	{
		_0024Zhb._0024sqe(_1);
	}

	public void _0024DKD(StatisticalDataType _1)
	{
		_0024Zhb._0024Sqe(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return m_interestEventIds.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024eKD(_1))
		{
			return;
		}
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CurrencyChange:
			_0024FqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024HqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024gqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024GqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
			_0024hqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024iqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024IqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ArenaBattle:
			_0024jqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterBattle:
			_0024JqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024lqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024kqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.ArrestWarrantDefeat:
			_0024KqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024LqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
			_0024mqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
		case GameEventIdDefine.ComposeSeal:
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024MqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.DecomposeItemCurrencyCount:
			_0024nqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterBattleStatistics:
			_0024NqB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024Zhb._0024Mqe(StatisticalDataType.AssistCooperateDelegateMission, 1);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024Zhb._0024Mqe(StatisticalDataType.AssistSharedDelegateMission, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccAssistSharedDelegateMission));
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024Zhb._0024Mqe(StatisticalDataType.JoinGuildExpedition, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccJoinGuildExpedition));
			break;
		case GameEventIdDefine.SoulAddExp:
		{
			ObjectGameEvent objectGameEvent = _1 as ObjectGameEvent;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(objectGameEvent._0024zGb<int>(3));
			if (configDataItemInfo != null)
			{
				if (configDataItemInfo.Rarity != Rarity.Rarity_None)
				{
					_0024Zhb._0024nqe(StatisticalDataType.SoulAddExp, (int)configDataItemInfo.Rarity, 1);
				}
				_0024Zhb._0024nqe(StatisticalDataType.SoulAddExp, 0, 1);
				_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccSoulLevelUp));
			}
			break;
		}
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
		{
			int p3 = (_1 as GameEventDefault).m_p1;
			_0024Zhb._0024tqe(p3, CharStatisticalDataType.InnerGradeUp, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterInnerGradeUp));
			break;
		}
		case GameEventIdDefine.BuyDecreaseMissionTime:
			_0024Zhb._0024Mqe(StatisticalDataType.BuyDecreaseMissionTime, 1);
			break;
		case GameEventIdDefine.RechargeCurrency:
			if (_1 is GameEventDefault { m_p1: var p, m_p2: var p2 })
			{
				_0024Zhb._0024nqe(StatisticalDataType.CurrencyRecharge, p, p2);
			}
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024oqB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024OqB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024pqB(_1 as GameEventDefault);
			break;
		}
	}

	protected virtual bool _0024eKD(GameEvent _1)
	{
		return m_interestEventIds.Contains(_1.m_eventId);
	}

	private void _0024FqB(GameEventDefault _1)
	{
		if (_1.m_p2 < 0)
		{
			_0024Zhb._0024nqe(StatisticalDataType.CurrencyConsume, _1.m_p1, -_1.m_p2);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCurrencyConsume, _1.m_p1));
		}
		else
		{
			_0024Zhb._0024nqe(StatisticalDataType.CurrencyGot, _1.m_p1, _1.m_p2);
		}
	}

	private void _0024gqB(GameEventDefault _1)
	{
		GameFunctionType p = (GameFunctionType)_1.m_p2;
		if (_1.m_p1 < 0)
		{
			_0024Zhb._0024Mqe(StatisticalDataType.EnergyConsume, -_1.m_p1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccEnergyConsume, -_1.m_p1));
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.DailyEnergyConsume, -_1.m_p1));
		}
		else if (_1.m_p1 > 0 && p == GameFunctionType.GameFunctionType_BuyEnergy)
		{
			_0024Zhb._0024Mqe(StatisticalDataType.EnergyBuy, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCrystalBuyEngeryTimes));
		}
	}

	private void _0024GqB(GameEventDefault _1)
	{
		_0024Zhb._0024Mqe(StatisticalDataType.PlayerLoginDay, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccPlayerLoginDay));
	}

	private void _0024hqB(GameEventDefault _1)
	{
		_0024Zhb._0024Mqe(StatisticalDataType.FriendInvite, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccFriendInvaite));
	}

	private void _0024HqB(EnumableGameEvent _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1.m_p1);
		if (configDataCardPoolInfo == null)
		{
			return;
		}
		if (_1.m_p2 == 0)
		{
			_0024Zhb._0024nqe(StatisticalDataType.SelectTenCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024Zhb._0024nqe(StatisticalDataType.SelectTenCard, -1, 1);
		}
		else
		{
			_0024Zhb._0024nqe(StatisticalDataType.SelectSingleCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024Zhb._0024nqe(StatisticalDataType.SelectSingleCard, -1, 1);
		}
		_0024Zhb._0024nqe(StatisticalDataType.SelectCard, -1, _1.m_p3);
		_0024Zhb._0024nqe(StatisticalDataType.SelectCard, (int)configDataCardPoolInfo.PoolType, _1.m_p3);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccSelectCard));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			if (configDataCharacterInfo != null)
			{
				_0024Zhb._0024nqe(StatisticalDataType.SelectCardCharacter, (int)configDataCharacterInfo.Rarity, 1);
			}
		}
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccSelectCardCharacter));
	}

	private void _0024iqB(EnumableGameEvent _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.m_p1);
		if (configDataRiftSectionInfo == null)
		{
			return;
		}
		if (configDataRiftSectionInfo.ChapterInfo != null)
		{
			_0024Zhb._0024nqe(StatisticalDataType.RiftWin, (int)configDataRiftSectionInfo.ChapterInfo.Hard, 1);
		}
		_0024Zhb._0024nqe(StatisticalDataType.RiftWin, -1, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccRiftWin));
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.DailyRiftWin));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zhb._0024tqe(item, CharStatisticalDataType.RiftWin, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterRiftWin, item));
		}
	}

	private void _0024IqB(GameEventDefault _1)
	{
		_0024Zhb._0024Mqe(StatisticalDataType.CharacterExpItemUse, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterUseAddExpItem));
	}

	private void _0024jqB(EnumableGameEvent _1)
	{
		_0024Zhb._0024Mqe(StatisticalDataType.ArenaBattle, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccArenaBattle));
		if (_1.m_p1 == 1)
		{
			_0024Zhb._0024Mqe(StatisticalDataType.ArenaWin, 1);
			_0024Zhb._0024Mqe(StatisticalDataType.ArenaConsecutiveVictory, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccArenaWin));
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.DailyArenaWin));
		}
		else if (_1.m_p1 == 0)
		{
			_0024Zhb._0024Nqe(StatisticalDataType.ArenaConsecutiveVictory, 0L);
		}
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccArenaConsecutiveWin));
		if (_1.m_p1 != 1 || _1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zhb._0024tqe(item, CharStatisticalDataType.ArenaWin, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterArenaWin, item));
		}
	}

	private void _0024JqB(EnumableGameEvent _1)
	{
		if (_1.m_param == null || _1.m_param.Count == 0)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zhb._0024tqe(item, CharStatisticalDataType.JoinBattle, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterBattle, item));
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
				_0024Zhb._0024nqe(StatisticalDataType.CharAssociationBattleWin, key, 1);
				_0024AHb._0024AnD(new EnumableGameEvent(GameEventIdDefine.AccCharacterAssociationBattleWin, key, 0, 0, 0, 0, 0, new List<int> { charA, charB }));
			}
		}
	}

	private void _0024kqB(EnumableGameEvent _1)
	{
		_0024Zhb._0024nqe(StatisticalDataType.SecretsVictory, _1.m_p1, 1);
		_0024Zhb._0024nqe(StatisticalDataType.SecretsVictory, -1, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccSecretsVictory));
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.DailySecretsVictory));
		if (_1.m_param == null)
		{
			return;
		}
		foreach (int item in _1.m_param)
		{
			_0024Zhb._0024tqe(item, CharStatisticalDataType.SecretsVictory, 1);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterSecretsWin, item));
		}
	}

	private void _0024KqB(GameEventDefault _1)
	{
		long num = _0024Zhb._0024Oqe(StatisticalDataType.ArrestWarrantDefeat);
		_0024Zhb._0024Mqe(StatisticalDataType.ArrestWarrantDefeat, _1.m_p1);
		long num2 = _0024Zhb._0024Oqe(StatisticalDataType.ArrestWarrantDefeat);
		_0024lPB("OnArrestWarrantDefeat oldCount:{0} newCount:{1}", num, num2);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccArrestWarrantDefect));
	}

	private void _0024lqB(EnumableGameEvent _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_p1);
		if (configDataDelegateMissionInfo == null)
		{
			return;
		}
		_0024Zhb._0024nqe(StatisticalDataType.DelegateMission, -1, 1);
		_0024Zhb._0024nqe(StatisticalDataType.DelegateMission, _1.m_p1, 1);
		_0024Zhb._0024nqe(StatisticalDataType.QualityDelegateMission, (int)configDataDelegateMissionInfo.Quality, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.DailyDelegate));
		if (_1.m_param != null)
		{
			foreach (int item in _1.m_param)
			{
				_0024Zhb._0024Tqe(item, CharStatisticalDataType.DelegateMission, _1.m_p1, 1);
				_0024Zhb._0024Tqe(item, CharStatisticalDataType.DelegateMission, 0, 1);
				_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterDelegateMission, item));
			}
		}
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccDelegateMissionNums));
	}

	private void _0024LqB(EnumableGameEvent _1)
	{
		int p = _1.m_p1;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p);
		if (configDataWayPointEventInfo == null)
		{
			return;
		}
		_0024Zhb._0024nqe(StatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
		_0024Zhb._0024nqe(StatisticalDataType.WayPointEvent, 0, 1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccWayPointEventTimes));
		foreach (int item in _1.m_param)
		{
			_0024Zhb._0024Tqe(item, CharStatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
			_0024Zhb._0024Tqe(item, CharStatisticalDataType.WayPointEvent, 0, 1);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				if (configDataWayPointEventInfo.RandomEventCategoryInfo != null)
				{
					foreach (ConfigDataRandomEventCategoryInfo item2 in configDataWayPointEventInfo.RandomEventCategoryInfo)
					{
						_0024Zhb._0024Tqe(item, CharStatisticalDataType.WayPointEventFortuitous, item2.ID, 1);
					}
				}
				_0024Zhb._0024Tqe(item, CharStatisticalDataType.WayPointEventFortuitous, 0, 1);
			}
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterWayPointEvent, item));
		}
	}

	private void _0024mqB(GameEventDefault _1)
	{
		_0024Zhb._0024Mqe(StatisticalDataType.SelectRecipe, _1.m_p1);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccSelectRecipe));
	}

	private void _0024MqB(GameEventDefault _1)
	{
	}

	private void _0024nqB(GameEventDefault _1)
	{
		_0024Zhb._0024nqe(StatisticalDataType.DecomposeItemCurrency, _1.m_p1, _1.m_p2);
		_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccDecomposeItemCurrency));
	}

	private void _0024NqB(ObjectGameEvent _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _1._0024zGb<CharacterBattleStatistics>(0);
		int charId = characterBattleStatistics.CharId;
		if (characterBattleStatistics.Guard > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.Guard, characterBattleStatistics.Guard);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterGuard, charId));
		}
		if (characterBattleStatistics.DoubleAttack > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.DoubleAttack, characterBattleStatistics.DoubleAttack);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterDoubleAttack, charId));
		}
		if (characterBattleStatistics.ChasingStrike > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.ChasingStrike, characterBattleStatistics.ChasingStrike);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterChasingStrike, charId));
		}
		if (characterBattleStatistics.AttackFast > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.AttackFast, characterBattleStatistics.AttackFast);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterAttackFast, charId));
		}
		if (characterBattleStatistics.Dodge > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.Dodge, characterBattleStatistics.Dodge);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterDodge, charId));
		}
		if (characterBattleStatistics.Critical > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.Critical, characterBattleStatistics.Critical);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterCritical, charId));
		}
		if (characterBattleStatistics.CooperateAttack > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.CooperateAttack, characterBattleStatistics.CooperateAttack);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterCooperateAttack, charId));
		}
		if (characterBattleStatistics.Damage > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.Damage, characterBattleStatistics.Damage);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterDamage, charId));
		}
		if (characterBattleStatistics.BeDamaged > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.BeDamaged, characterBattleStatistics.BeDamaged);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterBeDamaged, charId));
		}
		if (characterBattleStatistics.Heal > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.Heal, characterBattleStatistics.Heal);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterHeal, charId));
		}
		if (characterBattleStatistics.TreasureBoxes > 0)
		{
			_0024Zhb._0024tqe(charId, CharStatisticalDataType.TreasureBoxes, characterBattleStatistics.TreasureBoxes);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterTreasureBoxes, charId));
		}
		foreach (KeyValuePair<int, int> item in characterBattleStatistics.UseSkill)
		{
			_0024Zhb._0024Tqe(charId, CharStatisticalDataType.UseSkill, item.Key, item.Value);
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccCharacterUseSkill, charId));
		}
	}

	protected void _0024oqB(EnumableGameEvent _1)
	{
		bool num = _1.m_p1 == 1;
		bool flag = _1.m_p4 == 1;
		OldRegionCopyType p = (OldRegionCopyType)_1.m_p2;
		_ = _1.m_p3;
		if (num)
		{
			_0024Zhb._0024nqe(StatisticalDataType.OldRegionCompletedTimes, (int)p, 1);
			if (flag)
			{
				_0024Zhb._0024nqe(StatisticalDataType.OldRegionDailyFirstCompletedTimes, (int)p, 1);
			}
			_0024AHb._0024AnD(new GameEventDefault(GameEventIdDefine.AccOldRegionBattle));
		}
	}

	private void _0024OqB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p3;
		int p3 = _1.m_p4;
		bool flag = _1.m_p5 == 1;
		bool flag2 = _1.m_p6 == 1;
		_0024Zhb._0024Mqe(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount, p2);
		if (p != -1)
		{
			_0024Zhb._0024nqe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p, p3);
		}
		_0024Zhb._0024Mqe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p3);
		if (flag)
		{
			_0024Zhb._0024Mqe(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount, 1);
		}
		if (flag2)
		{
			_0024Zhb._0024Mqe(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount, 1);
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
		_0024AHb._0024AnD(gameEventDefault);
	}

	private void _0024pqB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		_0024XkD(StatisticalDataType.ActivityActiveValue, p, 0L);
		_0024lPB("OnActivityRemoved, activityId", p);
	}

	private void _0024PqB()
	{
		_0024BKD();
	}
}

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

	private IDataStatisticsDataContainerBase _0024xJb;

	private IGamePlayerCompBasicCtxBase _0024XJb;

	private IGamePlayerCompEventPipeBase _0024yJb;

	private IGamePlayerCompCharacterBase _0024YJb;

	private IOperateLog _0024zJb;

	public GamePlayerCompDataStatisticsBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024xJb = _0024NrB()._0024frd();
		_0024XJb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024yJb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024YJb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024zJb = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024yJb._0024RtD(this);
		_0024XJb.EventOnDailyRefresh += () =>
		{
			_0024TQD();
		};
		return true;
	}

	public override string GetName()
	{
		return "DataStatistics";
	}

	public long _0024oQD(StatisticalDataType p1)
	{
		return _0024xJb._0024XXe(p1);
	}

	public long _0024OQD(StatisticalDataType p1, int p2)
	{
		return _0024xJb._0024YXe(p1, p2);
	}

	public void _0024pQD(StatisticalDataType p1, long p2)
	{
		_0024xJb._0024WXe(p1, p2);
	}

	public void _0024PQD(StatisticalDataType p1, int p2, long p3)
	{
		_0024xJb._0024xXe(p1, p2, p3);
	}

	public long _0024qQD(StatisticalDataType p1)
	{
		return _0024xJb._0024yXe(p1);
	}

	public long _0024QQD(StatisticalDataType p1, int p2)
	{
		return _0024xJb._0024zXe(p1, p2);
	}

	public long _0024rQD(int p1, CharStatisticalDataType p2)
	{
		return _0024xJb._0024dye(p1, p2);
	}

	public long _0024RQD(int p1, CharStatisticalDataType p2, int p3)
	{
		return _0024xJb._0024Dye(p1, p2, p3);
	}

	public void _0024sQD(int p1, CharStatisticalDataType p2, long p3)
	{
		_0024xJb._0024eye(p1, p2, p3);
	}

	public void _0024SQD(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
		_0024xJb._0024Eye(p1, p2, p3, p4);
	}

	public void _0024tQD(int p1)
	{
		_0024xJb._0024fye(p1);
	}

	public void _0024TQD()
	{
		_0024xJb._0024ZXe();
		long num = _0024xJb._0024yXe(StatisticalDataType.EnergyConsume);
		_0024OrB("[DataStatistics] DailyEnergyConsume:{0}", num);
	}

	public void _0024uQD(StatisticalDataType p1)
	{
		_0024xJb._0024aye(p1);
	}

	public void _0024UQD(StatisticalDataType p1, int p2)
	{
		_0024xJb._0024Aye(p1, p2);
	}

	public void _0024vQD(StatisticalDataType p1)
	{
		_0024xJb._0024bye(p1);
	}

	public void _0024VQD(StatisticalDataType p1)
	{
		_0024xJb._0024Bye(p1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return m_interestEventIds.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024wQD(p1))
		{
			return;
		}
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CurrencyChange:
			_0024jRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024lRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024JRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024kRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
			_0024KRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024LRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024mRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.ArenaBattle:
			_0024MRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterBattle:
			_0024nRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024ORB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024NRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.ArrestWarrantDefeat:
			_0024oRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024pRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
			_0024PRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
		case GameEventIdDefine.ComposeSeal:
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024qRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.DecomposeItemCurrencyCount:
			_0024QRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterBattleStatistics:
			_0024rRB(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024xJb._0024VXe(StatisticalDataType.AssistCooperateDelegateMission, 1);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024xJb._0024VXe(StatisticalDataType.AssistSharedDelegateMission, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccAssistSharedDelegateMission));
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024xJb._0024VXe(StatisticalDataType.JoinGuildExpedition, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccJoinGuildExpedition));
			break;
		case GameEventIdDefine.SoulAddExp:
		{
			ObjectGameEvent objectGameEvent = p1 as ObjectGameEvent;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(objectGameEvent._0024HHb<int>(3));
			if (configDataItemInfo != null)
			{
				if (configDataItemInfo.Rarity != Rarity.Rarity_None)
				{
					_0024xJb._0024wXe(StatisticalDataType.SoulAddExp, (int)configDataItemInfo.Rarity, 1);
				}
				_0024xJb._0024wXe(StatisticalDataType.SoulAddExp, 0, 1);
				_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccSoulLevelUp));
			}
			break;
		}
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
		{
			int p4 = (p1 as GameEventDefault).m_p1;
			_0024xJb._0024cye(p4, CharStatisticalDataType.InnerGradeUp, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterInnerGradeUp));
			break;
		}
		case GameEventIdDefine.BuyDecreaseMissionTime:
			_0024xJb._0024VXe(StatisticalDataType.BuyDecreaseMissionTime, 1);
			break;
		case GameEventIdDefine.RechargeCurrency:
			if (p1 is GameEventDefault { m_p1: var p2, m_p2: var p3 })
			{
				_0024xJb._0024wXe(StatisticalDataType.CurrencyRecharge, p2, p3);
			}
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024RRB(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024sRB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024SRB(p1 as GameEventDefault);
			break;
		}
	}

	protected virtual bool _0024wQD(GameEvent p1)
	{
		return m_interestEventIds.Contains(p1.m_eventId);
	}

	private void _0024jRB(GameEventDefault p1)
	{
		if (p1.m_p2 < 0)
		{
			_0024xJb._0024wXe(StatisticalDataType.CurrencyConsume, p1.m_p1, -p1.m_p2);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCurrencyConsume, p1.m_p1));
		}
		else
		{
			_0024xJb._0024wXe(StatisticalDataType.CurrencyGot, p1.m_p1, p1.m_p2);
		}
	}

	private void _0024JRB(GameEventDefault p1)
	{
		GameFunctionType p2 = (GameFunctionType)p1.m_p2;
		if (p1.m_p1 < 0)
		{
			_0024xJb._0024VXe(StatisticalDataType.EnergyConsume, -p1.m_p1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccEnergyConsume, -p1.m_p1));
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.DailyEnergyConsume, -p1.m_p1));
		}
		else if (p1.m_p1 > 0 && p2 == GameFunctionType.GameFunctionType_BuyEnergy)
		{
			_0024xJb._0024VXe(StatisticalDataType.EnergyBuy, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCrystalBuyEngeryTimes));
		}
	}

	private void _0024kRB(GameEventDefault p1)
	{
		_0024xJb._0024VXe(StatisticalDataType.PlayerLoginDay, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccPlayerLoginDay));
	}

	private void _0024KRB(GameEventDefault p1)
	{
		_0024xJb._0024VXe(StatisticalDataType.FriendInvite, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccFriendInvaite));
	}

	private void _0024lRB(EnumableGameEvent p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1.m_p1);
		if (configDataCardPoolInfo == null)
		{
			return;
		}
		if (p1.m_p2 == 0)
		{
			_0024xJb._0024wXe(StatisticalDataType.SelectTenCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024xJb._0024wXe(StatisticalDataType.SelectTenCard, -1, 1);
		}
		else
		{
			_0024xJb._0024wXe(StatisticalDataType.SelectSingleCard, (int)configDataCardPoolInfo.PoolType, 1);
			_0024xJb._0024wXe(StatisticalDataType.SelectSingleCard, -1, 1);
		}
		_0024xJb._0024wXe(StatisticalDataType.SelectCard, -1, p1.m_p3);
		_0024xJb._0024wXe(StatisticalDataType.SelectCard, (int)configDataCardPoolInfo.PoolType, p1.m_p3);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccSelectCard));
		if (p1.m_param == null)
		{
			return;
		}
		foreach (int item in p1.m_param)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			if (configDataCharacterInfo != null)
			{
				_0024xJb._0024wXe(StatisticalDataType.SelectCardCharacter, (int)configDataCharacterInfo.Rarity, 1);
			}
		}
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccSelectCardCharacter));
	}

	private void _0024LRB(EnumableGameEvent p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1.m_p1);
		if (configDataRiftSectionInfo == null)
		{
			return;
		}
		if (configDataRiftSectionInfo.ChapterInfo != null)
		{
			_0024xJb._0024wXe(StatisticalDataType.RiftWin, (int)configDataRiftSectionInfo.ChapterInfo.Hard, 1);
		}
		_0024xJb._0024wXe(StatisticalDataType.RiftWin, -1, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccRiftWin));
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.DailyRiftWin));
		if (p1.m_param == null)
		{
			return;
		}
		foreach (int item in p1.m_param)
		{
			_0024xJb._0024cye(item, CharStatisticalDataType.RiftWin, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterRiftWin, item));
		}
	}

	private void _0024mRB(GameEventDefault p1)
	{
		_0024xJb._0024VXe(StatisticalDataType.CharacterExpItemUse, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterUseAddExpItem));
	}

	private void _0024MRB(EnumableGameEvent p1)
	{
		_0024xJb._0024VXe(StatisticalDataType.ArenaBattle, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccArenaBattle));
		if (p1.m_p1 == 1)
		{
			_0024xJb._0024VXe(StatisticalDataType.ArenaWin, 1);
			_0024xJb._0024VXe(StatisticalDataType.ArenaConsecutiveVictory, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccArenaWin));
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.DailyArenaWin));
		}
		else if (p1.m_p1 == 0)
		{
			_0024xJb._0024WXe(StatisticalDataType.ArenaConsecutiveVictory, 0L);
		}
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccArenaConsecutiveWin));
		if (p1.m_p1 != 1 || p1.m_param == null)
		{
			return;
		}
		foreach (int item in p1.m_param)
		{
			_0024xJb._0024cye(item, CharStatisticalDataType.ArenaWin, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterArenaWin, item));
		}
	}

	private void _0024nRB(EnumableGameEvent p1)
	{
		if (p1.m_param == null || p1.m_param.Count == 0)
		{
			return;
		}
		foreach (int item in p1.m_param)
		{
			_0024xJb._0024cye(item, CharStatisticalDataType.JoinBattle, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterBattle, item));
		}
		if (p1.m_p1 != 1)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataCharAssociationInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCharAssociationInfo())
		{
			int key = item2.Key;
			int charA = item2.Value.CharA;
			int charB = item2.Value.CharB;
			if (charA > 0 && charB > 0 && p1.m_param.Contains(charA) && p1.m_param.Contains(charB))
			{
				_0024xJb._0024wXe(StatisticalDataType.CharAssociationBattleWin, key, 1);
				_0024yJb._0024StD(new EnumableGameEvent(GameEventIdDefine.AccCharacterAssociationBattleWin, key, 0, 0, 0, 0, 0, new List<int> { charA, charB }));
			}
		}
	}

	private void _0024NRB(EnumableGameEvent p1)
	{
		_0024xJb._0024wXe(StatisticalDataType.SecretsVictory, p1.m_p1, 1);
		_0024xJb._0024wXe(StatisticalDataType.SecretsVictory, -1, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccSecretsVictory));
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.DailySecretsVictory));
		if (p1.m_param == null)
		{
			return;
		}
		foreach (int item in p1.m_param)
		{
			_0024xJb._0024cye(item, CharStatisticalDataType.SecretsVictory, 1);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterSecretsWin, item));
		}
	}

	private void _0024oRB(GameEventDefault p1)
	{
		long num = _0024xJb._0024XXe(StatisticalDataType.ArrestWarrantDefeat);
		_0024xJb._0024VXe(StatisticalDataType.ArrestWarrantDefeat, p1.m_p1);
		long num2 = _0024xJb._0024XXe(StatisticalDataType.ArrestWarrantDefeat);
		_0024OrB("OnArrestWarrantDefeat oldCount:{0} newCount:{1}", num, num2);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccArrestWarrantDefect));
	}

	private void _0024ORB(EnumableGameEvent p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_p1);
		if (configDataDelegateMissionInfo == null)
		{
			return;
		}
		_0024xJb._0024wXe(StatisticalDataType.DelegateMission, -1, 1);
		_0024xJb._0024wXe(StatisticalDataType.DelegateMission, p1.m_p1, 1);
		_0024xJb._0024wXe(StatisticalDataType.QualityDelegateMission, (int)configDataDelegateMissionInfo.Quality, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.DailyDelegate));
		if (p1.m_param != null)
		{
			foreach (int item in p1.m_param)
			{
				_0024xJb._0024Cye(item, CharStatisticalDataType.DelegateMission, p1.m_p1, 1);
				_0024xJb._0024Cye(item, CharStatisticalDataType.DelegateMission, 0, 1);
				_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterDelegateMission, item));
			}
		}
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccDelegateMissionNums));
	}

	private void _0024pRB(EnumableGameEvent p1)
	{
		int p2 = p1.m_p1;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo == null)
		{
			return;
		}
		_0024xJb._0024wXe(StatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
		_0024xJb._0024wXe(StatisticalDataType.WayPointEvent, 0, 1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccWayPointEventTimes));
		foreach (int item in p1.m_param)
		{
			_0024xJb._0024Cye(item, CharStatisticalDataType.WayPointEvent, (int)configDataWayPointEventInfo.EventType, 1);
			_0024xJb._0024Cye(item, CharStatisticalDataType.WayPointEvent, 0, 1);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				if (configDataWayPointEventInfo.RandomEventCategoryInfo != null)
				{
					foreach (ConfigDataRandomEventCategoryInfo item2 in configDataWayPointEventInfo.RandomEventCategoryInfo)
					{
						_0024xJb._0024Cye(item, CharStatisticalDataType.WayPointEventFortuitous, item2.ID, 1);
					}
				}
				_0024xJb._0024Cye(item, CharStatisticalDataType.WayPointEventFortuitous, 0, 1);
			}
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterWayPointEvent, item));
		}
	}

	private void _0024PRB(GameEventDefault p1)
	{
		_0024xJb._0024VXe(StatisticalDataType.SelectRecipe, p1.m_p1);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccSelectRecipe));
	}

	private void _0024qRB(GameEventDefault p1)
	{
	}

	private void _0024QRB(GameEventDefault p1)
	{
		_0024xJb._0024wXe(StatisticalDataType.DecomposeItemCurrency, p1.m_p1, p1.m_p2);
		_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccDecomposeItemCurrency));
	}

	private void _0024rRB(ObjectGameEvent p1)
	{
		CharacterBattleStatistics characterBattleStatistics = p1._0024HHb<CharacterBattleStatistics>(0);
		int charId = characterBattleStatistics.CharId;
		if (characterBattleStatistics.Guard > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.Guard, characterBattleStatistics.Guard);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterGuard, charId));
		}
		if (characterBattleStatistics.DoubleAttack > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.DoubleAttack, characterBattleStatistics.DoubleAttack);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterDoubleAttack, charId));
		}
		if (characterBattleStatistics.ChasingStrike > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.ChasingStrike, characterBattleStatistics.ChasingStrike);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterChasingStrike, charId));
		}
		if (characterBattleStatistics.AttackFast > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.AttackFast, characterBattleStatistics.AttackFast);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterAttackFast, charId));
		}
		if (characterBattleStatistics.Dodge > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.Dodge, characterBattleStatistics.Dodge);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterDodge, charId));
		}
		if (characterBattleStatistics.Critical > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.Critical, characterBattleStatistics.Critical);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterCritical, charId));
		}
		if (characterBattleStatistics.CooperateAttack > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.CooperateAttack, characterBattleStatistics.CooperateAttack);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterCooperateAttack, charId));
		}
		if (characterBattleStatistics.Damage > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.Damage, characterBattleStatistics.Damage);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterDamage, charId));
		}
		if (characterBattleStatistics.BeDamaged > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.BeDamaged, characterBattleStatistics.BeDamaged);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterBeDamaged, charId));
		}
		if (characterBattleStatistics.Heal > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.Heal, characterBattleStatistics.Heal);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterHeal, charId));
		}
		if (characterBattleStatistics.TreasureBoxes > 0)
		{
			_0024xJb._0024cye(charId, CharStatisticalDataType.TreasureBoxes, characterBattleStatistics.TreasureBoxes);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterTreasureBoxes, charId));
		}
		foreach (KeyValuePair<int, int> item in characterBattleStatistics.UseSkill)
		{
			_0024xJb._0024Cye(charId, CharStatisticalDataType.UseSkill, item.Key, item.Value);
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccCharacterUseSkill, charId));
		}
	}

	protected void _0024RRB(EnumableGameEvent p1)
	{
		bool num = p1.m_p1 == 1;
		bool flag = p1.m_p4 == 1;
		OldRegionCopyType p2 = (OldRegionCopyType)p1.m_p2;
		_ = p1.m_p3;
		if (num)
		{
			_0024xJb._0024wXe(StatisticalDataType.OldRegionCompletedTimes, (int)p2, 1);
			if (flag)
			{
				_0024xJb._0024wXe(StatisticalDataType.OldRegionDailyFirstCompletedTimes, (int)p2, 1);
			}
			_0024yJb._0024StD(new GameEventDefault(GameEventIdDefine.AccOldRegionBattle));
		}
	}

	private void _0024sRB(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p3;
		int p4 = p1.m_p4;
		bool flag = p1.m_p5 == 1;
		bool flag2 = p1.m_p6 == 1;
		_0024xJb._0024VXe(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount, p3);
		if (p2 != -1)
		{
			_0024xJb._0024wXe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p2, p4);
		}
		_0024xJb._0024VXe(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount, p4);
		if (flag)
		{
			_0024xJb._0024VXe(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount, 1);
		}
		if (flag2)
		{
			_0024xJb._0024VXe(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount, 1);
		}
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.AccHomeCookingComplete)
		{
			m_p1 = p1.m_p1,
			m_p2 = p1.m_p2,
			m_p3 = p1.m_p3,
			m_p4 = p1.m_p4,
			m_p5 = p1.m_p5,
			m_p6 = p1.m_p6
		};
		_0024yJb._0024StD(p5);
	}

	private void _0024SRB(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		_0024PQD(StatisticalDataType.ActivityActiveValue, p2, 0L);
		_0024OrB("OnActivityRemoved, activityId", p2);
	}

	private void _0024tRB()
	{
		_0024TQD();
	}
}

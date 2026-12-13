using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompTearlessGate : GamePlayerCompTearlessGateBase, IGamePlayerCompTearlessGate, IGamePlayerCompTearlessGateBase, IGamePlayerComp, IGamePlayerTearlessGateBase, IGamePlayerTearlessGate
{
	private IGamePlayerCompBag _0024Zdb;

	private IGamePlayerCompBattle _0024aDb;

	private ITearlessGateDataContainer _0024ADb;

	public GamePlayerCompTearlessGate(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Zdb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024aDb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024ADb = _0024kPB()._0024ZLd() as ITearlessGateDataContainer;
		return true;
	}

	public void _0024ayd(List<TearlessGateResultInfo> _1)
	{
		_0024tIB(_1);
	}

	public void _0024Ayd()
	{
		_0024yic();
	}

	public void _0024byd(List<TearlessGateResultInfo> _1)
	{
		_0024tIB(_1);
	}

	public void _0024Byd(List<TearlessGateResultInfo> _1)
	{
		_0024tIB(_1);
	}

	public void _0024cyd(Grid2D _1, List<int> _1, int _1)
	{
		_0024Yic(_1, _1, _1);
	}

	public void _0024Cyd(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024aDb._0024Kpd();
		bool isWin = _1.IsWin;
		if (_1 != null && _1.m_battleState > 4)
		{
			string key = m_compBasicCtxBase._0024PeD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & isWin)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			}
			_0024zic(_1, isWin, _1.CostFatigueValue, value, _0024aDb._0024Kpd().m_deadAttackerCharIds, _1.AchievementIds);
			if (_1.RewardItems != null && _1.RewardItems.Count > 0)
			{
				_0024Zdb._0024LOd(_1.RewardItems);
			}
			if (isWin && battleResultStatInfo != null)
			{
				_0024aDb._0024aFd(m_compBattleBase._0024gfd(), _1, battleResultStatInfo._0024lEb());
			}
		}
	}

	public void _0024dyd(List<BagItem> _1)
	{
		_0024Zdb._0024LOd(_1);
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		int num = _0024nWD();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024ADb._0024wcE().Contains(item.Index))
			{
				list.Add(item.ID);
			}
		}
		_0024Zic(list);
	}

	public void _0024Dyd(List<TearlessGateResultInfo> _1)
	{
		_0024tIB(_1);
	}

	public void _0024eyd()
	{
		_0024aIc();
	}

	public void _0024Eyd(TearlessGateGameInfo _1)
	{
		_0024ADb._0024LcE(_1);
		_0024rjc();
		_0024qjc();
	}

	public TearlessGateGameInfo _0024fyd()
	{
		return _0024ADb._0024KcE();
	}

	public TearlessGateLevelInfo _0024Fyd()
	{
		return _0024ADb._0024McE();
	}

	public TearlessGateGridInfo[,] _0024gyd()
	{
		return _0024ADb._0024aCE();
	}

	public HashSet<int> _0024Gyd()
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = _0024ADb._0024wcE();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo tearlessGateWeeklyRewardRuleInfo in ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos())
		{
			if (hashSet2.Contains(tearlessGateWeeklyRewardRuleInfo.Index))
			{
				hashSet.Add(tearlessGateWeeklyRewardRuleInfo.ID);
			}
		}
		return hashSet;
	}

	public int _0024hyd()
	{
		return _0024ADb._0024vcE();
	}

	public bool _0024Hyd(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		_1 = 0;
		TearlessGateGridInfo tearlessGateGridInfo = _0024ADb._0024ACE(_1);
		if (tearlessGateGridInfo == null)
		{
			_1 = 12701;
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			_1 = 12701;
			return false;
		}
		TearlessGateStoreItem tearlessGateStoreItem = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == _1);
		if (tearlessGateStoreItem == null)
		{
			_1 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(tearlessGateStoreItem.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			_1 = 5001;
			return false;
		}
		int num = _0024NWD();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * _1;
			_0024Zdb._0024ocD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024ADb._0024lcE(), needItem.ItemId, num2));
		}
		_0024ADb._0024ECE(_1, _1, _1);
		_0024tIB(_1);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024iyd(Grid2D _1)
	{
		return _0024ADb._0024oaD(_1);
	}

	public TearlessGateStoreItem _0024Iyd(Grid2D _1, int _1)
	{
		return _0024ADb._0024OaD(_1, _1);
	}

	public bool _0024jyd(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		_1 = 0;
		TearlessGateStoreItem tearlessGateStoreItem = _0024ADb._0024PaD(_1);
		if (tearlessGateStoreItem == null)
		{
			_1 = 12758;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(tearlessGateStoreItem.StoreId);
		int num = _0024NWD();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * _1;
			_0024Zdb._0024ocD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024ADb._0024lcE(), needItem.ItemId, num2));
		}
		_0024ADb._0024GCE(_1, _1);
		_0024tIB(_1);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024Jyd()
	{
		return _0024ADb._0024paD();
	}

	public bool _0024kyd(List<TearlessGateStoreItem> _1)
	{
		int _2 = 0;
		_0024OWD(out _2);
		if (_2 > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo != null)
			{
				_0024Zdb._0024ocD(configDataItemInfo.ItemType, configDataConfigableConstInt, _2, GameFunctionType.GameFunctionType_TearlessGate);
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024ADb._0024lcE(), configDataConfigableConstInt, _2));
			}
		}
		return _0024ADb._0024gCE(_1);
	}

	public void _0024Kyd(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		_0024Kjc(_1, 1);
		_0024tIB(_1);
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.TearlessGateUseItem, _0024ADb._0024lcE(), _1, 0, 0, 0, 0, _0024ADb._0024VCE()));
	}

	public bool _0024lyd(int _1, Grid2D _1, out int _1)
	{
		_0024cIc(_1, _1);
		bool result = _0024Hjc(_1, _1, out _1);
		_0024DIc();
		return result;
	}

	public bool _0024Lyd()
	{
		return _0024Njc();
	}

	public bool _0024myd()
	{
		return _0024ojc();
	}

	private bool _0024SIB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			_0024MPB("CheckHandleResultInfo resultInfo is null");
			return false;
		}
		return true;
	}

	private void _0024tIB(List<TearlessGateResultInfo> _1)
	{
		foreach (TearlessGateResultInfo item in _1)
		{
			_0024TIB(item);
		}
	}

	private void _0024TIB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			_0024MPB("OnTearlessGateCompleteEvent error resultInfo is null");
			return;
		}
		switch (_1.ResultType)
		{
		case TearlessGateResultType.Destination:
			_0024uIB(_1 as TearlessGateDestinationEventResultInfo);
			break;
		case TearlessGateResultType.Drop:
			_0024UIB(_1 as TearlessGateDropEventResultInfo);
			break;
		case TearlessGateResultType.Cost:
			_0024vIB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ReviveCharacter:
			_0024VIB(_1 as TearlessGateReviveCharacterEventResultInfo);
			break;
		case TearlessGateResultType.ChangeFatigue:
			_0024wIB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.RevealGrid:
			_0024WIB(_1 as TearlessGateRevealGridEventResultInfo);
			break;
		case TearlessGateResultType.PerfectExploration:
			_0024xIB(_1 as TearlessGatePerfectExplorationEventResultInfo);
			break;
		case TearlessGateResultType.Battle:
			_0024XIB(_1 as TearlessGateBattleEventResultInfo);
			break;
		case TearlessGateResultType.PlaceEvent:
			_0024yIB(_1 as TearlessGatePlaceEventEventResultInfo);
			break;
		case TearlessGateResultType.Damage:
			_0024YIB(_1 as TearlessGateDamageUnitResultInfo);
			break;
		case TearlessGateResultType.Heal:
			_0024zIB(_1 as TearlessGateHealResultInfo);
			break;
		case TearlessGateResultType.ReplaceGrid:
			_0024ZIB(_1 as TearlessGateReplaceGridResultInfo);
			break;
		case TearlessGateResultType.GameStart:
			_0024ajB(_1 as TearlessGateGameStartResultInfo);
			break;
		case TearlessGateResultType.EnterHiddenLevel:
			_0024AjB(_1 as TearlessGateEnterHiddenLevelResultInfo);
			break;
		case TearlessGateResultType.MonsterBuf:
			_0024bjB(_1 as TearlessGateMonsterBufChangeResultInfo);
			break;
		case TearlessGateResultType.CurLevelBuf:
			_0024BjB(_1 as TearlessGateCurLevelBufChangeResultInfo);
			break;
		case TearlessGateResultType.ChangeFabaoEnergy:
			_0024cjB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ChangeItemRarity:
			_0024CjB(_1 as TearlessGateChangeItemRarityEventResultInfo);
			break;
		}
		if (_1 is TearlessGateEventResultInfo { EventId: >0 } tearlessGateEventResultInfo)
		{
			_0024AIc(tearlessGateEventResultInfo.EventId);
		}
	}

	private void _0024uIB(TearlessGateDestinationEventResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		_0024OHe();
		if (_1.NextLevelInfo != null)
		{
			if (_1.NextLevelGroupConfId == -1)
			{
				_0024ADb._0024NcE(_1.NextLevelInfo);
				_0024ADb._0024QcE(_0024ADb._0024PcE() + 1);
			}
			else
			{
				_0024ADb._0024mcE(_1.NextLevelGroupConfId);
				_0024ADb._0024NcE(_1.NextLevelInfo);
				_0024ADb._0024QcE(1);
			}
			_0024ADb._0024fCE(_1.ResidentShopInfo);
		}
		else
		{
			_0024ADb._0024NcE(null);
		}
		_0024oHe();
	}

	private void _0024UIB(TearlessGateDropEventResultInfo _1)
	{
		_0024Zdb._0024LOd(_1.DropItems);
		foreach (BagItem dropItem in _1.DropItems)
		{
			if (dropItem != null && dropItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024ADb._0024JCE(TearlessGateStatType.AddItem, dropItem.m_itemId, dropItem.m_count);
			}
		}
	}

	private void _0024vIB(TearlessGateEventResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024MPB("OnHandleCostEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
				m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateEventInfo.ID.ToString());
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024ADb._0024lcE(), configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2));
			}
		}
	}

	private void _0024VIB(TearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			_0024ADb._0024ScE(_1.ReviveCharIdList);
		}
	}

	private void _0024wIB(TearlessGateEventResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024MPB("OnHandleChangeFatigueEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				_0024ADb._0024UcE(configDataTearlessGateEventInfo.Param1);
			}
		}
	}

	private void _0024WIB(TearlessGateRevealGridEventResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			_0024EjB(revealedGridInfo);
		}
	}

	private void _0024xIB(TearlessGatePerfectExplorationEventResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			_0024EjB(revealedGridInfo);
		}
		_0024Zdb._0024LOd(_1.RewardItems);
	}

	private void _0024XIB(TearlessGateBattleEventResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		_0024Zdb._0024LOd(_1.RewardItems);
		foreach (BagItem rewardItem in _1.RewardItems)
		{
			if (rewardItem != null && rewardItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024ADb._0024JCE(TearlessGateStatType.AddItem, rewardItem.m_itemId, rewardItem.m_count);
			}
		}
	}

	private void _0024yIB(TearlessGatePlaceEventEventResultInfo _1)
	{
		if (_0024SIB(_1) && _1.PlacedGridInfo != null)
		{
			_0024ADb._0024BCE(_1.PlacedGridInfo);
		}
	}

	private void _0024YIB(TearlessGateDamageUnitResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			if (_0024iWD(damageViewInfo.Damage.Target) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024zmb(damageViewInfo.Damage);
			}
		}
	}

	private void _0024zIB(TearlessGateHealResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		foreach (TearlessGateHealViewInfo healViewInfo in _1.HealViewInfos)
		{
			if (_0024iWD(healViewInfo.HealInfo.DestGrid) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024Zmb(healViewInfo.HealInfo);
			}
		}
	}

	private void _0024ZIB(TearlessGateReplaceGridResultInfo _1)
	{
		if (_0024SIB(_1) && _1.GridInfo != null)
		{
			_0024EjB(_1.GridInfo);
		}
	}

	private void _0024ajB(TearlessGateGameStartResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			_0024Xic(_1.GameInfo);
		}
	}

	private void _0024AjB(TearlessGateEnterHiddenLevelResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			int num = _0024ADb._0024OcE();
			int num2 = num + 1;
			_0024ujc(num, num2);
			if (_1.LevelInfo != null)
			{
				_0024ADb._0024ocE(_1.LevelInfo);
			}
			_0024ADb._0024pcE(num2);
		}
	}

	private void _0024bjB(TearlessGateMonsterBufChangeResultInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1.Pos);
		if (tearlessGateMonster != null && !_1.IsAdd)
		{
			tearlessGateMonster._0024FKc(_1.BufId);
		}
	}

	private void _0024BjB(TearlessGateCurLevelBufChangeResultInfo _1)
	{
		if (_1.IsAdd)
		{
			_0024jie(_1.BufId);
		}
	}

	private void _0024cjB(TearlessGateEventResultInfo _1)
	{
		if (_0024SIB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024MPB("OnHandleChangeFabaoEnergyEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				int num = Math.Max(0, Math.Min(_0024ADb._0024wCE() + configDataTearlessGateEventInfo.Param1, _0024SIc()));
				_0024ADb._0024WCE(num);
			}
		}
	}

	private void _0024CjB(TearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (!_0024SIB(_1))
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId) == null)
		{
			_0024MPB("OnHandleChangeItemRarityEventResultInfo error eventConf is null pos={0}", _1.Pos);
			return;
		}
		_0024Zdb._0024LOd(_1.ToItemList);
		foreach (int fromItemId in _1.FromItemIdList)
		{
			_0024Zdb._0024ocD(ItemType.ItemType_TearlessGateSecret, fromItemId, 1, GameFunctionType.GameFunctionType_TearlessGate);
		}
	}

	public IEnumerable<int> _0024Myd()
	{
		return _0024ADb._0024ycE();
	}

	public int _0024nyd(int _1, int _1 = 0)
	{
		_0024cIc(Grid2D.Null, _1);
		try
		{
			return _0024djB(_1, _1);
		}
		finally
		{
			_0024DIc();
		}
	}

	public int _0024Nyd(int _1)
	{
		_0024cIc(Grid2D.Null, _1);
		try
		{
			return _0024DjB(_1);
		}
		finally
		{
			_0024DIc();
		}
	}

	public int _0024oyd(int _1, int _1 = 0)
	{
		int num = _0024SWD(_1);
		_0024CIc(Grid2D.Null, _1, num);
		try
		{
			return _0024djB(num, _1);
		}
		finally
		{
			_0024DIc();
		}
	}

	public int _0024Oyd(int _1)
	{
		int num = _0024SWD(_1);
		_0024CIc(Grid2D.Null, _1, num);
		try
		{
			return _0024DjB(num);
		}
		finally
		{
			_0024DIc();
		}
	}

	private int _0024djB(int _1, int _1 = 0)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024ejB(_1, _1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			int result = value._0024XJc(_1);
			_0024DIc();
			return result;
		}
		return 0;
	}

	private int _0024DjB(int _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024ejB(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			return value._0024YJc();
		}
		return 0;
	}

	private ConfigDataTearlessGateDamageInfo _0024ejB(int _1, int _1 = 0)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.EffectConfs.Count == 0)
		{
			return null;
		}
		if (_1 >= configDataTearlessGateItemInfo.EffectConfs.Count)
		{
			return null;
		}
		ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = configDataTearlessGateItemInfo.EffectConfs.get_Item(_1);
		if (configDataTearlessGateEffectInfo.EffectType != TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
	}

	private void _0024EjB(TearlessGateGridInfo _1)
	{
		_0024ADb._0024BCE(_1);
		if (_1 is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			_0024sjc(tearlessGateBattleGridInfo);
		}
	}

	public void _0024pyd(int _1)
	{
		_0024djc(_1);
	}

	public void _0024Pyd(int _1)
	{
		_0024ejc(_1);
	}

	public void _0024qyd(int _1, int _1)
	{
		_0024fjc(_1, _1);
	}

	public bool _0024Qyd(int _1)
	{
		return _0024ADb._0024RCE().Contains(_1);
	}

	public bool _0024ryd(int _1)
	{
		return _0024ADb._0024SCE().Contains(_1);
	}

	public bool _0024Ryd(int _1)
	{
		return _0024ADb._0024TCE().Contains(_1);
	}

	public int _0024syd(int _1)
	{
		return _0024Gjc(_1);
	}

	public bool _0024Syd(int _1, int _1)
	{
		return _0024gjc(_1, _1);
	}

	public ITearlessGateBuf _0024tyd(int _1)
	{
		return _0024HIc(_1);
	}

	public void _0024Tyd(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1)
	{
		_0024ADb._0024WCE(_0024ADb._0024wCE() - _1);
		_0024tIB(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateUseFaBao, _0024ADb._0024lcE(), _1));
	}

	public int _0024uyd(int _1)
	{
		int num = _0024SWD(_1);
		_0024CIc(Grid2D.Null, _1, num);
		int result = _0024sIc(_1);
		_0024DIc();
		return result;
	}

	public int _0024Uyd()
	{
		return _0024SIc();
	}

	public bool _0024vyd()
	{
		return _0024UIc();
	}

	public IEnumerable<Grid2D> _0024Vyd(SkillFormType _1, Grid2D _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024iWD(_1);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024By(this, tearlessGateGridInfo, _1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			yield return item.Pos;
		}
		listUsePool._0024Hf();
	}
}

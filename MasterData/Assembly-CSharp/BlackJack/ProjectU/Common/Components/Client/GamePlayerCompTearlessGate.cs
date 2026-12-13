using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompTearlessGate : GamePlayerCompTearlessGateBase, IGamePlayerCompTearlessGate, IGamePlayerCompTearlessGateBase, IGamePlayerComp, IGamePlayerTearlessGateBase, IGamePlayerTearlessGate
{
	private IGamePlayerCompBag _0024wfb;

	private IGamePlayerCompBattle _0024Wfb;

	private ITearlessGateDataContainer _0024xfb;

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
		_0024wfb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024Wfb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024xfb = _0024fQB()._0024CQd() as ITearlessGateDataContainer;
		return true;
	}

	public void _0024kCD(List<TearlessGateResultInfo> _1)
	{
		_0024fJB(_1);
	}

	public void _0024KCD()
	{
		_0024XKc();
	}

	public void _0024lCD(List<TearlessGateResultInfo> _1)
	{
		_0024fJB(_1);
	}

	public void _0024LCD(List<TearlessGateResultInfo> _1)
	{
		_0024fJB(_1);
	}

	public void _0024mCD(Grid2D _1, List<int> _1, int _1)
	{
		_0024yKc(_1, _1, _1);
	}

	public void _0024MCD(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Wfb._0024OTd();
		bool isWin = _1.IsWin;
		if (_1 != null && _1.m_battleState > 4)
		{
			string key = m_compBasicCtxBase._0024ojD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & isWin)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			}
			_0024YKc(_1, isWin, _1.CostFatigueValue, value, _0024Wfb._0024OTd().m_deadAttackerCharIds, _1.AchievementIds);
			if (_1.RewardItems != null && _1.RewardItems.Count > 0)
			{
				_0024wfb._0024Ptd(_1.RewardItems);
			}
			if (isWin && battleResultStatInfo != null)
			{
				_0024Wfb._0024Ckd(m_compBattleBase._0024iJd(), _1, battleResultStatInfo._0024MEb());
			}
		}
	}

	public void _0024nCD(List<BagItem> _1)
	{
		_0024wfb._0024Ptd(_1);
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		int num = _0024Ece();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024xfb._0024EjE().Contains(item.Index))
			{
				list.Add(item.ID);
			}
		}
		_0024zKc(list);
	}

	public void _0024NCD(List<TearlessGateResultInfo> _1)
	{
		_0024fJB(_1);
	}

	public void _0024oCD()
	{
		_0024ZKc();
	}

	public void _0024OCD(TearlessGateGameInfo _1)
	{
		_0024xfb._0024uIE(_1);
		_0024QLc();
		_0024PLc();
	}

	public TearlessGateGameInfo _0024pCD()
	{
		return _0024xfb._0024tIE();
	}

	public TearlessGateLevelInfo _0024PCD()
	{
		return _0024xfb._0024vIE();
	}

	public TearlessGateGridInfo[,] _0024qCD()
	{
		return _0024xfb._0024IjE();
	}

	public HashSet<int> _0024QCD()
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = _0024xfb._0024EjE();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo tearlessGateWeeklyRewardRuleInfo in ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos())
		{
			if (hashSet2.Contains(tearlessGateWeeklyRewardRuleInfo.Index))
			{
				hashSet.Add(tearlessGateWeeklyRewardRuleInfo.ID);
			}
		}
		return hashSet;
	}

	public int _0024rCD()
	{
		return _0024xfb._0024DjE();
	}

	public bool _0024RCD(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		_1 = 0;
		TearlessGateGridInfo tearlessGateGridInfo = _0024xfb._0024jjE(_1);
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
		int num = _0024fce();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * _1;
			_0024wfb._0024MhD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024xfb._0024TIE(), needItem.ItemId, num2));
		}
		_0024xfb._0024njE(_1, _1, _1);
		_0024fJB(_1);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024sCD(Grid2D _1)
	{
		return _0024xfb._0024LfD(_1);
	}

	public TearlessGateStoreItem _0024SCD(Grid2D _1, int _1)
	{
		return _0024xfb._0024mfD(_1, _1);
	}

	public bool _0024tCD(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		_1 = 0;
		TearlessGateStoreItem tearlessGateStoreItem = _0024xfb._0024nfD(_1);
		if (tearlessGateStoreItem == null)
		{
			_1 = 12758;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(tearlessGateStoreItem.StoreId);
		int num = _0024fce();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * _1;
			_0024wfb._0024MhD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024xfb._0024TIE(), needItem.ItemId, num2));
		}
		_0024xfb._0024pjE(_1, _1);
		_0024fJB(_1);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024TCD()
	{
		return _0024xfb._0024MfD();
	}

	public bool _0024uCD(List<TearlessGateStoreItem> _1)
	{
		int _2 = 0;
		_0024gce(out _2);
		if (_2 > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo != null)
			{
				_0024wfb._0024MhD(configDataItemInfo.ItemType, configDataConfigableConstInt, _2, GameFunctionType.GameFunctionType_TearlessGate);
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024xfb._0024TIE(), configDataConfigableConstInt, _2));
			}
		}
		return _0024xfb._0024OjE(_1);
	}

	public void _0024UCD(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		_0024kLc(_1, 1);
		_0024fJB(_1);
		m_compEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.TearlessGateUseItem, _0024xfb._0024TIE(), _1, 0, 0, 0, 0, _0024xfb._0024eJE()));
	}

	public bool _0024vCD(int _1, Grid2D _1, out int _1)
	{
		_0024Blc(_1, _1);
		bool result = _0024hLc(_1, _1, out _1);
		_0024dlc();
		return result;
	}

	public bool _0024VCD()
	{
		return _0024nLc();
	}

	public bool _0024wCD()
	{
		return _0024NLc();
	}

	private bool _0024EJB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			_0024HQB("CheckHandleResultInfo resultInfo is null");
			return false;
		}
		return true;
	}

	private void _0024fJB(List<TearlessGateResultInfo> _1)
	{
		foreach (TearlessGateResultInfo item in _1)
		{
			_0024FJB(item);
		}
	}

	private void _0024FJB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			_0024HQB("OnTearlessGateCompleteEvent error resultInfo is null");
			return;
		}
		switch (_1.ResultType)
		{
		case TearlessGateResultType.Destination:
			_0024gJB(_1 as TearlessGateDestinationEventResultInfo);
			break;
		case TearlessGateResultType.Drop:
			_0024GJB(_1 as TearlessGateDropEventResultInfo);
			break;
		case TearlessGateResultType.Cost:
			_0024hJB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ReviveCharacter:
			_0024HJB(_1 as TearlessGateReviveCharacterEventResultInfo);
			break;
		case TearlessGateResultType.ChangeFatigue:
			_0024iJB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.RevealGrid:
			_0024IJB(_1 as TearlessGateRevealGridEventResultInfo);
			break;
		case TearlessGateResultType.PerfectExploration:
			_0024jJB(_1 as TearlessGatePerfectExplorationEventResultInfo);
			break;
		case TearlessGateResultType.Battle:
			_0024JJB(_1 as TearlessGateBattleEventResultInfo);
			break;
		case TearlessGateResultType.PlaceEvent:
			_0024kJB(_1 as TearlessGatePlaceEventEventResultInfo);
			break;
		case TearlessGateResultType.Damage:
			_0024KJB(_1 as TearlessGateDamageUnitResultInfo);
			break;
		case TearlessGateResultType.Heal:
			_0024lJB(_1 as TearlessGateHealResultInfo);
			break;
		case TearlessGateResultType.ReplaceGrid:
			_0024LJB(_1 as TearlessGateReplaceGridResultInfo);
			break;
		case TearlessGateResultType.GameStart:
			_0024mJB(_1 as TearlessGateGameStartResultInfo);
			break;
		case TearlessGateResultType.EnterHiddenLevel:
			_0024MJB(_1 as TearlessGateEnterHiddenLevelResultInfo);
			break;
		case TearlessGateResultType.MonsterBuf:
			_0024nJB(_1 as TearlessGateMonsterBufChangeResultInfo);
			break;
		case TearlessGateResultType.CurLevelBuf:
			_0024NJB(_1 as TearlessGateCurLevelBufChangeResultInfo);
			break;
		case TearlessGateResultType.ChangeFabaoEnergy:
			_0024oJB(_1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ChangeItemRarity:
			_0024OJB(_1 as TearlessGateChangeItemRarityEventResultInfo);
			break;
		}
		if (_1 is TearlessGateEventResultInfo { EventId: >0 } tearlessGateEventResultInfo)
		{
			_0024alc(tearlessGateEventResultInfo.EventId);
		}
	}

	private void _0024gJB(TearlessGateDestinationEventResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		_0024Aoe();
		if (_1.NextLevelInfo != null)
		{
			if (_1.NextLevelGroupConfId == -1)
			{
				_0024xfb._0024wIE(_1.NextLevelInfo);
				_0024xfb._0024zIE(_0024xfb._0024yIE() + 1);
			}
			else
			{
				_0024xfb._0024UIE(_1.NextLevelGroupConfId);
				_0024xfb._0024wIE(_1.NextLevelInfo);
				_0024xfb._0024zIE(1);
			}
			_0024xfb._0024NjE(_1.ResidentShopInfo);
		}
		else
		{
			_0024xfb._0024wIE(null);
		}
		_0024aoe();
	}

	private void _0024GJB(TearlessGateDropEventResultInfo _1)
	{
		_0024wfb._0024Ptd(_1.DropItems);
		foreach (BagItem dropItem in _1.DropItems)
		{
			if (dropItem != null && dropItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024xfb._0024sjE(TearlessGateStatType.AddItem, dropItem.m_itemId, dropItem.m_count);
			}
		}
	}

	private void _0024hJB(TearlessGateEventResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024HQB("OnHandleCostEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateEventInfo.ID.ToString());
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024xfb._0024TIE(), configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2));
			}
		}
	}

	private void _0024HJB(TearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			_0024xfb._0024bjE(_1.ReviveCharIdList);
		}
	}

	private void _0024iJB(TearlessGateEventResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024HQB("OnHandleChangeFatigueEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				_0024xfb._0024djE(configDataTearlessGateEventInfo.Param1);
			}
		}
	}

	private void _0024IJB(TearlessGateRevealGridEventResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			_0024QJB(revealedGridInfo);
		}
	}

	private void _0024jJB(TearlessGatePerfectExplorationEventResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			_0024QJB(revealedGridInfo);
		}
		_0024wfb._0024Ptd(_1.RewardItems);
	}

	private void _0024JJB(TearlessGateBattleEventResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		_0024wfb._0024Ptd(_1.RewardItems);
		foreach (BagItem rewardItem in _1.RewardItems)
		{
			if (rewardItem != null && rewardItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024xfb._0024sjE(TearlessGateStatType.AddItem, rewardItem.m_itemId, rewardItem.m_count);
			}
		}
	}

	private void _0024kJB(TearlessGatePlaceEventEventResultInfo _1)
	{
		if (_0024EJB(_1) && _1.PlacedGridInfo != null)
		{
			_0024xfb._0024kjE(_1.PlacedGridInfo);
		}
	}

	private void _0024KJB(TearlessGateDamageUnitResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			if (_0024ZBe(damageViewInfo.Damage.Target) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024CMb(damageViewInfo.Damage);
			}
		}
	}

	private void _0024lJB(TearlessGateHealResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		foreach (TearlessGateHealViewInfo healViewInfo in _1.HealViewInfos)
		{
			if (_0024ZBe(healViewInfo.HealInfo.DestGrid) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024dMb(healViewInfo.HealInfo);
			}
		}
	}

	private void _0024LJB(TearlessGateReplaceGridResultInfo _1)
	{
		if (_0024EJB(_1) && _1.GridInfo != null)
		{
			_0024QJB(_1.GridInfo);
		}
	}

	private void _0024mJB(TearlessGateGameStartResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			_0024xKc(_1.GameInfo);
		}
	}

	private void _0024MJB(TearlessGateEnterHiddenLevelResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			int num = _0024xfb._0024xIE();
			int num2 = num + 1;
			_0024TLc(num, num2);
			if (_1.LevelInfo != null)
			{
				_0024xfb._0024WIE(_1.LevelInfo);
			}
			_0024xfb._0024XIE(num2);
		}
	}

	private void _0024nJB(TearlessGateMonsterBufChangeResultInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1.Pos);
		if (tearlessGateMonster != null && !_1.IsAdd)
		{
			tearlessGateMonster._0024fnc(_1.BufId);
		}
	}

	private void _0024NJB(TearlessGateCurLevelBufChangeResultInfo _1)
	{
		if (_1.IsAdd)
		{
			_0024voe(_1.BufId);
		}
	}

	private void _0024oJB(TearlessGateEventResultInfo _1)
	{
		if (_0024EJB(_1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024HQB("OnHandleChangeFabaoEnergyEventResultInfo error eventConf is null pos={0}", _1.Pos);
			}
			else
			{
				int num = Math.Max(0, Math.Min(_0024xfb._0024EJE() + configDataTearlessGateEventInfo.Param1, _0024slc()));
				_0024xfb._0024fJE(num);
			}
		}
	}

	private void _0024OJB(TearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (!_0024EJB(_1))
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId) == null)
		{
			_0024HQB("OnHandleChangeItemRarityEventResultInfo error eventConf is null pos={0}", _1.Pos);
			return;
		}
		_0024wfb._0024Ptd(_1.ToItemList);
		foreach (int fromItemId in _1.FromItemIdList)
		{
			_0024wfb._0024MhD(ItemType.ItemType_TearlessGateSecret, fromItemId, 1, GameFunctionType.GameFunctionType_TearlessGate);
		}
	}

	public IEnumerable<int> _0024WCD()
	{
		return _0024xfb._0024GjE();
	}

	public int _0024xCD(int _1, int _1 = 0)
	{
		_0024Blc(Grid2D.Null, _1);
		try
		{
			return _0024pJB(_1, _1);
		}
		finally
		{
			_0024dlc();
		}
	}

	public int _0024XCD(int _1)
	{
		_0024Blc(Grid2D.Null, _1);
		try
		{
			return _0024PJB(_1);
		}
		finally
		{
			_0024dlc();
		}
	}

	public int _0024yCD(int _1, int _1 = 0)
	{
		int num = _0024kce(_1);
		_0024clc(Grid2D.Null, _1, num);
		try
		{
			return _0024pJB(num, _1);
		}
		finally
		{
			_0024dlc();
		}
	}

	public int _0024YCD(int _1)
	{
		int num = _0024kce(_1);
		_0024clc(Grid2D.Null, _1, num);
		try
		{
			return _0024PJB(num);
		}
		finally
		{
			_0024dlc();
		}
	}

	private int _0024pJB(int _1, int _1 = 0)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024qJB(_1, _1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			int result = value._0024xmc(_1);
			_0024dlc();
			return result;
		}
		return 0;
	}

	private int _0024PJB(int _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024qJB(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			return value._0024ymc();
		}
		return 0;
	}

	private ConfigDataTearlessGateDamageInfo _0024qJB(int _1, int _1 = 0)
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

	private void _0024QJB(TearlessGateGridInfo _1)
	{
		_0024xfb._0024kjE(_1);
		if (_1 is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			_0024RLc(tearlessGateBattleGridInfo);
		}
	}

	public void _0024zCD(int _1)
	{
		_0024CLc(_1);
	}

	public void _0024ZCD(int _1)
	{
		_0024DLc(_1);
	}

	public void _0024adD(int _1, int _1)
	{
		_0024ELc(_1, _1);
	}

	public bool _0024AdD(int _1)
	{
		return _0024xfb._0024aJE().Contains(_1);
	}

	public bool _0024bdD(int _1)
	{
		return _0024xfb._0024bJE().Contains(_1);
	}

	public bool _0024BdD(int _1)
	{
		return _0024xfb._0024cJE().Contains(_1);
	}

	public int _0024cdD(int _1)
	{
		return _0024gLc(_1);
	}

	public bool _0024CdD(int _1, int _1)
	{
		return _0024FLc(_1, _1);
	}

	public ITearlessGateBuf _0024ddD(int _1)
	{
		return _0024hlc(_1);
	}

	public void _0024DdD(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1)
	{
		_0024xfb._0024fJE(_0024xfb._0024EJE() - _1);
		_0024fJB(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateUseFaBao, _0024xfb._0024TIE(), _1));
	}

	public int _0024edD(int _1)
	{
		int num = _0024kce(_1);
		_0024clc(Grid2D.Null, _1, num);
		int result = _0024Rlc(_1);
		_0024dlc();
		return result;
	}

	public int _0024EdD()
	{
		return _0024slc();
	}

	public bool _0024fdD()
	{
		return _0024ulc();
	}

	public IEnumerable<Grid2D> _0024FdD(SkillFormType _1, Grid2D _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZBe(_1);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024by(this, tearlessGateGridInfo, _1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			yield return item.Pos;
		}
		listUsePool._0024if();
	}
}

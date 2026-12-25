using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompTearlessGate : GamePlayerCompTearlessGateBase, IGamePlayerCompTearlessGate, IGamePlayerCompTearlessGateBase, IGamePlayerComp, IGamePlayerTearlessGateBase, IGamePlayerTearlessGate
{
	private IGamePlayerCompBag _0024TFb;

	private IGamePlayerCompBattle _0024uFb;

	private ITearlessGateDataContainer _0024UFb;

	public GamePlayerCompTearlessGate(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024TFb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024uFb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024UFb = _0024NrB()._0024ERd() as ITearlessGateDataContainer;
		return true;
	}

	public void _0024mDD(List<TearlessGateResultInfo> p1)
	{
		_0024NkB(p1);
	}

	public void _0024MDD()
	{
		_0024LLc();
	}

	public void _0024nDD(List<TearlessGateResultInfo> p1)
	{
		_0024NkB(p1);
	}

	public void _0024NDD(List<TearlessGateResultInfo> p1)
	{
		_0024NkB(p1);
	}

	public void _0024oDD(Grid2D p1, List<int> p2, int p3)
	{
		_0024mLc(p1, p2, p3);
	}

	public void _0024ODD(Grid2D p1, BattleRecord p2, TearlessGateBattleFinishResult p3)
	{
		BattleResultStatInfo battleResultStatInfo = _0024uFb._0024QUd();
		bool isWin = p3.IsWin;
		if (p2 != null && p2.m_battleState > 4)
		{
			string key = m_compBasicCtxBase._0024qkD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & isWin)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			}
			_0024MLc(p1, isWin, p3.CostFatigueValue, value, _0024uFb._0024QUd().m_deadAttackerCharIds, p3.AchievementIds);
			if (p3.RewardItems != null && p3.RewardItems.Count > 0)
			{
				_0024TFb._0024Rud(p3.RewardItems);
			}
			if (isWin && battleResultStatInfo != null)
			{
				_0024uFb._0024Eld(m_compBattleBase._0024kKd(), p2, battleResultStatInfo._0024Sfb());
			}
		}
	}

	public void _0024pDD(List<BagItem> p1)
	{
		_0024TFb._0024Rud(p1);
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		int num = _0024Gde();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024UFb._0024vkE().Contains(item.Index))
			{
				list.Add(item.ID);
			}
		}
		_0024nLc(list);
	}

	public void _0024PDD(List<TearlessGateResultInfo> p1)
	{
		_0024NkB(p1);
	}

	public void _0024qDD()
	{
		_0024NLc();
	}

	public void _0024QDD(TearlessGateGameInfo p1)
	{
		_0024UFb._0024KkE(p1);
		_0024EMc();
		_0024DMc();
	}

	public TearlessGateGameInfo _0024rDD()
	{
		return _0024UFb._0024JkE();
	}

	public TearlessGateLevelInfo _0024RDD()
	{
		return _0024UFb._0024LkE();
	}

	public TearlessGateGridInfo[,] _0024sDD()
	{
		return _0024UFb._0024zkE();
	}

	public HashSet<int> _0024SDD()
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = _0024UFb._0024vkE();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo tearlessGateWeeklyRewardRuleInfo in ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos())
		{
			if (hashSet2.Contains(tearlessGateWeeklyRewardRuleInfo.Index))
			{
				hashSet.Add(tearlessGateWeeklyRewardRuleInfo.ID);
			}
		}
		return hashSet;
	}

	public int _0024tDD()
	{
		return _0024UFb._0024ukE();
	}

	public bool _0024TDD(Grid2D p1, int p2, int p3, List<TearlessGateResultInfo> p4, out int p5)
	{
		p5 = 0;
		TearlessGateGridInfo tearlessGateGridInfo = _0024UFb._0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			p5 = 12701;
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			p5 = 12701;
			return false;
		}
		TearlessGateStoreItem tearlessGateStoreItem = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == p2);
		if (tearlessGateStoreItem == null)
		{
			p5 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(tearlessGateStoreItem.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			p5 = 5001;
			return false;
		}
		int num = _0024hde();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * p3;
			_0024TFb._0024OiD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024UFb._0024kkE(), needItem.ItemId, num2));
		}
		_0024UFb._0024DKE(p1, p2, p3);
		_0024NkB(p4);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024uDD(Grid2D p1)
	{
		return _0024UFb._0024NgD(p1);
	}

	public TearlessGateStoreItem _0024UDD(Grid2D p1, int p2)
	{
		return _0024UFb._0024ogD(p1, p2);
	}

	public bool _0024vDD(int p1, int p2, List<TearlessGateResultInfo> p3, out int p4)
	{
		p4 = 0;
		TearlessGateStoreItem tearlessGateStoreItem = _0024UFb._0024pgD(p1);
		if (tearlessGateStoreItem == null)
		{
			p4 = 12758;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(tearlessGateStoreItem.StoreId);
		int num = _0024hde();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			int num2 = count * p2;
			_0024TFb._0024OiD(needItem.ItemType, needItem.ItemId, num2, GameFunctionType.GameFunctionType_TearlessGate);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024UFb._0024kkE(), needItem.ItemId, num2));
		}
		_0024UFb._0024FKE(p1, p2);
		_0024NkB(p3);
		return true;
	}

	public IEnumerable<TearlessGateStoreItem> _0024VDD()
	{
		return _0024UFb._0024OgD();
	}

	public bool _0024wDD(List<TearlessGateStoreItem> p1)
	{
		int p2 = 0;
		_0024ide(out p2);
		if (p2 > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo != null)
			{
				_0024TFb._0024OiD(configDataItemInfo.ItemType, configDataConfigableConstInt, p2, GameFunctionType.GameFunctionType_TearlessGate);
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024UFb._0024kkE(), configDataConfigableConstInt, p2));
			}
		}
		return _0024UFb._0024fKE(p1);
	}

	public void _0024WDD(int p1, Grid2D p2, List<TearlessGateResultInfo> p3)
	{
		_0024ymc(p1, 1);
		_0024NkB(p3);
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.TearlessGateUseItem, _0024UFb._0024kkE(), p1, 0, 0, 0, 0, _0024UFb._0024UKE()));
	}

	public bool _0024xDD(int p1, Grid2D p2, out int p3)
	{
		_0024PLc(p2, p1);
		bool result = _0024vmc(p1, p2, out p3);
		_0024rLc();
		return result;
	}

	public bool _0024XDD()
	{
		return _0024bMc();
	}

	public bool _0024yDD()
	{
		return _0024BMc();
	}

	private bool _0024nkB(TearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			_0024qrB("CheckHandleResultInfo resultInfo is null");
			return false;
		}
		return true;
	}

	private void _0024NkB(List<TearlessGateResultInfo> p1)
	{
		foreach (TearlessGateResultInfo item in p1)
		{
			_0024okB(item);
		}
	}

	private void _0024okB(TearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			_0024qrB("OnTearlessGateCompleteEvent error resultInfo is null");
			return;
		}
		switch (p1.ResultType)
		{
		case TearlessGateResultType.Destination:
			_0024OkB(p1 as TearlessGateDestinationEventResultInfo);
			break;
		case TearlessGateResultType.Drop:
			_0024pkB(p1 as TearlessGateDropEventResultInfo);
			break;
		case TearlessGateResultType.Cost:
			_0024PkB(p1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ReviveCharacter:
			_0024qkB(p1 as TearlessGateReviveCharacterEventResultInfo);
			break;
		case TearlessGateResultType.ChangeFatigue:
			_0024QkB(p1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.RevealGrid:
			_0024rkB(p1 as TearlessGateRevealGridEventResultInfo);
			break;
		case TearlessGateResultType.PerfectExploration:
			_0024RkB(p1 as TearlessGatePerfectExplorationEventResultInfo);
			break;
		case TearlessGateResultType.Battle:
			_0024skB(p1 as TearlessGateBattleEventResultInfo);
			break;
		case TearlessGateResultType.PlaceEvent:
			_0024SkB(p1 as TearlessGatePlaceEventEventResultInfo);
			break;
		case TearlessGateResultType.Damage:
			_0024tkB(p1 as TearlessGateDamageUnitResultInfo);
			break;
		case TearlessGateResultType.Heal:
			_0024TkB(p1 as TearlessGateHealResultInfo);
			break;
		case TearlessGateResultType.ReplaceGrid:
			_0024ukB(p1 as TearlessGateReplaceGridResultInfo);
			break;
		case TearlessGateResultType.GameStart:
			_0024UkB(p1 as TearlessGateGameStartResultInfo);
			break;
		case TearlessGateResultType.EnterHiddenLevel:
			_0024vkB(p1 as TearlessGateEnterHiddenLevelResultInfo);
			break;
		case TearlessGateResultType.MonsterBuf:
			_0024VkB(p1 as TearlessGateMonsterBufChangeResultInfo);
			break;
		case TearlessGateResultType.CurLevelBuf:
			_0024wkB(p1 as TearlessGateCurLevelBufChangeResultInfo);
			break;
		case TearlessGateResultType.ChangeFabaoEnergy:
			_0024WkB(p1 as TearlessGateEventResultInfo);
			break;
		case TearlessGateResultType.ChangeItemRarity:
			_0024xkB(p1 as TearlessGateChangeItemRarityEventResultInfo);
			break;
		}
		if (p1 is TearlessGateEventResultInfo { EventId: >0 } tearlessGateEventResultInfo)
		{
			_0024oLc(tearlessGateEventResultInfo.EventId);
		}
	}

	private void _0024OkB(TearlessGateDestinationEventResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		_0024Ppe();
		if (p1.NextLevelInfo != null)
		{
			if (p1.NextLevelGroupConfId == -1)
			{
				_0024UFb._0024MkE(p1.NextLevelInfo);
				_0024UFb._0024PkE(_0024UFb._0024OkE() + 1);
			}
			else
			{
				_0024UFb._0024lkE(p1.NextLevelGroupConfId);
				_0024UFb._0024MkE(p1.NextLevelInfo);
				_0024UFb._0024PkE(1);
			}
			_0024UFb._0024eKE(p1.ResidentShopInfo);
		}
		else
		{
			_0024UFb._0024MkE(null);
		}
		_0024ppe();
	}

	private void _0024pkB(TearlessGateDropEventResultInfo p1)
	{
		_0024TFb._0024Rud(p1.DropItems);
		foreach (BagItem dropItem in p1.DropItems)
		{
			if (dropItem != null && dropItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024UFb._0024IKE(TearlessGateStatType.AddItem, dropItem.m_itemId, dropItem.m_count);
			}
		}
	}

	private void _0024PkB(TearlessGateEventResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024qrB("OnHandleCostEventResultInfo error eventConf is null pos={0}", p1.Pos);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateEventInfo.ID.ToString());
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCostItem, _0024UFb._0024kkE(), configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2));
			}
		}
	}

	private void _0024qkB(TearlessGateReviveCharacterEventResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			_0024UFb._0024RkE(p1.ReviveCharIdList);
		}
	}

	private void _0024QkB(TearlessGateEventResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024qrB("OnHandleChangeFatigueEventResultInfo error eventConf is null pos={0}", p1.Pos);
			}
			else
			{
				_0024UFb._0024TkE(configDataTearlessGateEventInfo.Param1);
			}
		}
	}

	private void _0024rkB(TearlessGateRevealGridEventResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			_0024zkB(revealedGridInfo);
		}
	}

	private void _0024RkB(TearlessGatePerfectExplorationEventResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		foreach (TearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			_0024zkB(revealedGridInfo);
		}
		_0024TFb._0024Rud(p1.RewardItems);
	}

	private void _0024skB(TearlessGateBattleEventResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		_0024TFb._0024Rud(p1.RewardItems);
		foreach (BagItem rewardItem in p1.RewardItems)
		{
			if (rewardItem != null && rewardItem.m_itemId == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))
			{
				_0024UFb._0024IKE(TearlessGateStatType.AddItem, rewardItem.m_itemId, rewardItem.m_count);
			}
		}
	}

	private void _0024SkB(TearlessGatePlaceEventEventResultInfo p1)
	{
		if (_0024nkB(p1) && p1.PlacedGridInfo != null)
		{
			_0024UFb._0024AKE(p1.PlacedGridInfo);
		}
	}

	private void _0024tkB(TearlessGateDamageUnitResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		foreach (TearlessGateDamageViewInfo damageViewInfo in p1.DamageViewInfos)
		{
			if (_0024Bde(damageViewInfo.Damage.Target) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024Inb(damageViewInfo.Damage);
			}
		}
	}

	private void _0024TkB(TearlessGateHealResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		foreach (TearlessGateHealViewInfo healViewInfo in p1.HealViewInfos)
		{
			if (_0024Bde(healViewInfo.HealInfo.DestGrid) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				tearlessGateBattleGridInfo._0024jnb(healViewInfo.HealInfo);
			}
		}
	}

	private void _0024ukB(TearlessGateReplaceGridResultInfo p1)
	{
		if (_0024nkB(p1) && p1.GridInfo != null)
		{
			_0024zkB(p1.GridInfo);
		}
	}

	private void _0024UkB(TearlessGateGameStartResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			_0024lLc(p1.GameInfo);
		}
	}

	private void _0024vkB(TearlessGateEnterHiddenLevelResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			int num = _0024UFb._0024NkE();
			int num2 = num + 1;
			_0024HMc(num, num2);
			if (p1.LevelInfo != null)
			{
				_0024UFb._0024nkE(p1.LevelInfo);
			}
			_0024UFb._0024okE(num2);
		}
	}

	private void _0024VkB(TearlessGateMonsterBufChangeResultInfo p1)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1.Pos);
		if (tearlessGateMonster != null && !p1.IsAdd)
		{
			tearlessGateMonster._0024tNc(p1.BufId);
		}
	}

	private void _0024wkB(TearlessGateCurLevelBufChangeResultInfo p1)
	{
		if (p1.IsAdd)
		{
			_0024kPe(p1.BufId);
		}
	}

	private void _0024WkB(TearlessGateEventResultInfo p1)
	{
		if (_0024nkB(p1))
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_0024qrB("OnHandleChangeFabaoEnergyEventResultInfo error eventConf is null pos={0}", p1.Pos);
			}
			else
			{
				int p2 = Math.Max(0, Math.Min(_0024UFb._0024vKE() + configDataTearlessGateEventInfo.Param1, _0024gmc()));
				_0024UFb._0024VKE(p2);
			}
		}
	}

	private void _0024xkB(TearlessGateChangeItemRarityEventResultInfo p1)
	{
		if (!_0024nkB(p1))
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId) == null)
		{
			_0024qrB("OnHandleChangeItemRarityEventResultInfo error eventConf is null pos={0}", p1.Pos);
			return;
		}
		_0024TFb._0024Rud(p1.ToItemList);
		foreach (int fromItemId in p1.FromItemIdList)
		{
			_0024TFb._0024OiD(ItemType.ItemType_TearlessGateSecret, fromItemId, 1, GameFunctionType.GameFunctionType_TearlessGate);
		}
	}

	public IEnumerable<int> _0024YDD()
	{
		return _0024UFb._0024xkE();
	}

	public int _0024zDD(int p1, int p2 = 0)
	{
		_0024PLc(Grid2D.Null, p1);
		try
		{
			return _0024XkB(p1, p2);
		}
		finally
		{
			_0024rLc();
		}
	}

	public int _0024ZDD(int p1)
	{
		_0024PLc(Grid2D.Null, p1);
		try
		{
			return _0024ykB(p1);
		}
		finally
		{
			_0024rLc();
		}
	}

	public int _0024aeD(int p1, int p2 = 0)
	{
		int num = _0024mde(p1);
		_0024qLc(Grid2D.Null, p1, num);
		try
		{
			return _0024XkB(num, p2);
		}
		finally
		{
			_0024rLc();
		}
	}

	public int _0024AeD(int p1)
	{
		int num = _0024mde(p1);
		_0024qLc(Grid2D.Null, p1, num);
		try
		{
			return _0024ykB(num);
		}
		finally
		{
			_0024rLc();
		}
	}

	private int _0024XkB(int p1, int p2 = 0)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024YkB(p1, p2);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			int result = value._0024lnc(p2);
			_0024rLc();
			return result;
		}
		return 0;
	}

	private int _0024ykB(int p1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = _0024YkB(p1);
		if (configDataTearlessGateDamageInfo == null)
		{
			return 0;
		}
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(configDataTearlessGateDamageInfo.ID, out value))
		{
			return value._0024mnc();
		}
		return 0;
	}

	private ConfigDataTearlessGateDamageInfo _0024YkB(int p1, int p2 = 0)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.EffectConfs.Count == 0)
		{
			return null;
		}
		if (p2 >= configDataTearlessGateItemInfo.EffectConfs.Count)
		{
			return null;
		}
		ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = configDataTearlessGateItemInfo.EffectConfs.get_Item(p2);
		if (configDataTearlessGateEffectInfo.EffectType != TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
	}

	private void _0024zkB(TearlessGateGridInfo p1)
	{
		_0024UFb._0024AKE(p1);
		if (p1 is TearlessGateBattleGridInfo p2)
		{
			_0024FMc(p2);
		}
	}

	public void _0024beD(int p1)
	{
		_0024Qmc(p1);
	}

	public void _0024BeD(int p1)
	{
		_0024Rmc(p1);
	}

	public void _0024ceD(int p1, int p2)
	{
		_0024Smc(p1, p2);
	}

	public bool _0024CeD(int p1)
	{
		return _0024UFb._0024QKE().Contains(p1);
	}

	public bool _0024deD(int p1)
	{
		return _0024UFb._0024RKE().Contains(p1);
	}

	public bool _0024DeD(int p1)
	{
		return _0024UFb._0024SKE().Contains(p1);
	}

	public int _0024eeD(int p1)
	{
		return _0024umc(p1);
	}

	public bool _0024EeD(int p1, int p2)
	{
		return _0024Tmc(p1, p2);
	}

	public ITearlessGateBuf _0024feD(int p1)
	{
		return _0024vLc(p1);
	}

	public void _0024FeD(int p1, Grid2D p2, int p3, List<TearlessGateResultInfo> p4)
	{
		_0024UFb._0024VKE(_0024UFb._0024vKE() - p3);
		_0024NkB(p4);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateUseFaBao, _0024UFb._0024kkE(), p1));
	}

	public int _0024geD(int p1)
	{
		int p2 = _0024mde(p1);
		_0024qLc(Grid2D.Null, p1, p2);
		int result = _0024Fmc(p1);
		_0024rLc();
		return result;
	}

	public int _0024GeD()
	{
		return _0024gmc();
	}

	public bool _0024heD()
	{
		return _0024imc();
	}

	public IEnumerable<Grid2D> _0024HeD(SkillFormType p1, Grid2D p2)
	{
		TearlessGateGridInfo p3 = _0024Bde(p2);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024Dy(this, p3, p1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			yield return item.Pos;
		}
		listUsePool._0024if();
	}
}

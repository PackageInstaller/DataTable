using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

public class GlobalStoreSystem : ReactiveSystemBase<Game>, IEnterStateSystem, ISystem
{
	private IAllOfMatcher _matcher;

	private GameStoreMode _storeConfig;

	private GlobalStoreComponent _globalStoreComponent;

	protected override void OnCreate()
	{
		base.OnCreate();
		_matcher = Matcher<Game>.AllOf<PlayerStoreComponent>();
		IGroup obj = GetContext<Game>().GetGroup(_matcher);
		monitors += obj.OnAdded(OnAddPlayerStoreComponent);
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		Entity[] entities = GetWorld().GetContexts().GetContext<Game>().GetEntities(_matcher);
		if (entities != null && entities.Length != 0)
		{
			Entity[] array = entities;
			for (int i = 0; i < array.Length; i++)
			{
				PlayerStoreComponent component = array[i].GetComponent<PlayerStoreComponent, Game>();
				StoreUtils.CheckRefreshTimes(GetWorld(), component);
			}
		}
	}

	public void EnterState()
	{
		if (CheckStoreValid())
		{
			Entity[] entities = GetWorld().GetContexts().GetContext<Game>().GetEntities(_matcher);
			if (entities != null && entities.Length != 0)
			{
				OnAddPlayerStoreComponent(entities);
			}
		}
	}

	private bool CheckStoreValid()
	{
		Tables tables = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		GameStateComponent singletonComponent = GetWorld().GetSingletonComponent<GameStateComponent>();
		_storeConfig = tables.TbGameStoreMode.Get((int)singletonComponent.GameMode);
		if (_storeConfig == null || !_storeConfig.IsShow)
		{
			return false;
		}
		return true;
	}

	private void OnAddPlayerStoreComponent(Entity[] entities)
	{
		_globalStoreComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		if (!_globalStoreComponent.isInit)
		{
			_globalStoreComponent.isInit = true;
			InitGloabalStoreComp(_globalStoreComponent);
		}
		foreach (Entity playerEntity in entities)
		{
			InitPlayerStoreComp(_globalStoreComponent, playerEntity);
		}
	}

	private void OnAddPlayerStoreComponent(List<Entity> entities)
	{
		if (!CheckStoreValid())
		{
			return;
		}
		_globalStoreComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		if (!_globalStoreComponent.isInit)
		{
			_globalStoreComponent.isInit = true;
			InitGloabalStoreComp(_globalStoreComponent);
		}
		foreach (Entity entity in entities)
		{
			InitPlayerStoreComp(_globalStoreComponent, entity);
		}
	}

	private void InitGloabalStoreComp(GlobalStoreComponent globalStoreComponent)
	{
		GetWorld().GetSingletonComponent<GameStateComponent>();
		Tables tables = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		globalStoreComponent.CurrencyID = _storeConfig.CurrencyId;
		int num = 0;
		for (int i = 0; i < _storeConfig.ExpList.Count; i++)
		{
			num += _storeConfig.ExpList[i];
			globalStoreComponent.ExpIntervalList.Add(num);
		}
		globalStoreComponent.Exp_Refresh = _storeConfig.RefreshExp;
		globalStoreComponent.RefreshTimes = _storeConfig.RefreshTimes;
		globalStoreComponent.RefreshInterval = _storeConfig.RefreshInterval;
		globalStoreComponent.RefreshCost = _storeConfig.RefreshCost;
		globalStoreComponent.RoundRefreshType = _storeConfig.RoundResetType;
		globalStoreComponent.RoundRefreshTimesArr = _storeConfig.RefreshArr;
		globalStoreComponent.RoundVipRefreshTimesArr = _storeConfig.VipRefreshArr;
		globalStoreComponent.DemotionType = (eStoreScope)_storeConfig.DemotionType;
		globalStoreComponent.DemotionFactor = _storeConfig.DemotionFactor;
		globalStoreComponent.AutoRefreshType = (eStoreScope)_storeConfig.AutoRefreshType;
		TbGameStoreGroup tbGameStoreGroup = tables.TbGameStoreGroup;
		TbGameStore tbGameStore = tables.TbGameStore;
		foreach (int groupId in _storeConfig.GroupIds)
		{
			GameStoreGroup gameStoreGroup = tbGameStoreGroup.Get(groupId);
			if (gameStoreGroup == null)
			{
				continue;
			}
			foreach (int item in gameStoreGroup.ItemType)
			{
				InGameGoodsType inGameGoodsType = (InGameGoodsType)item;
				globalStoreComponent.GoodsTypeGroupDic.Add(inGameGoodsType, gameStoreGroup);
				switch (inGameGoodsType)
				{
				case InGameGoodsType.SpBD:
					globalStoreComponent.RoleBDGoodsNum = gameStoreGroup.ItemCount;
					InitGoodsCfg(tbGameStore, globalStoreComponent.RoleBDGradeGoodsIdMap, gameStoreGroup.GoodsLst);
					break;
				case InGameGoodsType.NmlBD:
					globalStoreComponent.NormalBDGoodsNum = gameStoreGroup.ItemCount;
					InitGoodsCfg(tbGameStore, globalStoreComponent.NormalBDGradeGoodsIdMap, gameStoreGroup.GoodsLst);
					break;
				}
			}
		}
		GameConst gameConst = tables.TbGameConst.Get(91016);
		GameConst gameConst2 = tables.TbGameConst.Get(91007);
		GameConst gameConst3 = tables.TbGameConst.Get(91004);
		GameConst gameConst4 = tables.TbGameConst.Get(91005);
		GameConst gameConst5 = tables.TbGameConst.Get(91006);
		GameConst gameConst6 = tables.TbGameConst.Get(91018);
		globalStoreComponent.RecommendFactor = gameConst.IntData;
		globalStoreComponent.CounterDelayTime = gameConst2.IntData;
		globalStoreComponent.CounterNum = gameConst3.IntData;
		globalStoreComponent.CounterRatio = gameConst4.IntArray;
		globalStoreComponent.CounterEconomicValue = gameConst5.IntData;
		globalStoreComponent.RecommandCounterRatio = gameConst6.IntArray;
	}

	private void InitGoodsCfg(TbGameStore tb, Dictionary<int, int> gradeGoodsIdMap, List<int> goodsIds)
	{
		gradeGoodsIdMap.Clear();
		for (int i = 0; i < goodsIds.Count; i++)
		{
			GameStore gameStore = tb.Get(goodsIds[i]);
			if (gameStore != null)
			{
				gradeGoodsIdMap.Add(gameStore.Args, gameStore.Id);
			}
		}
	}

	private void InitPlayerStoreComp(GlobalStoreComponent globalStoreComponent, Entity playerEntity)
	{
		PlayerStoreComponent component = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		if (component == null || component.isInit)
		{
			return;
		}
		component.isInit = true;
		int num = 0;
		uint playerId = playerEntity.GetComponent<PlayerIdComponent, Game>().PlayerId;
		DsaSyncBaseComponent singletonComponent = GetWorld().GetSingletonComponent<DsaSyncBaseComponent>();
		if (singletonComponent != null && singletonComponent.NormalPlayerSyncInfos.ContainsKey(playerId) && singletonComponent.NormalPlayerSyncInfos[playerId] is BattlePlayerSyncInfo && (singletonComponent.NormalPlayerSyncInfos[playerId] as BattlePlayerSyncInfo).StoreAddRefreshCount != 0 && _storeConfig.VipRefreshArr.Count > 0)
		{
			num = _storeConfig.VipRefreshArr[0];
		}
		PlayerBDDataComponent component2 = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component2 != null)
		{
			component.curExp = 0;
			component.curLevel = 1;
			component.curRefreshTimes = 0;
			int refresh_timesLimit = globalStoreComponent.RefreshTimes + num;
			component.refresh_timesLimit = refresh_timesLimit;
			component.vipRefreshCount = num;
			StoreUtils.SetRoundRefreshTimes(GetWorld(), globalStoreComponent, component, 0);
			if (globalStoreComponent.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.SpBD, out GameStoreGroup value))
			{
				if (value.BuyLimitArr.Count > 0 && value.BuyLimitArr[0] >= 0)
				{
					component.remainRoleBdBuyTimes = value.BuyLimitArr[0];
				}
				else
				{
					component.remainRoleBdBuyTimes = int.MaxValue;
				}
			}
			if (globalStoreComponent.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.NmlBD, out GameStoreGroup value2))
			{
				if (value2.BuyLimitArr.Count > 0 && value2.BuyLimitArr[0] >= 0)
				{
					component.remainNormalBdBuyTimes = value2.BuyLimitArr[0];
				}
				else
				{
					component.remainNormalBdBuyTimes = int.MaxValue;
				}
			}
			StoreUtils.RefreshPlayerStore(GetWorld(), playerEntity, globalStoreComponent, component, component2);
		}
		component.buyGoodsType = (PreferGoodsType)RandomUtil.worldRandomInt(0, 4);
		NotifyStoreChangeClient(GetWorld(), playerEntity, component);
	}

	public void NotifyStoreChangeClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp)
	{
		StoreUtils.NotifyStoreChangeClient(world, playerEntity, playerStoreComp);
	}
}

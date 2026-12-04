using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelBattleStore : ModelBase
{
	private int _currencyId;

	public int RefreshTimes;

	public bool RefreshTimesIsHide;

	public int RefreshInterval;

	public int RefreshCost;

	public List<int> ExpIntervalList = new List<int>();

	public int AutoOpenStore;

	public Dictionary<int, int> RoleBDGradeGoodsIdMap = new Dictionary<int, int>();

	public Dictionary<int, int> BDGradeGoodsIdMap = new Dictionary<int, int>();

	public InGameGoodsType GoodsType;

	public int GoodsIndex;

	public bool SingleGoodsRefresh;

	private bool isInit;

	private bool isFirstGame;

	private int next_notifyValue;

	private int cur_maxCost;

	public bool InPurchase;

	public Dictionary<int, int> SuitTagMap = new Dictionary<int, int>();

	private Func<int, bool> _hasSuitTagFunc;

	private const int ComboClickTimes = 5;

	private Random _random;

	public int CurrencyId
	{
		get
		{
			if (!isInit)
			{
				InitConfig();
			}
			return _currencyId;
		}
	}

	public Func<int, bool> HasSuitTagFunc
	{
		get
		{
			if (_hasSuitTagFunc == null)
			{
				_hasSuitTagFunc = HasSuitTag;
			}
			return _hasSuitTagFunc;
		}
	}

	protected override void Ctor()
	{
		base.Ctor();
	}

	protected override void Dtor()
	{
		base.Dtor();
	}

	protected override void OnReset()
	{
	}

	public bool SelectGoods(InGameGoodsType goodsType, int goodsIndex)
	{
		if (GoodsType == goodsType && GoodsIndex == goodsIndex)
		{
			return false;
		}
		GoodsType = goodsType;
		GoodsIndex = goodsIndex;
		Signals.Get<BattleStoreSelectSignal>().Dispatch();
		return true;
	}

	public int GetSpecialBDGoodsId(int gradeLv)
	{
		if (!isInit)
		{
			InitConfig();
		}
		if (RoleBDGradeGoodsIdMap.ContainsKey(gradeLv))
		{
			return RoleBDGradeGoodsIdMap.get_Item(gradeLv);
		}
		return 0;
	}

	public int GetBDGoodsIdByGrade(int gradeLv)
	{
		if (!isInit)
		{
			InitConfig();
		}
		if (BDGradeGoodsIdMap.ContainsKey(gradeLv))
		{
			return BDGradeGoodsIdMap.get_Item(gradeLv);
		}
		return 0;
	}

	public void CheckNextShowValue(PlayerStoreComponent storeComp, int cur_num, bool clearCache)
	{
		if (storeComp == null)
		{
			return;
		}
		if (!isInit)
		{
			InitConfig();
		}
		if (clearCache)
		{
			next_notifyValue = cur_num;
		}
		int num = int.MaxValue;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (GoodsInfo roleBDGoods in storeComp.roleBDGoodsList)
		{
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(roleBDGoods.actuaId);
			if (passiveSkillGroup == null)
			{
				continue;
			}
			if (num3 == 0)
			{
				num3 = passiveSkillGroup.GradeLevel;
				num4 = passiveSkillGroup.GradeLevel;
			}
			else if (num3 > passiveSkillGroup.GradeLevel)
			{
				num3 = passiveSkillGroup.GradeLevel;
			}
			else
			{
				if (num4 >= passiveSkillGroup.GradeLevel)
				{
					continue;
				}
				num4 = passiveSkillGroup.GradeLevel;
			}
			GameStore gameStore = PbConfigManager.GetTables().TbGameStore.Get(GetSpecialBDGoodsId(num3));
			if (gameStore.ItemPrice > next_notifyValue && num > gameStore.ItemPrice)
			{
				num = gameStore.ItemPrice;
			}
			if (num2 < gameStore.ItemPrice)
			{
				num2 = gameStore.ItemPrice;
			}
		}
		GameStore gameStore2 = PbConfigManager.GetTables().TbGameStore.Get(GetSpecialBDGoodsId(num4));
		cur_maxCost = gameStore2.ItemPrice;
		num3 = 0;
		num4 = 0;
		foreach (GoodsInfo normalBDGoods in storeComp.normalBDGoodsList)
		{
			PassiveSkillGroup passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(normalBDGoods.actuaId);
			if (passiveSkillGroup2 == null)
			{
				continue;
			}
			if (num3 == 0)
			{
				num3 = passiveSkillGroup2.GradeLevel;
				num4 = passiveSkillGroup2.GradeLevel;
			}
			else if (num3 > passiveSkillGroup2.GradeLevel)
			{
				num3 = passiveSkillGroup2.GradeLevel;
			}
			else
			{
				if (num4 >= passiveSkillGroup2.GradeLevel)
				{
					continue;
				}
				num4 = passiveSkillGroup2.GradeLevel;
			}
			GameStore gameStore3 = PbConfigManager.GetTables().TbGameStore.Get(GetBDGoodsIdByGrade(num3));
			if (gameStore3.ItemPrice > next_notifyValue && num > gameStore3.ItemPrice)
			{
				num = gameStore3.ItemPrice;
			}
			if (num2 < gameStore3.ItemPrice)
			{
				num2 = gameStore3.ItemPrice;
			}
		}
		GameStore gameStore4 = PbConfigManager.GetTables().TbGameStore.Get(GetBDGoodsIdByGrade(num4));
		if (cur_maxCost < gameStore4.ItemPrice)
		{
			cur_maxCost = gameStore4.ItemPrice;
		}
		if (num2 <= next_notifyValue || num > num2 || num == int.MaxValue)
		{
			next_notifyValue = -1;
		}
		else
		{
			next_notifyValue = num;
		}
	}

	public int GetNextNotifyValue()
	{
		return next_notifyValue;
	}

	public int GetCurMaxCost()
	{
		return cur_maxCost;
	}

	public void GetNextLevelExp(int exp, out int lastLvExp, out int nextNeedExp, out int level)
	{
		lastLvExp = 0;
		nextNeedExp = 0;
		level = 0;
		for (int i = 0; i < ExpIntervalList.Count; i++)
		{
			int num = ExpIntervalList.get_Item(i);
			if (exp >= num)
			{
				exp -= num;
				lastLvExp += num;
				continue;
			}
			level = i + 1;
			nextNeedExp = num;
			return;
		}
		level = ExpIntervalList.Count + 1;
	}

	private void InitConfig()
	{
		isInit = true;
		RoleBDGradeGoodsIdMap.Clear();
		BDGradeGoodsIdMap.Clear();
		GameStateComponent singletonComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
		GameStoreMode gameStoreMode = PbConfigManager.GetTables().TbGameStoreMode.Get((int)singletonComponent.GameMode);
		if (gameStoreMode != null)
		{
			_currencyId = gameStoreMode.CurrencyId;
			RefreshTimes = gameStoreMode.RefreshTimes;
			RefreshTimesIsHide = gameStoreMode.RefreshTimesIsHide > 0;
			RefreshInterval = gameStoreMode.RefreshInterval;
			RefreshCost = gameStoreMode.RefreshCost;
			ExpIntervalList = gameStoreMode.ExpList;
			if (!MonoSingleton<GuideManager>.Instance.CheckPlayerGuideCountByMode((int)singletonComponent.GameMode))
			{
				AutoOpenStore = gameStoreMode.AutoOpenStore;
			}
			else
			{
				AutoOpenStore = 0;
			}
			TbGameStore tbGameStore = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables()
				.TbGameStore;
			for (int i = 0; i < gameStoreMode.GroupIds.Count; i++)
			{
				GameStoreGroup gameStoreGroup = PbConfigManager.GetTables().TbGameStoreGroup.Get(gameStoreMode.GroupIds.get_Item(i));
				if (gameStoreGroup == null)
				{
					continue;
				}
				foreach (int item in gameStoreGroup.ItemType)
				{
					switch ((InGameGoodsType)(ushort)item)
					{
					case InGameGoodsType.SpBD:
						InitGoodsCfg(tbGameStore, RoleBDGradeGoodsIdMap, gameStoreGroup.GoodsLst);
						break;
					case InGameGoodsType.NmlBD:
						InitGoodsCfg(tbGameStore, BDGradeGoodsIdMap, gameStoreGroup.GoodsLst);
						break;
					}
				}
			}
		}
		isFirstGame = MonoSingleton<GuideManager>.Instance.IsFirstGuideGame();
	}

	private void InitGoodsCfg(TbGameStore tb, Dictionary<int, int> gradeGoodsIdMap, List<int> goodsIds)
	{
		gradeGoodsIdMap.Clear();
		for (int i = 0; i < goodsIds.Count; i++)
		{
			GameStore gameStore = tb.Get(goodsIds.get_Item(i));
			if (gameStore != null)
			{
				gradeGoodsIdMap.Add(gameStore.Args, gameStore.Id);
			}
		}
	}

	public void AddSuitTag(int tagId)
	{
		if (SuitTagMap.ContainsKey(tagId))
		{
			SuitTagMap.get_Item(tagId)++;
		}
		else
		{
			SuitTagMap.set_Item(tagId, 1);
		}
	}

	public bool HasSuitTag(int tagId)
	{
		if (SuitTagMap.ContainsKey(tagId))
		{
			return SuitTagMap.get_Item(tagId) > 0;
		}
		return false;
	}

	public int GetComboClickCheckTimes()
	{
		if (!isFirstGame)
		{
			return 0;
		}
		return 5;
	}

	public void SetComboClickDisable()
	{
		isFirstGame = false;
	}

	public void OnDoubleClickSwitch()
	{
		isFirstGame = false;
	}

	public void SetEnterBackPackWayIcon(Image img, EEnterBackPackWay way)
	{
		switch (way)
		{
		case EEnterBackPackWay.KillPlayer:
			UIUtils.SetImageAsync(2701, img, small: true);
			break;
		case EEnterBackPackWay.AssistKillPlayer:
			UIUtils.SetImageAsync(2704, img, small: true);
			break;
		case EEnterBackPackWay.KillMinionWave:
		case EEnterBackPackWay.KillJungleMonsters:
			UIUtils.SetImageAsync(2705, img, small: true);
			break;
		case EEnterBackPackWay.Interact:
		case EEnterBackPackWay.Mission:
		case EEnterBackPackWay.DropItem:
			UIUtils.SetImageAsync(2702, img, small: true);
			break;
		case EEnterBackPackWay.KillTurret:
		case EEnterBackPackWay.TurretArmor:
			UIUtils.SetImageAsync(2703, img, small: true);
			break;
		case EEnterBackPackWay.PayloadControlBot:
		case EEnterBackPackWay.PayloadFirstCrossCheckPoint:
			UIUtils.SetImageAsync(2707, img, small: true);
			break;
		case EEnterBackPackWay.TeamIncrement:
			UIUtils.SetImageAsync(2706, img, small: true);
			break;
		case EEnterBackPackWay.NaturalIncrement:
		case EEnterBackPackWay.FlowAdd:
		case EEnterBackPackWay.Reissue:
		case EEnterBackPackWay.Sell:
			break;
		}
	}

	private bool GetRandom()
	{
		if (_random == null)
		{
			_random = new Random();
		}
		if (_random.Next(0, 2) > 0)
		{
			return true;
		}
		return false;
	}

	public bool GetNormalBDRecommand(PlayerStoreComponent storeComp, out int recommandIdx)
	{
		bool flag = false;
		bool flag2 = false;
		recommandIdx = -1;
		int num = 0;
		for (int i = 0; i < storeComp.normalBDGoodsList.Count; i++)
		{
			GameStore gameStore = PbConfigManager.GetTables().TbGameStore.Get(storeComp.normalBDGoodsList.get_Item(i).goodsId);
			if (storeComp.normalBDGoodsList.get_Item(i).weight > 0)
			{
				if (!flag)
				{
					flag2 = false;
					recommandIdx = i;
					num = gameStore.Args;
					flag = true;
				}
				else if (storeComp.normalBDGoodsList.get_Item(i).weight > storeComp.normalBDGoodsList.get_Item(recommandIdx).weight)
				{
					flag2 = false;
					recommandIdx = i;
					num = gameStore.Args;
				}
				else
				{
					if (storeComp.normalBDGoodsList.get_Item(i).weight != storeComp.normalBDGoodsList.get_Item(recommandIdx).weight)
					{
						continue;
					}
					if (gameStore.Args > num)
					{
						flag2 = false;
						recommandIdx = i;
						num = gameStore.Args;
					}
					else if (gameStore.Args == num)
					{
						flag2 = true;
						if (GetRandom())
						{
							recommandIdx = i;
						}
					}
				}
			}
			else
			{
				if (flag)
				{
					continue;
				}
				if (recommandIdx > 0)
				{
					if (gameStore.Args > num)
					{
						recommandIdx = i;
						num = gameStore.Args;
					}
				}
				else
				{
					recommandIdx = i;
					num = gameStore.Args;
				}
			}
		}
		if (flag2)
		{
			GoodsInfo value = storeComp.normalBDGoodsList.get_Item(recommandIdx);
			value.weight++;
			storeComp.normalBDGoodsList.set_Item(recommandIdx, value);
		}
		return flag;
	}

	public bool GetRoleBDRecommand(PlayerStoreComponent storeComp, out int recommandIdx)
	{
		bool flag = false;
		bool flag2 = false;
		recommandIdx = -1;
		int num = 0;
		for (int i = 0; i < storeComp.roleBDGoodsList.Count; i++)
		{
			GameStore gameStore = PbConfigManager.GetTables().TbGameStore.Get(storeComp.roleBDGoodsList.get_Item(i).goodsId);
			if (storeComp.roleBDGoodsList.get_Item(i).weight > 1000)
			{
				if (!flag)
				{
					flag2 = false;
					recommandIdx = i;
					num = gameStore.Args;
					flag = true;
				}
				else if (storeComp.roleBDGoodsList.get_Item(i).weight > storeComp.roleBDGoodsList.get_Item(recommandIdx).weight)
				{
					flag2 = false;
					recommandIdx = i;
					num = gameStore.Args;
				}
				else
				{
					if (storeComp.roleBDGoodsList.get_Item(i).weight != storeComp.roleBDGoodsList.get_Item(recommandIdx).weight)
					{
						continue;
					}
					if (gameStore.Args > num)
					{
						flag2 = false;
						recommandIdx = i;
						num = gameStore.Args;
					}
					else if (gameStore.Args == num)
					{
						flag2 = true;
						if (GetRandom())
						{
							recommandIdx = i;
						}
					}
				}
			}
			else
			{
				if (flag)
				{
					continue;
				}
				if (recommandIdx >= 0)
				{
					if (gameStore.Args > num)
					{
						recommandIdx = i;
						num = gameStore.Args;
					}
				}
				else
				{
					recommandIdx = i;
					num = gameStore.Args;
				}
			}
		}
		if (flag2)
		{
			GoodsInfo value = storeComp.roleBDGoodsList.get_Item(recommandIdx);
			value.weight++;
			storeComp.roleBDGoodsList.set_Item(recommandIdx, value);
		}
		return flag;
	}
}

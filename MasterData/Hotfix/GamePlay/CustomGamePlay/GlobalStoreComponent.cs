using System.Collections.Generic;
using CSnap.Core;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GlobalStoreComponent : BaseComponent
{
	public bool AllowPurchase = true;

	public bool isInit;

	public int CurrencyID;

	public int RefreshTimes;

	public int RefreshInterval;

	public int RefreshCost;

	public int RoundRefreshType;

	public List<int> RoundRefreshTimesArr;

	public List<int> RoundVipRefreshTimesArr;

	public Dictionary<InGameGoodsType, GameStoreGroup> GoodsTypeGroupDic = new Dictionary<InGameGoodsType, GameStoreGroup>();

	public int RoleBDGoodsNum;

	public int NormalBDGoodsNum;

	public Dictionary<int, int> RoleBDGradeGoodsIdMap = new Dictionary<int, int>();

	public Dictionary<int, int> NormalBDGradeGoodsIdMap = new Dictionary<int, int>();

	public Dictionary<uint, int> PreorderPlayerMap = new Dictionary<uint, int>();

	public List<int> ExpIntervalList = new List<int>();

	public int Exp_Refresh;

	public eStoreScope DemotionType;

	public int DemotionFactor;

	public eStoreScope AutoRefreshType;

	public bool isRecommendValid;

	public int RecommendFactor;

	public int CounterDelayTime;

	public int CounterNum;

	public List<int> CounterRatio;

	public int CounterEconomicValue;

	public List<int> RecommandCounterRatio;

	public int GetGoodsIdByBD(World world, InGameGoodsType goodsType, int actualId)
	{
		int value = 0;
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(actualId);
		if (passiveSkillGroup != null)
		{
			switch (goodsType)
			{
			case InGameGoodsType.SpBD:
				RoleBDGradeGoodsIdMap.TryGetValue(passiveSkillGroup.GradeLevel, out value);
				break;
			case InGameGoodsType.NmlBD:
				NormalBDGradeGoodsIdMap.TryGetValue(passiveSkillGroup.GradeLevel, out value);
				break;
			}
		}
		return value;
	}

	public override void OnReset()
	{
		AllowPurchase = true;
		isInit = false;
		CurrencyID = 0;
		RefreshTimes = 0;
		RefreshInterval = 0;
		RefreshCost = 0;
		RoundRefreshTimesArr = null;
		RoundVipRefreshTimesArr = null;
		GoodsTypeGroupDic.Clear();
		RoleBDGradeGoodsIdMap.Clear();
		NormalBDGradeGoodsIdMap.Clear();
		PreorderPlayerMap.Clear();
		RoleBDGoodsNum = 0;
		NormalBDGoodsNum = 0;
		ExpIntervalList.Clear();
		Exp_Refresh = 0;
		DemotionFactor = 0;
	}
}

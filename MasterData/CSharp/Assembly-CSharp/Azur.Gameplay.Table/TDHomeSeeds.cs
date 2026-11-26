using System.Collections.Generic;
using System.Linq;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDHomeSeeds
{
	private List<string> pathList;

	private List<Vector3> pathOffsetList;

	public int rowOffset;

	public List<string> dropPathList => OnGetDropPathList();

	public List<Vector3> dropOffsetPathList => OnGetDropOffsetPathList();

	public int id => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> fieldType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 1));

	public int cropType => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString cropName => Singleton<TableMgr>.Instance.GetLangStr("home_seeds", TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 3));

	public int cropStar => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 4);

	public int nextLevelSeedId => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 5);

	public int cropID => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 6);

	public string cropUnlockCondition => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString cropUnlockConditionVStr => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 7);

	public string upgradeCondition => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString upgradeConditionVStr => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 8);

	public int harvestType => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 9);

	public LangString numShow => Singleton<TableMgr>.Instance.GetLangStr("home_seeds", TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 10));

	public int dropType => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> corpUpgrade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> homeDropId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 13));

	public int homeDropId_exp => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> upgrade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> harvestUpgrade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 16));

	public List<int> harvestSurprise => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 17));

	public int harvestSurprise_exp => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 18);

	public string cancelWithdraw => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString cancelWithdrawVStr => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 19);

	public List<int> homeDropSeedId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 20));

	public List<int> homeDropNextSeedId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 21));

	public int needWater => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 22);

	public List<int> needWaterCycle => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 23));

	public Dictionary<int, int> technologyExpSow => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 24));

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 25));

	public string[] dropPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 26));

	public string dropOffset => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString dropOffsetVStr => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 27);

	public List<int> homeItemSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 28));

	public int seedParam => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 29);

	public List<List<int>> growParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 30));

	public List<int> preHarvestParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetVString(rowOffset, 31));

	public int harvestParam => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 32);

	public int goldHarvestParam => TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().GetInt(rowOffset, 33);

	public int GetObjId(HomeCropState state)
	{
		return state switch
		{
			HomeCropState.SEED => seedParam, 
			HomeCropState.GROW1 => OnGetGrow2ObjId(), 
			HomeCropState.GROW2 => OnGetGrow2ObjId(), 
			HomeCropState.HARVEST => harvestParam, 
			_ => 0, 
		};
	}

	private List<string> OnGetDropPathList()
	{
		if (pathList != null)
		{
			return pathList;
		}
		pathList = dropPath.ToList();
		return pathList;
	}

	private List<Vector3> OnGetDropOffsetPathList()
	{
		if (pathOffsetList != null)
		{
			return pathOffsetList;
		}
		pathOffsetList = new List<Vector3>();
		dropOffset.ToListVec3(ref pathOffsetList);
		return pathOffsetList;
	}

	public void OnGetGrowData(ref List<int> growObjId, ref List<int> growTime)
	{
		for (int i = 0; i < growParam.Count; i++)
		{
			int item = growParam.get_Item(i).get_Item(0);
			int item2 = growParam.get_Item(i).get_Item(1);
			growObjId.Add(item);
			growTime.Add(item2);
		}
	}

	public int OnGetGrow2ObjId()
	{
		int result = 0;
		if (preHarvestParam.Count == 2)
		{
			result = preHarvestParam.get_Item(0);
		}
		return result;
	}

	public int OnGetGrow2Time()
	{
		int result = 0;
		if (preHarvestParam.Count == 2)
		{
			result = preHarvestParam.get_Item(1);
		}
		return result;
	}

	public bool GetIsDropIdListContainsGoldDropId(List<uint> dropIdList)
	{
		foreach (int item in harvestSurprise)
		{
			if (dropIdList.Contains((uint)item))
			{
				return true;
			}
		}
		return false;
	}

	public float GetCropUpgradeProbabilityOnHarvest()
	{
		int num = corpUpgrade.SafeGetDataSlient(0, 0);
		int num2 = corpUpgrade.SafeGetDataSlient(1, 0);
		int num3 = corpUpgrade.SafeGetDataSlient(2, 0);
		int num4 = num + num2 + num3;
		if (num4 == 0)
		{
			return 0f;
		}
		return num.ToFloat() / num4.ToFloat();
	}

	public float GetReturnSeedProbabilityOnHarvest()
	{
		int num = corpUpgrade.SafeGetDataSlient(0, 0);
		int num2 = corpUpgrade.SafeGetDataSlient(1, 0);
		int num3 = corpUpgrade.SafeGetDataSlient(2, 0);
		int num4 = num + num2 + num3;
		if (num4 == 0)
		{
			return 0f;
		}
		return num2.ToFloat() / num4.ToFloat();
	}

	public static bool operator ==(TDHomeSeeds left, TDHomeSeeds right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeSeeds left, TDHomeSeeds right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeSeeds? left, TDHomeSeeds? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDHomeSeeds? left, TDHomeSeeds? right)
	{
		return !(left == right);
	}
}

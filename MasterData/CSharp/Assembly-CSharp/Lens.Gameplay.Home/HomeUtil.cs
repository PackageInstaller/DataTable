using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cinemachine;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Home;

public static class HomeUtil
{
	private struct RectExitCapsuleInfo
	{
		public Vector3 CenterOffset;

		public float Radius;

		public float Height;
	}

	private struct RectExitEdgeDistance(ERectExitEdge edge, float distance) : IComparable<RectExitEdgeDistance>
	{
		public ERectExitEdge Edge = edge;

		public float Distance = distance;

		public int CompareTo(RectExitEdgeDistance other)
		{
			return Distance.CompareTo(other.Distance);
		}
	}

	private enum ERectExitEdge
	{
		Left,
		Right,
		Bottom,
		Top
	}

	private class HideNodeState
	{
		public HashSet<string> hideSourceKeySet = new HashSet<string>();

		public bool active = true;
	}

	private const float RectExitBoundaryPadding = 0.02f;

	private const float RectExitMaxOutwardExtension = 6f;

	private const float RectExitOutwardExtensionStep = 0.5f;

	private const float RectExitCapsuleCastOriginHeight = 40f;

	private const float RectExitCapsuleCastMaxDistance = 80f;

	private const float RectExitMinimumSurfaceNormalY = 0f;

	private const int RectExitCollisionLayerMask = 2101249;

	private static readonly Dictionary<string, HideNodeState> s_hideNodeDic = new Dictionary<string, HideNodeState>();

	public static Vector2 GridId2Pos(uint id)
	{
		uint num = id >> 16;
		uint num2 = id & 0xFFFF;
		int num3 = (int)((num >> 1) ^ (0L - (long)(num & 1)));
		int num4 = (int)((num2 >> 1) ^ (0L - (long)(num2 & 1)));
		return new Vector2(num3, num4);
	}

	public static uint Pos2GridId(int x, int y)
	{
		int num = (x << 1) ^ (x >> 31);
		uint num2 = (uint)((y << 1) ^ (y >> 31));
		return (uint)(num << 16) | (num2 & 0xFFFF);
	}

	public static uint Pos2GridId(Vector2 pos)
	{
		return Pos2GridId(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.y));
	}

	public static uint Pos2GridId(Vector3 pos)
	{
		return Pos2GridId(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.z));
	}

	public static Vector2 RotId2Vector2(uint rotId)
	{
		return rotId switch
		{
			0u => Vector2.up, 
			1u => Vector2.right, 
			2u => Vector2.down, 
			3u => Vector2.left, 
			_ => Vector2.zero, 
		};
	}

	public static Vector2 GetAABBExpandSize(float rotY, Vector2 size)
	{
		float num = math.abs(math.sin(math.radians(rotY)));
		float num2 = math.abs(math.cos(math.radians(rotY)));
		float x = size.x * num2 + size.y * num;
		float y = size.x * num + size.y * num2;
		return new Vector2(x, y);
	}

	public static Vector2 GetRectMinMaxY(float xMin, float xMax, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
	{
		Vector2 lineSegMinMaxY = GetLineSegMinMaxY(xMin, xMax, p1, p2);
		Vector2 lineSegMinMaxY2 = GetLineSegMinMaxY(xMin, xMax, p2, p3);
		Vector2 lineSegMinMaxY3 = GetLineSegMinMaxY(xMin, xMax, p3, p4);
		Vector2 lineSegMinMaxY4 = GetLineSegMinMaxY(xMin, xMax, p4, p1);
		if (lineSegMinMaxY.x < 0f || lineSegMinMaxY2.x < 0f || lineSegMinMaxY3.x < 0f || lineSegMinMaxY4.x < 0f)
		{
			return -Vector2.one;
		}
		float x = Mathf.Min((lineSegMinMaxY.x < 0f) ? float.MaxValue : lineSegMinMaxY.x, (lineSegMinMaxY2.x < 0f) ? float.MaxValue : lineSegMinMaxY2.x, (lineSegMinMaxY3.x < 0f) ? float.MaxValue : lineSegMinMaxY3.x, (lineSegMinMaxY4.x < 0f) ? float.MaxValue : lineSegMinMaxY4.x);
		float y = Mathf.Max((lineSegMinMaxY.y < 0f) ? float.MinValue : lineSegMinMaxY.y, (lineSegMinMaxY2.y < 0f) ? float.MinValue : lineSegMinMaxY2.y, (lineSegMinMaxY3.y < 0f) ? float.MinValue : lineSegMinMaxY3.y, (lineSegMinMaxY4.y < 0f) ? float.MinValue : lineSegMinMaxY4.y);
		return new Vector2(x, y);
	}

	public static Vector2 GetLineSegMinMaxY(float xMin, float xMax, Vector2 point1, Vector2 point2)
	{
		if (point1.x > point2.x)
		{
			Vector2 vector = point2;
			Vector2 vector2 = point1;
			point1 = vector;
			point2 = vector2;
		}
		if (point1.x >= xMax || point2.x <= xMin)
		{
			return -Vector2.one;
		}
		xMin = math.max(point1.x, xMin);
		xMax = math.min(point2.x, xMax);
		if (point2.x == point1.x)
		{
			return new Vector2(math.min(point1.y, point2.y), math.max(point1.y, point2.y));
		}
		float num = (point2.y - point1.y) / (point2.x - point1.x);
		float x = (xMin - point1.x) * num + point1.y;
		float y = (xMax - point1.x) * num + point1.y;
		return new Vector2(x, y);
	}

	public static bool CheckAABBOverlap(Vector2 min1, Vector2 max1, Vector2 min2, Vector2 max2)
	{
		if ((min1.x > min2.x && min1.x < max2.x) || (max1.x > min2.x && min1.x < max2.x))
		{
			if (!(min1.y > min2.y) || !(min1.y < max2.y))
			{
				if (max1.y > min2.y)
				{
					return min1.y < max2.y;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool CheckBuildOverlap(BaseHomeBuild build1, BaseHomeBuild build2)
	{
		build1.GetGridInfo(out var gridPos, out var gridSize);
		build2.GetGridInfo(out var gridPos2, out var gridSize2);
		return CheckAABBOverlap(gridPos, gridPos + gridSize, gridPos2, gridPos2 + gridSize2);
	}

	public static bool CheckBuildCompletelyOverlap(BaseHomeBuild build1, BaseHomeBuild build2)
	{
		build1.GetGridInfo(out var gridPos, out var gridSize);
		build2.GetGridInfo(out var gridPos2, out var gridSize2);
		if (gridPos == gridPos2 && gridSize == gridSize2)
		{
			return true;
		}
		return false;
	}

	public static HomeBuildPutState GetHomeBuildPutStateByGridInfoWhilePut(HomeBuildBlock homeBuildBlock, Vector2 gridPos, Vector2 gridSize)
	{
		if (homeBuildBlock == null)
		{
			return HomeBuildPutState.OUT_OF_AREA;
		}
		for (int i = 0; (float)i < gridSize.x; i++)
		{
			for (int j = 0; (float)j < gridSize.y; j++)
			{
				uint gridId = Pos2GridId(new Vector2(gridPos.x + (float)i, gridPos.y + (float)j));
				if (AzurWorld.HomeMgr.BuildModule.OnIsHadBuildByGridId(gridId))
				{
					return HomeBuildPutState.OVERLAP_BUILD;
				}
				if (AzurWorld.HomeMgr.BuildModule.OnCheckHasMine(gridId))
				{
					return HomeBuildPutState.OVERLAP_MINE;
				}
				if (!AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(gridId))
				{
					return HomeBuildPutState.OUT_OF_AREA;
				}
			}
		}
		return HomeBuildPutState.SUCCESS;
	}

	public static WorldMapBuildType GetBuildTypeByBuildId(uint buildId)
	{
		return (WorldMapBuildType)TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).groupId).type;
	}

	public static void GetBuildGrids(BaseHomeBuild build, List<uint> grids, uint expand = 0u)
	{
		grids.Clear();
		build.GetGridInfo(out var gridPos, out var gridSize);
		for (int i = (int)(0 - expand); (float)i < gridSize.x + (float)expand; i++)
		{
			for (int j = (int)(0 - expand); (float)j < gridSize.y + (float)expand; j++)
			{
				uint item = Pos2GridId(new Vector2(math.max(gridPos.x + (float)i, 0f), math.max(gridPos.y + (float)j, 0f)));
				if (!grids.Contains(item))
				{
					grids.Add(item);
				}
			}
		}
	}

	public static HomeBuildData GetBuildData(uint guid)
	{
		return StoreManager.GetStore<HomeStore>().GetBuildData(guid);
	}

	public static bool CheckIsCollectBuildingGuid(uint buildingGuid)
	{
		return StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsHadCollectBuild((int)buildingGuid);
	}

	public static List<int> GetAllBuildGuidByGroupId(int buildGroupId)
	{
		return StoreManager.GetStore<HomeStore>().GetAllBuildGuidByGroupId(buildGroupId);
	}

	public static bool OnCheckPosIsInBlockArea(Vector3 worldPos, Vector2 blockStartPos, Vector2 blockEndPos, int offset = 0)
	{
		float num = Mathf.Min(blockStartPos.x, blockEndPos.x) - (float)offset;
		float num2 = Mathf.Max(blockStartPos.x, blockEndPos.x) + (float)offset;
		float num3 = Mathf.Min(blockStartPos.y, blockEndPos.y) - (float)offset;
		float num4 = Mathf.Max(blockStartPos.y, blockEndPos.y) + (float)offset;
		if (worldPos.x >= num && worldPos.x <= num2 && worldPos.z >= num3 && worldPos.z <= num4)
		{
			return true;
		}
		return false;
	}

	public static bool OnCheckGridPosIsInBlockArea(Vector2 worldPos, Vector2 blockStartPos, Vector2 blockEndPos, int offset = 0)
	{
		float num = Mathf.Min(blockStartPos.x, blockEndPos.x) - (float)offset;
		float num2 = Mathf.Max(blockStartPos.x, blockEndPos.x) + (float)offset;
		float num3 = Mathf.Min(blockStartPos.y, blockEndPos.y) - (float)offset;
		float num4 = Mathf.Max(blockStartPos.y, blockEndPos.y) + (float)offset;
		if (worldPos.x >= num && worldPos.x <= num2 && worldPos.y >= num3 && worldPos.y <= num4)
		{
			return true;
		}
		return false;
	}

	public static bool OnCheckGridPosIsInBlockArea(uint gridId, Vector2 blockStartPos, Vector2 blockEndPos, int offset = 0)
	{
		return OnCheckGridPosIsInBlockArea(GridId2Pos(gridId), blockStartPos, blockEndPos, offset);
	}

	public static bool OnCheckGridPosIsInBlockArea(Vector2 worldPos, HomeBuildBlockConfig.BlockLayer buildBlockLayer, int offset = 0)
	{
		return OnCheckGridPosIsInBlockArea(worldPos, buildBlockLayer.StartPos, buildBlockLayer.EndPos, offset);
	}

	public static bool OnCheckGridPosIsInBlockArea(uint gridId, HomeBuildBlockConfig.BlockLayer buildBlockLayer, int offset = 0)
	{
		return OnCheckGridPosIsInBlockArea(gridId, buildBlockLayer.StartPos, buildBlockLayer.EndPos, offset);
	}

	public static Vector2 OnGetPlayerGridPos()
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return Vector2.negativeInfinity;
		}
		Vector3 worldPosition = aliveEntity.transform.worldPosition;
		return new Vector2(worldPosition.x, worldPosition.z);
	}

	public static bool OnCheckIsUnLockHomePlowLand()
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(705))
		{
			return false;
		}
		return AzurWorld.HomeMgr.OnGetMaxNumFieldNum() > 0;
	}

	public static void OpenHomeTechnology(bool isTopLayer = false, Action<bool> callback = null)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene() || !AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(702))
		{
			return;
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (!(topPage.name == PageHomeScienceMain.Name) && !(topPage.name == PageHomeScienceEnter.Name))
		{
			int num = PlayerPrefsUtility.GetInt($"pageHomeScienceEnter_{AzurWorld.playerMgr.myPlayerData.baseInfoData.id}");
			if (TimeUtility.Now < (double)num)
			{
				PageHomeScienceMainOptions pageHomeScienceMainOptions = ClassManager.Get<PageHomeScienceMainOptions>();
				pageHomeScienceMainOptions.isTopLayer = isTopLayer;
				UIManager.Open(PageHomeScienceMain.Name, pageHomeScienceMainOptions, callback);
			}
			else
			{
				PageHomeScienceEnterOptions pageHomeScienceEnterOptions = ClassManager.Get<PageHomeScienceEnterOptions>();
				pageHomeScienceEnterOptions.isTopLayer = isTopLayer;
				UIManager.Open(PageHomeScienceEnter.Name, pageHomeScienceEnterOptions, callback);
			}
		}
	}

	public static void OpenHomeTechPointTip()
	{
		if (!AzurWorld.DungeonMgr.CheckIsDungeonScene() && AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(702))
		{
			if (!(UIManager.GetPage(PageTechPointGet.Name) is PageTechPointGet pageTechPointGet))
			{
				UIManager.Open(PageTechPointGet.Name);
			}
			else
			{
				pageTechPointGet.AddEndTimer();
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetBuildingCount(EHomeBuildGroupType groupType)
	{
		return GetBuildingCount((int)groupType);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetBuildingCount(int groupId)
	{
		if (!TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping.TryGetValue(groupId, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (int item in value)
		{
			TDHomeBuildingNum data = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetData(item);
			if (AzurWorld.ConditionMgr.CheckCond(data.unlockCondition))
			{
				num += data.addNum;
				continue;
			}
			break;
		}
		return num;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetBasicCountByHomeLevel(EHomeLevelPropertyType type)
	{
		HomeStoreModule_CultivationLevel levelModule = StoreManager.GetStore<HomeStore>().LevelModule;
		if (levelModule == null)
		{
			return 0;
		}
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)levelModule.GetCurHomeLevel());
		if (data == default(TDHomeLevel))
		{
			return 0;
		}
		return type switch
		{
			EHomeLevelPropertyType.DispatchWorkerMax => data.dispatch_worker_max, 
			EHomeLevelPropertyType.WorkerMax => data.worker_max, 
			EHomeLevelPropertyType.PastureWokerMax => data.pasture_woker_max, 
			EHomeLevelPropertyType.TableFoodMax => data.table_food_max, 
			_ => 0, 
		};
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetHomeCollectionWorkingLimit()
	{
		return GetBasicCountByHomeLevel(EHomeLevelPropertyType.DispatchWorkerMax);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetPetStationedWorkingLimit()
	{
		int basicCountByHomeLevel = GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax);
		int num = TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
		return basicCountByHomeLevel + num;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static int GetRanchWorkingLimit()
	{
		int basicCountByHomeLevel = GetBasicCountByHomeLevel(EHomeLevelPropertyType.PastureWokerMax);
		int num = TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
		return basicCountByHomeLevel + num;
	}

	public static List<ProductCombineLinkNode> ToList_HomeProductCombineLink()
	{
		return StoreManager.GetStore<HomeStore>().ProductModule.GetCombineLinkList();
	}

	public static void Push_HomeProductCombineLink(LuaTable table)
	{
		HomeStoreModule_Product productModule = StoreManager.GetStore<HomeStore>().ProductModule;
		if (productModule == null)
		{
			MJLog.LogError("咩有找到 HomeStore.ProductModule");
		}
		else
		{
			productModule.PushCombineLink(table);
		}
	}

	public static void Remove_HomeProductCombineLink(LuaTable table, bool includeSelf = false)
	{
		StoreManager.GetStore<HomeStore>().ProductModule.RemoveCombineLinkToNode(table, includeSelf);
	}

	public static void Clear_HomeProductCombineLink()
	{
		StoreManager.GetStore<HomeStore>().ProductModule.ClearCombineLink();
	}

	public static int GetHomeLevel()
	{
		return (int)(StoreManager.GetStore<HomeStore>()?.LevelModule?.GetCurHomeLevel()).GetValueOrDefault();
	}

	public static string[] GetHomeLevelColor(int level)
	{
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(level);
		int num = data.level_color.IndexOf('|');
		string[] array = new string[2]
		{
			data.level_color.Substring(0, num),
			null
		};
		string level_color = data.level_color;
		int num2 = num + 1;
		array[1] = level_color.Substring(num2, level_color.Length - num2);
		return array;
	}

	public static string GetCurrentHomeLevelIcon(int level, bool useSmall)
	{
		string text = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(level).level_icon[0];
		if (useSmall)
		{
			return text.Replace(".png", "_small.png");
		}
		return text;
	}

	public static void OnHandleShowReapRewardsPanel(uint oldLevel, uint oldExp, object msgData, WorldMapBuildType fromBuild)
	{
		Dictionary<WorldMapBuildType, List<Lens.Gameplay.UI.CommonItem>> dictionary = new Dictionary<WorldMapBuildType, List<Lens.Gameplay.UI.CommonItem>>();
		long num = 0L;
		List<Lens.Gameplay.UI.CommonItem> basicGroup = null;
		List<Lens.Gameplay.UI.CommonItem> extraGroup = null;
		switch (fromBuild)
		{
		case WorldMapBuildType.WmbtHomeCollect:
		case WorldMapBuildType.WmbtRanch:
		{
			List<Protocal.Cs.CommonItem> rewards2 = (msgData as Rewards).rewards;
			num += ExtractHomeLevelExp(rewards2);
			DataUtil.TryParseRewardGroup(msgData, out basicGroup, out extraGroup, needSort: true);
			basicGroup.AddRange(extraGroup);
			if (basicGroup.Count > 0)
			{
				dictionary.set_Item(fromBuild, basicGroup);
			}
			break;
		}
		case WorldMapBuildType.WmbtFieldHouse:
		{
			SCGetAutoWorkCropReward sCGetAutoWorkCropReward = msgData as SCGetAutoWorkCropReward;
			num += ExtractHomeLevelExp(sCGetAutoWorkCropReward.reward.rewards);
			DataUtil.TryParseRewardGroup(sCGetAutoWorkCropReward.reward, out basicGroup, out extraGroup);
			basicGroup = SortCropRewards(basicGroup);
			extraGroup = SortCropRewards(extraGroup);
			basicGroup.AddRange(extraGroup);
			if (basicGroup.Count > 0)
			{
				dictionary.set_Item(fromBuild, basicGroup);
			}
			break;
		}
		default:
		{
			if (!(msgData is SCGetAllBuildRewardReq sCGetAllBuildRewardReq))
			{
				break;
			}
			foreach (BuildRewardBase basis in sCGetAllBuildRewardReq.bases)
			{
				List<Protocal.Cs.CommonItem> rewards = basis.award.rewards;
				if (rewards != null && rewards.Count == 0)
				{
					continue;
				}
				bool flag = basis.type == 16;
				num += ExtractHomeLevelExp(basis.award.rewards);
				DataUtil.TryParseRewardGroup(basis.award, out basicGroup, out extraGroup, !flag);
				if (basicGroup == null)
				{
					continue;
				}
				if (flag)
				{
					basicGroup = SortCropRewards(basicGroup);
				}
				if (extraGroup != null)
				{
					if (flag)
					{
						extraGroup = SortCropRewards(extraGroup);
					}
					basicGroup.AddRange(extraGroup);
				}
				if (basicGroup.Count > 0)
				{
					dictionary.set_Item((WorldMapBuildType)basis.type, basicGroup);
				}
			}
			if (!dictionary.TryGetValue(WorldMapBuildType.WmbtProduct, out var value))
			{
				break;
			}
			foreach (Lens.Gameplay.UI.CommonItem item in value)
			{
				if (item.itemType.Equals(25u))
				{
					AzurWorld.mountMgr.ShowFlyMountSaddleEnqueueNoPlay();
					break;
				}
			}
			break;
		}
		}
		HomeReapRewardsOptions op = new HomeReapRewardsOptions
		{
			DeltaExp = num,
			OldExp = oldExp,
			OldLevel = oldLevel,
			Rewards = dictionary
		};
		CheckLevel(ref op);
		UIManager.Open("PageHomeReapRewards", op);
	}

	public static List<Lens.Gameplay.UI.CommonItem> SortCropRewards(List<Lens.Gameplay.UI.CommonItem> rewards)
	{
		rewards.Sort((Lens.Gameplay.UI.CommonItem x, Lens.Gameplay.UI.CommonItem y) =>
		{
			if (x.itemType == y.itemType)
			{
				if (x.itemType != 3)
				{
					return -x.itemId.CompareTo(y.itemId);
				}
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)x.itemId);
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)y.itemId);
				int num = TypeToSort(data.type);
				int num2 = TypeToSort(data2.type);
				if (num == num2)
				{
					if (data.rarity == data2.rarity)
					{
						if (data.itemGrade == data2.itemGrade)
						{
							return -x.itemId.CompareTo(y.itemId);
						}
						return -data.itemGrade.CompareTo(data2.itemGrade);
					}
					return -data.rarity.CompareTo(data2.rarity);
				}
				return num.CompareTo(num2);
			}
			return x.itemType.CompareTo(y.itemType);
		});
		return rewards;
		static int TypeToSort(int type)
		{
			if (type == 310)
			{
				return 10;
			}
			return 0;
		}
	}

	public static long ExtractHomeLevelExp(IList<Protocal.Cs.CommonItem> rewards)
	{
		long num = 0L;
		for (int num2 = rewards.Count - 1; num2 >= 0; num2--)
		{
			Protocal.Cs.CommonItem commonItem = rewards.get_Item(num2);
			if (IsHomeLevelExp(commonItem.itemtype, commonItem.itemid))
			{
				num += commonItem.itemnum;
				rewards.RemoveAt(num2);
			}
		}
		return num;
	}

	public static long ExtractHomeLevelExp(IList<Lens.Gameplay.UI.CommonItem> rewards)
	{
		long num = 0L;
		for (int num2 = rewards.Count - 1; num2 >= 0; num2--)
		{
			Lens.Gameplay.UI.CommonItem commonItem = rewards.get_Item(num2);
			if (IsHomeLevelExp(commonItem.itemType, commonItem.itemId))
			{
				num += commonItem.itemNum;
				rewards.RemoveAt(num2);
			}
		}
		return num;
	}

	public static bool CheckLevel(ref HomeReapRewardsOptions op)
	{
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)op.OldLevel);
		if (op.OldLevel == TDHomeLevelTable.MaxLevel)
		{
			op.IsMax = true;
			return false;
		}
		long num = op.DeltaExp + op.OldExp;
		uint num2 = op.OldLevel;
		while (num >= data.exp)
		{
			num -= data.exp;
			num2++;
			data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)num2);
			if (num2 == TDHomeLevelTable.MaxLevel)
			{
				break;
			}
		}
		return num2 > op.OldLevel;
	}

	public static string GetBuildingPageName(int buildingId, int buildingType)
	{
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingId, showErrorTips: false);
		if (data != null && HomeConst.BuildingProductionGroup2PageName.ContainsKey(data.groupId))
		{
			return HomeConst.BuildingProductionGroup2PageName.get_Item(data.groupId);
		}
		if (HomeConst.BuildingType2PageName.ContainsKey(buildingType))
		{
			return HomeConst.BuildingType2PageName.get_Item(buildingType);
		}
		return null;
	}

	public static int GetMaxproduceQueueNum(int buildingId)
	{
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId, showErrorTips: false);
		while (data.nextLevel > 0)
		{
			data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(data.nextLevel, showErrorTips: false);
		}
		TDHomeBuildingProduction data2 = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(data.id, showErrorTips: false);
		if (data2 != null)
		{
			return data2.productionQueueNum;
		}
		return 1;
	}

	public static int OnGetDefaultPetTableTrough()
	{
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(TDGameTable.GetDataByDefaultInt("HOME_BUILD_PET_TABLE_ID", 10011));
		if (data == null)
		{
			return 0;
		}
		return data.trough;
	}

	public static void OnHandleShowHomeReward(int errCode, object o)
	{
		if (errCode == 0)
		{
			if (!(o is Rewards rewards))
			{
				MJLog.LogError("获取奖励数据失败", ELogModule.Home);
				return;
			}
			ExtractHomeLevelExp(rewards.rewards);
			DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
			WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
			WorldAdapter.ShowCommonRewards(DataConst.tempDropRewardList, (int)rewards.src);
		}
	}

	public static void OnHandleShowHomeRewardShowType(int errCode, object o, int showType, string title = null, bool needCombine = false)
	{
		if (errCode == 0)
		{
			if (!(o is Rewards rewards))
			{
				MJLog.LogError("[{0}] 获取奖励数据失败！预期的类型：{1}；得到：{2}", ELogModule.Home, "Rewards", o.GetType());
				return;
			}
			ExtractHomeLevelExp(rewards.rewards);
			DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
			WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
			WorldAdapter.ShowCommonRewardsWithShowType(DataConst.tempDropRewardList, showType, title, needCombine);
		}
	}

	public static bool IsHomeLevelExp(uint itemType, uint itemId)
	{
		if (itemType == 10)
		{
			return itemId == 1003;
		}
		return false;
	}

	public static bool CheckCurrencyExceed(IList<Lens.Gameplay.UI.CommonItem> items)
	{
		if (items == null || items.Count == 0)
		{
			return false;
		}
		Dictionary<int, long> currencyCache = new Dictionary<int, long>();
		return CheckCurrencyExceedInternal(items, currencyCache);
	}

	public static bool CheckCurrencyExceed(IList<Lens.Gameplay.UI.CommonItem> items, Dictionary<int, long> currencyCache)
	{
		if (items == null || items.Count == 0)
		{
			return false;
		}
		return CheckCurrencyExceedInternal(items, currencyCache);
	}

	private static bool CheckCurrencyExceedInternal(IList<Lens.Gameplay.UI.CommonItem> items, Dictionary<int, long> currencyCache)
	{
		foreach (Lens.Gameplay.UI.CommonItem item in items)
		{
			if (item.itemNum == 0 || item.itemType != 10)
			{
				continue;
			}
			int itemId = (int)item.itemId;
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(itemId);
			long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(itemId);
			if (elementCurrencyMaxNum > 0)
			{
				long num = (currencyCache.TryGetValue(itemId, out var value) ? value : 0);
				if (currencyNum + num + item.itemNum > elementCurrencyMaxNum)
				{
					return true;
				}
				currencyCache.set_Item(itemId, num + item.itemNum);
			}
		}
		return false;
	}

	public static bool CheckCurrencyExceed(IList<HomeWorldCollectItem> items)
	{
		if (items == null || items.Count == 0)
		{
			return false;
		}
		Dictionary<int, long> currencyCache = new Dictionary<int, long>();
		return CheckCurrencyExceedInternal(items, currencyCache);
	}

	public static bool CheckCurrencyExceed(IList<HomeWorldCollectItem> items, Dictionary<int, long> currencyCache)
	{
		if (items == null || items.Count == 0)
		{
			return false;
		}
		return CheckCurrencyExceedInternal(items, currencyCache);
	}

	private static bool CheckCurrencyExceedInternal(IList<HomeWorldCollectItem> items, Dictionary<int, long> currencyCache)
	{
		foreach (HomeWorldCollectItem item in items)
		{
			if (item.ItemNum <= 0 || item.ItemType != 10)
			{
				continue;
			}
			int itemId = item.ItemId;
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(itemId);
			long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(itemId);
			if (elementCurrencyMaxNum > 0)
			{
				long num = (currencyCache.TryGetValue(itemId, out var value) ? value : 0);
				if (currencyNum + num + item.ItemNum > elementCurrencyMaxNum)
				{
					return true;
				}
				currencyCache.set_Item(itemId, num + item.ItemNum);
			}
		}
		return false;
	}

	public static void ConfirmIfCurrencyExceed(bool hasExceed, Action onConfirm)
	{
		if (hasExceed)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit");
			pageCommonTipParams.confirmCallback = onConfirm;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			onConfirm?.Invoke();
		}
	}

	public static bool IsFieldBuild(int buildId)
	{
		if (buildId == HomeConst.HomeBuildIdOfDryFarmLand || buildId == HomeConst.HomeBuildIdOfFertileFarmLand)
		{
			return true;
		}
		return false;
	}

	public static bool IsInHome()
	{
		return LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Home;
	}

	public static void CheckStartBuildingGuide(int buildingId)
	{
		switch (TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId).groupId).type)
		{
		case 2:
			LuaShitManager.GuideManager.DoAction("startGuide", 305);
			break;
		case 1:
			LuaShitManager.GuideManager.DoAction("startGuide", 303);
			break;
		}
	}

	public static bool GetIsBlockUnlock(int blockId)
	{
		if (blockId == 0)
		{
			return true;
		}
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData(blockId);
		return LuaShitManager.ConditionManager.DoFunc<string, bool>("singleIsComplete", data.unlockCondi);
	}

	public static bool IsAccessoryProductBuild(uint guid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
		if (buildData == null)
		{
			return false;
		}
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId);
		if (data == null)
		{
			return false;
		}
		return data.groupId == 21;
	}

	public static int GetBuildingType(uint guid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
		if (buildData == null)
		{
			return 0;
		}
		return TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId).groupId).type;
	}

	public static bool CheckFieldHouseAbleToPut(BaseHomeBlock block, int buildingId, int exceptBuildGuid)
	{
		int type = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId).groupId).type;
		if (type == 16 && block is HomeBuildBlock homeBuildBlock && homeBuildBlock.IsBuildTypeExist((WorldMapBuildType)type, exceptBuildGuid))
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_pageHomePlayerEdit_01"));
			return false;
		}
		return true;
	}

	public static void LeaveHome()
	{
		if (LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.HomeDorm)
		{
			SwitchInOutHome();
		}
	}

	public static void SwitchInOutHome()
	{
		switch (LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule"))
		{
		case EWorldType.Home:
			if (LuaShitManager.L_WorldManager.DoFunc<bool>("getIsActive"))
			{
				PageCommonTipParams pageCommonTipParams2 = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams2.txtContent = TDWordsTable.GetValue("notice_home_transfer_out");
				pageCommonTipParams2.confirmCallback = () =>
				{
					StoreManager.GetStore<HomeStore>().Req_ExitHome();
				};
				GameUtil.ShowCommonTip(pageCommonTipParams2);
				return;
			}
			break;
		case EWorldType.HomeDorm:
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_dorm_exit");
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<HomeStore>().Req_ExitDorm();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		}
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", 7);
	}

	public static void FocusBuild(uint guid, int focusType = 0)
	{
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", guid == 0, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", guid == 0, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		HomeBuildCameraTacticsManager homeBuildCameraTacticsManager = null;
		if (focusType != 0)
		{
			if (guid == 0)
			{
				CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom);
				CameraManager.DeactivateTactics(ECameraType.HomeBuild);
			}
			else
			{
				CameraManager.ActivateTactics(ECameraType.HomeBuild, CinemachineBlendDefinition.Style.EaseInOut, 1000);
				homeBuildCameraTacticsManager = CameraManager.GetTactics(ECameraType.HomeBuild) as HomeBuildCameraTacticsManager;
			}
		}
		AzurWorld.HomeMgr.LookAtBuild(guid, out var dis, out var focusTrans, out var centerTrans, out var _);
		if (homeBuildCameraTacticsManager != null)
		{
			if (focusType == 1)
			{
				homeBuildCameraTacticsManager.SetHomeBuildData(focusTrans, dis);
			}
			else
			{
				homeBuildCameraTacticsManager.SetHomeBuildData(centerTrans, 2f);
			}
		}
	}

	public static void ShowOrHideEntityNode(bool isShow, string node)
	{
		if (node == HomeConst.HideNodeOfHomePet)
		{
			AzurWorld.HomeMgr.SetAllPetHide(!isShow, "LHomeUtil");
		}
		else
		{
			AzurWorld.Instance.SetNodeVisible(node, isShow, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		}
	}

	public static void FocusBuildWithCustomHideList(uint guid, int focusType, List<string> hideNodeList, string hideSourceKey)
	{
		if (focusType == 0)
		{
			return;
		}
		ShowOrHideEntityNodeWithCustomNodeList(isShow: false, hideNodeList, hideSourceKey);
		CameraManager.ActivateTactics(ECameraType.HomeBuild, CinemachineBlendDefinition.Style.EaseInOut, 1000);
		if (CameraManager.GetTactics(ECameraType.HomeBuild) is HomeBuildCameraTacticsManager homeBuildCameraTacticsManager)
		{
			AzurWorld.HomeMgr.LookAtBuild(guid, out var dis, out var focusTrans, out var centerTrans, out var _);
			switch (focusType)
			{
			case 1:
				homeBuildCameraTacticsManager.SetHomeBuildData(focusTrans, dis);
				break;
			case 2:
				homeBuildCameraTacticsManager.SetHomeBuildData(centerTrans, dis);
				break;
			}
		}
	}

	public static void ExitFocusBuildAndRevertCustomHideNodeList(List<string> hideNodeList, string hideSourceKey)
	{
		AzurWorld.HomeMgr.ExitLookAtBuilding();
		CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom);
		CameraManager.DeactivateTactics(ECameraType.HomeBuild);
		ShowOrHideEntityNodeWithCustomNodeList(isShow: true, hideNodeList, hideSourceKey);
	}

	public static void ShowOrHideEntityNodeWithCustomNodeList(bool isShow, List<string> nodeList, string hideSourceKey)
	{
		foreach (string node in nodeList)
		{
			if (!s_hideNodeDic.TryGetValue(node, out var value))
			{
				value = new HideNodeState();
				s_hideNodeDic.set_Item(node, value);
			}
			if (isShow)
			{
				value.hideSourceKeySet.Remove(hideSourceKey);
				if (value.hideSourceKeySet.Count == 0 && !value.active)
				{
					ShowOrHideEntityNode(isShow: true, node);
					value.active = true;
				}
			}
			else
			{
				value.hideSourceKeySet.Add(hideSourceKey);
				if (value.hideSourceKeySet.Count > 0 && value.active)
				{
					ShowOrHideEntityNode(isShow: false, node);
					value.active = false;
				}
			}
		}
	}

	public static bool CheckBuildCanProduct(uint guid, int productId)
	{
		if (guid == 0 || productId <= 0)
		{
			return false;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(guid);
		if (buildData == null)
		{
			return false;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		HomeStoreModule_Product productModule = store.ProductModule;
		productModule.GetIsExistMaxProductLimitById(productId, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
		if (isHadMax && canProductMaxNum <= 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_product_num_max"));
			return false;
		}
		if (!productModule.CheckProduceQueueAvaliable(guid))
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_product_lack_produce_queue"));
			return false;
		}
		if (data.isNeedPet && buildData.petGuid == 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_product_need_pet"));
			return false;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		if (list != null && list.Count > 0)
		{
			RewardData rewardData = list.get_Item(0);
			uint itemType = (uint)rewardData.itemType;
			uint itemId = (uint)rewardData.itemId;
			if (itemType == 25)
			{
				if (AzurWorld.mountMgr.GetIdMountSaddleUnlock(itemId))
				{
					AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_home_product_reachlimit"));
					return false;
				}
				if (CheckProductInQueue(productId, useRewardId: true))
				{
					AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_home_product_willreachlimit"));
					return false;
				}
			}
		}
		productModule.GetLimitForBuildingItem(productId, out var count, out var limitCnt);
		if (limitCnt != 0 && count >= limitCnt)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_home_building_reach_limit"));
			return false;
		}
		return true;
	}

	public static bool CheckProductInQueue(int productId, bool useRewardId)
	{
		bool flag = false;
		List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false).rewardId);
		int num = 0;
		if (list != null && list.Count > 0)
		{
			num = list.get_Item(0).itemId;
		}
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			List<HomeBuildProductData> products = buildData.Value.products;
			if (products == null)
			{
				continue;
			}
			for (int i = 0; i < products.Count; i++)
			{
				HomeBuildProductData homeBuildProductData = products.get_Item(i);
				if (homeBuildProductData == null)
				{
					continue;
				}
				if (!useRewardId)
				{
					if (homeBuildProductData.productId == productId)
					{
						flag = true;
						break;
					}
					continue;
				}
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)homeBuildProductData.productId, showErrorTips: false);
				if (data != null)
				{
					List<RewardData> list2 = DataUtil.ParseRewardConfig(data.rewardId);
					if (list2 != null && list2.Count > 0 && (uint)list2.get_Item(0).itemId == num)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	public static void LogDebug(string logStr)
	{
	}

	public static void LogError(string logStr)
	{
		MJLog.LogError(logStr, ELogModule.Home);
	}

	public static void LogInfo(string logStr)
	{
	}

	private static bool IsWalkableRectExitSurface(Collider collider)
	{
		if (!collider || collider.isTrigger)
		{
			return false;
		}
		CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(collider);
		if (!collisionSoundTag)
		{
			collisionSoundTag = collider.GetComponentInParent<CollisionSoundTag>();
		}
		ECollisionForceBehavior eCollisionForceBehavior = ECollisionForceBehavior.NotWalkable | ECollisionForceBehavior.CanNotStepOn;
		if ((bool)collisionSoundTag)
		{
			return (collisionSoundTag.collisionForceBehavior & eCollisionForceBehavior) == 0;
		}
		return true;
	}

	private static bool TryGetControlledEntityCapsule(out Vector3 sourcePosition, out RectExitCapsuleInfo capsuleInfo)
	{
		sourcePosition = default;
		capsuleInfo = default;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.transform == null)
		{
			LogError("[矩形区域推出] 未获取到当前受控实体或其 Transform");
			return false;
		}
		CapsuleCollider capsuleCollider = (aliveEntity.model as ICollider)?.GetCollider(0) as CapsuleCollider;
		if (!capsuleCollider || !capsuleCollider.enabled || capsuleCollider.direction != 1)
		{
			LogError("[矩形区域推出] 当前受控实体缺少可用的直立主胶囊体");
			return false;
		}
		Vector3 lossyScale = capsuleCollider.transform.lossyScale;
		float num = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z));
		float num2 = capsuleCollider.radius * num;
		float num3 = Mathf.Max(capsuleCollider.height * Mathf.Abs(lossyScale.y), num2 * 2f);
		if (num2 <= 0f || num3 <= 0f)
		{
			LogError(ZString.Format("[矩形区域推出] 主胶囊体尺寸无效：半径 {0}，高度 {1}", num2, num3));
			return false;
		}
		sourcePosition = aliveEntity.transform.position;
		capsuleInfo = new RectExitCapsuleInfo
		{
			CenterOffset = capsuleCollider.bounds.center - sourcePosition,
			Radius = num2,
			Height = num3
		};
		return true;
	}

	private static void GetRectExitCapsulePoints(Vector3 position, RectExitCapsuleInfo capsuleInfo, out Vector3 point1, out Vector3 point2)
	{
		Vector3 vector = position + capsuleInfo.CenterOffset;
		float num = capsuleInfo.Height * 0.5f - capsuleInfo.Radius;
		point1 = vector + Vector3.up * num;
		point2 = vector - Vector3.up * num;
	}

	private static bool TryGetRectExitPosition(Vector3 candidatePosition, RectExitCapsuleInfo capsuleInfo, out Vector3 targetPosition)
	{
		targetPosition = default;
		Vector3 vector = candidatePosition + Vector3.up * 40f;
		GetRectExitCapsulePoints(vector, capsuleInfo, out var point, out var point2);
		if (!Physics.CapsuleCast(point, point2, capsuleInfo.Radius, Vector3.down, out var hitInfo, 80f, 2101249, QueryTriggerInteraction.Ignore))
		{
			LogDebug(ZString.Format("[矩形区域推出] 候选位置 {0} 未命中碰撞体", candidatePosition));
			return false;
		}
		targetPosition = vector + Vector3.down * hitInfo.distance;
		bool flag = hitInfo.normal.y > 0f;
		bool flag2 = IsWalkableRectExitSurface(hitInfo.collider);
		if (!flag || !flag2)
		{
			LogDebug(ZString.Format("[矩形区域推出] 首接触面不满足：候选位置 {0}，落点 {1}，法线Y {2}，表面可用 {3}，碰撞体 {4}", candidatePosition, targetPosition, hitInfo.normal.y, flag2, hitInfo.collider.name));
			return false;
		}
		return true;
	}

	private static bool TryFindRectExitPositionOnEdge(Vector3 sourcePosition, RectExitCapsuleInfo capsuleInfo, ERectExitEdge edge, float extension, Rect expandedRect, out Vector3 targetPosition)
	{
		Vector3 vector = sourcePosition + capsuleInfo.CenterOffset;
		return TryGetRectExitPosition(edge switch
		{
			ERectExitEdge.Left => new Vector3(expandedRect.xMin - extension, vector.y, Mathf.Clamp(vector.z, expandedRect.yMin, expandedRect.yMax)), 
			ERectExitEdge.Right => new Vector3(expandedRect.xMax + extension, vector.y, Mathf.Clamp(vector.z, expandedRect.yMin, expandedRect.yMax)), 
			ERectExitEdge.Bottom => new Vector3(Mathf.Clamp(vector.x, expandedRect.xMin, expandedRect.xMax), vector.y, expandedRect.yMin - extension), 
			_ => new Vector3(Mathf.Clamp(vector.x, expandedRect.xMin, expandedRect.xMax), vector.y, expandedRect.yMax + extension), 
		} - capsuleInfo.CenterOffset, capsuleInfo, out targetPosition);
	}

	public static bool TryFindRectExitPosition(Rect rect, out Vector3 targetPosition)
	{
		targetPosition = default;
		if (!TryGetControlledEntityCapsule(out var sourcePosition, out var capsuleInfo))
		{
			return false;
		}
		float num = capsuleInfo.Radius + 0.02f;
		Rect expandedRect = new Rect(rect.xMin - num, rect.yMin - num, rect.xMax - rect.xMin + num * 2f, rect.yMax - rect.yMin + num * 2f);
		Vector3 arg = sourcePosition + capsuleInfo.CenterOffset;
		if (arg.x < expandedRect.xMin || arg.x > expandedRect.xMax || arg.z < expandedRect.yMin || arg.z > expandedRect.yMax)
		{
			LogDebug(ZString.Format("[矩形区域推出] 角色胶囊中心 {0} 已在区域外，无需推出", arg));
			return false;
		}
		RectExitEdgeDistance[] array = new RectExitEdgeDistance[4]
		{
			new RectExitEdgeDistance(ERectExitEdge.Left, arg.x - expandedRect.xMin),
			new RectExitEdgeDistance(ERectExitEdge.Right, expandedRect.xMax - arg.x),
			new RectExitEdgeDistance(ERectExitEdge.Bottom, arg.z - expandedRect.yMin),
			new RectExitEdgeDistance(ERectExitEdge.Top, expandedRect.yMax - arg.z)
		};
		Array.Sort(array);
		int num2 = Mathf.CeilToInt(12f);
		for (int i = 0; i <= num2; i++)
		{
			float num3 = Mathf.Min((float)i * 0.5f, 6f);
			for (int j = 0; j < array.Length; j++)
			{
				if (TryFindRectExitPositionOnEdge(sourcePosition, capsuleInfo, array[j].Edge, num3, expandedRect, out targetPosition))
				{
					LogInfo(ZString.Format("[矩形区域推出] 找到推出位置：边 {0}，外扩 {1}，目标位置 {2}", array[j].Edge, num3, targetPosition));
					return true;
				}
			}
		}
		LogError(ZString.Format("[矩形区域推出] 未找到合法推出位置：区域 {0}，角色位置 {1}，最大外扩 {2}", rect, sourcePosition, 6f));
		return false;
	}
}

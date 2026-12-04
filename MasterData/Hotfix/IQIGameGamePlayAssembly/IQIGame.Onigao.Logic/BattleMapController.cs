using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleMapController : TController
{
	private BattlePlayController _playCtrl;

	private int mapWidth;

	private int width;

	private int height;

	private BattleMapNode[,] nodes;

	private static LFloat CellWidth => BattleMapHelper.CellWidth;

	private static LFloat Sqrt3 => BattleMapHelper.Sqrt3;

	public LVector2 startPos { get; private set; }

	public LFloat radius { get; private set; }

	public BattleMapNode[,] Map => nodes;

	public void Initialize(BattlePlayController playCtrl, int battleSceneID)
	{
		CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(battleSceneID);
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(cfgBattleScene.BattleSceneFile);
		if (sceneConfig == null)
		{
			LogicLog.LogError("BattleMapController::Initialize 场景配置不存在," + cfgBattleScene.BattleSceneFile);
		}
		radius = new LFloat(isUseRawVal: true, sceneConfig.radius);
		LFloat lFloat = radius * radius;
		mapWidth = (radius.ToInt() + 1) * 2;
		_playCtrl = playCtrl;
		startPos = new LVector2(-((float)mapWidth / 2f).ToLFloat(), -((float)mapWidth / 2f).ToLFloat());
		if (sceneConfig.map.Count > 0 && sceneConfig.map.get_Item(0).nodes.Count > 0)
		{
			width = sceneConfig.map.Count;
			height = sceneConfig.map.get_Item(0).nodes.Count;
			nodes = new BattleMapNode[width, height];
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					nodes[i, j] = new BattleMapNode(i, j, MapToWorldPos(new LVector2Int(i, j)));
					if (!sceneConfig.map.get_Item(i).nodes.get_Item(j))
					{
						BattleMapHelper.SetMapNodeObstruct(nodes[i, j], EBattleMapObstructType.OutSide, obstruct: true, 0);
					}
				}
			}
			return;
		}
		width = (mapWidth / (3 * CellWidth) + 1).Ceil().ToLFloat().ToInt();
		height = (mapWidth / (Sqrt3 * CellWidth / 2) + 1).Ceil().ToLFloat().ToInt();
		nodes = new BattleMapNode[width, height];
		for (int k = 0; k < width; k++)
		{
			for (int l = 0; l < height; l++)
			{
				nodes[k, l] = new BattleMapNode(k, l, MapToWorldPos(new LVector2Int(k, l)));
				if (MapToWorldPos(nodes[k, l].pos).sqrMagnitude > lFloat)
				{
					BattleMapHelper.SetMapNodeObstruct(nodes[k, l], EBattleMapObstructType.OutSide, obstruct: true, 0);
				}
			}
		}
	}

	public void SetObstruct(LVector2 worldPos, LFloat worldRadius, List<LVector2Int> list, int obstructUnitID)
	{
		LVector2Int lVector2Int = WorldToMapPos(worldPos);
		int range = WorldToMapLength(worldRadius);
		LFloat lFloat = worldRadius * worldRadius;
		List<LVector2Int> list2 = ListPool<LVector2Int>.Get();
		GetNeighborCoor(lVector2Int, list2, range);
		if (!list2.Contains(lVector2Int))
		{
			list2.Add(lVector2Int);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			LVector2Int lVector2Int2 = list2.get_Item(i);
			if (!list.Contains(lVector2Int2) && GetMapUsable(obstructUnitID, lVector2Int2.x, lVector2Int2.y, out var _) && (MapToWorldPos(lVector2Int2) - worldPos).sqrMagnitude <= lFloat)
			{
				list.Add(lVector2Int2);
				SetMapNodeObstruct(lVector2Int2, EBattleMapObstructType.Role, obstruct: true, obstructUnitID);
			}
		}
		ListPool<LVector2Int>.Put(list2);
	}

	public void SetMapNodeObstruct(LVector2Int pos, EBattleMapObstructType obType, bool obstruct, int obstructUnitID)
	{
		int x = pos.x;
		int y = pos.y;
		if (x >= 0 && x < width && y >= 0 && y < height)
		{
			BattleMapHelper.SetMapNodeObstruct(nodes[x, y], obType, obstruct, obstructUnitID);
		}
	}

	public bool FindPath(LVector2 worldStart, LVector2 worldEnd, LFloat worldRadius, int obstructID, List<LVector2Int> path, LFloat maxStartDistance, LFloat maxEndDistance)
	{
		return BattleMapHelper.FindPath(nodes, startPos, worldStart, worldEnd, worldRadius, obstructID, path, maxStartDistance, maxEndDistance);
	}

	public bool GetMapCanUse(int unitGuid, LVector2 worldPos, LFloat worldRadius, out LVector2 pos)
	{
		LVector2Int lVector2Int = WorldToMapPos(worldPos);
		int mapRadius = WorldToMapLength(worldRadius);
		bool result = false;
		pos = worldPos;
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		List<LVector2Int> list2 = ListPool<LVector2Int>.Get();
		LVector2Int lVector2Int2 = lVector2Int;
		int num = 0;
		while (num < 3)
		{
			if (MapCanUse(unitGuid, lVector2Int2, mapRadius))
			{
				pos = MapToWorldPos(lVector2Int2);
				result = true;
				break;
			}
			if (list.Count <= 0)
			{
				num++;
				List<LVector2Int> list3 = ListPool<LVector2Int>.Get();
				GetNeighborCoor(lVector2Int, list3, num);
				for (int i = 0; i < list3.Count; i++)
				{
					if (!list2.Contains(list3.get_Item(i)))
					{
						list.Add(list3.get_Item(i));
					}
				}
				ListPool<LVector2Int>.Put(list3);
			}
			if (list.Count > 0)
			{
				list2.Add(lVector2Int2);
				int index = list.Count - 1;
				lVector2Int2 = list.get_Item(index);
				list.RemoveAt(list.Count - 1);
			}
		}
		ListPool<LVector2Int>.Put(list);
		ListPool<LVector2Int>.Put(list2);
		return result;
	}

	public bool MapCanUse(int obstructID, LVector2 worldPos, LFloat worldRadius, EBattleMapObstructType checkObstructType = EBattleMapObstructType.All)
	{
		LVector2Int lVector2Int = WorldToMapPos(worldPos);
		if (!GetMapUsable(obstructID, lVector2Int.x, lVector2Int.y, out var obstructType) && (obstructType & checkObstructType) != 0)
		{
			return false;
		}
		int range = WorldToMapLength(worldRadius) + 1;
		LFloat lFloat = worldRadius * worldRadius;
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		GetNeighborCoor(lVector2Int, list, range);
		for (int i = 0; i < list.Count; i++)
		{
			LVector2Int lVector2Int2 = list.get_Item(i);
			if (!(lVector2Int2 == lVector2Int) && !((MapToWorldPos(lVector2Int2) - worldPos).sqrMagnitude > lFloat) && !GetMapUsable(obstructID, lVector2Int2.x, lVector2Int2.y, out obstructType) && (obstructType & checkObstructType) != 0)
			{
				ListPool<LVector2Int>.Put(list);
				return false;
			}
		}
		ListPool<LVector2Int>.Put(list);
		return true;
	}

	private bool MapCanUse(int obstructUnitGuid, LVector2Int mapPos, int mapRadius, EBattleMapObstructType checkObstructType = EBattleMapObstructType.All)
	{
		return BattleMapHelper.MapCanUse(nodes, obstructUnitGuid, mapPos, mapRadius, checkObstructType);
	}

	private bool GetMapUsable(int obstructUnitGuid, int x, int y, out EBattleMapObstructType obstructType)
	{
		return BattleMapHelper.GetMapUsable(nodes, obstructUnitGuid, x, y, out obstructType);
	}

	private void GetNeighborCoor(LVector2Int center, List<LVector2Int> list, int range)
	{
		BattleMapHelper.GetNeighborCoor(center, list, range);
	}

	protected override void OnDispose()
	{
		nodes = null;
		width = 0;
		height = 0;
	}

	public LVector2Int WorldToMapPos(LVector2 worldPos)
	{
		return BattleMapHelper.WorldToMapPos(worldPos, startPos);
	}

	public LVector2 MapToWorldPos(LVector2Int mapPos)
	{
		return BattleMapHelper.MapToWorldPos(mapPos, startPos);
	}

	private int WorldToMapLength(LFloat worldLength, bool isCeil = true)
	{
		return BattleMapHelper.WorldToMapLength(worldLength);
	}

	public void MapPathToWorldPath(List<LVector2Int> mapPath, List<LVector2> worldPath)
	{
		if (mapPath == null || mapPath.Count <= 0)
		{
			return;
		}
		int count = mapPath.Count;
		List<bool> list = ListPool<bool>.Get();
		for (int i = 0; i < count; i++)
		{
			list.Add(item: false);
		}
		for (int j = 1; j < count - 1; j++)
		{
			LVector2Int lVector2Int = mapPath.get_Item(j) - mapPath.get_Item(j - 1);
			LVector2Int lVector2Int2 = mapPath.get_Item(j + 1) - mapPath.get_Item(j);
			if (lVector2Int == lVector2Int2)
			{
				list.set_Item(j, true);
			}
			else if (j < count - 2 && mapPath.get_Item(j + 2) - mapPath.get_Item(j + 1) == lVector2Int)
			{
				list.set_Item(j, true);
				list.set_Item(j + 1, true);
			}
		}
		for (int num = mapPath.Count - 2; num >= 1; num--)
		{
			if (list.get_Item(num))
			{
				mapPath.RemoveAt(num);
			}
		}
		LVector2Int lVector2Int3 = LVector2Int.zero;
		int num2 = 0;
		if (mapPath.Count > 1)
		{
			num2 = 1;
		}
		worldPath.Add(MapToWorldPos(mapPath.get_Item(num2)));
		for (int k = num2 + 1; k < mapPath.Count; k++)
		{
			LVector2Int lVector2Int4 = mapPath.get_Item(k) - mapPath.get_Item(k - 1);
			if (lVector2Int4 != lVector2Int3 || k == mapPath.Count - 1)
			{
				lVector2Int3 = lVector2Int4;
				worldPath.Add(MapToWorldPos(mapPath.get_Item(k)));
			}
		}
		ListPool<bool>.Put(list);
	}
}

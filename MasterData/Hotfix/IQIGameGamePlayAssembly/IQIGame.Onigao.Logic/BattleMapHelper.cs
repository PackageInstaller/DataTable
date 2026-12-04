using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public static class BattleMapHelper
{
	public static readonly LFloat CellWidth = 0.2f.ToLFloat();

	public static readonly LFloat Sqrt3 = LMath.Sqrt(3.ToLFloat());

	private const int MultiH = 3;

	private static readonly LVector2Int[] oddRowOffset = new LVector2Int[6]
	{
		new LVector2Int(0, 2),
		new LVector2Int(-1, 1),
		new LVector2Int(-1, -1),
		new LVector2Int(0, -2),
		new LVector2Int(0, 1),
		new LVector2Int(0, -1)
	};

	private static readonly LVector2Int[] evenRowOffset = new LVector2Int[6]
	{
		new LVector2Int(0, 2),
		new LVector2Int(0, 1),
		new LVector2Int(0, -1),
		new LVector2Int(0, -2),
		new LVector2Int(1, 1),
		new LVector2Int(1, -1)
	};

	private static LVector2Int[] _mapNear4 = new LVector2Int[4];

	public static int WorldToMapLength(LFloat worldLength)
	{
		return (worldLength / CellWidth / Sqrt3).Ceil().ToLFloat().ToInt();
	}

	public static bool FindPath(BattleMapNode[,] nodes, LVector2 startPos, LVector2 worldStart, LVector2 worldEnd, LFloat worldRadius, int obstructID, List<LVector2Int> path, LFloat maxStartDistance, LFloat maxEndDistance)
	{
		LVector2Int lVector2Int = WorldToMapPos(worldStart, startPos);
		LVector2Int lVector2Int2 = WorldToMapPos(worldEnd, startPos);
		LFloat lFloat = maxStartDistance * maxStartDistance;
		LFloat lFloat2 = maxEndDistance * maxEndDistance;
		int mapRadius = WorldToMapLength(worldRadius);
		List<BattleMapNode> list = ListPool<BattleMapNode>.Get();
		List<LVector2Int> list2 = null;
		List<LVector2Int> list3 = null;
		try
		{
			BattleMapNode node = GetNode(nodes, lVector2Int.x, lVector2Int.y);
			node.disEndSqrt = (worldStart - worldEnd).sqrMagnitude;
			BattleMapNode node2 = GetNode(nodes, lVector2Int2.x, lVector2Int2.y);
			node2.disStartSqrt = (worldStart - worldEnd).sqrMagnitude;
			list.Add(node);
			node.searchState = EBattleMapSearchState.Open;
			BattleMapNode battleMapNode = null;
			while (list.Count > 0)
			{
				BattleMapNode battleMapNode2 = list.get_Item(0);
				if (battleMapNode2.h > 0 && (battleMapNode == null || battleMapNode2.h < battleMapNode.h))
				{
					battleMapNode = battleMapNode2;
				}
				list.RemoveAt(0);
				battleMapNode2.searchState = EBattleMapSearchState.Closed;
				if (battleMapNode2.disEndSqrt <= lFloat2)
				{
					GeneratePath(battleMapNode2, path);
					return true;
				}
				if (list2 == null)
				{
					list2 = ListPool<LVector2Int>.Get();
					list3 = ListPool<LVector2Int>.Get();
					GetRadiusOffsets(mapRadius, 0, list2);
					GetRadiusOffsets(mapRadius, 1, list3);
				}
				List<BattleMapNode> list4 = ListPool<BattleMapNode>.Get();
				List<BattleMapNode> list5 = ListPool<BattleMapNode>.Get();
				try
				{
					GetNeighbors(nodes, battleMapNode2, obstructID, list4, list2, list3);
					foreach (BattleMapNode item in list4)
					{
						if (item.searchState == EBattleMapSearchState.Closed)
						{
							continue;
						}
						int num = battleMapNode2.g + 1;
						if (item.searchState == EBattleMapSearchState.Unvisited)
						{
							item.disEndSqrt = (item.worldPos - worldEnd).sqrMagnitude;
							item.disStartSqrt = (item.worldPos - worldStart).sqrMagnitude;
							if (item.disStartSqrt <= lFloat)
							{
								item.g = num;
								item.h = GetHeuristic(item, node2);
								item.f = item.g + item.h;
								item.parent = battleMapNode2;
								list5.Add(item);
							}
							else
							{
								item.searchState = EBattleMapSearchState.Closed;
							}
						}
						else if (num < item.g)
						{
							item.g = num;
							item.f = item.g + item.h;
							item.parent = battleMapNode2;
						}
					}
					list.AddRange(list5);
					foreach (BattleMapNode item2 in list5)
					{
						item2.searchState = EBattleMapSearchState.Open;
					}
					list.Sort((BattleMapNode x, BattleMapNode y) =>
					{
						if (x.f != y.f)
						{
							return x.f.CompareTo(y.f);
						}
						return (x.disEndSqrt != y.disEndSqrt) ? x.disEndSqrt.CompareTo(y.disEndSqrt) : (-x.disStartSqrt.CompareTo(y.disStartSqrt));
					});
				}
				finally
				{
					ListPool<BattleMapNode>.Put(list4);
					ListPool<BattleMapNode>.Put(list5);
				}
			}
			GeneratePath(battleMapNode, path);
			return false;
		}
		finally
		{
			int upperBound = nodes.GetUpperBound(0);
			int upperBound2 = nodes.GetUpperBound(1);
			for (int num2 = nodes.GetLowerBound(0); num2 <= upperBound; num2++)
			{
				for (int num3 = nodes.GetLowerBound(1); num3 <= upperBound2; num3++)
				{
					nodes[num2, num3].Reset();
				}
			}
			ListPool<BattleMapNode>.Put(list);
			if (list2 != null)
			{
				ListPool<LVector2Int>.Put(list2);
			}
			if (list3 != null)
			{
				ListPool<LVector2Int>.Put(list3);
			}
		}
	}

	public static bool MapCanUse(BattleMapNode[,] nodes, int obstructUnitGuid, LVector2Int mapPos, int mapRadius, EBattleMapObstructType checkObstructType = EBattleMapObstructType.All)
	{
		if (!GetMapUsable(nodes, obstructUnitGuid, mapPos.x, mapPos.y, out var obstructType) && (obstructType & checkObstructType) > EBattleMapObstructType.None)
		{
			return false;
		}
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		try
		{
			GetNeighborCoor(mapPos, list, mapRadius);
			int num = mapRadius * mapRadius;
			foreach (LVector2Int item in list)
			{
				if (!GetMapUsable(nodes, obstructUnitGuid, item.x, item.y, out obstructType) && (obstructType & checkObstructType) > EBattleMapObstructType.None && (item - mapPos).sqrMagnitude <= num)
				{
					return false;
				}
			}
			return true;
		}
		finally
		{
			ListPool<LVector2Int>.Put(list);
		}
	}

	private static void GetRadiusOffsets(int mapRadius, int rowParity, List<LVector2Int> offsets)
	{
		LVector2Int lVector2Int = new LVector2Int(0, rowParity);
		GetNeighborCoor(lVector2Int, offsets, mapRadius);
		int num = mapRadius * mapRadius;
		int num2 = 0;
		for (int i = 0; i < offsets.Count; i++)
		{
			LVector2Int lVector2Int2 = offsets.get_Item(i) - lVector2Int;
			if (!(lVector2Int2 == LVector2Int.zero) && lVector2Int2.sqrMagnitude <= num)
			{
				offsets.set_Item(num2, lVector2Int2);
				num2++;
			}
		}
		offsets.RemoveRange(num2, offsets.Count - num2);
	}

	private static bool MapCanUse(BattleMapNode[,] nodes, int obstructUnitGuid, LVector2Int mapPos, List<LVector2Int> radiusOffsets)
	{
		if (!GetMapUsable(nodes, obstructUnitGuid, mapPos.x, mapPos.y, out var obstructType) && (obstructType & EBattleMapObstructType.All) > EBattleMapObstructType.None)
		{
			return false;
		}
		foreach (LVector2Int radiusOffset in radiusOffsets)
		{
			LVector2Int lVector2Int = mapPos + radiusOffset;
			if (!GetMapUsable(nodes, obstructUnitGuid, lVector2Int.x, lVector2Int.y, out obstructType) && (obstructType & EBattleMapObstructType.All) > EBattleMapObstructType.None)
			{
				return false;
			}
		}
		return true;
	}

	public static bool GetMapUsable(BattleMapNode[,] nodes, int obstructUnitGuid, int x, int y, out EBattleMapObstructType obstructType)
	{
		if (x < 0 || x >= nodes.GetLength(0) || y < 0 || y >= nodes.GetLength(1))
		{
			obstructType = EBattleMapObstructType.OutSide;
			return false;
		}
		BattleMapNode battleMapNode = nodes[x, y];
		obstructType = battleMapNode.battleMapObstructType;
		if (obstructUnitGuid == 0 || battleMapNode.obstructUnitID != obstructUnitGuid)
		{
			return battleMapNode.battleMapObstructType == EBattleMapObstructType.None;
		}
		return true;
	}

	public static void GetNeighborCoor(LVector2Int center, List<LVector2Int> list, int range)
	{
		if (range == 1)
		{
			GetNeighborCoor(center, list);
		}
		else
		{
			if (range <= 1)
			{
				return;
			}
			List<LVector2Int> list2 = ListPool<LVector2Int>.Get();
			HashSet<LVector2Int> hashSet = HashSetPool<LVector2Int>.Get();
			List<LVector2Int> list3 = ListPool<LVector2Int>.Get();
			try
			{
				list2.Add(center);
				hashSet.Add(center);
				int num = 0;
				for (int i = 0; i < range; i++)
				{
					int count = list2.Count;
					while (num < count)
					{
						LVector2Int center2 = list2.get_Item(num);
						num++;
						list3.Clear();
						GetNeighborCoor(center2, list3);
						for (int j = 0; j < list3.Count; j++)
						{
							if (hashSet.Add(list3.get_Item(j)))
							{
								list2.Add(list3.get_Item(j));
							}
						}
					}
				}
				hashSet.Clear();
				hashSet.UnionWith(list);
				for (int k = 0; k < list2.Count; k++)
				{
					if (hashSet.Add(list2.get_Item(k)))
					{
						list.Add(list2.get_Item(k));
					}
				}
			}
			finally
			{
				ListPool<LVector2Int>.Put(list3);
				HashSetPool<LVector2Int>.Put(hashSet);
				ListPool<LVector2Int>.Put(list2);
			}
		}
	}

	private static void GetNeighborCoor(LVector2Int center, List<LVector2Int> list)
	{
		bool flag = list.Count > 0;
		LVector2Int[] array = ((center.y % 2 == 0) ? oddRowOffset : evenRowOffset);
		for (int i = 0; i < array.Length; i++)
		{
			LVector2Int item = center + array[i];
			if (!flag || !list.Contains(item))
			{
				list.Add(item);
			}
		}
	}

	private static void GetNeighbors(BattleMapNode[,] nodes, BattleMapNode node, int obstructID, List<BattleMapNode> neighbors, List<LVector2Int> evenRowRadiusOffsets, List<LVector2Int> oddRowRadiusOffsets)
	{
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		try
		{
			GetNeighborCoor(node.pos, list);
			foreach (LVector2Int item in list)
			{
				if (item.x < 0 || item.x >= nodes.GetLength(0) || item.y < 0 || item.y >= nodes.GetLength(1))
				{
					continue;
				}
				BattleMapNode battleMapNode = nodes[item.x, item.y];
				if (battleMapNode != null)
				{
					if (battleMapNode.pathUsability == EBattleMapUsability.Unknown)
					{
						List<LVector2Int> radiusOffsets = ((item.y % 2 == 0) ? evenRowRadiusOffsets : oddRowRadiusOffsets);
						battleMapNode.pathUsability = (MapCanUse(nodes, obstructID, item, radiusOffsets) ? EBattleMapUsability.Usable : EBattleMapUsability.Blocked);
					}
					if (battleMapNode.pathUsability == EBattleMapUsability.Usable)
					{
						neighbors.Add(battleMapNode);
					}
				}
			}
		}
		finally
		{
			ListPool<LVector2Int>.Put(list);
		}
	}

	private static BattleMapNode GetNode(BattleMapNode[,] nodes, int x, int y)
	{
		if (x < 0)
		{
			x = 0;
		}
		else if (x >= nodes.GetLength(0))
		{
			x = nodes.GetLength(0) - 1;
		}
		if (y < 0)
		{
			y = 0;
		}
		else if (y >= nodes.GetLength(1))
		{
			y = nodes.GetLength(1) - 1;
		}
		return nodes[x, y];
	}

	private static void GeneratePath(BattleMapNode node, List<LVector2Int> path)
	{
		int num = 0;
		while (node != null && num++ < 10000)
		{
			path.Add(new LVector2Int(node.x, node.y));
			node = node.parent;
		}
		path.Reverse();
	}

	private static LFloat GetHeuristic(BattleMapNode node, BattleMapNode target)
	{
		return 3 * (Math.Abs(node.x / 2.ToLFloat() - target.x / 2.ToLFloat() + node.y - target.y) + Math.Abs(node.x - target.x) + Math.Abs(node.x - target.x + (target.x / 2.ToLFloat() - node.x / 2.ToLFloat()) + target.y - node.y)) / 2.ToLFloat();
	}

	public static void SetMapNodeObstruct(BattleMapNode node, EBattleMapObstructType obType, bool obstruct, int obstructUnitID)
	{
		EBattleMapObstructType battleMapObstructType = node.battleMapObstructType;
		if (obstruct)
		{
			node.battleMapObstructType = battleMapObstructType | obType;
			node.obstructUnitID = obstructUnitID;
		}
		else
		{
			obType = ~obType;
			node.battleMapObstructType = battleMapObstructType & obType;
			node.obstructUnitID = 0;
		}
	}

	public static LVector2 MapToWorldPos(LVector2Int mapPos, LVector2 startPos)
	{
		return (mapPos.y % 2) switch
		{
			0 => new LVector2(mapPos.x.ToLFloat() * 3 * CellWidth, mapPos.y.ToLFloat() * Sqrt3 * CellWidth * 0.5f.ToLFloat()) + startPos, 
			1 => new LVector2((mapPos.x.ToLFloat() * 3 + 1.5f.ToLFloat()) * CellWidth, mapPos.y.ToLFloat() * Sqrt3 * CellWidth * 0.5f.ToLFloat()) + startPos, 
			_ => LVector2.zero, 
		};
	}

	public static LVector2Int WorldToMapPos(LVector2 worldPos, LVector2 startPos)
	{
		LVector2 lVector = worldPos - startPos;
		int num = (lVector.y / CellWidth / Sqrt3 * 2).Floor().ToLFloat().ToInt();
		int num2 = (lVector.x / CellWidth / 3.ToLFloat()).Floor().ToLFloat().ToInt();
		int x = num2 + 1;
		int y = num + 1;
		_mapNear4[0] = new LVector2Int(num2, num);
		_mapNear4[1] = new LVector2Int(x, num);
		_mapNear4[2] = new LVector2Int(num2, y);
		_mapNear4[3] = new LVector2Int(x, y);
		LFloat lFloat = -LFloat.one;
		int num3 = 0;
		for (int i = 0; i < _mapNear4.Length; i++)
		{
			LFloat sqrMagnitude = (MapToWorldPos(_mapNear4[i], startPos) - worldPos).sqrMagnitude;
			if (lFloat < LFloat.zero || sqrMagnitude < lFloat)
			{
				lFloat = sqrMagnitude;
				num3 = i;
			}
		}
		return _mapNear4[num3];
	}
}

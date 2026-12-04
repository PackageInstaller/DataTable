using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NF.AI.PathFinding.Common;
using NF.AI.PathFinding.JPSPlus;
using NF.Mathematics;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandMeshCtrl : TController
{
	private int rowCount;

	private int columnCount;

	private readonly List<MeshUnit[,]> groundLayers = new List<MeshUnit[,]>(5);

	private HashSet<int>[,] _navigationSuppressedEntityIds;

	private JPSPlus _jpsPlus;

	private bool[,] _jpsPlusMap;

	private bool _jpsMapDirty = true;

	public void InitAll()
	{
		InitializeGrid();
	}

	private void InitializeGrid()
	{
		rowCount = Mathf.CeilToInt(HomelandConstant.Width / HomelandConstant.UnitSize);
		columnCount = Mathf.CeilToInt(HomelandConstant.Length / HomelandConstant.UnitSize);
		groundLayers.Clear();
		for (int i = 0; i < 5; i++)
		{
			groundLayers.Add(new MeshUnit[rowCount, columnCount]);
		}
		_navigationSuppressedEntityIds = new HashSet<int>[rowCount, columnCount];
		_jpsPlusMap = new bool[columnCount, rowCount];
		for (int j = 0; j < rowCount; j++)
		{
			for (int k = 0; k < columnCount; k++)
			{
				for (int l = 0; l < groundLayers.Count; l++)
				{
					groundLayers.get_Item(l)[j, k] = new MeshUnit(true, MeshUnitState.Empty);
				}
			}
		}
	}

	private bool CheckCellIsWall(int x, int y)
	{
		if (!IsValidGridPosition(x, y))
		{
			return true;
		}
		return !IsCellWalkable(x, y);
	}

	public void RefreshJPSMap()
	{
		if (!_jpsMapDirty && _jpsPlus != null)
		{
			return;
		}
		JPSPlusMapBaker jPSPlusMapBaker = new JPSPlusMapBaker();
		for (int i = 0; i < rowCount; i++)
		{
			for (int j = 0; j < columnCount; j++)
			{
				_jpsPlusMap[j, i] = CheckCellIsWall(i, j);
			}
		}
		jPSPlusMapBaker.Init(_jpsPlusMap);
		JPSPlusBakedMap bakedMap = jPSPlusMapBaker.Bake();
		if (_jpsPlus == null)
		{
			_jpsPlus = new JPSPlus();
		}
		_jpsPlus.Init(bakedMap);
		_jpsMapDirty = false;
	}

	public void SetCellState(int x, int y, MeshUnitState state, int entityId = 0)
	{
		SetCellState(0, x, y, state, entityId);
	}

	public void SetCellState(int layer, int x, int y, MeshUnitState state, int entityId = 0)
	{
		if (!IsValidGroundLayer(layer) || !IsValidGridPosition(x, y))
		{
			return;
		}
		MeshUnit[,] array = groundLayers.get_Item(layer);
		if (state == MeshUnitState.Occupied && entityId > 0)
		{
			MeshUnit meshUnit = array[x, y];
			ref List<int> occupiedEntityIds = ref meshUnit.OccupiedEntityIds;
			if (occupiedEntityIds == null)
			{
				occupiedEntityIds = new List<int>(1);
			}
			if (!meshUnit.OccupiedEntityIds.Contains(entityId))
			{
				meshUnit.OccupiedEntityIds.Add(entityId);
			}
			meshUnit.state = state;
			meshUnit.isEmpty = false;
			array[x, y] = meshUnit;
			_jpsMapDirty = true;
		}
		else if (state == MeshUnitState.Empty && entityId > 0)
		{
			MeshUnit meshUnit2 = array[x, y];
			meshUnit2.OccupiedEntityIds?.Remove(entityId);
			if (meshUnit2.OccupiedEntityIds == null || meshUnit2.OccupiedEntityIds.Count == 0)
			{
				meshUnit2.state = state;
				meshUnit2.isEmpty = true;
			}
			array[x, y] = meshUnit2;
			_jpsMapDirty = true;
		}
	}

	public MeshUnitState GetCellState(int x, int y)
	{
		if (!IsCellWalkable(x, y))
		{
			return MeshUnitState.Occupied;
		}
		return MeshUnitState.Empty;
	}

	public MeshUnitState GetCellState(int layer, int x, int y)
	{
		if (IsValidGroundLayer(layer) && IsValidGridPosition(x, y))
		{
			return groundLayers.get_Item(layer)[x, y].state;
		}
		return MeshUnitState.Obstacle;
	}

	public int GetCellOccupiedEntityId(int x, int y)
	{
		return GetCellOccupiedEntityId(0, x, y);
	}

	public int GetCellOccupiedEntityId(int layer, int x, int y)
	{
		if (IsValidGroundLayer(layer) && IsValidGridPosition(x, y))
		{
			List<int> occupiedEntityIds = groundLayers.get_Item(layer)[x, y].OccupiedEntityIds;
			if (occupiedEntityIds == null || occupiedEntityIds.Count <= 0)
			{
				return 0;
			}
			return occupiedEntityIds.get_Item(0);
		}
		return 0;
	}

	public bool CheckCellOccupied(int x, int y, int entityId = 0)
	{
		return CheckCellOccupied(0, x, y, entityId);
	}

	public bool CheckCellOccupied(int layer, int x, int y, int entityId = 0)
	{
		if (!IsValidGroundLayer(layer) || !IsValidGridPosition(x, y))
		{
			return true;
		}
		MeshUnit meshUnit = groundLayers.get_Item(layer)[x, y];
		if (meshUnit.state == MeshUnitState.Empty)
		{
			return false;
		}
		if (meshUnit.OccupiedEntityIds == null || meshUnit.OccupiedEntityIds.Count == 0)
		{
			return true;
		}
		foreach (int occupiedEntityId in meshUnit.OccupiedEntityIds)
		{
			if (occupiedEntityId != entityId)
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetCellOccupiedEntityIds(int x, int y, out List<int> entityIds)
	{
		return TryGetCellOccupiedEntityIds(0, x, y, out entityIds);
	}

	public bool TryGetCellOccupiedEntityIds(int layer, int x, int y, out List<int> entityIds)
	{
		if (IsValidGroundLayer(layer) && IsValidGridPosition(x, y))
		{
			entityIds = groundLayers.get_Item(layer)[x, y].OccupiedEntityIds;
			if (entityIds != null)
			{
				return entityIds.Count > 0;
			}
			return false;
		}
		entityIds = null;
		return false;
	}

	private bool IsValidGridPosition(int x, int z)
	{
		if (x >= 0 && x < rowCount && z >= 0)
		{
			return z < columnCount;
		}
		return false;
	}

	public bool IsCellWalkable(int x, int z)
	{
		if (!IsValidGridPosition(x, z))
		{
			return false;
		}
		HashSet<int> hashSet = _navigationSuppressedEntityIds[x, z];
		foreach (MeshUnit[,] groundLayer in groundLayers)
		{
			MeshUnit meshUnit = groundLayer[x, z];
			if (meshUnit.state == MeshUnitState.Obstacle)
			{
				return false;
			}
			if (meshUnit.OccupiedEntityIds != null)
			{
				foreach (int occupiedEntityId in meshUnit.OccupiedEntityIds)
				{
					if (hashSet == null || !hashSet.Contains(occupiedEntityId))
					{
						return false;
					}
				}
			}
			if (meshUnit.state == MeshUnitState.Occupied && (meshUnit.OccupiedEntityIds == null || meshUnit.OccupiedEntityIds.Count == 0))
			{
				return false;
			}
		}
		return true;
	}

	public void SetNavigationEntitySuppressed(int x, int z, int entityId, bool suppressed)
	{
		if (!IsValidGridPosition(x, z) || entityId <= 0)
		{
			return;
		}
		HashSet<int> hashSet = _navigationSuppressedEntityIds[x, z];
		if (suppressed)
		{
			if (hashSet == null)
			{
				hashSet = new HashSet<int>();
			}
			hashSet.Add(entityId);
			_navigationSuppressedEntityIds[x, z] = hashSet;
			_jpsMapDirty = true;
		}
		else if (hashSet != null)
		{
			hashSet.Remove(entityId);
			if (hashSet.Count == 0)
			{
				_navigationSuppressedEntityIds[x, z] = null;
			}
			_jpsMapDirty = true;
		}
	}

	private static bool IsValidGroundLayer(int layer)
	{
		if (layer >= 0)
		{
			return layer < 5;
		}
		return false;
	}

	public void FindPath(Vector2Int start, Vector2Int end, List<AStarNode> paths)
	{
		if (!IsValidGridPosition(start.x, start.y))
		{
			LogGame.LogError($"寻路起点{start}越界");
			return;
		}
		if (!IsValidGridPosition(end.x, end.y))
		{
			LogGame.LogError($"寻路终点{end}越界");
			return;
		}
		if (_jpsPlusMap[start.y, start.x])
		{
			LogGame.LogError($"寻路起点{start}被占用");
			return;
		}
		if (_jpsPlusMap[end.y, end.x])
		{
			LogGame.LogError($"寻路终点{end}被占用");
			return;
		}
		Int2 p = new Int2(start.x, start.y);
		_jpsPlus.SetStart(in p);
		Int2 p2 = new Int2(end.x, end.y);
		_jpsPlus.SetGoal(in p2);
		if (!_jpsPlus.StepAll())
		{
			LogGame.LogError($"寻路从{start}到{end}失败");
		}
		else
		{
			_jpsPlus.GetPaths(paths);
		}
	}

	protected override void OnDispose()
	{
		groundLayers.Clear();
		_navigationSuppressedEntityIds = null;
		_jpsPlusMap = null;
		_jpsMapDirty = true;
	}
}

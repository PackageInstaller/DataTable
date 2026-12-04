using System.Collections.Generic;
using IQIGame.Rendering.InstancedObjects;
using NF.AI.PathFinding.Common;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandMapCtrl : HomeLandSubBaseCtrl
{
	private Dictionary<int, HomeLandMeshCtrl> meshes = new Dictionary<int, HomeLandMeshCtrl>();

	private int _lastEntityGridKind;

	private int _lastEntityGridId;

	private Vector2Int _lastEntityGridMeshPos;

	private Vector2Int _lastEntityGridSize;

	private HomeLandEntityDirection _lastEntityGridDirection;

	private bool _hasLastEntityGridState;

	private bool _lastEntityGridValid;

	private InstancedMapGrid _instancedEntityGrid;

	private NativeArray<InstancedMapGridCell> _instancedEntityGridCells;

	private NativeArray<int2> _instancedWallGridCoordinates;

	private bool _ownsInstancedEntityGrid;

	private HomeLandWallSpanId _lastWallGridSpanId;

	private HomeLandWallSurfaceSide _lastWallGridSide;

	private Vector2Int _lastWallGridMeshPos;

	private Vector2Int _lastWallGridSize;

	private int _lastWallGridEntityId;

	private int _lastWallGridTopologyVersion;

	private bool _lastWallGridValid;

	private bool _hasLastWallGridState;

	private static readonly Color EntityGridValidColor = new Color(0f, 1f, 0f, 0.32f);

	private static readonly Color EntityGridInvalidColor = new Color(1f, 0f, 0f, 0.32f);

	private const int EntityGridKindFurniture = 1;

	private const int EntityGridKindNpc = 2;

	private const int EntityGridKindFull = 3;

	private const int EntityGridExtension = 5;

	protected override void OnDispose()
	{
		meshes.Clear();
		ExitHomeLand();
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public void InitAll()
	{
		for (int i = 1; i <= 3; i++)
		{
			meshes.set_Item(i, AddSubController<HomeLandMeshCtrl>());
			meshes.get_Item(i).InitAll();
		}
	}

	public void FindPath(int floor, Vector2Int start, Vector2Int end, List<AStarNode> paths)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			value.FindPath(start, end, paths);
		}
	}

	public void SetCellState(int floor, int x, int y, MeshUnitState meshUnitState, int entityId = 0)
	{
		SetCellState(floor, 0, x, y, meshUnitState, entityId);
	}

	public void SetCellState(int floor, int layer, int x, int y, MeshUnitState meshUnitState, int entityId = 0)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			value.SetCellState(layer, x, y, meshUnitState, entityId);
		}
	}

	public MeshUnitState GetCellState(int floor, int x, int y)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.GetCellState(x, y);
		}
		return MeshUnitState.Obstacle;
	}

	public MeshUnitState GetCellState(int floor, int layer, int x, int y)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.GetCellState(layer, x, y);
		}
		return MeshUnitState.Obstacle;
	}

	public bool CheckCellOccupied(int floor, int x, int y, int entityId = 0)
	{
		return CheckCellOccupied(floor, 0, x, y, entityId);
	}

	public bool CheckCellOccupied(int floor, int layer, int x, int y, int entityId = 0)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.CheckCellOccupied(layer, x, y, entityId);
		}
		return true;
	}

	public bool IsCellWalkable(int floor, int x, int y)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.IsCellWalkable(x, y);
		}
		return false;
	}

	public int GetCellOccupiedEntityId(int floor, int x, int y)
	{
		return GetCellOccupiedEntityId(floor, 0, x, y);
	}

	public int GetCellOccupiedEntityId(int floor, int layer, int x, int y)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.GetCellOccupiedEntityId(layer, x, y);
		}
		return 0;
	}

	public bool TryGetCellOccupiedEntityIds(int floor, int x, int y, out List<int> entityIds)
	{
		return TryGetCellOccupiedEntityIds(floor, 0, x, y, out entityIds);
	}

	public bool TryGetCellOccupiedEntityIds(int floor, int layer, int x, int y, out List<int> entityIds)
	{
		entityIds = null;
		if (meshes.TryGetValue(floor, out var value))
		{
			return value.TryGetCellOccupiedEntityIds(layer, x, y, out entityIds);
		}
		return false;
	}

	public void SetNavigationEntitySuppressed(int floor, int x, int y, int entityId, bool suppressed)
	{
		if (meshes.TryGetValue(floor, out var value))
		{
			value.SetNavigationEntitySuppressed(x, y, entityId, suppressed);
		}
	}

	public void RefreshJPSMap()
	{
		foreach (HomeLandMeshCtrl value in meshes.Values)
		{
			value.RefreshJPSMap();
		}
	}

	public void RefreshCurrentFloorJpsMap()
	{
		if (meshes.TryGetValue(homeLandMainCtrl.currentFloor, out var value))
		{
			value.RefreshJPSMap();
		}
	}

	public void ExitHomeLand()
	{
		ClearEntityGridDrawState();
		ClearWallGridDrawState();
		HideInstancedEntityGrid();
		HideInstancedWallGrid();
		if (_ownsInstancedEntityGrid && _instancedEntityGrid != null)
		{
			_instancedEntityGrid.Dispose();
		}
		if (_instancedEntityGridCells.IsCreated)
		{
			_instancedEntityGridCells.Dispose();
		}
		if (_instancedWallGridCoordinates.IsCreated)
		{
			_instancedWallGridCoordinates.Dispose();
		}
		_instancedEntityGrid = null;
		_ownsInstancedEntityGrid = false;
	}

	private void ClearEntityGridDrawState()
	{
		_hasLastEntityGridState = false;
		_lastEntityGridKind = 0;
		_lastEntityGridId = 0;
		_lastEntityGridMeshPos = default;
		_lastEntityGridSize = default;
		_lastEntityGridDirection = HomeLandEntityDirection.Up;
	}

	private void ClearWallGridDrawState()
	{
		_hasLastWallGridState = false;
		_lastWallGridSpanId = default;
		_lastWallGridSide = HomeLandWallSurfaceSide.None;
		_lastWallGridMeshPos = default;
		_lastWallGridSize = default;
		_lastWallGridEntityId = 0;
		_lastWallGridTopologyVersion = 0;
	}

	private bool IsSameEntityGridDrawState(int kind, int entityId, Vector2Int meshPos, Vector2Int size, HomeLandEntityDirection direction, bool valid)
	{
		if (_hasLastEntityGridState && _lastEntityGridKind == kind && _lastEntityGridId == entityId && _lastEntityGridMeshPos == meshPos && _lastEntityGridSize == size && _lastEntityGridDirection == direction)
		{
			return _lastEntityGridValid == valid;
		}
		return false;
	}

	private void CacheEntityGridDrawState(int kind, int entityId, Vector2Int meshPos, Vector2Int size, HomeLandEntityDirection direction, bool valid)
	{
		_hasLastEntityGridState = true;
		_lastEntityGridKind = kind;
		_lastEntityGridId = entityId;
		_lastEntityGridMeshPos = meshPos;
		_lastEntityGridSize = size;
		_lastEntityGridDirection = direction;
		_lastEntityGridValid = valid;
	}

	public void ShowFullGrid()
	{
		ClearWallGridDrawState();
		HideInstancedWallGrid();
		if (!IsSameEntityGridDrawState(3, 0, Vector2Int.zero, new Vector2Int(HomelandConstant.RowCount, HomelandConstant.ColumnCount), HomeLandEntityDirection.Up, valid: true) && InitializeInstancedEntityGrid())
		{
			_instancedEntityGrid.ClearCellStates();
			_instancedEntityGrid.ClearGuideRange();
			_instancedEntityGrid.SetBaseGridVisible(visible: true);
			_instancedEntityGrid.SetEditMode(enabled: true);
			CacheEntityGridDrawState(3, 0, Vector2Int.zero, new Vector2Int(HomelandConstant.RowCount, HomelandConstant.ColumnCount), HomeLandEntityDirection.Up, valid: true);
		}
	}

	public void ToggleGrid(bool show)
	{
		if (!show)
		{
			ClearEntityGridDrawState();
			ClearWallGridDrawState();
			HideInstancedEntityGrid();
			HideInstancedWallGrid();
		}
	}

	public void DrawEntityGridLines(THomeLandReusableEntity entity)
	{
		if (entity != null)
		{
			ClearWallGridDrawState();
			HideInstancedWallGrid();
			if (entity is BaseHomeLandEntity entity2)
			{
				DrawInstancedEntityGrid(entity2);
			}
			else if (entity is HomeLandNpcEntity npcEntity)
			{
				DrawInstancedNpcGrid(npcEntity);
			}
		}
	}

	public bool DrawWallEntityGridLines(HomeLandVirtualWallMountedEntity entity)
	{
		if (!InitializeInstancedEntityGrid())
		{
			ToggleGrid(show: false);
			return false;
		}
		HomeLandWallTopologyManager homeLandWallTopologyManager = homeLandMainCtrl.entityCtrl?.PillarWallTopology;
		if (entity == null || homeLandWallTopologyManager == null || !homeLandWallTopologyManager.TryGetActiveSpan(entity.PreviewSpanId, out var span) || span.Floor != homeLandMainCtrl.currentFloor || entity.entitySize.x <= 0 || entity.entitySize.y <= 0 || (entity.PreviewSide != HomeLandWallSurfaceSide.Front && entity.PreviewSide != HomeLandWallSurfaceSide.Back))
		{
			ToggleGrid(show: false);
			return false;
		}
		bool posValid = entity.posValid;
		if (IsSameWallGridDrawState(entity, homeLandWallTopologyManager.Version, posValid))
		{
			return true;
		}
		CreateWallGridSurface(entity, span, out var surface, out var coordinate);
		ClearEntityGridDrawState();
		HideInstancedEntityGrid();
		int num = entity.entitySize.x * entity.entitySize.y;
		EnsureInstancedWallGridCoordinateCapacity(num);
		int num2 = 0;
		for (int i = 0; i < entity.entitySize.y; i++)
		{
			for (int j = 0; j < entity.entitySize.x; j++)
			{
				_instancedWallGridCoordinates.set_Item(num2++, coordinate + new int2(j, i));
			}
		}
		_instancedEntityGrid.SetWallEditMode(enabled: true);
		_instancedEntityGrid.SetWallFootprintState(_instancedWallGridCoordinates.GetSubArray(0, num), posValid, in surface);
		int gridHeight = HomeLandVirtualWallMounting.GetGridHeight(span);
		int num3 = 0;
		int num4 = 0;
		HomeLandWallAttachmentRequest previewAttachment = entity.PreviewAttachment;
		if (homeLandWallTopologyManager.CanPlaceOnSurface(previewAttachment, out var error))
		{
			Vector2Int size = new Vector2Int(1, previewAttachment.Size.y);
			for (int k = 1; k <= 5; k++)
			{
				HomeLandWallAttachmentRequest request = new HomeLandWallAttachmentRequest(previewAttachment.SpanId, previewAttachment.Side, previewAttachment.OccupiedSides, previewAttachment.Floor, previewAttachment.OffsetU - k, previewAttachment.OffsetV, size, previewAttachment.Layer);
				if (!homeLandWallTopologyManager.CanPlaceOnSurface(request, out error))
				{
					break;
				}
				num3++;
			}
			for (int l = 0; l < 5; l++)
			{
				HomeLandWallAttachmentRequest request2 = new HomeLandWallAttachmentRequest(previewAttachment.SpanId, previewAttachment.Side, previewAttachment.OccupiedSides, previewAttachment.Floor, previewAttachment.OffsetU + previewAttachment.Size.x + l, previewAttachment.OffsetV, size, previewAttachment.Layer);
				if (!homeLandWallTopologyManager.CanPlaceOnSurface(request2, out error))
				{
					break;
				}
				num4++;
			}
		}
		Vector2Int vector2Int = span.End2 - span.Start2;
		float3 y = new float3((vector2Int.x != 0) ? ((vector2Int.x > 0) ? 1 : (-1)) : 0, 0f, (vector2Int.y != 0) ? ((vector2Int.y > 0) ? 1 : (-1)) : 0);
		bool flag = math.dot(surface.AxisX, y) < 0f;
		InstancedMapGridGuideRange range = new InstancedMapGridGuideRange
		{
			Coordinate = coordinate,
			GridSize = new int2(entity.entitySize.x, entity.entitySize.y),
			Left = (flag ? num4 : num3),
			Right = (flag ? num3 : num4),
			Down = Mathf.Max(0, Mathf.Min(5, coordinate.y)),
			Up = Mathf.Max(0, Mathf.Min(5, gridHeight - coordinate.y - entity.entitySize.y))
		};
		_instancedEntityGrid.SetWallGuideRange(in range, posValid, in surface);
		CacheWallGridDrawState(entity, homeLandWallTopologyManager.Version, posValid);
		return true;
	}

	private bool IsSameWallGridDrawState(HomeLandVirtualWallMountedEntity entity, int topologyVersion, bool valid)
	{
		if (_hasLastWallGridState && _lastWallGridEntityId == entity.id && _lastWallGridSpanId.Equals(entity.PreviewSpanId) && _lastWallGridSide == entity.PreviewSide && _lastWallGridMeshPos == entity.entityMeshPos && _lastWallGridSize == entity.entitySize && _lastWallGridTopologyVersion == topologyVersion)
		{
			return _lastWallGridValid == valid;
		}
		return false;
	}

	private void CacheWallGridDrawState(HomeLandVirtualWallMountedEntity entity, int topologyVersion, bool valid)
	{
		_hasLastWallGridState = true;
		_lastWallGridEntityId = entity.id;
		_lastWallGridSpanId = entity.PreviewSpanId;
		_lastWallGridSide = entity.PreviewSide;
		_lastWallGridMeshPos = entity.entityMeshPos;
		_lastWallGridSize = entity.entitySize;
		_lastWallGridTopologyVersion = topologyVersion;
		_lastWallGridValid = valid;
	}

	private static void CreateWallGridSurface(HomeLandVirtualWallMountedEntity entity, HomeLandVirtualWallSpan span, out InstancedMapGridSurface surface, out int2 coordinate)
	{
		Vector2Int vector2Int = span.End2 - span.Start2;
		Vector3 vector = new Vector3((vector2Int.x != 0) ? ((vector2Int.x > 0) ? 1 : (-1)) : 0, 0f, (vector2Int.y != 0) ? ((vector2Int.y > 0) ? 1 : (-1)) : 0);
		Vector3 vector2 = ((span.Axis == HomeLandWallEdgeAxis.Horizontal) ? Vector3.forward : Vector3.right);
		if (entity.PreviewSide == HomeLandWallSurfaceSide.Back)
		{
			vector2 = -vector2;
		}
		Vector3 lhs = Vector3.Cross(Vector3.up, vector2);
		Vector2Int gridOrigin = HomeLandVirtualWallMounting.GetGridOrigin2(span);
		Vector3 vector3 = new Vector3((float)gridOrigin.x * HomelandConstant.WallTopologyUnitSize, 0f, (float)gridOrigin.y * HomelandConstant.WallTopologyUnitSize) + vector2 * HomelandConstant.HalfUnitSize;
		int x = entity.entityMeshPos.x;
		if (Vector3.Dot(lhs, vector) < 0f)
		{
			int num = span.LengthUnits / 2;
			vector3 += vector * ((float)num * HomelandConstant.UnitSize);
			x = num - entity.entityMeshPos.x - entity.entitySize.x;
		}
		coordinate = new int2(x, entity.entityMeshPos.y);
		surface = new InstancedMapGridSurface
		{
			Origin = new float3(vector3.x, vector3.y, vector3.z),
			AxisX = new float3(lhs.x, lhs.y, lhs.z),
			AxisY = new float3(0f, 1f, 0f),
			Normal = new float3(vector2.x, vector2.y, vector2.z)
		};
	}

	private void DrawInstancedEntityGrid(BaseHomeLandEntity entity)
	{
		bool posValid = entity.posValid;
		if (!IsSameEntityGridDrawState(1, entity.id, entity.entityMeshPos, entity.entitySize, entity.entityDirection, posValid) && InitializeInstancedEntityGrid())
		{
			(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(entity.entitySize.x, entity.entitySize.y, entity.entityDirection);
			int minX = Mathf.Max(0, entity.entityMeshPos.x - 5);
			int minY = Mathf.Max(0, entity.entityMeshPos.y - 5);
			int maxX = Mathf.Min(HomelandConstant.RowCount, entity.entityMeshPos.x + rotatedEntitySize.Item1 + 5);
			int maxY = Mathf.Min(HomelandConstant.ColumnCount, entity.entityMeshPos.y + rotatedEntitySize.Item2 + 5);
			InstancedMapGridCellState state = ((!posValid) ? InstancedMapGridCellState.Invalid : InstancedMapGridCellState.Valid);
			int cellCount = FillCrossGridCells(entity.entityMeshPos, rotatedEntitySize.Item1, rotatedEntitySize.Item2, minX, minY, maxX, maxY, state);
			ShowInstancedEntityGrid(cellCount);
			CacheEntityGridDrawState(1, entity.id, entity.entityMeshPos, entity.entitySize, entity.entityDirection, posValid);
		}
	}

	private void DrawInstancedNpcGrid(HomeLandNpcEntity npcEntity)
	{
		Vector2Int currentMeshPos = npcEntity.currentMeshPos;
		bool flag = IsCellWalkable(npcEntity.Floor, currentMeshPos.x, currentMeshPos.y);
		if (!IsSameEntityGridDrawState(2, npcEntity.id, currentMeshPos, HomelandConstant.NpcSize, npcEntity.Direction, flag) && InitializeInstancedEntityGrid())
		{
			int minX = Mathf.Max(0, currentMeshPos.x - 5);
			int minY = Mathf.Max(0, currentMeshPos.y - 5);
			int maxX = Mathf.Min(HomelandConstant.RowCount, currentMeshPos.x + HomelandConstant.NpcSize.x + 5);
			int maxY = Mathf.Min(HomelandConstant.ColumnCount, currentMeshPos.y + HomelandConstant.NpcSize.y + 5);
			InstancedMapGridCellState state = ((!flag) ? InstancedMapGridCellState.Invalid : InstancedMapGridCellState.Valid);
			int cellCount = FillCrossGridCells(currentMeshPos, HomelandConstant.NpcSize.x, HomelandConstant.NpcSize.y, minX, minY, maxX, maxY, state);
			ShowInstancedEntityGrid(cellCount);
			CacheEntityGridDrawState(2, npcEntity.id, currentMeshPos, HomelandConstant.NpcSize, npcEntity.Direction, flag);
		}
	}

	private int FillCrossGridCells(Vector2Int origin, int width, int height, int minX, int minY, int maxX, int maxY, InstancedMapGridCellState state)
	{
		int num = (maxX - minX) * height;
		int num2 = width * (maxY - minY - height);
		EnsureInstancedEntityGridCellCapacity(num + num2);
		int result = 0;
		int num3 = origin.y + height;
		for (int i = origin.y; i < num3; i++)
		{
			for (int j = minX; j < maxX; j++)
			{
				_instancedEntityGridCells.set_Item(result++, new InstancedMapGridCell
				{
					Coordinate = new int2(j, i),
					State = state
				});
			}
		}
		for (int k = minY; k < maxY; k++)
		{
			if (k < origin.y || k >= num3)
			{
				for (int l = origin.x; l < origin.x + width; l++)
				{
					_instancedEntityGridCells.set_Item(result++, new InstancedMapGridCell
					{
						Coordinate = new int2(l, k),
						State = state
					});
				}
			}
		}
		return result;
	}

	private void ShowInstancedEntityGrid(int cellCount)
	{
		_instancedEntityGrid.SetBaseGridVisible(visible: true);
		_instancedEntityGrid.SetCellStates(_instancedEntityGridCells.GetSubArray(0, cellCount));
		_instancedEntityGrid.SetEditMode(enabled: true);
	}

	private bool InitializeInstancedEntityGrid()
	{
		if (_instancedEntityGrid == null)
		{
			_instancedEntityGrid = InstancedMapGrid.Instance;
		}
		if (!_instancedEntityGrid.IsInitialized)
		{
			_instancedEntityGrid.Initialize(HomelandConstant.UnitSize, new Color(0.5f, 0.5f, 0.5f, 1f), EntityGridValidColor, EntityGridInvalidColor);
			_ownsInstancedEntityGrid = true;
		}
		_instancedEntityGrid.SetBaseGridBounds(new Rect(0f, 0f, HomelandConstant.Width, HomelandConstant.Length));
		return true;
	}

	private void EnsureInstancedEntityGridCellCapacity(int requiredCapacity)
	{
		if (!_instancedEntityGridCells.IsCreated || _instancedEntityGridCells.Length < requiredCapacity)
		{
			if (_instancedEntityGridCells.IsCreated)
			{
				_instancedEntityGridCells.Dispose();
			}
			_instancedEntityGridCells = new NativeArray<InstancedMapGridCell>(Mathf.Max(16, requiredCapacity), Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}
	}

	private void EnsureInstancedWallGridCoordinateCapacity(int requiredCapacity)
	{
		if (!_instancedWallGridCoordinates.IsCreated || _instancedWallGridCoordinates.Length < requiredCapacity)
		{
			if (_instancedWallGridCoordinates.IsCreated)
			{
				_instancedWallGridCoordinates.Dispose();
			}
			_instancedWallGridCoordinates = new NativeArray<int2>(Mathf.Max(16, requiredCapacity), Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}
	}

	private void HideInstancedEntityGrid()
	{
		if (_instancedEntityGrid != null && _instancedEntityGrid.IsInitialized)
		{
			_instancedEntityGrid.SetEditMode(enabled: false);
		}
	}

	private void HideInstancedWallGrid()
	{
		if (_instancedEntityGrid != null && _instancedEntityGrid.IsInitialized)
		{
			_instancedEntityGrid.SetWallEditMode(enabled: false);
		}
	}
}

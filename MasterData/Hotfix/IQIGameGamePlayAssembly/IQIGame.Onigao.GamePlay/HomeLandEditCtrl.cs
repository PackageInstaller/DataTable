using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandEditCtrl : HomeLandSubBaseCtrl
{
	private readonly struct EntityCommitSnapshot(BaseHomeLandEntity entity)
	{
		public readonly BaseHomeLandEntity Entity = entity;

		public readonly HomeLandEntityData Data = entity.homeLandEntityData.CreateCopy(usePool: false);

		public readonly bool WasPersistent = Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(entity.id);
	}

	private struct RaycastHitResult
	{
		public GameObject hitObject;

		public int layer;

		public BaseHomeLandEntity entity;
	}

	private HomeLandEntityCtrl _entityCtrl;

	private HomeLandMapCtrl _mapCtrl;

	private HomeLandNpcCtrl _npcCtrl;

	private BaseHomeLandEntity _currentHomeLandEntity;

	private readonly List<BaseHomeLandEntity> _selectedHomeLandEntities = new List<BaseHomeLandEntity>();

	private readonly HashSet<int> _selectedHomeLandEntityIds = new HashSet<int>();

	private UIHomeLandMove _entityMove;

	private HomeLandEditMode _editMode;

	private HomeLandEditState _editState;

	private bool _floorTileModeActive;

	private int _floorTileVisibilityVersion;

	private bool _isDisposed;

	private bool _multiEditOccupancyReleased;

	private readonly List<Vector2Int> _moveOriginalPositions = new List<Vector2Int>();

	private readonly HashSet<(int floor, int layer, int x, int y)> _validationOccupiedFloorCells = new HashSet<(int, int, int, int)>();

	private readonly Dictionary<int, HomeLandWallAttachmentRequest> _validationWallAttachmentRequests = new Dictionary<int, HomeLandWallAttachmentRequest>();

	private const float LONG_PRESS_DURATION = 0.5f;

	private const float FURNITURE_HANDLE_MOVE_THRESHOLD = 12f;

	private const float REFERENCE_SCREEN_DPI = 160f;

	private bool _isPressing;

	private float _pressStartTime;

	private Vector2 _pressStartPosition;

	private int _pressFingerIndex = -1;

	private int _npcDragFingerIndex = -1;

	private Vector2 _screenPos;

	private int _suppressTapUntilFrame = -1;

	private int _suppressDragUntilFrame = -1;

	private Camera _mainCamera;

	private bool _furnitureHandlePointerCaptured;

	private bool _furnitureHandleLongPressPending;

	private bool _isFurnitureHandleDragging;

	private int _furnitureHandleFingerIndex = -1;

	private float _furnitureHandlePressStartTime;

	private Vector2 _furnitureHandlePressStartPosition;

	private Vector2 _furnitureHandleScreenOffset;

	private Vector2 _virtualWallHandleScreenOffset;

	private bool _isVirtualWallHandleDragging;

	private bool _pillarStretchHandlePressed;

	private bool _isPillarStretchHandleDragging;

	private HomeLandNpcEntity _currentNpcEntity;

	private Vector3 _lastValidNpcDragPos;

	private bool _hasLastValidNpcDragPos;

	private HomeLandPillarEntity _pillarStretchSource;

	private readonly List<HomeLandPillarEntity> _pillarStretchEntities = new List<HomeLandPillarEntity>();

	private readonly List<Vector2Int> _pillarStretchDesiredPositions = new List<Vector2Int>();

	private readonly List<Vector2Int> _pillarStretchBuildPositions = new List<Vector2Int>();

	private Vector2Int _pillarStretchOriginCenter2;

	private HomeLandEntityDirection _pillarStretchDesiredDirection;

	private int _pillarStretchRequestVersion;

	private int _pillarStretchAppliedVersion;

	private bool _isApplyingPillarStretch;

	private HomeLandVirtualWallHit? _currentVirtualWallHit;

	private HomeLandPillarEntity _currentVirtualWallTargetPillar;

	private readonly HashSet<int> _floorTileStrokeKeys = new HashSet<int>();

	private int _floorTileBrushCid;

	private int _floorTileStrokeFingerIndex = -1;

	private Vector2Int _lastFloorTileStrokeCell;

	private bool _hasLastFloorTileStrokeCell;

	private bool _isFloorTileStrokeActive;

	public bool IsEdit => _editState == HomeLandEditState.Edit;

	public HomeLandEditMode CurrentEditMode => _editMode;

	public bool IsFloorTileModeActive => _floorTileModeActive;

	public bool IsWallFurnitureModeActive
	{
		get
		{
			if (IsGlobalEditing)
			{
				return _editMode == HomeLandEditMode.WallFurniture;
			}
			return false;
		}
	}

	private bool IsGlobalEditing => Singleton<HomeLandModule>.Instance.HomeData.IsEditing;

	private bool IsEntityEditing
	{
		get
		{
			if (_editState == HomeLandEditState.Edit)
			{
				if (_selectedHomeLandEntities.Count <= 0)
				{
					return _currentNpcEntity != null;
				}
				return true;
			}
			return false;
		}
	}

	private bool HasPendingEntityEdit
	{
		get
		{
			if (IsEntityEditing)
			{
				return HasDirtySelectedEntity();
			}
			return false;
		}
	}

	public async UniTask Init()
	{
		_isDisposed = false;
		_mainCamera = Camera.main;
		_entityCtrl = homeLandMainCtrl.entityCtrl;
		_mapCtrl = homeLandMainCtrl.mapCtrl;
		_npcCtrl = homeLandMainCtrl.npcCtrl;
		await ManagerCenter.UI.ShowWindowAsync<UIHomeLandMove>();
		if (_isDisposed)
		{
			ManagerCenter.UI.CloseWindow<UIHomeLandMove>();
			return;
		}
		_entityMove = ManagerCenter.UI.GetEntityUI<UIHomeLandMove>();
		if (_entityMove != null)
		{
			_entityMove.onClickEditMode += EditModelChange;
			_entityMove.onClickEdit += Edit;
			_entityMove.onClickFunc += EntityFunc;
			_entityMove.onClickRemove += RemoveEntity;
			_entityMove.onClickCancel += ResetEntity;
			_entityMove.onClickRotate += RotateEntity;
			_entityMove.onClickSave += CommitEntityEdit;
			SetEditTouchEnable(enable: true);
		}
	}

	private void EditModelChange(HomeLandEditMode editMode)
	{
		if (!IsGlobalEditing || HasPendingEntityEdit || (editMode == HomeLandEditMode.FloorTile && _currentNpcEntity != null))
		{
			return;
		}
		if (editMode == HomeLandEditMode.None)
		{
			bool hasEntityChanges = Singleton<HomeLandModule>.Instance.HomeData.HasEntityChanges;
			if (hasEntityChanges)
			{
				_mapCtrl.RefreshJPSMap();
			}
			_npcCtrl.ResumeAfterEdit(hasEntityChanges);
		}
		else
		{
			_npcCtrl.SetEditPaused(paused: true);
		}
		if (_editMode != editMode)
		{
			DeselectCurrentEntity();
			ClearVirtualWallHit();
			_mapCtrl.ToggleGrid(show: false);
		}
		_editMode = editMode;
		SetFloorTileModeActive(editMode == HomeLandEditMode.FloorTile);
		homeLandMainCtrl.cameraCtrl.SetPillarEditMode(editMode == HomeLandEditMode.Pillar || editMode == HomeLandEditMode.FloorTile);
		_editState = ((_currentNpcEntity == null) ? HomeLandEditState.Select : HomeLandEditState.Edit);
		if (_floorTileModeActive)
		{
			_entityMove?.ShowEditMenu(show: false);
			_entityMove?.ShowSelectMenu(show: false);
		}
		homeLandMainCtrl.RestoreWallVisibilityForCurrentMode();
	}

	private void SetFloorTileModeActive(bool active)
	{
		if (!_floorTileModeActive && !active)
		{
			CancelFloorTileStroke();
			return;
		}
		_floorTileModeActive = active;
		CancelFloorTileStroke();
		_isPressing = false;
		_pressFingerIndex = -1;
		CancelFurnitureHandlePress();
		if (active)
		{
			_mapCtrl?.ShowFullGrid();
			_npcCtrl?.SetEditPaused(paused: true);
		}
		else
		{
			_mapCtrl?.ToggleGrid(show: false);
			homeLandMainCtrl?.RestoreWallVisibilityForCurrentMode();
		}
		ApplyFloorTileVisibility(active, ++_floorTileVisibilityVersion).Forget();
	}

	private async UniTask ApplyFloorTileVisibility(bool active, int version)
	{
		if (_entityCtrl == null)
		{
			return;
		}
		await _entityCtrl.SetFloorTileVisibility(active);
		if (!_isDisposed && version == _floorTileVisibilityVersion && active == _floorTileModeActive)
		{
			if (active)
			{
				_entityCtrl.ShowVirtualWalls(show: true);
			}
			else
			{
				homeLandMainCtrl?.RestoreWallVisibilityForCurrentMode();
			}
		}
	}

	public void AddFurniture()
	{
		if (IsGlobalEditing && _editMode == HomeLandEditMode.Furniture)
		{
			homeLandMainCtrl.AddEntity(HomeLandEntityType.Furniture, homeLandMainCtrl.FakerPlayer.unityPosOfData);
		}
	}

	public void AddPillar(HomeLandWallShape wallShape)
	{
		if (IsGlobalEditing && _editMode == HomeLandEditMode.Pillar)
		{
			homeLandMainCtrl.AddPillar(wallShape, homeLandMainCtrl.cameraCtrl.PillarEditFocusPosition);
		}
	}

	public void AddWallFurniture()
	{
		if (IsGlobalEditing && _editMode == HomeLandEditMode.WallFurniture && TryResolveAddVirtualWallHit(HomeLandEntityType.WallFurniture, out var hit))
		{
			homeLandMainCtrl.AddWallFurniture(hit);
		}
	}

	public void AddDoor()
	{
		if (IsGlobalEditing && _editMode == HomeLandEditMode.WallFurniture && TryResolveAddVirtualWallHit(HomeLandEntityType.Door, out var hit))
		{
			homeLandMainCtrl.AddDoor(hit);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		CheckLongPress();
		BaseHomeLandEntity entity = null;
		bool flag = IsPillarStretchSource();
		if (IsGlobalEditing && ((_selectedHomeLandEntities.Count == 1) | flag) && _currentHomeLandEntity != null && _currentHomeLandEntity.Floor == homeLandMainCtrl.currentFloor && IsCurrentEntityDragHandleSupported())
		{
			entity = _currentHomeLandEntity;
		}
		_entityMove?.UpdateFurnitureDragHandle(entity, _mainCamera, IsPillarStretchHandleAvailable());
	}

	protected override void OnDispose()
	{
		_isDisposed = true;
		SetFloorTileModeActive(active: false);
		if (_entityMove != null)
		{
			_entityMove.onClickEditMode -= EditModelChange;
			_entityMove.onClickEdit -= Edit;
			_entityMove.onClickFunc -= EntityFunc;
			_entityMove.onClickRemove -= RemoveEntity;
			_entityMove.onClickCancel -= ResetEntity;
			_entityMove.onClickRotate -= RotateEntity;
			_entityMove.onClickSave -= CommitEntityEdit;
		}
		SetEditTouchEnable(enable: false);
		DeselectCurrentEntity();
		ManagerCenter.UI.CloseWindow<UIHomeLandMove>();
		_entityMove = null;
		_mainCamera = null;
		_currentHomeLandEntity = null;
		ClearVirtualWallHit();
		_currentNpcEntity = null;
		_npcDragFingerIndex = -1;
	}

	public void BeginGlobalEdit()
	{
		_editState = HomeLandEditState.Select;
		_npcCtrl.SetEditPaused(_editMode != HomeLandEditMode.None);
		SetFloorTileModeActive(_editMode == HomeLandEditMode.FloorTile);
		homeLandMainCtrl.cameraCtrl?.SetPillarEditMode(_editMode == HomeLandEditMode.Pillar || _editMode == HomeLandEditMode.FloorTile);
		homeLandMainCtrl.RestoreWallVisibilityForCurrentMode();
	}

	public bool TryFinishCurrentEdit()
	{
		if (_currentNpcEntity != null)
		{
			return false;
		}
		if (_editState == HomeLandEditState.Edit && HasDirtySelectedEntity() && !TryCommitSelectedEntityEdits())
		{
			return false;
		}
		DeselectCurrentEntity();
		ClearVirtualWallHit();
		CancelFloorTileStroke();
		_multiEditOccupancyReleased = false;
		_editState = HomeLandEditState.None;
		if (_editMode == HomeLandEditMode.FloorTile)
		{
			_mapCtrl.ShowFullGrid();
		}
		else
		{
			_mapCtrl.ToggleGrid(show: false);
		}
		_entityMove?.ShowEditMenu(show: false);
		_entityMove?.ShowSelectMenu(show: false);
		return true;
	}

	public void CancelCurrentEditForGlobalExit()
	{
		SetFloorTileModeActive(active: false);
		homeLandMainCtrl.cameraCtrl?.SetPillarEditMode(enabled: false);
		if (_currentNpcEntity != null)
		{
			Vector3 targetPos = (_hasLastValidNpcDragPos ? _lastValidNpcDragPos : _currentNpcEntity.currentPhysicalPos);
			_currentNpcEntity.EditEnd(targetPos);
		}
		List<BaseHomeLandEntity> list = new List<BaseHomeLandEntity>();
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity == null)
			{
				continue;
			}
			if (Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(selectedHomeLandEntity.id))
			{
				selectedHomeLandEntity.SetEntityPosState(valid: true);
				selectedHomeLandEntity.EditEnd(save: false);
				if (_multiEditOccupancyReleased)
				{
					selectedHomeLandEntity.SetMeshPosState(MeshUnitState.Occupied);
				}
			}
			else
			{
				list.Add(selectedHomeLandEntity);
			}
		}
		DeselectCurrentEntity();
		foreach (BaseHomeLandEntity item in list)
		{
			_entityCtrl.RemoveEntity(item.id);
		}
		ClearVirtualWallHit();
		_currentNpcEntity = null;
		_npcDragFingerIndex = -1;
		_hasLastValidNpcDragPos = false;
		_multiEditOccupancyReleased = false;
		_editState = HomeLandEditState.None;
		_mapCtrl.ToggleGrid(show: false);
	}

	public void FinishGlobalEdit()
	{
		SetFloorTileModeActive(active: false);
		homeLandMainCtrl.cameraCtrl?.SetPillarEditMode(enabled: false);
		DeselectCurrentEntity();
		ClearVirtualWallHit();
		_currentNpcEntity = null;
		_npcDragFingerIndex = -1;
		_hasLastValidNpcDragPos = false;
		_multiEditOccupancyReleased = false;
		_editState = HomeLandEditState.None;
		_mapCtrl.ToggleGrid(show: false);
		homeLandMainCtrl.RestoreWallVisibilityForCurrentMode();
		_entityMove?.ShowEditMenu(show: false);
		_entityMove?.ShowSelectMenu(show: false);
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		SetEditTouchEnable(enable: true);
	}

	private void Edit()
	{
		if (_selectedHomeLandEntities.Count != 0)
		{
			_editState = HomeLandEditState.Edit;
		}
	}

	private void EntityFunc()
	{
	}

	private void RemoveEntity()
	{
		if (_selectedHomeLandEntities.Count == 0)
		{
			return;
		}
		List<BaseHomeLandEntity> list = new List<BaseHomeLandEntity>(_selectedHomeLandEntities.Count);
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity != null && _entityCtrl.GetEntityById(selectedHomeLandEntity.id) != null)
			{
				list.Add(selectedHomeLandEntity);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (BaseHomeLandEntity item in list)
		{
			hashSet.Add(item.id);
		}
		if (!_entityCtrl.CanRemoveEntities(hashSet, out var _))
		{
			foreach (BaseHomeLandEntity item2 in list)
			{
				item2.SetEntityPosState(valid: false);
			}
			return;
		}
		bool flag = SelectedEntitiesAffectNavigation();
		DeselectCurrentEntity();
		foreach (BaseHomeLandEntity item3 in list)
		{
			if (item3 is HomeLandPillarEntity homeLandPillarEntity && !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(item3.id))
			{
				_entityCtrl.RemoveEntity(homeLandPillarEntity.id);
			}
			else
			{
				_entityCtrl.RemoveEntity(item3.id, validateWallDependencies: false);
			}
		}
		_entityMove.ShowSelectMenu(show: false);
		if (flag)
		{
			_mapCtrl.RefreshCurrentFloorJpsMap();
		}
		_mapCtrl.ToggleGrid(show: false);
	}

	private void ResetEntity()
	{
		List<BaseHomeLandEntity> list = new List<BaseHomeLandEntity>();
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity == null)
			{
				continue;
			}
			if (Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(selectedHomeLandEntity.id))
			{
				selectedHomeLandEntity.SetEntityPosState(valid: true);
				selectedHomeLandEntity.EditEnd(save: false);
				if (_multiEditOccupancyReleased)
				{
					selectedHomeLandEntity.SetMeshPosState(MeshUnitState.Occupied);
				}
				selectedHomeLandEntity.EditStart();
			}
			else
			{
				list.Add(selectedHomeLandEntity);
			}
		}
		if (list.Count > 0)
		{
			DeselectCurrentEntity(removeUncommittedStretchPreviews: false);
			foreach (BaseHomeLandEntity item in list)
			{
				_entityCtrl.RemoveEntity(item.id);
			}
		}
		_multiEditOccupancyReleased = false;
		_mapCtrl.ToggleGrid(show: false);
		_editState = HomeLandEditState.Select;
		_entityMove.ShowSelectMenu(_selectedHomeLandEntities.Count > 0);
	}

	private void RotateEntity()
	{
		if (_pillarStretchSource != null || _currentHomeLandEntity is HomeLandVirtualWallMountedEntity)
		{
			return;
		}
		EnsureMultiEditOccupancyReleased();
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			selectedHomeLandEntity?.RotateTarget();
		}
		ValidateSelectedEntities();
		UpdateGridDisplay();
	}

	private void CommitEntityEdit()
	{
		if (TryCommitSelectedEntityEdits())
		{
			_editState = HomeLandEditState.Select;
			_entityMove.ShowSelectMenu(show: true);
			_entityMove.ShowEditMenu(show: false);
			if (SelectedEntitiesAffectNavigation())
			{
				_mapCtrl.RefreshCurrentFloorJpsMap();
			}
			_mapCtrl.ToggleGrid(show: false);
		}
	}

	private bool HasDirtySelectedEntity()
	{
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity != null && selectedHomeLandEntity.isDirty)
			{
				return true;
			}
		}
		return false;
	}

	private bool SelectedEntitiesAffectNavigation()
	{
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity?.homeLandEntityData != null && selectedHomeLandEntity.homeLandEntityData.type != HomeLandEntityType.WallFurniture)
			{
				return true;
			}
		}
		return false;
	}

	private void MoveSelectedEntities(Vector3 targetPosition)
	{
		if (_currentHomeLandEntity == null || _selectedHomeLandEntities.Count < 2)
		{
			return;
		}
		Vector2Int vector2Int = new Vector2Int(Mathf.RoundToInt((targetPosition.x - _currentHomeLandEntity.unityPosOfData.x) / HomelandConstant.UnitSize), Mathf.RoundToInt((targetPosition.z - _currentHomeLandEntity.unityPosOfData.z) / HomelandConstant.UnitSize));
		if (vector2Int == Vector2Int.zero)
		{
			return;
		}
		EnsureMultiEditOccupancyReleased();
		_moveOriginalPositions.Clear();
		Vector2Int meshPos = vector2Int;
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			_moveOriginalPositions.Add(selectedHomeLandEntity.entityMeshPos);
			selectedHomeLandEntity.LogicMove(vector2Int);
			Vector2Int vector2Int2 = selectedHomeLandEntity.entityMeshPos - _moveOriginalPositions.get_Item(_moveOriginalPositions.Count - 1);
			meshPos.x = GetCommonMoveAxis(vector2Int.x, meshPos.x, vector2Int2.x);
			meshPos.y = GetCommonMoveAxis(vector2Int.y, meshPos.y, vector2Int2.y);
		}
		for (int i = 0; i < _selectedHomeLandEntities.Count; i++)
		{
			BaseHomeLandEntity baseHomeLandEntity = _selectedHomeLandEntities.get_Item(i);
			Vector2Int meshPos2 = _moveOriginalPositions.get_Item(i) - baseHomeLandEntity.entityMeshPos;
			baseHomeLandEntity.LogicMove(meshPos2);
			baseHomeLandEntity.LogicMove(meshPos);
		}
		ValidateSelectedEntities();
	}

	private void MoveSelectedVirtualWallEntities(HomeLandVirtualWallHit wallHit)
	{
		if (!(_currentHomeLandEntity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity) || !homeLandVirtualWallMountedEntity.IsOnSurface(wallHit))
		{
			return;
		}
		Vector2Int vector2Int = wallHit.Offset - homeLandVirtualWallMountedEntity.entityMeshPos;
		if (vector2Int == Vector2Int.zero)
		{
			return;
		}
		_moveOriginalPositions.Clear();
		Vector2Int meshPos = vector2Int;
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (!(selectedHomeLandEntity is HomeLandVirtualWallMountedEntity { PreviewSpanId: var previewSpanId } homeLandVirtualWallMountedEntity2) || !previewSpanId.Equals(homeLandVirtualWallMountedEntity.PreviewSpanId) || homeLandVirtualWallMountedEntity2.PreviewSide != homeLandVirtualWallMountedEntity.PreviewSide)
			{
				return;
			}
			_moveOriginalPositions.Add(selectedHomeLandEntity.entityMeshPos);
			selectedHomeLandEntity.LogicMove(vector2Int);
			Vector2Int vector2Int2 = selectedHomeLandEntity.entityMeshPos - _moveOriginalPositions.get_Item(_moveOriginalPositions.Count - 1);
			meshPos.x = GetCommonMoveAxis(vector2Int.x, meshPos.x, vector2Int2.x);
			meshPos.y = GetCommonMoveAxis(vector2Int.y, meshPos.y, vector2Int2.y);
		}
		for (int i = 0; i < _selectedHomeLandEntities.Count; i++)
		{
			BaseHomeLandEntity baseHomeLandEntity = _selectedHomeLandEntities.get_Item(i);
			baseHomeLandEntity.LogicMove(_moveOriginalPositions.get_Item(i) - baseHomeLandEntity.entityMeshPos);
			baseHomeLandEntity.LogicMove(meshPos);
		}
		ValidateSelectedEntities();
	}

	private void EnsureMultiEditOccupancyReleased()
	{
		if (_multiEditOccupancyReleased || _selectedHomeLandEntities.Count < 2)
		{
			return;
		}
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			selectedHomeLandEntity?.SetMeshPosState(MeshUnitState.Empty);
		}
		_multiEditOccupancyReleased = true;
	}

	private static int GetCommonMoveAxis(int requestedAxis, int currentCommonAxis, int actualAxis)
	{
		if (requestedAxis > 0)
		{
			return Mathf.Min(currentCommonAxis, actualAxis);
		}
		if (requestedAxis < 0)
		{
			return Mathf.Max(currentCommonAxis, actualAxis);
		}
		return 0;
	}

	private bool ValidateSelectedEntities()
	{
		if (_selectedHomeLandEntities.Count == 0)
		{
			return false;
		}
		bool flag = true;
		_validationOccupiedFloorCells.Clear();
		_validationWallAttachmentRequests.Clear();
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity == null)
			{
				flag = false;
				continue;
			}
			if (selectedHomeLandEntity is HomeLandVirtualWallMountedEntity { PreviewAttachment: var previewAttachment } homeLandVirtualWallMountedEntity)
			{
				_validationWallAttachmentRequests.set_Item(homeLandVirtualWallMountedEntity.id, previewAttachment);
				continue;
			}
			if (!selectedHomeLandEntity.CheckTempPosValid())
			{
				flag = false;
				continue;
			}
			(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(selectedHomeLandEntity.entitySize.x, selectedHomeLandEntity.entitySize.y, selectedHomeLandEntity.entityDirection);
			for (int i = selectedHomeLandEntity.entityMeshPos.x; i < selectedHomeLandEntity.entityMeshPos.x + rotatedEntitySize.Item1; i++)
			{
				for (int j = selectedHomeLandEntity.entityMeshPos.y; j < selectedHomeLandEntity.entityMeshPos.y + rotatedEntitySize.Item2; j++)
				{
					if (!_validationOccupiedFloorCells.Add((selectedHomeLandEntity.Floor, selectedHomeLandEntity.OccupancyLayer, i, j)))
					{
						flag = false;
					}
				}
			}
		}
		string error;
		if (_validationWallAttachmentRequests.Count == 1)
		{
			using Dictionary<int, HomeLandWallAttachmentRequest>.Enumerator enumerator2 = _validationWallAttachmentRequests.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				KeyValuePair<int, HomeLandWallAttachmentRequest> current2 = enumerator2.Current;
				if (!_entityCtrl.PillarWallTopology.CanAttach(current2.Key, current2.Value, out error))
				{
					flag = false;
				}
			}
		}
		else if (_validationWallAttachmentRequests.Count > 1 && !_entityCtrl.PillarWallTopology.CanAttachBatch(_validationWallAttachmentRequests, out error))
		{
			flag = false;
		}
		foreach (BaseHomeLandEntity selectedHomeLandEntity2 in _selectedHomeLandEntities)
		{
			selectedHomeLandEntity2?.SetEntityPosState(flag);
		}
		return flag;
	}

	private bool TryCommitSelectedEntityEdits()
	{
		if (!HasDirtySelectedEntity() || !ValidateSelectedEntities())
		{
			return false;
		}
		bool flag = false;
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity is HomeLandPillarEntity)
			{
				flag = true;
				break;
			}
		}
		string error;
		if (flag)
		{
			if (!_entityCtrl.CanApplyCurrentPillarTopology(null, out error))
			{
				foreach (BaseHomeLandEntity selectedHomeLandEntity2 in _selectedHomeLandEntities)
				{
					selectedHomeLandEntity2?.SetEntityPosState(valid: false);
				}
				return false;
			}
			_entityCtrl.PillarWallTopology.BeginBatchUpdate();
		}
		Dictionary<int, HomeLandWallAttachmentRequest> dictionary = new Dictionary<int, HomeLandWallAttachmentRequest>();
		foreach (BaseHomeLandEntity selectedHomeLandEntity3 in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity3 is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity && selectedHomeLandEntity3.isDirty)
			{
				dictionary.set_Item(selectedHomeLandEntity3.id, homeLandVirtualWallMountedEntity.PreviewAttachment);
			}
		}
		if (dictionary.Count > 0 && !_entityCtrl.PillarWallTopology.TryAttachBatch(dictionary, out error))
		{
			if (flag)
			{
				_entityCtrl.PillarWallTopology.EndBatchUpdate();
			}
			return false;
		}
		List<EntityCommitSnapshot> list = new List<EntityCommitSnapshot>();
		foreach (BaseHomeLandEntity selectedHomeLandEntity4 in _selectedHomeLandEntities)
		{
			if (selectedHomeLandEntity4 != null && selectedHomeLandEntity4.isDirty)
			{
				list.Add(new EntityCommitSnapshot(selectedHomeLandEntity4));
			}
		}
		bool flag2 = true;
		try
		{
			foreach (BaseHomeLandEntity selectedHomeLandEntity5 in _selectedHomeLandEntities)
			{
				if (selectedHomeLandEntity5 != null && selectedHomeLandEntity5.isDirty && !_entityCtrl.CommitEntity(selectedHomeLandEntity5))
				{
					flag2 = false;
					break;
				}
			}
		}
		finally
		{
			if (flag)
			{
				_entityCtrl.PillarWallTopology.EndBatchUpdate();
			}
		}
		if (!flag2)
		{
			RollbackFailedEntityBatch(list);
			return false;
		}
		_multiEditOccupancyReleased = false;
		foreach (BaseHomeLandEntity selectedHomeLandEntity6 in _selectedHomeLandEntities)
		{
			selectedHomeLandEntity6?.EditStart();
		}
		EndPillarStretchSession();
		return true;
	}

	private void RollbackFailedEntityBatch(IReadOnlyList<EntityCommitSnapshot> snapshots)
	{
		foreach (EntityCommitSnapshot snapshot in snapshots)
		{
			snapshot.Entity.SetMeshPosState(MeshUnitState.Empty);
			if (!snapshot.WasPersistent && Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(snapshot.Entity.id))
			{
				Singleton<HomeLandModule>.Instance.HomeData.RemoveEntity(snapshot.Entity.id);
			}
			snapshot.Entity.homeLandEntityData.CopyFrom(snapshot.Data);
			snapshot.Entity.SetEntityPosState(valid: true);
			snapshot.Entity.EditEnd(save: false);
			if (snapshot.WasPersistent)
			{
				Singleton<HomeLandModule>.Instance.HomeData.UpdateEntity(snapshot.Entity.homeLandEntityData);
				snapshot.Entity.SetMeshPosState(MeshUnitState.Occupied);
			}
			else
			{
				snapshot.Entity.isDirty = true;
			}
		}
		_entityCtrl.PillarWallTopology.BeginBatchUpdate();
		string error;
		try
		{
			foreach (EntityCommitSnapshot snapshot2 in snapshots)
			{
				if (snapshot2.Entity is HomeLandPillarEntity homeLandPillarEntity)
				{
					if (snapshot2.WasPersistent)
					{
						_entityCtrl.PillarWallTopology.TryAddOrUpdatePiece(homeLandPillarEntity.WallPlacement, out error);
					}
					else
					{
						_entityCtrl.PillarWallTopology.RemovePiece(homeLandPillarEntity.id);
					}
				}
			}
		}
		finally
		{
			_entityCtrl.PillarWallTopology.EndBatchUpdate();
		}
		Dictionary<int, HomeLandWallAttachmentRequest> dictionary = new Dictionary<int, HomeLandWallAttachmentRequest>();
		foreach (EntityCommitSnapshot snapshot3 in snapshots)
		{
			if (snapshot3.Entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
			{
				if (snapshot3.WasPersistent)
				{
					dictionary.set_Item(homeLandVirtualWallMountedEntity.id, homeLandVirtualWallMountedEntity.PreviewAttachment);
				}
				else
				{
					_entityCtrl.PillarWallTopology.Detach(homeLandVirtualWallMountedEntity.id);
				}
			}
		}
		_entityCtrl.PillarWallTopology.TryAttachBatch(dictionary, out error);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (EntityCommitSnapshot snapshot4 in snapshots)
		{
			if (snapshot4.Entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity2)
			{
				homeLandVirtualWallMountedEntity2.RefreshWallPlacementPresentation();
				if (homeLandVirtualWallMountedEntity2 is DoorEntity)
				{
					hashSet.Add(homeLandVirtualWallMountedEntity2.id);
				}
			}
			else if (snapshot4.Entity is HomeLandPillarEntity)
			{
				_entityCtrl.RefreshVirtualWallMountedPresentations(snapshot4.Entity.id, hashSet);
			}
		}
		_entityCtrl.DoorPassageManager.UpdateDoors(_entityCtrl, hashSet);
		_multiEditOccupancyReleased = false;
	}

	public void NewEntity(BaseHomeLandEntity baseHomeLandEntity)
	{
		if (IsGlobalEditing && !_floorTileModeActive)
		{
			DeselectCurrentEntity();
			if (baseHomeLandEntity is HomeLandVirtualWallMountedEntity)
			{
				ClearVirtualWallHit();
			}
			SelectEntityInternal(baseHomeLandEntity);
			_currentHomeLandEntity.isDirty = true;
			_currentHomeLandEntity.CheckTempPosValid();
			_npcCtrl.SetEditPaused(paused: true);
			UpdateGridDisplay();
			_editState = HomeLandEditState.Edit;
			_entityMove.ShowSelectMenu(show: false);
			_entityMove.ShowEditMenu(show: true);
		}
	}

	private void SetEditTouchEnable(bool enable)
	{
		homeLandMainCtrl.gamepadCtrl.onTouchGesture -= OnDrag;
		homeLandMainCtrl.gamepadCtrl.onTouchTap -= OnPointerTap;
		homeLandMainCtrl.gamepadCtrl.onTouchUp -= OnPointerUp;
		homeLandMainCtrl.gamepadCtrl.onTouchDown -= OnPointerDown;
		if (enable)
		{
			homeLandMainCtrl.gamepadCtrl.onTouchGesture += OnDrag;
			homeLandMainCtrl.gamepadCtrl.onTouchTap += OnPointerTap;
			homeLandMainCtrl.gamepadCtrl.onTouchUp += OnPointerUp;
			homeLandMainCtrl.gamepadCtrl.onTouchDown += OnPointerDown;
		}
	}

	private void OnPointerTap(LeanFinger finger)
	{
		if (Time.frameCount > _suppressTapUntilFrame && IsGlobalEditing && !finger.StartedOverGui && _editState != HomeLandEditState.None && _editMode != HomeLandEditMode.FloorTile && _editMode != HomeLandEditMode.None)
		{
			if (_editState == HomeLandEditState.Select)
			{
				SelectEntity(finger.ScreenPosition);
			}
			else
			{
				EditEntity(finger.ScreenPosition);
			}
		}
	}

	private void OnPointerDown(LeanFinger finger)
	{
		if (!finger.StartedOverGui && !TryBeginFloorTileStroke(finger) && !TryBeginFurnitureHandlePress(finger) && !IsEntityEditing && !_isPressing)
		{
			_isPressing = true;
			_pressStartTime = Time.unscaledTime;
			_pressStartPosition = finger.ScreenPosition;
			_pressFingerIndex = finger.Index;
		}
	}

	private void OnPointerUp(LeanFinger leanFinger)
	{
		if (TryEndFloorTileStroke(leanFinger))
		{
			return;
		}
		if (_isPressing && leanFinger.Index == _pressFingerIndex)
		{
			_isPressing = false;
			_pressFingerIndex = -1;
		}
		if (_furnitureHandlePointerCaptured && leanFinger.Index == _furnitureHandleFingerIndex)
		{
			bool isFurnitureHandleDragging = _isFurnitureHandleDragging;
			bool flag = isFurnitureHandleDragging && _isPillarStretchHandleDragging;
			CancelFurnitureHandlePress();
			if (isFurnitureHandleDragging && !flag)
			{
				CompleteFurnitureHandleDrag();
			}
			_suppressTapUntilFrame = Time.frameCount + 1;
			_suppressDragUntilFrame = Time.frameCount + 1;
		}
		else if (_currentNpcEntity != null && leanFinger.Index == _npcDragFingerIndex)
		{
			Vector3 vector = ((_currentNpcEntity.transform != null) ? _currentNpcEntity.transform.position : _currentNpcEntity.currentPhysicalPos);
			if (!TryGetNpcInteractEntity(vector, _currentNpcEntity, out var _) && !IsNpcDragPosWalkable(_currentNpcEntity, vector) && _hasLastValidNpcDragPos)
			{
				_currentNpcEntity.GetComponent<HomeLandNpcMoveComponent>(ETComponentType.HomeLandNpcMoveComponent)?.Move(_lastValidNpcDragPos);
				vector = _lastValidNpcDragPos;
			}
			_currentNpcEntity.EditEnd(vector);
			_npcCtrl.CommitNpcEdit(_currentNpcEntity, vector);
			_currentNpcEntity = null;
			_npcDragFingerIndex = -1;
			_hasLastValidNpcDragPos = false;
			_editState = (IsGlobalEditing ? HomeLandEditState.Select : HomeLandEditState.None);
			_mapCtrl.ToggleGrid(show: false);
		}
	}

	private void OnDrag(List<LeanFinger> fingers)
	{
		if (Time.frameCount <= _suppressDragUntilFrame || (!IsGlobalEditing && _currentNpcEntity == null) || TryDragFloorTileStroke(fingers))
		{
			return;
		}
		foreach (LeanFinger finger in fingers)
		{
			if (finger.StartedOverGui)
			{
				return;
			}
		}
		if (_isPressing)
		{
			for (int i = 0; i < fingers.Count; i++)
			{
				if (fingers.get_Item(i).Index == _pressFingerIndex && Vector2.Distance(_pressStartPosition, fingers.get_Item(i).ScreenPosition) >= GetFurnitureHandleMoveThreshold())
				{
					_isPressing = false;
					_pressFingerIndex = -1;
					break;
				}
			}
		}
		else if (_furnitureHandlePointerCaptured)
		{
			LeanFinger leanFinger = null;
			for (int j = 0; j < fingers.Count; j++)
			{
				if (fingers.get_Item(j).Index == _furnitureHandleFingerIndex)
				{
					leanFinger = fingers.get_Item(j);
					break;
				}
			}
			if (leanFinger == null)
			{
				return;
			}
			if (_furnitureHandleLongPressPending && Vector2.Distance(_furnitureHandlePressStartPosition, leanFinger.ScreenPosition) >= GetFurnitureHandleMoveThreshold())
			{
				CancelFurnitureHandlePress();
			}
			else if (_isFurnitureHandleDragging)
			{
				if (_isVirtualWallHandleDragging)
				{
					EditEntity(leanFinger.ScreenPosition + _virtualWallHandleScreenOffset);
				}
				else
				{
					EditEntity(leanFinger.ScreenPosition + _furnitureHandleScreenOffset);
				}
			}
		}
		else if (_currentNpcEntity != null)
		{
			for (int k = 0; k < fingers.Count; k++)
			{
				if (fingers.get_Item(k).Index == _npcDragFingerIndex)
				{
					EditEntity(fingers.get_Item(k).ScreenPosition);
					break;
				}
			}
		}
		else
		{
			Vector2 screenCenter = LeanGesture.GetScreenCenter(fingers);
			EditEntity(screenCenter);
		}
	}

	private void CheckLongPress()
	{
		if (!_floorTileModeActive)
		{
			CheckFurnitureHandleLongPress();
			if (_isPressing && !IsEntityEditing && Time.unscaledTime - _pressStartTime >= 0.5f)
			{
				OnLongPress(_pressStartPosition);
				_isPressing = false;
			}
		}
	}

	private void OnLongPress(Vector2 position)
	{
		_screenPos = position;
		SelectNpcEntity();
		if (_currentNpcEntity != null)
		{
			_npcDragFingerIndex = _pressFingerIndex;
		}
		_pressFingerIndex = -1;
	}

	private bool TryBeginFurnitureHandlePress(LeanFinger finger)
	{
		bool flag = IsPillarStretchSource();
		bool flag2 = _entityMove?.IsPillarStretchHandleHit(finger.ScreenPosition) ?? false;
		bool flag3 = _entityMove?.IsFurnitureDragHandleHit(finger.ScreenPosition) ?? false;
		bool flag4 = (_editState == HomeLandEditState.Select || IsPillarStretchStartAvailable()) | flag;
		if (!IsGlobalEditing || !flag4 || (_selectedHomeLandEntities.Count != 1 && !flag) || !IsCurrentEntityDragHandleSupported() || (!flag2 && !flag3) || (flag2 && !IsPillarStretchHandleAvailable()))
		{
			return false;
		}
		_isPressing = false;
		_furnitureHandlePointerCaptured = true;
		_furnitureHandleLongPressPending = true;
		_isFurnitureHandleDragging = false;
		_furnitureHandleFingerIndex = finger.Index;
		_furnitureHandlePressStartTime = Time.unscaledTime;
		_furnitureHandlePressStartPosition = finger.ScreenPosition;
		_pillarStretchHandlePressed = flag2;
		return true;
	}

	private void CheckFurnitureHandleLongPress()
	{
		if (!_furnitureHandlePointerCaptured || !_furnitureHandleLongPressPending)
		{
			return;
		}
		bool flag = IsPillarStretchSource();
		bool flag2 = (_editState == HomeLandEditState.Select || IsPillarStretchStartAvailable()) | flag;
		if (!IsGlobalEditing || !flag2 || (_selectedHomeLandEntities.Count != 1 && !flag) || !IsCurrentEntityDragHandleSupported())
		{
			CancelFurnitureHandlePress();
		}
		else
		{
			if (Time.unscaledTime - _furnitureHandlePressStartTime < 0.5f)
			{
				return;
			}
			_furnitureHandleLongPressPending = false;
			bool flag3 = _pillarStretchHandlePressed && IsPillarStretchStartAvailable();
			if (_pillarStretchHandlePressed && !flag3 && !flag)
			{
				CancelFurnitureHandlePress();
				return;
			}
			if (_currentHomeLandEntity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
			{
				if (!_entityCtrl.PillarWallTopology.TryGetActiveSpan(homeLandVirtualWallMountedEntity.PreviewSpanId, out var span))
				{
					CancelFurnitureHandlePress();
					return;
				}
				Vector3 worldCenter = HomeLandVirtualWallMounting.GetWorldCenter(span, homeLandVirtualWallMountedEntity.entityMeshPos, homeLandVirtualWallMountedEntity.entitySize);
				Vector3 vector = _mainCamera.WorldToScreenPoint(worldCenter);
				if (vector.z <= 0f)
				{
					CancelFurnitureHandlePress();
					return;
				}
				_virtualWallHandleScreenOffset = new Vector2(vector.x, vector.y) - _furnitureHandlePressStartPosition;
				_isVirtualWallHandleDragging = true;
			}
			else
			{
				Vector3 vector2 = _mainCamera.WorldToScreenPoint(_currentHomeLandEntity.unityPosOfData);
				if (vector2.z <= 0f)
				{
					CancelFurnitureHandlePress();
					return;
				}
				_furnitureHandleScreenOffset = new Vector2(vector2.x, vector2.y) - _furnitureHandlePressStartPosition;
			}
			if (flag3)
			{
				BeginPillarStretchSession((HomeLandPillarEntity)_currentHomeLandEntity);
			}
			_isPillarStretchHandleDragging = _pillarStretchHandlePressed;
			_isFurnitureHandleDragging = true;
			Edit();
			UpdateGridDisplay();
		}
	}

	private bool IsPillarStretchStartAvailable()
	{
		if (_editMode == HomeLandEditMode.Pillar && _selectedHomeLandEntities.Count == 1 && _currentHomeLandEntity is HomeLandPillarEntity { CanStretch: not false })
		{
			return _pillarStretchSource == null;
		}
		return false;
	}

	private bool IsPillarStretchSource()
	{
		if (_pillarStretchSource != null)
		{
			return _currentHomeLandEntity == _pillarStretchSource;
		}
		return false;
	}

	private void CompleteFurnitureHandleDrag()
	{
		bool flag = SelectedEntitiesAffectNavigation();
		if (HasDirtySelectedEntity() && !TryCommitSelectedEntityEdits())
		{
			ResetEntity();
		}
		_editState = (IsGlobalEditing ? HomeLandEditState.Select : HomeLandEditState.None);
		_entityMove.ShowEditMenu(show: false);
		_entityMove.ShowSelectMenu(IsGlobalEditing && _selectedHomeLandEntities.Count > 0);
		if (flag)
		{
			_mapCtrl.RefreshCurrentFloorJpsMap();
		}
		_mapCtrl.ToggleGrid(show: false);
	}

	private void CancelFurnitureHandlePress()
	{
		_furnitureHandlePointerCaptured = false;
		_furnitureHandleLongPressPending = false;
		_isFurnitureHandleDragging = false;
		_furnitureHandleFingerIndex = -1;
		_furnitureHandleScreenOffset = Vector2.zero;
		_virtualWallHandleScreenOffset = Vector2.zero;
		_isVirtualWallHandleDragging = false;
		_pillarStretchHandlePressed = false;
		_isPillarStretchHandleDragging = false;
	}

	private static float GetFurnitureHandleMoveThreshold()
	{
		if (Screen.dpi <= 0f)
		{
			return 12f;
		}
		float num = Mathf.Max(1f, Screen.dpi / 160f);
		return 12f * num;
	}

	private bool IsPillarStretchHandleAvailable()
	{
		if (!IsPillarStretchStartAvailable())
		{
			return IsPillarStretchSource();
		}
		return true;
	}

	private bool IsCurrentEntityDragHandleSupported()
	{
		if (_currentHomeLandEntity?.homeLandEntityData == null)
		{
			return false;
		}
		if (_editMode == HomeLandEditMode.Furniture)
		{
			return _currentHomeLandEntity.homeLandEntityData.type == HomeLandEntityType.Furniture;
		}
		if (_editMode == HomeLandEditMode.Pillar)
		{
			return _currentHomeLandEntity.homeLandEntityData.type == HomeLandEntityType.Pillar;
		}
		if (_editMode == HomeLandEditMode.WallFurniture)
		{
			return _currentHomeLandEntity is HomeLandVirtualWallMountedEntity;
		}
		return false;
	}

	private void EditEntity(Vector2 position)
	{
		if (_editState != HomeLandEditState.Edit)
		{
			return;
		}
		Vector3 groundPos2;
		Vector3 dragPreviewPos;
		if (_currentHomeLandEntity != null)
		{
			Vector3 groundPos;
			if (_currentHomeLandEntity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
			{
				if (TryRaycastVirtualWall(position, homeLandVirtualWallMountedEntity.entitySize, homeLandVirtualWallMountedEntity.AlignToWallBottom, out var hit))
				{
					if (_selectedHomeLandEntities.Count > 1)
					{
						MoveSelectedVirtualWallEntities(hit);
					}
					else
					{
						homeLandVirtualWallMountedEntity.SetVirtualWallPlacement(hit);
					}
				}
			}
			else if (TryRaycastToGround(position, out groundPos) && (!_isPillarStretchHandleDragging || !TryUpdatePillarStretch(groundPos)))
			{
				if (_selectedHomeLandEntities.Count > 1)
				{
					MoveSelectedEntities(groundPos);
				}
				else
				{
					_currentHomeLandEntity.MoveTarget(groundPos);
				}
			}
			UpdateGridDisplay();
		}
		else if (_currentNpcEntity != null && TryRaycastToGround(position, out groundPos2) && TryGetNpcDragPreviewPos(_currentNpcEntity, groundPos2, out dragPreviewPos))
		{
			_currentNpcEntity.GetComponent<HomeLandNpcMoveComponent>(ETComponentType.HomeLandNpcMoveComponent)?.Move(dragPreviewPos);
			_mapCtrl.DrawEntityGridLines(_currentNpcEntity);
			_mapCtrl.ToggleGrid(show: true);
		}
	}

	private bool TryRaycast(Vector2 screenPos, out RaycastHitResult result)
	{
		result = default;
		Ray ray = _mainCamera.ScreenPointToRay(screenPos);
		bool flag = Physics.Raycast(ray, out var hitInfo);
		if (_entityCtrl.TryRaycastInstancedEntities(ray, _mainCamera.farClipPlane, 256, out var entity, out var distance) && (!flag || distance < hitInfo.distance))
		{
			result.entity = entity;
			result.layer = 8;
			return true;
		}
		if (flag)
		{
			result.hitObject = hitInfo.transform.gameObject;
			result.layer = hitInfo.transform.gameObject.layer;
			return true;
		}
		return false;
	}

	private bool TryRaycastToGround(Vector2 screenPos, out Vector3 groundPos)
	{
		groundPos = default;
		if (Physics.Raycast(_mainCamera.ScreenPointToRay(screenPos), out var hitInfo, float.PositiveInfinity, LayerMaskConsts.Layer_Ground))
		{
			groundPos = hitInfo.point;
			return true;
		}
		return false;
	}

	private bool TryGetNpcDragPreviewPos(HomeLandNpcEntity npcEntity, Vector3 groundPos, out Vector3 dragPreviewPos)
	{
		dragPreviewPos = default;
		if (npcEntity == null)
		{
			return false;
		}
		if (!HomeLandUtils.CheckWorldPosValid(groundPos))
		{
			return false;
		}
		dragPreviewPos = groundPos;
		if (IsNpcDragPosWalkable(npcEntity, groundPos))
		{
			_lastValidNpcDragPos = groundPos;
			_hasLastValidNpcDragPos = true;
		}
		return true;
	}

	private bool IsNpcDragPosWalkable(HomeLandNpcEntity npcEntity, Vector3 worldPos)
	{
		if (npcEntity == null || !HomeLandUtils.CheckWorldPosValid(worldPos))
		{
			return false;
		}
		Vector2Int vector2Int = HomeLandUtils.WorldToGrid(worldPos);
		return _mapCtrl.IsCellWalkable(npcEntity.Floor, vector2Int.x, vector2Int.y);
	}

	private bool TryGetNpcInteractEntity(Vector3 worldPos, HomeLandNpcEntity npcEntity, out BaseHomeLandEntity targetInteract)
	{
		targetInteract = null;
		if (npcEntity == null || !HomeLandUtils.CheckWorldPosValid(worldPos))
		{
			return false;
		}
		Vector2Int pos = HomeLandUtils.WorldToGrid(worldPos);
		targetInteract = Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.GetInteractNpcEntityByPos(npcEntity.Floor, pos);
		return targetInteract != null;
	}

	private bool TryUpdatePillarStretch(Vector3 groundPosition)
	{
		if (_pillarStretchSource == null || _currentHomeLandEntity != _pillarStretchSource)
		{
			return false;
		}
		float num = (float)_pillarStretchOriginCenter2.x * HomelandConstant.WallTopologyUnitSize;
		float num2 = (float)_pillarStretchOriginCenter2.y * HomelandConstant.WallTopologyUnitSize;
		float num3 = (groundPosition.x - num) / HomelandConstant.UnitSize;
		float num4 = (groundPosition.z - num2) / HomelandConstant.UnitSize;
		bool flag = Mathf.Abs(num3) > Mathf.Abs(num4);
		if (Mathf.Abs(num3) < 0.5f && Mathf.Abs(num4) < 0.5f)
		{
			flag = false;
		}
		float num5 = (flag ? num3 : num4);
		int num6 = ((!(num5 < 0f)) ? 1 : (-1));
		int num7 = Mathf.FloorToInt(Mathf.Abs(num5) / (float)HomeLandPillarEntity.PillarSize.y) + 1;
		HomeLandEntityDirection direction = (flag ? HomeLandEntityDirection.Right : HomeLandEntityDirection.Up);
		Vector2Int vector2Int = (flag ? new Vector2Int(HomeLandPillarEntity.PillarSize.y, HomeLandPillarEntity.PillarSize.x) : HomeLandPillarEntity.PillarSize);
		Vector2Int vector2Int2 = _pillarStretchOriginCenter2 - vector2Int;
		Vector2Int vector2Int3 = new Vector2Int(vector2Int2.x / 2, vector2Int2.y / 2);
		vector2Int3.x = Mathf.Clamp(vector2Int3.x, 0, HomelandConstant.RowCount - vector2Int.x);
		vector2Int3.y = Mathf.Clamp(vector2Int3.y, 0, HomelandConstant.ColumnCount - vector2Int.y);
		Vector2Int vector2Int4 = (flag ? new Vector2Int(num6 * HomeLandPillarEntity.PillarSize.y, 0) : new Vector2Int(0, num6 * HomeLandPillarEntity.PillarSize.y));
		_pillarStretchBuildPositions.Clear();
		if (_pillarStretchBuildPositions.Capacity < num7)
		{
			_pillarStretchBuildPositions.Capacity = num7;
		}
		for (int i = 0; i < num7; i++)
		{
			Vector2Int item = vector2Int3 + vector2Int4 * i;
			if (item.x < 0 || item.y < 0 || item.x + vector2Int.x > HomelandConstant.RowCount || item.y + vector2Int.y > HomelandConstant.ColumnCount)
			{
				break;
			}
			_pillarStretchBuildPositions.Add(item);
		}
		RequestPillarStretchPreview(_pillarStretchBuildPositions, direction);
		return true;
	}

	private void RequestPillarStretchPreview(List<Vector2Int> positions, HomeLandEntityDirection direction)
	{
		if (_pillarStretchSource != null && positions.Count != 0)
		{
			_pillarStretchDesiredPositions.Clear();
			_pillarStretchDesiredPositions.AddRange(positions);
			_pillarStretchDesiredDirection = direction;
			_pillarStretchRequestVersion++;
			_pillarStretchSource.SetStretchPlacement(positions.get_Item(0), direction);
			if (!_isApplyingPillarStretch)
			{
				ApplyPillarStretchPreview().Forget();
			}
		}
	}

	private async UniTask ApplyPillarStretchPreview()
	{
		_isApplyingPillarStretch = true;
		try
		{
			while (_pillarStretchSource != null && _pillarStretchAppliedVersion != _pillarStretchRequestVersion)
			{
				int targetVersion = _pillarStretchRequestVersion;
				List<Vector2Int> positions = ListPool<Vector2Int>.Get();
				positions.AddRange(_pillarStretchDesiredPositions);
				HomeLandEntityDirection direction = _pillarStretchDesiredDirection;
				HomeLandPillarEntity source = _pillarStretchSource;
				try
				{
					while (_pillarStretchEntities.Count < positions.Count)
					{
						int count = _pillarStretchEntities.Count;
						HomeLandPillarEntity homeLandPillarEntity = await _entityCtrl.CreatePillarStretchPreview(positions.get_Item(count), direction, source.Floor);
						if (_pillarStretchSource != source || targetVersion != _pillarStretchRequestVersion)
						{
							if (homeLandPillarEntity != null)
							{
								_entityCtrl.RemoveEntity(homeLandPillarEntity.id);
							}
							break;
						}
						if (homeLandPillarEntity == null)
						{
							break;
						}
						_pillarStretchEntities.Add(homeLandPillarEntity);
						if (_selectedHomeLandEntityIds.Add(homeLandPillarEntity.id))
						{
							_selectedHomeLandEntities.Add(homeLandPillarEntity);
							homeLandPillarEntity.EditStart();
						}
					}
					if (_pillarStretchSource == source && targetVersion == _pillarStretchRequestVersion)
					{
						while (_pillarStretchEntities.Count > positions.Count)
						{
							RemovePillarStretchPreviewAt(_pillarStretchEntities.Count - 1);
						}
						int num = Mathf.Min(_pillarStretchEntities.Count, positions.Count);
						for (int i = 0; i < num; i++)
						{
							_pillarStretchEntities.get_Item(i).SetStretchPlacement(positions.get_Item(i), direction);
						}
						_pillarStretchAppliedVersion = targetVersion;
						_currentHomeLandEntity = _pillarStretchSource;
						ValidateSelectedEntities();
						_mapCtrl.DrawEntityGridLines(_pillarStretchSource);
					}
				}
				finally
				{
					ListPool<Vector2Int>.Put(positions);
				}
			}
		}
		finally
		{
			_isApplyingPillarStretch = false;
			if (_pillarStretchSource != null && _pillarStretchAppliedVersion != _pillarStretchRequestVersion)
			{
				ApplyPillarStretchPreview().Forget();
			}
		}
	}

	private void RemovePillarStretchPreviewAt(int index)
	{
		HomeLandPillarEntity homeLandPillarEntity = _pillarStretchEntities.get_Item(index);
		_pillarStretchEntities.RemoveAt(index);
		_selectedHomeLandEntities.Remove(homeLandPillarEntity);
		_selectedHomeLandEntityIds.Remove(homeLandPillarEntity.id);
		_entityCtrl.RemoveEntity(homeLandPillarEntity.id);
	}

	private void BeginPillarStretchSession(HomeLandPillarEntity pillar)
	{
		_pillarStretchSource = pillar;
		_pillarStretchOriginCenter2 = pillar.CenterPosition2;
		_pillarStretchEntities.Clear();
		_pillarStretchEntities.Add(pillar);
		_pillarStretchDesiredPositions.Clear();
		_pillarStretchDesiredPositions.Add(pillar.entityMeshPos);
		_pillarStretchDesiredDirection = pillar.Direction;
		_pillarStretchRequestVersion++;
		_pillarStretchAppliedVersion = _pillarStretchRequestVersion;
	}

	private void CancelPillarStretchSession()
	{
		for (int num = _pillarStretchEntities.Count - 1; num >= 0; num--)
		{
			HomeLandPillarEntity homeLandPillarEntity = _pillarStretchEntities.get_Item(num);
			if (homeLandPillarEntity != null && !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(homeLandPillarEntity.id))
			{
				_entityCtrl.RemoveEntity(homeLandPillarEntity.id);
			}
		}
		EndPillarStretchSession();
	}

	private void EndPillarStretchSession()
	{
		_pillarStretchSource = null;
		_pillarStretchEntities.Clear();
		_pillarStretchDesiredPositions.Clear();
		_pillarStretchRequestVersion++;
		_pillarStretchAppliedVersion = _pillarStretchRequestVersion;
	}

	private void SelectEntity(Vector2 position)
	{
		_screenPos = position;
		if (_editMode == HomeLandEditMode.WallFurniture)
		{
			SelectVirtualWallEntity();
		}
		else
		{
			SelectDefaultEntity();
		}
		UpdateGridDisplay();
	}

	private void SelectVirtualWallEntity()
	{
		HomeLandVirtualWallHit hit;
		if (TryGetVirtualWallModeEntity(_screenPos, out var entity))
		{
			DeselectCurrentEntity();
			ClearVirtualWallHit();
			SelectEntityInternal(entity);
		}
		else if (TryRaycastVirtualWall(_screenPos, Vector2Int.one, alignToBottom: false, out hit))
		{
			DeselectCurrentEntity();
			SetVirtualWallTarget(hit);
			_entityMove.ShowSelectMenu(show: false);
		}
		else
		{
			ClearVirtualWallHit();
			ClearCurrentEntity();
		}
	}

	private void SelectNpcEntity()
	{
		if (TryRaycast(_screenPos, out var result) && result.layer == 10)
		{
			HomeLandNpcEntity npcByGO = _npcCtrl.GetNpcByGO(result.hitObject);
			if (npcByGO != null)
			{
				DeselectCurrentEntity();
				_currentNpcEntity = npcByGO;
				_lastValidNpcDragPos = ((npcByGO.transform != null) ? npcByGO.transform.position : npcByGO.currentPhysicalPos);
				_hasLastValidNpcDragPos = true;
				_currentNpcEntity.EditStart();
				_editState = HomeLandEditState.Edit;
			}
		}
	}

	private void SelectDefaultEntity()
	{
		if (!TryRaycast(_screenPos, out var result))
		{
			return;
		}
		DeselectCurrentEntity();
		if (result.layer == 8 && result.entity != null)
		{
			BaseHomeLandEntity entity = result.entity;
			if (IsEntitySelectableForCurrentMode(entity.homeLandEntityData.type))
			{
				SelectEntityInternal(entity);
				return;
			}
		}
		ClearCurrentEntity();
	}

	private bool TryGetVirtualWallModeEntity(Vector2 screenPosition, out BaseHomeLandEntity entity)
	{
		entity = null;
		Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
		bool flag = Physics.Raycast(ray, out var hitInfo);
		int entityTypeMask = 28;
		if (!_entityCtrl.TryRaycastInstancedEntities(ray, _mainCamera.farClipPlane, 256, out var entity2, out var distance, entityTypeMask) || (flag && hitInfo.distance <= distance) || entity2 == null || !entity2.canEdit || entity2.Floor != homeLandMainCtrl.currentFloor)
		{
			return false;
		}
		entity = ((entity2 is HomeLandVirtualWallMountedEntity) ? entity2 : null);
		return entity != null;
	}

	private bool IsEntitySelectableForCurrentMode(HomeLandEntityType entityType)
	{
		return _editMode switch
		{
			HomeLandEditMode.Furniture => entityType == HomeLandEntityType.Furniture, 
			HomeLandEditMode.Pillar => entityType == HomeLandEntityType.Pillar, 
			_ => false, 
		};
	}

	private void DeselectCurrentEntity(bool removeUncommittedStretchPreviews = true)
	{
		CancelFurnitureHandlePress();
		if (removeUncommittedStretchPreviews)
		{
			CancelPillarStretchSession();
		}
		else
		{
			EndPillarStretchSession();
		}
		foreach (BaseHomeLandEntity selectedHomeLandEntity in _selectedHomeLandEntities)
		{
			selectedHomeLandEntity?.SetEntitySelect(selected: false);
		}
		_selectedHomeLandEntities.Clear();
		_selectedHomeLandEntityIds.Clear();
		_currentHomeLandEntity = null;
	}

	private void SelectEntityInternal(BaseHomeLandEntity entity)
	{
		if (entity != null && _selectedHomeLandEntityIds.Add(entity.id))
		{
			_selectedHomeLandEntities.Add(entity);
			_currentHomeLandEntity = entity;
			_currentHomeLandEntity.EditStart();
			_entityMove.ShowSelectMenu(show: true);
		}
	}

	private void ClearCurrentEntity()
	{
		DeselectCurrentEntity();
		_entityMove.ShowSelectMenu(show: false);
	}

	private void ClearVirtualWallHit()
	{
		_currentVirtualWallTargetPillar?.SetEntitySelect(selected: false);
		_currentVirtualWallTargetPillar = null;
		_currentVirtualWallHit = null;
	}

	private void SetVirtualWallTarget(HomeLandVirtualWallHit wallHit)
	{
		ClearVirtualWallHit();
		_currentVirtualWallHit = wallHit;
		_currentVirtualWallTargetPillar = _entityCtrl.GetEntityById(wallHit.Span.Id.EntityId) as HomeLandPillarEntity;
		_currentVirtualWallTargetPillar?.SetEntitySelect(selected: true);
	}

	private bool TryResolveAddVirtualWallHit(HomeLandEntityType entityType, out HomeLandVirtualWallHit hit)
	{
		Vector2Int size = TestHomeLandData.GetSize(entityType);
		bool flag = entityType == HomeLandEntityType.Door;
		if (_currentVirtualWallTargetPillar != null && _currentVirtualWallHit.HasValue)
		{
			hit = _currentVirtualWallHit.Value;
			return IsVirtualWallPlacementAvailable(hit, size, flag);
		}
		Vector3 unityPosOfData = homeLandMainCtrl.FakerPlayer.unityPosOfData;
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		HomeLandVirtualWallHit homeLandVirtualWallHit = default;
		bool flag2 = false;
		foreach (HomeLandVirtualWallSpan value in _entityCtrl.PillarWallTopology.ActiveSpans.Values)
		{
			if (value.Floor != homeLandMainCtrl.currentFloor || !(_entityCtrl.GetEntityById(value.Id.EntityId) is HomeLandPillarEntity homeLandPillarEntity))
			{
				continue;
			}
			int num3 = value.LengthUnits / 2;
			int gridHeight = HomeLandVirtualWallMounting.GetGridHeight(value);
			if (size.x > num3 || size.y > gridHeight)
			{
				continue;
			}
			Vector3 centerPos = homeLandPillarEntity.GetCenterPos();
			centerPos.y = unityPosOfData.y;
			float sqrMagnitude = (centerPos - unityPosOfData).sqrMagnitude;
			int num4 = ((!flag) ? (gridHeight - size.y) : 0);
			for (int i = 0; i < 2; i++)
			{
				HomeLandWallSurfaceSide homeLandWallSurfaceSide = ((i == 0) ? HomeLandWallSurfaceSide.Front : HomeLandWallSurfaceSide.Back);
				if ((value.Sides & homeLandWallSurfaceSide) == 0)
				{
					continue;
				}
				for (int j = 0; j <= num3 - size.x; j++)
				{
					for (int k = 0; k <= num4; k++)
					{
						HomeLandVirtualWallHit homeLandVirtualWallHit2 = new HomeLandVirtualWallHit(value, homeLandWallSurfaceSide, new Vector2Int(j, k), HomeLandVirtualWallMounting.GetWorldCenter(value, new Vector2Int(j, k), size), HomeLandVirtualWallMounting.GetFacingDirection(value.Axis, homeLandWallSurfaceSide));
						if (IsVirtualWallPlacementAvailable(homeLandVirtualWallHit2, size, flag))
						{
							Vector3 worldPosition = homeLandVirtualWallHit2.WorldPosition;
							worldPosition.y = unityPosOfData.y;
							float sqrMagnitude2 = (worldPosition - unityPosOfData).sqrMagnitude;
							if (!flag2 || (!(sqrMagnitude > num) && (!Mathf.Approximately(sqrMagnitude, num) || !(sqrMagnitude2 >= num2))))
							{
								flag2 = true;
								num = sqrMagnitude;
								num2 = sqrMagnitude2;
								homeLandVirtualWallHit = homeLandVirtualWallHit2;
							}
						}
					}
				}
			}
		}
		hit = homeLandVirtualWallHit;
		if (flag2)
		{
			DeselectCurrentEntity();
			SetVirtualWallTarget(homeLandVirtualWallHit);
		}
		return flag2;
	}

	private bool IsVirtualWallPlacementAvailable(HomeLandVirtualWallHit hit, Vector2Int size, bool isDoor)
	{
		HomeLandWallSurfaceSide occupiedSides = (isDoor ? HomeLandWallSurfaceSide.Both : hit.Side);
		HomeLandWallAttachmentRequest request = new HomeLandWallAttachmentRequest(hit.Span.Id, hit.Side, occupiedSides, hit.Span.Floor, hit.Offset.x, (!isDoor) ? hit.Offset.y : 0, size, 0);
		string error;
		return _entityCtrl.PillarWallTopology.CanPlaceOnSurface(request, out error);
	}

	private bool TryRaycastVirtualWall(Vector2 screenPosition, Vector2Int size, bool alignToBottom, out HomeLandVirtualWallHit hit)
	{
		Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
		return HomeLandVirtualWallMounting.TryRaycast(_entityCtrl.PillarWallTopology, ray, homeLandMainCtrl.currentFloor, size, alignToBottom, out hit);
	}

	private void UpdateGridDisplay()
	{
		if (_currentHomeLandEntity is HomeLandVirtualWallMountedEntity entity)
		{
			if (_mapCtrl.DrawWallEntityGridLines(entity))
			{
				_mapCtrl.ToggleGrid(show: true);
			}
		}
		else if (_currentHomeLandEntity != null)
		{
			_mapCtrl.DrawEntityGridLines(_currentHomeLandEntity);
			_mapCtrl.ToggleGrid(show: true);
		}
		else
		{
			_mapCtrl.ToggleGrid(show: false);
		}
	}

	public void SetFloorTileBrushCid(int tileCid)
	{
		if (HomeLandFloorTileData.IsSupportedTileCid(tileCid))
		{
			_floorTileBrushCid = tileCid;
		}
	}

	public int GetFloorTileBrushCid()
	{
		return _floorTileBrushCid;
	}

	public int GetFloorTileCid(int floor, int x, int y)
	{
		return Singleton<HomeLandModule>.Instance.HomeData.GetFloorTileCid(floor, x, y);
	}

	private bool TryBeginFloorTileStroke(LeanFinger finger)
	{
		if (!IsGlobalEditing || !_floorTileModeActive)
		{
			return false;
		}
		CancelFloorTileStroke();
		_isFloorTileStrokeActive = true;
		_floorTileStrokeFingerIndex = finger.Index;
		_editState = HomeLandEditState.Edit;
		PaintFloorTileAtScreenPosition(finger.ScreenPosition);
		return true;
	}

	private bool TryDragFloorTileStroke(List<LeanFinger> fingers)
	{
		if (!_floorTileModeActive)
		{
			return false;
		}
		if (!_isFloorTileStrokeActive)
		{
			return true;
		}
		for (int i = 0; i < fingers.Count; i++)
		{
			LeanFinger leanFinger = fingers.get_Item(i);
			if (leanFinger.Index == _floorTileStrokeFingerIndex)
			{
				PaintFloorTileAtScreenPosition(leanFinger.ScreenPosition);
				break;
			}
		}
		return true;
	}

	private bool TryEndFloorTileStroke(LeanFinger finger)
	{
		if (!_floorTileModeActive)
		{
			return false;
		}
		if (_isFloorTileStrokeActive && finger.Index == _floorTileStrokeFingerIndex)
		{
			CancelFloorTileStroke();
			_editState = (IsGlobalEditing ? HomeLandEditState.Select : HomeLandEditState.None);
		}
		return true;
	}

	private void PaintFloorTileAtScreenPosition(Vector2 screenPosition)
	{
		if (!TryRaycastToGround(screenPosition, out var groundPos))
		{
			_hasLastFloorTileStrokeCell = false;
			return;
		}
		Vector2Int vector2Int = HomeLandUtils.WorldToGrid(groundPos);
		int currentFloor = homeLandMainCtrl.currentFloor;
		if (!HomeLandFloorTileData.IsValid(currentFloor, vector2Int.x, vector2Int.y, _floorTileBrushCid))
		{
			_hasLastFloorTileStrokeCell = false;
			return;
		}
		if (_hasLastFloorTileStrokeCell)
		{
			PaintFloorTileLine(currentFloor, _lastFloorTileStrokeCell, vector2Int);
		}
		else
		{
			PaintFloorTileCell(currentFloor, vector2Int.x, vector2Int.y);
		}
		_lastFloorTileStrokeCell = vector2Int;
		_hasLastFloorTileStrokeCell = true;
	}

	private void PaintFloorTileLine(int floor, Vector2Int start, Vector2Int end)
	{
		int num = start.x;
		int num2 = start.y;
		int num3 = Mathf.Abs(end.x - start.x);
		int num4 = Mathf.Abs(end.y - start.y);
		int num5 = ((start.x < end.x) ? 1 : (-1));
		int num6 = ((start.y < end.y) ? 1 : (-1));
		int num7 = num3 - num4;
		while (true)
		{
			PaintFloorTileCell(floor, num, num2);
			if (num != end.x || num2 != end.y)
			{
				int num8 = num7 * 2;
				if (num8 > -num4)
				{
					num7 -= num4;
					num += num5;
				}
				if (num8 < num3)
				{
					num7 += num3;
					num2 += num6;
				}
				continue;
			}
			break;
		}
	}

	private void PaintFloorTileCell(int floor, int x, int y)
	{
		int item = HomeLandFloorTileData.PackKey(floor, x, y);
		if (_floorTileStrokeKeys.Add(item))
		{
			HomeLandData homeData = Singleton<HomeLandModule>.Instance.HomeData;
			if (homeData.GetFloorTileCid(floor, x, y) != _floorTileBrushCid && homeData.SetFloorTile(floor, x, y, _floorTileBrushCid))
			{
				_entityCtrl.InstancedEntityService.SetFloorTile(floor, x, y, _floorTileBrushCid, homeLandMainCtrl.currentFloor);
			}
		}
	}

	private void CancelFloorTileStroke()
	{
		_isFloorTileStrokeActive = false;
		_floorTileStrokeFingerIndex = -1;
		_hasLastFloorTileStrokeCell = false;
		_floorTileStrokeKeys.Clear();
	}

	internal void OnFloorChanged()
	{
		CancelFloorTileStroke();
		if (_floorTileModeActive)
		{
			_editState = (IsGlobalEditing ? HomeLandEditState.Select : HomeLandEditState.None);
			_mapCtrl.ShowFullGrid();
		}
	}
}

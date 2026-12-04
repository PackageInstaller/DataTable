using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class HomeLandVirtualWallMountedEntity : BaseHomeLandEntity
{
	private HomeLandWallSpanId _previewSpanId;

	private HomeLandWallSurfaceSide _previewSide;

	public HomeLandWallSpanId PreviewSpanId => _previewSpanId;

	public HomeLandWallSurfaceSide PreviewSide => _previewSide;

	public override HomeLandEntityDirection Direction
	{
		get
		{
			if (!TryGetPreviewSpan(out var span))
			{
				return entityDirection;
			}
			HomeLandEntityDirection facingDirection = HomeLandVirtualWallMounting.GetFacingDirection(span.Axis, _previewSide);
			if (!TryGetAnchorPillarPreviewTransform(out var _, out var _, out var _, out var quarterTurns))
			{
				return facingDirection;
			}
			return RotateDirection(facingDirection, quarterTurns);
		}
	}

	public virtual bool AlignToWallBottom => false;

	protected virtual HomeLandWallSurfaceSide OccupiedSurfaceSides => _previewSide;

	protected virtual float SurfacePresentationOffset => HomelandConstant.HalfUnitSize;

	public HomeLandWallAttachmentRequest PreviewAttachment => new HomeLandWallAttachmentRequest(_previewSpanId, _previewSide, OccupiedSurfaceSides, Floor, entityMeshPos.x, entityMeshPos.y, entitySize, OccupancyLayer);

	protected override void Init(HomeLandEntityData homeLandEntityData)
	{
		base.Init(homeLandEntityData);
		LoadStoredPlacement();
	}

	public override async UniTask LoadAndInstantiate()
	{
		await base.LoadAndInstantiate();
		RefreshWallPlacementPresentation();
	}

	public void SetVirtualWallPlacement(HomeLandVirtualWallHit hit)
	{
		Vector2Int vector2Int = (AlignToWallBottom ? new Vector2Int(hit.Offset.x, 0) : hit.Offset);
		if (!_previewSpanId.Equals(hit.Span.Id) || _previewSide != hit.Side || !(entityMeshPos == vector2Int) || entityDirection != hit.Direction)
		{
			int entityId = _previewSpanId.EntityId;
			_previewSpanId = hit.Span.Id;
			_previewSide = hit.Side;
			Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.UpdateVirtualWallMountedEntityAnchor(this, entityId, _previewSpanId.EntityId);
			entityMeshPos = vector2Int;
			entityDirection = hit.Direction;
			isDirty = true;
			CheckTempPosValid();
			PresentationEntity?.UpdatePosition();
		}
	}

	public bool IsOnSurface(HomeLandVirtualWallHit hit)
	{
		if (_previewSpanId.Equals(hit.Span.Id))
		{
			return _previewSide == hit.Side;
		}
		return false;
	}

	public override void MoveTarget(Vector3 targetPos)
	{
	}

	public override void LogicMove(Vector2Int meshPos)
	{
		if (!(meshPos == Vector2Int.zero))
		{
			Vector2Int vector2Int = DealPosBound(entityMeshPos + meshPos);
			if (!(vector2Int == entityMeshPos))
			{
				entityMeshPos = vector2Int;
				isDirty = true;
				CheckTempPosValid();
				PresentationEntity?.UpdatePosition();
			}
		}
	}

	public override void Rotate(Vector2 pivotPoint)
	{
	}

	protected override Vector2Int DealPosBound(Vector2Int pos)
	{
		if (!TryGetPreviewSpan(out var span))
		{
			return pos;
		}
		pos.y = ((!AlignToWallBottom) ? Mathf.Clamp(pos.y, 0, Mathf.Max(0, HomeLandVirtualWallMounting.GetGridHeight(span) - entitySize.y)) : 0);
		return pos;
	}

	public override Vector3 GetCenterPos()
	{
		if (!TryGetPreviewSpan(out var span))
		{
			return Vector3.zero;
		}
		Vector3 worldCenter = HomeLandVirtualWallMounting.GetWorldCenter(span, entityMeshPos, entitySize);
		Vector3 vector = ((span.Axis == HomeLandWallEdgeAxis.Horizontal) ? Vector3.forward : Vector3.right);
		float num = ((_previewSide == HomeLandWallSurfaceSide.Front) ? 1f : (-1f));
		Vector3 vector2 = worldCenter + vector * (SurfacePresentationOffset * num);
		if (TryGetAnchorPillarPreviewTransform(out var storedPivot, out var previewPivot, out var previewRotation, out var _))
		{
			vector2 = previewPivot + previewRotation * (vector2 - storedPivot);
		}
		return vector2;
	}

	public void RefreshWallPlacementPresentation()
	{
		bool flag = IsWallPlacementPresentationActive();
		PresentationEntity?.SetVisible(flag);
		if (flag)
		{
			PresentationEntity?.UpdatePosition();
		}
	}

	public override bool CheckTempPosValid()
	{
		bool flag = homeLandEntityData != null && TryGetPreviewSpan(out var _) && Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.PillarWallTopology.CanAttach(id, PreviewAttachment, out var _);
		SetEntityPosState(flag);
		return flag;
	}

	public override void SetMeshPosState(MeshUnitState meshUnitState)
	{
	}

	protected override void SetMeshPosState(Vector2Int position, HomeLandEntityDirection direction, MeshUnitState meshUnitState)
	{
	}

	public override bool EditEnd(bool save)
	{
		if (save && !posValid)
		{
			return false;
		}
		if (save)
		{
			homeLandEntityData.position = entityMeshPos;
			homeLandEntityData.direction = entityDirection;
			homeLandEntityData.wallSpanEntityId = _previewSpanId.EntityId;
			homeLandEntityData.wallSpanSurfaceIndex = _previewSpanId.SurfaceIndex;
			homeLandEntityData.wallSurfaceSide = _previewSide;
		}
		else
		{
			LoadStoredPlacement();
			PresentationEntity?.UpdatePosition();
		}
		inScene = true;
		isDirty = false;
		RefreshWallPlacementPresentation();
		return true;
	}

	public override void OnEntityDestroyed(HomeLandEntityCtrl entityCtrl)
	{
		entityCtrl.PillarWallTopology.Detach(id);
		base.OnEntityDestroyed(entityCtrl);
	}

	public override void OnPoolReset()
	{
		_previewSpanId = default;
		_previewSide = HomeLandWallSurfaceSide.None;
		base.OnPoolReset();
	}

	private void LoadStoredPlacement()
	{
		if (homeLandEntityData != null)
		{
			int entityId = _previewSpanId.EntityId;
			_previewSpanId = new HomeLandWallSpanId(homeLandEntityData.wallSpanEntityId, (byte)homeLandEntityData.wallSpanSurfaceIndex);
			_previewSide = homeLandEntityData.wallSurfaceSide;
			(Singleton<HomeLandModule>.Instance.homeLandController?.entityCtrl)?.UpdateVirtualWallMountedEntityAnchor(this, entityId, _previewSpanId.EntityId);
			entityMeshPos = homeLandEntityData.position;
			entityDirection = homeLandEntityData.direction;
		}
	}

	private bool TryGetPreviewSpan(out HomeLandVirtualWallSpan span)
	{
		if (Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.PillarWallTopology.TryGetActiveSpan(_previewSpanId, out span) && span.Floor == Floor && (_previewSide == HomeLandWallSurfaceSide.Front || _previewSide == HomeLandWallSurfaceSide.Back) && (span.Sides & _previewSide) != 0)
		{
			return true;
		}
		span = null;
		return false;
	}

	private bool IsWallPlacementPresentationActive()
	{
		if (!TryGetPreviewSpan(out var _))
		{
			return false;
		}
		HomeLandMainCtrl homeLandController = Singleton<HomeLandModule>.Instance.homeLandController;
		HomeLandEntityCtrl entityCtrl = homeLandController.entityCtrl;
		if (entityCtrl.IsFloorTileVisibilityEnabled)
		{
			return false;
		}
		if (!entityCtrl.IsVirtualWallAttachmentVisible(PreviewAttachment) && (homeLandController.wallShowMode != WallShowMode.Auto || (!isDirty && Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(id))))
		{
			return false;
		}
		if (entityCtrl.PillarWallTopology.TryGetAttachment(id, out var attachment))
		{
			return attachment.IsValid;
		}
		return !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(id);
	}

	private bool TryGetAnchorPillarPreviewTransform(out Vector3 storedPivot, out Vector3 previewPivot, out Quaternion previewRotation, out int quarterTurns)
	{
		storedPivot = default;
		previewPivot = default;
		previewRotation = Quaternion.identity;
		quarterTurns = 0;
		if (!(Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.GetEntityById(_previewSpanId.EntityId) is HomeLandPillarEntity { homeLandEntityData: not null } homeLandPillarEntity))
		{
			return false;
		}
		Vector2Int position = homeLandPillarEntity.homeLandEntityData.position;
		HomeLandEntityDirection direction = homeLandPillarEntity.homeLandEntityData.direction;
		if (homeLandPillarEntity.entityMeshPos == position && homeLandPillarEntity.entityDirection == direction)
		{
			return false;
		}
		storedPivot = GetPillarWorldCenter(homeLandPillarEntity, position, direction);
		previewPivot = GetPillarWorldCenter(homeLandPillarEntity, homeLandPillarEntity.entityMeshPos, homeLandPillarEntity.entityDirection);
		quarterTurns = (homeLandPillarEntity.entityDirection - direction + 4) % 4;
		previewRotation = HomeLandUtils.GetDirEulerQuaternion(homeLandPillarEntity.entityDirection) * Quaternion.Inverse(HomeLandUtils.GetDirEulerQuaternion(direction));
		return true;
	}

	private static Vector3 GetPillarWorldCenter(HomeLandPillarEntity pillar, Vector2Int position, HomeLandEntityDirection direction)
	{
		(int, int) rotatedEntitySize = HomeLandUtils.GetRotatedEntitySize(pillar.entitySize.x, pillar.entitySize.y, direction);
		return new Vector3(((float)position.x + (float)rotatedEntitySize.Item1 * 0.5f) * HomelandConstant.UnitSize, 0f, ((float)position.y + (float)rotatedEntitySize.Item2 * 0.5f) * HomelandConstant.UnitSize);
	}

	private static HomeLandEntityDirection RotateDirection(HomeLandEntityDirection direction, int quarterTurns)
	{
		return (HomeLandEntityDirection)((int)(direction + quarterTurns) % 4);
	}
}

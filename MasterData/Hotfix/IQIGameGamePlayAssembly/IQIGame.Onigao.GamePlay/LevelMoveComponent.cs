using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelMoveComponent : EntityMoveComponent
{
	private struct SyncSmoothPathDot
	{
		public Vector3 position;

		public float speedRatio;

		public EntityMoveDirType dirType;
	}

	private LevelAnimationComponent _animComponent;

	private int _carrierEntityId;

	private LevelMoveComponent _carrierEntityMoveCom;

	private Transform _physicTrans;

	private IQIGame.Onigao.Game.RectInt _physicWalkableArea;

	private Queue<SyncSmoothPathDot> _smoothPathQueue = new Queue<SyncSmoothPathDot>();

	public LevelPlayRealityEntity entity => _entity as LevelPlayRealityEntity;

	public override TransformAgent transform => entity.transform;

	protected override TNavigationController navigationCtrl => Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.navigationCtrl;

	public Collider collider { get; protected set; }

	public bool inPhysicalMoveArea { get; protected set; }

	public bool inLockPhysicalState => _physicTrans != null;

	public bool isPlayerMoveUseless
	{
		get
		{
			if (inLockPhysicalState)
			{
				return _physicWalkableArea == IQIGame.Onigao.Game.RectInt.Empty;
			}
			return false;
		}
	}

	protected override EntityAnimationComponent animComponent
	{
		get
		{
			_animComponent = _animComponent ?? entity.GetAnimationComponent();
			return _animComponent;
		}
	}

	public override uint MaxStore => 100u;

	public bool isOnCarrier => _carrierEntityId != 0;

	private event Action<Vector3, bool> moveDeltaEvent;

	protected override void ResetEntityCollider()
	{
		if (_entity.isPlayerAvatarEntity)
		{
			AddCharacterController();
			return;
		}
		DestroyCollider();
		GameObject gameObject = transform.gameObject;
		DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
		if (dynLevelEntity == null)
		{
			return;
		}
		ObstacleInfo obstacle = dynLevelEntity.levelEntityConfig.obstacle;
		if (obstacle != null && !obstacle.invalid)
		{
			if (obstacle.isCapsule)
			{
				CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
				capsuleCollider.radius = GameMathUtil.LogicValue2Float(obstacle.radius);
				capsuleCollider.height = GameMathUtil.LogicValue2Float(obstacle.height);
				capsuleCollider.center = new Vector3(0f, capsuleCollider.height / 2f, 0f);
				collider = capsuleCollider;
			}
			else
			{
				BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
				boxCollider.size = new Vector3(GameMathUtil.LogicValue2Float(obstacle.rectW), GameMathUtil.LogicValue2Float(obstacle.height), GameMathUtil.LogicValue2Float(obstacle.rectH));
				boxCollider.center = new Vector3(GameMathUtil.LogicValue2Float(obstacle.x), GameMathUtil.LogicValue2Float(obstacle.height) / 2f, GameMathUtil.LogicValue2Float(obstacle.y));
				collider = boxCollider;
			}
			SetColliderActive(dynLevelEntity.isObstacleActive);
		}
	}

	protected override void OnStartHide()
	{
		base.OnStartHide();
		DestroyCollider();
	}

	private void DestroyCollider()
	{
		if (collider != null)
		{
			UnityEngine.Object.Destroy(collider);
			collider = null;
		}
	}

	public void SetColliderActive(bool active)
	{
		if (!(collider == null))
		{
			collider.enabled = active;
		}
	}

	protected override bool MoveStepInner(Vector3 pos, out Vector3 realPos)
	{
		if (_physicTrans != null)
		{
			return PhysicalMoveStep(pos, out realPos);
		}
		return NavigationMoveStep(pos, out realPos);
	}

	public bool PhysicalMoveStep(Vector3 tryEndPos, out Vector3 realEndPos)
	{
		if (TryPhysicMove(tryEndPos, out realEndPos))
		{
			if (_carrierEntityId != 0)
			{
				transform.position = realEndPos;
			}
			else
			{
				MoveCharacterController(realEndPos);
			}
			return true;
		}
		return false;
	}

	private bool TryPhysicMove(Vector3 footPosition, out Vector3 physicPos)
	{
		if (_physicWalkableArea.IsEmpty)
		{
			physicPos = transform.position;
			return false;
		}
		float y = _physicTrans.position.y;
		float y2 = footPosition.y;
		if (Math.Abs(y - y2) > 1f)
		{
			physicPos = transform.position;
			return false;
		}
		Vector3 position = _physicTrans.position;
		float num = ((float)_physicWalkableArea.X - (float)_physicWalkableArea.Width * 0.5f) / 100f;
		float num2 = ((float)_physicWalkableArea.Y - (float)_physicWalkableArea.Height * 0.5f) / 100f;
		Rect rect = new Rect(position.x + num, position.z + num2, (float)_physicWalkableArea.Width / 100f, (float)_physicWalkableArea.Height / 100f);
		if (rect.Contains(new Vector2(footPosition.x, footPosition.z)))
		{
			physicPos = new Vector3(footPosition.x, y, footPosition.z);
			return true;
		}
		float x = Math.Max(rect.min.x, Math.Min(footPosition.x, rect.max.x));
		float z = Math.Max(rect.min.y, Math.Min(footPosition.z, rect.max.y));
		physicPos = new Vector3(x, y, z);
		return true;
	}

	public void SwtichPhysicalMovement(bool active)
	{
		if (!inLockPhysicalState && inPhysicalMoveArea != active)
		{
			inPhysicalMoveArea = active;
		}
	}

	public void LockPhysicalMovement(Transform physicTrans, IQIGame.Onigao.Game.RectInt walkableArea)
	{
		if (!(_physicTrans == physicTrans))
		{
			_physicTrans = physicTrans;
			_physicWalkableArea = walkableArea;
		}
	}

	public override void OnPoolReset()
	{
		_animComponent = null;
		moveDeltaEvent = null;
		_carrierEntityId = 0;
		if (_carrierEntityMoveCom != null)
		{
			_carrierEntityMoveCom.moveDeltaEvent -= UpdatePosFollowCarrier;
			_carrierEntityMoveCom = null;
		}
		_physicTrans = null;
		collider = null;
		inPhysicalMoveArea = false;
	}

	public void SyncPositionAndStop(float x, float y, float z)
	{
		Vector3 adjustedPosByGround = LevelPlayUtil.GetAdjustedPosByGround(x, y, z);
		StopAndSetPosition(adjustedPosByGround);
	}

	public void SyncRotation(Vector3 eulerAngle)
	{
		transform.eulerAngles = eulerAngle;
	}

	private void UpdatePosFollowCarrier(Vector3 carrierMoveDelta, bool isStopped)
	{
		if (_isEntityModelActive)
		{
			SetPosition(transform.position + carrierMoveDelta, !isStopped);
			entity.UpdatePosToData(transform.position);
		}
	}

	protected override void SetPosition(Vector3 position, bool isMoving = false)
	{
		Vector3 arg = position - transform.position;
		base.SetPosition(position);
		moveDeltaEvent?.Invoke(arg, !isMoving);
	}

	public void ChangeCarrier(int carrierEntityId, bool forbiddenMove, bool isRemoved)
	{
		if (isRemoved)
		{
			ClearCarrier();
			return;
		}
		IQIGame.Onigao.Game.RectInt walkableArea = IQIGame.Onigao.Game.RectInt.Empty;
		Transform physicTrans = null;
		if ((_carrierEntityId != carrierEntityId || _carrierEntityMoveCom == null) && Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.entityCtrl.entitys.TryGetValue(carrierEntityId, out var value) && value is LevelNormalEntity levelNormalEntity)
		{
			_carrierEntityMoveCom = levelNormalEntity.GetMoveComponent();
			_carrierEntityMoveCom.moveDeltaEvent += UpdatePosFollowCarrier;
			physicTrans = levelNormalEntity.transform;
			if (levelNormalEntity.GetDynLevelEntity().levelEntityConfig.paramMap.TryGetValue(EntityDynamicParamType.TriggerRect, out var value2))
			{
				EntityParamTriggerRect entityParamTriggerRect = value2 as EntityParamTriggerRect;
				if (entityParamTriggerRect.isPhysicNavTrigger || !entityParamTriggerRect.isRotatable)
				{
					walkableArea = entityParamTriggerRect.rect;
				}
			}
			if (levelNormalEntity.interactType != 0)
			{
				levelNormalEntity.SetInteractType(0);
			}
		}
		_carrierEntityId = carrierEntityId;
		if (forbiddenMove)
		{
			walkableArea = IQIGame.Onigao.Game.RectInt.Empty;
		}
		LockPhysicalMovement(physicTrans, walkableArea);
	}

	public void AutoMoveOnPath(Vector3 curPos, Vector3 pathPoint1, Vector3? pathPoint2, float speedRatio, EntityMoveDirType dirType)
	{
		if ((curPos - entity.unityPosOfData).sqrMagnitude > 1f)
		{
			LogGame.LogWarning($"同步位置时，由于距离相差太远，进行了校准。客户端位置：{entity.unityPosOfData}, 服务器位置：{curPos}");
			SetPosition(curPos);
		}
		if (curPos == pathPoint1 && !pathPoint2.HasValue)
		{
			StopMove();
			SetPosition(curPos);
			return;
		}
		_smoothPathQueue.Clear();
		SyncSmoothPathDot syncSmoothPathDot = new SyncSmoothPathDot
		{
			position = pathPoint1,
			speedRatio = speedRatio,
			dirType = dirType
		};
		_smoothPathQueue.Enqueue(syncSmoothPathDot);
		if (pathPoint2.HasValue)
		{
			SyncSmoothPathDot syncSmoothPathDot2 = new SyncSmoothPathDot
			{
				position = pathPoint1,
				speedRatio = speedRatio,
				dirType = dirType
			};
			_smoothPathQueue.Enqueue(syncSmoothPathDot2);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (transform != null)
		{
			UpdateLookAt(deltaTime);
			if (_carrierEntityId != 0 || (_entity is LevelNormalEntity levelNormalEntity && levelNormalEntity.GetDynLevelEntity().isElevator))
			{
				AutoMoveUpdate(deltaTime);
			}
			else
			{
				UpdateAutoMoveOnPath(deltaTime);
			}
			UpdateSpeedDamp(deltaTime);
		}
	}

	private void UpdateAutoMoveOnPath(float deltaTime)
	{
		if (_smoothPathQueue.Count <= 0)
		{
			return;
		}
		SyncSmoothPathDot syncSmoothPathDot = _smoothPathQueue.Peek();
		Vector3 position = syncSmoothPathDot.position;
		serverSyncSpeedRatio = syncSmoothPathDot.speedRatio;
		dirType = syncSmoothPathDot.dirType;
		float maxDistanceDelta = _entity.defaultMeterSpeed * displaySpeedRatio * deltaTime;
		Vector3 vector = Vector3.MoveTowards(transform.position, position, maxDistanceDelta);
		SetAnimTargetSpeed(displaySpeedRatio);
		Vector3 lhs = position - vector;
		autoMoveUnnormalizedDir = position - entity.unityPosOfData;
		if (Vector3.Dot(lhs, autoMoveUnnormalizedDir) <= 0f)
		{
			if (_smoothPathQueue.Count > 1)
			{
				if (MoveStepInnerNoCharacterCtrl(vector, checkNavMesh: false, out var _))
				{
					_entity.UpdatePosToData(vector);
				}
				_smoothPathQueue.Dequeue();
				return;
			}
			StopPositionUpdate();
			if (MoveStepInnerNoCharacterCtrl(vector, checkNavMesh: false, out var _))
			{
				_entity.UpdatePosToData(vector);
			}
			SetAnimTargetSpeed(0f);
			if (_rotationYAfterMove.HasValue)
			{
				RotateWithAnimation(_rotationYAfterMove.Value, -1f, animCaseLeftRight: false);
				_rotationYAfterMove = null;
			}
		}
		else
		{
			switch (dirType)
			{
			case EntityMoveDirType.KeepVertical:
				transform.LookAt(new Vector3(position.x, transform.position.y, position.z));
				break;
			case EntityMoveDirType.Free:
				transform.LookAt(new Vector3(position.x, position.y, position.z));
				break;
			}
			if (MoveStepInnerNoCharacterCtrl(vector, checkNavMesh: false, out var _))
			{
				_entity.UpdatePosToData(vector);
			}
		}
	}

	protected override void StopPositionUpdate()
	{
		base.StopPositionUpdate();
		_smoothPathQueue.Clear();
	}

	private void ClearCarrier()
	{
		_carrierEntityId = 0;
		if (_carrierEntityMoveCom != null)
		{
			_carrierEntityMoveCom.StopAtTargetPos();
			_carrierEntityMoveCom.moveDeltaEvent -= UpdatePosFollowCarrier;
			(_carrierEntityMoveCom.entity as LevelNormalEntity).RecoverInteractType();
			_carrierEntityMoveCom = null;
		}
		LockPhysicalMovement(null, IQIGame.Onigao.Game.RectInt.Empty);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}

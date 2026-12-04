using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class EntityMoveComponent : TReusableEvtComponent
{
	private float _animationTargetSpeedRatio;

	private Vector3 targetPositon;

	private Vector3? _actionPosition;

	protected Vector3 autoMoveUnnormalizedDir;

	protected EntityMoveDirType dirType;

	protected float serverSyncSpeedRatio;

	protected float _displayExtraSpeedRatio = 1f;

	private float _animationSpeedRatio;

	protected TViewEntity _keepLookAtEntity;

	private float? _KeepLookEntitySnailStopTimer;

	private Tween _bubbleReturnTween;

	private float _animSmoothDampCurVelocity;

	protected int? _rotationYAfterMove;

	protected bool _isEntityModelActive;

	public abstract TransformAgent transform { get; }

	protected abstract EntityAnimationComponent animComponent { get; }

	protected abstract TNavigationController navigationCtrl { get; }

	public CharacterController characterController { get; protected set; }

	public Quaternion savedQuaterion { get; private set; }

	public bool rotatonNeedRestore { get; set; }

	public bool isCharacterControllerPrepared
	{
		get
		{
			if (characterController != null)
			{
				return characterController.enabled;
			}
			return false;
		}
	}

	public float displaySpeedRatio => serverSyncSpeedRatio * _displayExtraSpeedRatio;

	public bool isAutoMove => autoMoveUnnormalizedDir != default(Vector3);

	public Quaternion rotationYBeforeKeepLook { get; protected set; }

	protected virtual float _entityHeight => 1f;

	protected virtual float _groundDetectRayLength => 2f;

	public bool isLookingAtOtherEntity => _keepLookAtEntity != null;

	public override void OnCreate(TEntity entity)
	{
		if (entity is TViewEntity entity2)
		{
			_entity = entity2;
		}
		else
		{
			LogGame.LogError("该组件不支持非TViewEntity类型的entity。");
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (transform != null)
		{
			UpdateLookAt(deltaTime);
			AutoMoveUpdate(deltaTime);
			UpdateSpeedDamp(deltaTime);
		}
	}

	protected virtual void OnStartHide()
	{
		if (characterController != null)
		{
			characterController.enabled = false;
		}
	}

	protected virtual void SetPosition(Vector3 position, bool isMoving = false)
	{
		transform.position = position;
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
		{
			EntityLoadState entityLoadState = EntityLoadState.None;
			if (arg is EntityLoadState entityLoadState2)
			{
				entityLoadState = entityLoadState2;
			}
			else if (arg is int num)
			{
				entityLoadState = (EntityLoadState)num;
			}
			if (entityLoadState == EntityLoadState.CompleteByLoad || entityLoadState == EntityLoadState.CompleteFromPool)
			{
				_isEntityModelActive = true;
				ResetEntityCollider();
			}
			break;
		}
		case TComponentEvent.OnEntityObjectStartHide:
			OnStartHide();
			break;
		case TComponentEvent.OnEntityObjectHided:
			_isEntityModelActive = false;
			break;
		}
	}

	protected virtual void ResetEntityCollider()
	{
		if (_entity.isPlayerAvatarEntity)
		{
			AddCharacterController();
		}
	}

	protected void AddCharacterController()
	{
		GameObject gameObject = transform.gameObject;
		characterController = gameObject.GetComponent<CharacterController>();
		if (characterController == null)
		{
			characterController = gameObject.AddComponent<CharacterController>();
		}
		characterController.enabled = true;
		characterController.height = 1f - characterController.skinWidth;
		Vector3 center = characterController.center;
		center.y = characterController.height * 0.5f + characterController.skinWidth;
		characterController.center = center;
		characterController.radius = 0.3f;
	}

	public virtual Vector3 TransferLocation(Vector3 position)
	{
		ClearActionPosition();
		if (characterController != null)
		{
			characterController.GetComponent<EntityDriver>()?.ClearSceneGroundTriggers();
		}
		Vector3 result = StickCloseToGround(position);
		StopPositionUpdate();
		return result;
	}

	public void MoveStep(float selfAngle, float selfPower)
	{
		MoveStep(selfAngle, selfPower, Vector3.zero);
	}

	public void MoveStep(float selfAngle, float selfPower, Vector3 extraSpeed)
	{
		if (!_entity.isPlayerAvatarEntity)
		{
			LogGame.LogError("组件属性不是玩家可操作的，不能使用该方法!");
		}
		else
		{
			if (!_isEntityModelActive)
			{
				return;
			}
			Vector3 forward = Vector3.forward;
			if (ManagerCenter.UI.MainCamera != null)
			{
				forward = ManagerCenter.UI.MainCamera.transform.forward;
			}
			else
			{
				LogGame.LogWarning("MainCamera is null，可能正在切换场景。");
			}
			Vector3 vector = Vector3.zero;
			if (selfPower > 0f)
			{
				Vector3 vector2 = Vector3.ProjectOnPlane(forward, Vector3.up);
				if (vector2.sqrMagnitude < 0.001f)
				{
					Vector3 vector3 = ((ManagerCenter.UI.MainCamera != null) ? ManagerCenter.UI.MainCamera.transform.up : Vector3.forward);
					vector2 = Vector3.ProjectOnPlane((forward.y < 0f) ? vector3 : (-vector3), Vector3.up);
				}
				vector2.Normalize();
				Quaternion quaternion = ((vector2 != Vector3.zero) ? Quaternion.LookRotation(vector2) : transform.rotation) * Quaternion.Euler(0f, 0f - selfAngle + 90f, 0f);
				vector = quaternion * Vector3.forward * _entity.defaultMeterSpeed * selfPower;
				transform.rotation = quaternion;
			}
			Vector3 vector4 = (vector + extraSpeed) * Time.deltaTime;
			MoveStep(transform.position + vector4, selfPower, adjustRotation: false);
		}
	}

	public void MoveStep(Vector3 targetPosNearBy, float selfPower, bool adjustRotation)
	{
		MoveStep(targetPosNearBy, selfPower, adjustRotation, null);
	}

	public void MoveStep(Vector3 targetPosNearBy, float selfPower, bool adjustRotation, Vector3? moveDirection)
	{
		ClearActionPosition();
		StopPositionUpdate();
		SetAnimTargetSpeed(selfPower);
		bool flag = targetPosNearBy == _entity.unityPosOfData;
		if (flag && !moveDirection.HasValue)
		{
			return;
		}
		transform.DOKill();
		if (adjustRotation)
		{
			Vector3 worldPosition = (moveDirection.HasValue ? (transform.position + moveDirection.Value) : targetPosNearBy);
			worldPosition.y = transform.position.y;
			transform.LookAt(worldPosition);
		}
		if (flag)
		{
			return;
		}
		Vector3 realEndPos;
		if (_entity.isPlayerAvatarEntity)
		{
			if (!MoveStepInner(targetPosNearBy, out realEndPos))
			{
				return;
			}
		}
		else if (!MoveStepInnerNoCharacterCtrl(targetPosNearBy, checkNavMesh: false, out realEndPos))
		{
			return;
		}
		_entity.UpdatePosToData(realEndPos);
	}

	protected virtual bool MoveStepInnerNoCharacterCtrl(Vector3 tryEndPos, bool checkNavMesh, out Vector3 realEndPos)
	{
		Vector3 unityPosOfData = _entity.unityPosOfData;
		if (checkNavMesh)
		{
			if (!navigationCtrl.TryMove(unityPosOfData, tryEndPos, out realEndPos))
			{
				return false;
			}
		}
		else
		{
			realEndPos = tryEndPos;
		}
		SetTransPosCloseToGround(realEndPos);
		MsgDispatcher.Broadcast(MsgEventType.EntityPosChangedByNavigation, _entity.id, realEndPos);
		return true;
	}

	protected bool NavigationMoveStep(Vector3 tryEndPos, out Vector3 realEndPos)
	{
		Vector3 unityPosOfData = _entity.unityPosOfData;
		tryEndPos.y = unityPosOfData.y;
		if (navigationCtrl != null)
		{
			if (!navigationCtrl.TryMove(unityPosOfData, tryEndPos, out realEndPos))
			{
				tryEndPos = Vector3.Lerp(unityPosOfData, tryEndPos, 0.5f);
				if (!navigationCtrl.TryMove(unityPosOfData, tryEndPos, out realEndPos))
				{
					return false;
				}
			}
		}
		else
		{
			realEndPos = tryEndPos;
		}
		SetTransPosCloseToGround(realEndPos);
		return true;
	}

	protected virtual bool MoveStepInner(Vector3 pos, out Vector3 realPos)
	{
		return NavigationMoveStep(pos, out realPos);
	}

	public void StickCloseToGround()
	{
		StickCloseToGround(transform.position);
	}

	public Vector3 StickCloseToGround(Vector3 targetPos)
	{
		bool groundHit;
		return StickCloseToGround(targetPos, out groundHit);
	}

	public Vector3 StickCloseToGround(Vector3 targetPos, out bool groundHit)
	{
		Vector3 verticalLandingPointOnGround = GetVerticalLandingPointOnGround(targetPos, out groundHit);
		if (characterController != null)
		{
			characterController.enabled = false;
			SetPosition(verticalLandingPointOnGround);
			characterController.enabled = true;
			characterController.Move(Vector3.zero);
		}
		else
		{
			SetPosition(verticalLandingPointOnGround);
		}
		return verticalLandingPointOnGround;
	}

	protected void SetTransPosCloseToGround(Vector3 recastPos)
	{
		Vector3 verticalLandingPointOnGround = GetVerticalLandingPointOnGround(recastPos);
		if (_entity.isPlayerAvatarEntity)
		{
			MoveCharacterController(verticalLandingPointOnGround);
		}
		else
		{
			SetPosition(verticalLandingPointOnGround);
		}
	}

	protected Vector3 GetVerticalLandingPointOnGround(Vector3 recastPos)
	{
		bool groundHit;
		return GetVerticalLandingPointOnGround(recastPos, out groundHit);
	}

	private Vector3 GetVerticalLandingPointOnGround(Vector3 recastPos, out bool groundHit)
	{
		groundHit = false;
		if (TryGetActionPosition(out var position))
		{
			return position;
		}
		Vector3 result = recastPos;
		if (GameScenePlayUtil.TryGroundRaycast(recastPos, _entityHeight, _groundDetectRayLength, out var hitInfo))
		{
			groundHit = true;
			result.y = hitInfo.point.y;
		}
		return result;
	}

	protected virtual void MoveCharacterController(Vector3 targetPos)
	{
		Vector3 motion = targetPos - transform.position;
		characterController.Move(motion);
	}

	protected void SetAnimTargetSpeed(float speedRatio)
	{
		_animationTargetSpeedRatio = speedRatio;
	}

	protected void UpdateSpeedDamp(float deltaTime)
	{
		if (_animationTargetSpeedRatio >= 0f)
		{
			float animationSpeedRatio = _animationSpeedRatio;
			animationSpeedRatio = Mathf.SmoothDamp(animationSpeedRatio, _animationTargetSpeedRatio, ref _animSmoothDampCurVelocity, (animationSpeedRatio < _animationTargetSpeedRatio) ? 0.15f : 0.25f);
			animationSpeedRatio = ((Mathf.Abs(animationSpeedRatio - _animationTargetSpeedRatio) < 0.01f) ? _animationTargetSpeedRatio : animationSpeedRatio);
			SetAnimationSpeed(animationSpeedRatio);
			if (animationSpeedRatio == _animationTargetSpeedRatio)
			{
				_animationTargetSpeedRatio = -1f;
			}
		}
	}

	public void StopMove(bool stopAnimationNow = false)
	{
		StopPositionUpdate();
		if (stopAnimationNow)
		{
			_animationTargetSpeedRatio = -1f;
			SetAnimationSpeed(0f);
			return;
		}
		if (_animationSpeedRatio >= 0.75f)
		{
			animComponent?.PlayBrake();
		}
		_animationTargetSpeedRatio = 0f;
	}

	private void SetAnimationSpeed(float speedRatio)
	{
		_animationSpeedRatio = speedRatio;
		animComponent?.SetMoveSpeed(_entity.defaultMeterSpeed * speedRatio);
	}

	public virtual void SetSmoothMoveTarget(Vector3 target, float speedRatio, EntityMoveDirType dirType)
	{
		if (transform == null)
		{
			return;
		}
		ClearActionPosition();
		transform.DOKill();
		_rotationYAfterMove = null;
		targetPositon = target;
		float num = _entity.defaultMeterSpeed * speedRatio * 0.5f;
		float num2 = num * num;
		float sqrMagnitude = (targetPositon - transform.position).sqrMagnitude;
		if (sqrMagnitude > num2 * 2f)
		{
			StopPositionUpdate();
			SetPosition(targetPositon);
			return;
		}
		if (sqrMagnitude > num2)
		{
			speedRatio *= 1.3f;
		}
		autoMoveUnnormalizedDir = target - transform.position;
		serverSyncSpeedRatio = speedRatio;
		this.dirType = dirType;
	}

	protected virtual void StopPositionUpdate()
	{
		autoMoveUnnormalizedDir = default;
	}

	protected virtual void AutoMoveUpdate(float deltaTime)
	{
		if (autoMoveUnnormalizedDir == Vector3.zero)
		{
			return;
		}
		float maxDistanceDelta = _entity.defaultMeterSpeed * displaySpeedRatio * deltaTime;
		Vector3 vector = Vector3.MoveTowards(transform.position, targetPositon, maxDistanceDelta);
		if (Vector3.Dot(targetPositon - vector, autoMoveUnnormalizedDir) <= 0f)
		{
			StopPositionUpdate();
			SetPosition(targetPositon);
			SetAnimTargetSpeed(0f);
			if (_rotationYAfterMove.HasValue)
			{
				RotateWithAnimation(_rotationYAfterMove.Value, -1f, animCaseLeftRight: false);
				_rotationYAfterMove = null;
			}
			return;
		}
		switch (dirType)
		{
		case EntityMoveDirType.KeepVertical:
			transform.LookAt(new Vector3(targetPositon.x, transform.position.y, targetPositon.z));
			break;
		case EntityMoveDirType.Free:
			transform.LookAt(new Vector3(targetPositon.x, targetPositon.y, targetPositon.z));
			break;
		}
		SetPosition(vector, isMoving: true);
		bool flag = Mathf.Abs(autoMoveUnnormalizedDir.x) < 0.001f && Mathf.Abs(autoMoveUnnormalizedDir.z) < 0.001f;
		SetAnimTargetSpeed(flag ? 0f : serverSyncSpeedRatio);
	}

	public void StopAndSetPosition(Vector3 position)
	{
		ClearActionPosition();
		StopMove(stopAnimationNow: true);
		SetPosition(position);
	}

	public void SetActionPosition(Vector3 position)
	{
		StopMove(stopAnimationNow: true);
		_actionPosition = position;
		SetPosition(position);
	}

	public bool TryGetActionPosition(out Vector3 position)
	{
		position = _actionPosition.GetValueOrDefault();
		return _actionPosition.HasValue;
	}

	public void ClearActionPosition()
	{
		_actionPosition = null;
	}

	public void StopAtTargetPos()
	{
		ClearActionPosition();
		StopMove(stopAnimationNow: true);
		SetPosition(targetPositon);
	}

	public void StartSaveRotation()
	{
		rotatonNeedRestore = true;
		savedQuaterion = transform.rotation;
	}

	public void EndSaveRotation()
	{
		rotatonNeedRestore = false;
	}

	public void RotateAfterMove(int rotationY, bool isPlayerAvatar, bool isInstantly)
	{
		if (transform != null)
		{
			if (autoMoveUnnormalizedDir != Vector3.zero)
			{
				_rotationYAfterMove = rotationY;
			}
			else if (isInstantly)
			{
				Vector3 eulerAngles = transform.eulerAngles;
				eulerAngles.y = rotationY;
				Quaternion rotation = Quaternion.Euler(eulerAngles);
				Rotate2(rotation);
			}
			else
			{
				RotateWithAnimation(rotationY, 1f, isPlayerAvatar ? true : false);
			}
		}
	}

	public UniTask RotateWithAnimation(float rotationY, float duration = -1f, bool animCaseLeftRight = true, float delayTime = 0f)
	{
		if (transform == null)
		{
			return UniTask.CompletedTask;
		}
		Vector3 eulerAngles = transform.eulerAngles;
		eulerAngles.y = rotationY;
		return RotateWithAnimation(Quaternion.Euler(eulerAngles), duration, animCaseLeftRight, delayTime);
	}

	public UniTask RotateWithAnimation(Vector3 lookAtPosition, float duration = -1f, bool animCaseLeftRight = true, float delayTime = 0f)
	{
		if (transform == null)
		{
			return UniTask.CompletedTask;
		}
		Vector3 forward = lookAtPosition - transform.position;
		forward.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation(forward, Vector3.up);
		return RotateWithAnimation(quaternion, duration, animCaseLeftRight, delayTime);
	}

	public async UniTask RotateWithAnimation(Quaternion quaternion, float duration = -1f, bool animCaseLeftRight = true, float delayTime = 0f)
	{
		if (transform == null)
		{
			return;
		}
		if (duration == -1f)
		{
			duration = (float)_entity.cfgEntity.RotationTime / 1000f;
		}
		Quaternion rotation = transform.rotation;
		if (Quaternion.Angle(rotation, quaternion) < 8f)
		{
			return;
		}
		transform.DOKill();
		Vector3 lhs = rotation * Vector3.forward;
		Vector3 rhs = quaternion * Vector3.forward;
		bool isTurnLeft = Vector3.Cross(lhs, rhs).y < 0f;
		if (delayTime == 0f)
		{
			if (animCaseLeftRight)
			{
				PlayTurnAnim(isTurnLeft);
			}
			else
			{
				animComponent?.PlaySnail();
			}
			if (!transform.isValueNull)
			{
				await DOTween.Sequence().SetLink(transform.gameObject).SetTarget((Transform)transform)
					.Append(transform.DORotateQuaternion(quaternion, duration))
					.AppendCallback(DelayBackToIdle)
					.ToUniTask();
			}
			return;
		}
		Sequence seq = null;
		seq = DOTween.Sequence().SetLink(transform.gameObject).SetTarget((Transform)transform)
			.AppendInterval(delayTime)
			.AppendCallback(() =>
			{
				if (animCaseLeftRight)
				{
					PlayTurnAnim(isTurnLeft);
				}
				else
				{
					animComponent?.PlaySnail();
				}
				if (transform.isValueNull)
				{
					seq.Kill(complete: true);
					animComponent?.ResetAnim();
				}
			})
			.Append(transform.DORotateQuaternion(quaternion, duration))
			.AppendCallback(DelayBackToIdle);
		await seq.ToUniTask();
	}

	public void CancelBubbleRotation()
	{
		Tween bubbleReturnTween = _bubbleReturnTween;
		_bubbleReturnTween = null;
		bubbleReturnTween?.Kill();
	}

	public async UniTask RotateAfterBubble(Quaternion rotation, float duration, bool playTurnAnimation)
	{
		CancelBubbleRotation();
		if (transform == null || transform.isValueNull || Quaternion.Angle(transform.rotation, rotation) < 8f)
		{
			return;
		}
		transform.DOKill();
		if (playTurnAnimation)
		{
			PlayTurnAnim(Vector3.Cross(transform.forward, rotation * Vector3.forward).y < 0f);
		}
		TweenerCore<Quaternion, Quaternion, NoOptions> tween = (TweenerCore<Quaternion, Quaternion, NoOptions>)(_bubbleReturnTween = transform.DORotateQuaternion(rotation, duration).SetLink(transform.gameObject));
		try
		{
			await tween.ToUniTask();
			if ((_bubbleReturnTween == tween) & playTurnAnimation)
			{
				animComponent?.ResetAnim();
			}
		}
		finally
		{
			if (_bubbleReturnTween == tween)
			{
				_bubbleReturnTween = null;
			}
		}
	}

	public void Rotate2(Quaternion rotation)
	{
		transform.DOKill();
		transform.rotation = rotation;
	}

	public virtual void SetActionRotation(Vector3 euler)
	{
		Rotate2(Quaternion.Euler(euler));
	}

	private void DelayBackToIdle()
	{
		animComponent?.RestoreDefaultAnimationDelay(0.2f).Forget();
	}

	private void PlayTurnAnim(bool isTurnLeft)
	{
		if (animComponent != null)
		{
			if (isTurnLeft)
			{
				animComponent.PlayTurnLeft();
			}
			else
			{
				animComponent.PlayTurnRight();
			}
		}
	}

	public void StartLookAtTarget(TViewEntity keepLookAtEntity)
	{
		transform.DOKill();
		StopMove(stopAnimationNow: true);
		if (_keepLookAtEntity != keepLookAtEntity)
		{
			rotationYBeforeKeepLook = transform.rotation;
		}
		_keepLookAtEntity = keepLookAtEntity;
	}

	public void StopLookAtEntity()
	{
		if (_keepLookAtEntity != null)
		{
			transform.DOKill();
			if (!_keepLookAtEntity.isTransformNull)
			{
				Vector3 position = _keepLookAtEntity.transform.position;
				position.y = transform.position.y;
				transform.LookAt(position);
			}
			_keepLookAtEntity = null;
			rotationYBeforeKeepLook = default;
			_KeepLookEntitySnailStopTimer = null;
		}
	}

	protected void UpdateLookAt(float deltaTime)
	{
		if (_keepLookAtEntity == null || _keepLookAtEntity.isTransformNull)
		{
			return;
		}
		Vector3 vector = _keepLookAtEntity.transform.position - transform.position;
		vector.y = 0f;
		if (vector == Vector3.zero)
		{
			return;
		}
		Quaternion quaternion = Quaternion.LookRotation(vector);
		bool flag;
		if (Mathf.Abs(Vector3.SignedAngle(transform.forward, vector, Vector3.up)) > 1f)
		{
			float maxDegreesDelta = _entity.cfgEntity.GetEntityRotateSpeed() * deltaTime;
			transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternion, maxDegreesDelta);
			flag = false;
		}
		else
		{
			transform.rotation = quaternion;
			flag = true;
		}
		if (animComponent != null && animComponent.isBubbleAnimationActive)
		{
			_KeepLookEntitySnailStopTimer = null;
			return;
		}
		if (!flag)
		{
			if (!_KeepLookEntitySnailStopTimer.HasValue)
			{
				_KeepLookEntitySnailStopTimer = 0.2f;
				animComponent?.PlaySnail();
			}
			return;
		}
		if (_KeepLookEntitySnailStopTimer.HasValue)
		{
			_KeepLookEntitySnailStopTimer -= deltaTime;
		}
		if (_KeepLookEntitySnailStopTimer.HasValue && _KeepLookEntitySnailStopTimer <= 0f)
		{
			_KeepLookEntitySnailStopTimer = null;
			animComponent?.ResetAnim();
		}
	}

	public override void OnReset()
	{
		CancelBubbleRotation();
		ClearActionPosition();
		base.OnReset();
		OnStartHide();
		StopPositionUpdate();
		_entity = null;
		_animationTargetSpeedRatio = 0f;
		targetPositon = default;
		dirType = EntityMoveDirType.None;
		serverSyncSpeedRatio = 0f;
		_animationSpeedRatio = 0f;
		_rotationYAfterMove = null;
		_keepLookAtEntity = null;
		_animSmoothDampCurVelocity = 0f;
		characterController = null;
		savedQuaterion = default;
		rotatonNeedRestore = false;
		_isEntityModelActive = false;
		_displayExtraSpeedRatio = 1f;
		_KeepLookEntitySnailStopTimer = null;
		rotationYBeforeKeepLook = default;
	}
}

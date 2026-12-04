using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandNpcMoveComponent : TViewComponent
{
	private HomeLandNpcEntity _homeLandNpcEntity;

	private float _animationTargetSpeed;

	private Transform _keepLookAtTrans;

	private float _lastSignedAngle;

	private float _animationSpeed;

	private float _animVelocity;

	private AnimatorAgent _animatorAgent;

	private Vector3 position
	{
		get
		{
			if (_homeLandNpcEntity.transform != null)
			{
				return _homeLandNpcEntity.transform.position;
			}
			return _homeLandNpcEntity.currentPhysicalPos;
		}
	}

	private HomeLandTransformAgent transform => _homeLandNpcEntity.transform;

	protected override void OnDispose()
	{
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			_animatorAgent = _homeLandNpcEntity.GetAnimator();
			break;
		case TComponentEvent.OnEntityObjectHided:
			_animatorAgent = null;
			break;
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		UpdateSpeedDamp();
		UpdateLookAt(deltaTime);
	}

	public override void OnCreate(TEntity entity)
	{
		if (entity is HomeLandNpcEntity homeLandNpcEntity)
		{
			_homeLandNpcEntity = homeLandNpcEntity;
		}
		else
		{
			LogGame.LogError("entity 不是 HomeLandNpcEntity");
		}
	}

	public void Move(Vector3 targetPos)
	{
		if (_homeLandNpcEntity != null && !(targetPos == position))
		{
			Vector2Int currentMeshPos = new Vector2Int(Mathf.RoundToInt((targetPos.x - HomelandConstant.HalfUnitSize) / HomelandConstant.UnitSize), Mathf.RoundToInt((targetPos.z - HomelandConstant.HalfUnitSize) / HomelandConstant.UnitSize));
			_homeLandNpcEntity.currentMeshPos = currentMeshPos;
			_homeLandNpcEntity.currentPhysicalPos = targetPos;
			if (transform != null)
			{
				transform.position = targetPos;
			}
		}
	}

	public void MoveStep(Vector3 targetPosNearBy, float power, bool adjustRotation)
	{
		if (transform != null)
		{
			SetAnimTargetSpeed(power);
			if (!(Vector3.Distance(targetPosNearBy, position) < 0.001f))
			{
				transform.DOKill();
				if (adjustRotation)
				{
					Vector3 worldPosition = targetPosNearBy;
					worldPosition.y = transform.position.y;
					transform.LookAt(worldPosition);
				}
				if (MoveStepInner(targetPosNearBy, out var realEndPos))
				{
					transform.position = realEndPos;
					_homeLandNpcEntity.currentPhysicalPos = realEndPos;
				}
			}
		}
		else
		{
			_homeLandNpcEntity.currentPhysicalPos = targetPosNearBy;
		}
	}

	public bool MoveStepInner(Vector3 tryEndPos, out Vector3 realEndPos)
	{
		realEndPos = tryEndPos;
		if (GameScenePlayUtil.TryGroundRaycast(tryEndPos, out var hitInfo))
		{
			realEndPos.y = hitInfo.point.y;
		}
		return true;
	}

	public void StopMove(bool stopAnimationNow = false)
	{
		if (stopAnimationNow)
		{
			_animationTargetSpeed = -1f;
			SetAnimationSpeed(0f);
			return;
		}
		if (_animationSpeed >= 0.75f)
		{
			_animatorAgent?.CrossFade(AnimationConst.Name_Brake, 0.1f);
		}
		_animationTargetSpeed = 0f;
	}

	private void UpdateSpeedDamp()
	{
		if (_animationTargetSpeed >= 0f)
		{
			float animationSpeed = _animationSpeed;
			animationSpeed = Mathf.SmoothDamp(animationSpeed, _animationTargetSpeed, ref _animVelocity, (animationSpeed < _animationTargetSpeed) ? 0.15f : 0.25f);
			animationSpeed = ((Mathf.Abs(animationSpeed - _animationTargetSpeed) < 0.01f) ? _animationTargetSpeed : animationSpeed);
			SetAnimationSpeed(animationSpeed);
			if (Mathf.Approximately(animationSpeed, _animationTargetSpeed))
			{
				_animationTargetSpeed = -1f;
			}
		}
	}

	private void SetAnimationSpeed(float speedRatio)
	{
		_animationSpeed = speedRatio;
		if (_animatorAgent != null)
		{
			_animatorAgent.SetFloat(AnimationConst.Param_Speed, _homeLandNpcEntity.defaultMeterSpeed * speedRatio);
		}
	}

	protected void SetAnimTargetSpeed(float speedRatio)
	{
		_animationTargetSpeed = speedRatio;
	}

	private void DelayBackToIdle()
	{
		ResetAnimDelay(0.2f).Forget();
	}

	public void ResetAnim()
	{
		if (_animatorAgent != null)
		{
			_animatorAgent.SetTrigger(AnimationConst.Param_Reset);
		}
	}

	public async UniTaskVoid ResetAnimDelay(float delaySec)
	{
		if (_animatorAgent != null && await _animatorAgent.DelayForAnim(delaySec))
		{
			_animatorAgent.SetTrigger(AnimationConst.Param_Reset);
		}
	}

	public void PlaySnail()
	{
		if (_animatorAgent != null && _animatorAgent.HasState(0, AnimationConst.Name_Walk))
		{
			_animatorAgent.CrossFade(AnimationConst.Name_Walk, 0.1f);
		}
	}

	public UniTask RotateWithAnimation(Vector3 lookAtPosition, float duration, bool animCaseLeftRight = true, float delayTime = 0f)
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

	public async UniTask RotateWithAnimation(Quaternion quaternion, float duration, bool animCaseLeftRight = true, float delayTime = 0f)
	{
		if (transform == null)
		{
			return;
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
				PlaySnail();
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
					PlaySnail();
				}
				if (transform.isValueNull)
				{
					seq.Kill(complete: true);
					ResetAnim();
				}
			})
			.Append(transform.DORotateQuaternion(quaternion, duration))
			.AppendCallback(DelayBackToIdle);
		await seq.ToUniTask();
	}

	public void StartLookAtTarget(TransformAgent targetTrans)
	{
		transform.DOKill();
		StopMove();
		_animatorAgent?.SetTrigger(AnimationConst.Param_Reset);
		_keepLookAtTrans = targetTrans;
	}

	public void StopLookAtEntity()
	{
		if (!(_keepLookAtTrans == null))
		{
			transform.DOKill();
			transform.LookAt(_keepLookAtTrans.position);
			_keepLookAtTrans = null;
			_lastSignedAngle = 0f;
		}
	}

	protected void UpdateLookAt(float deltaTime)
	{
		if (_keepLookAtTrans == null || transform == null)
		{
			return;
		}
		Vector3 vector = _keepLookAtTrans.position - transform.position;
		vector.y = 0f;
		if (vector == Vector3.zero)
		{
			return;
		}
		Quaternion quaternion = Quaternion.LookRotation(vector);
		float num = Quaternion.Angle(transform.rotation, quaternion);
		float num2 = Vector3.SignedAngle(transform.forward, vector, Vector3.up);
		if (num > 1f)
		{
			float num3 = 0.5f;
			float maxDegreesDelta = 90f / num3 * deltaTime;
			transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternion, maxDegreesDelta);
			if (_lastSignedAngle == 0f || (_lastSignedAngle < 0f && num2 > 0f) || (_lastSignedAngle > 0f && num2 < 0f))
			{
				if (num2 > 0f)
				{
					PlayTurnAnim(isTurnLeft: false);
				}
				else
				{
					PlayTurnAnim(isTurnLeft: true);
				}
			}
			_lastSignedAngle = num2;
		}
		else
		{
			if (_animatorAgent != null)
			{
				_animatorAgent.SetTrigger(AnimationConst.Param_Reset);
			}
			transform.rotation = quaternion;
		}
	}

	private void PlayTurnAnim(bool isTurnLeft)
	{
		if (_animatorAgent == null)
		{
			return;
		}
		if (isTurnLeft)
		{
			if (_animatorAgent.HasState(0, AnimationConst.Name_State_TurnLeft))
			{
				_animatorAgent.CrossFade(AnimationConst.Name_State_TurnLeft, 0.1f);
			}
		}
		else if (_animatorAgent.HasState(0, AnimationConst.Name_State_TurnRight))
		{
			_animatorAgent.CrossFade(AnimationConst.Name_State_TurnRight, 0.1f);
		}
	}
}

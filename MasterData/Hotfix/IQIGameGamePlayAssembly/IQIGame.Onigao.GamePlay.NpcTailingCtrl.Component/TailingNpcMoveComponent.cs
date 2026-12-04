using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.Component;

public class TailingNpcMoveComponent : TComponent
{
	private TailingNpcEntity _tailingNpcEntity;

	private TNavigationController _navigationCtrl;

	private float _animationTargetSpeed;

	private Transform _keepLookAtTrans;

	private float _lastSignedAngle;

	private float _animationSpeed;

	private float _animVelocity;

	private AnimatorAgent _animatorAgent;

	private Vector3 position => _tailingNpcEntity.myTransform.position;

	private Transform transform => _tailingNpcEntity.myTransform;

	protected override void OnDispose()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		UpdateSpeedDamp();
		UpdateLookAt(deltaTime);
	}

	public override void OnCreate(TEntity entity)
	{
		if (entity is TailingNpcEntity tailingNpcEntity)
		{
			_tailingNpcEntity = tailingNpcEntity;
			_navigationCtrl = Singleton<GameplayAreaManager>.Instance.curSceneArea.navigationCtrl;
			_animatorAgent = tailingNpcEntity.GetAnimator();
		}
		else
		{
			LogGame.LogError("entity 不是 TailingNpcEntity");
		}
	}

	public void MoveStep(Vector3 targetPosNearBy, float power, bool adjustRotation)
	{
		SetAnimTargetSpeed(power);
		if (!(targetPosNearBy == position))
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
			}
		}
	}

	public bool MoveStepInner(Vector3 tryEndPos, out Vector3 realEndPos)
	{
		Vector3 startPos = transform.position;
		if (!_navigationCtrl.TryMove(startPos, tryEndPos, out realEndPos))
		{
			return false;
		}
		SetTransPosCloseToGround(realEndPos);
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

	private void SetTransPosCloseToGround(Vector3 recastPos)
	{
		Vector3 vector = recastPos;
		if (GameScenePlayUtil.TryGroundRaycast(recastPos, out var hitInfo))
		{
			vector.y = hitInfo.point.y;
		}
		transform.position = vector;
	}

	private void UpdateSpeedDamp()
	{
		if (_animationTargetSpeed >= 0f)
		{
			float animationSpeed = _animationSpeed;
			animationSpeed = Mathf.SmoothDamp(animationSpeed, _animationTargetSpeed, ref _animVelocity, (animationSpeed < _animationTargetSpeed) ? 0.15f : 0.25f);
			animationSpeed = ((Mathf.Abs(animationSpeed - _animationTargetSpeed) < 0.01f) ? _animationTargetSpeed : animationSpeed);
			SetAnimationSpeed(animationSpeed);
			if (animationSpeed == _animationTargetSpeed)
			{
				_animationTargetSpeed = -1f;
			}
		}
	}

	private void SetAnimationSpeed(float speedRatio)
	{
		_animationSpeed = speedRatio;
		_animatorAgent.SetFloat(AnimationConst.Param_Speed, _tailingNpcEntity.defaultMeterSpeed * speedRatio);
	}

	protected void SetAnimTargetSpeed(float speedRatio)
	{
		_animationTargetSpeed = speedRatio;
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
		if (_keepLookAtTrans == null)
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
			_animatorAgent?.SetTrigger(AnimationConst.Param_Reset);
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

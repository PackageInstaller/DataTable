using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class GuideJumpState : BaseState
{
	private Vector3 _startPos;

	private Vector3 _endPos;

	private float _landHeight;

	private float _gravity;

	private Action _callback;

	private Action<EGuideJumpExitReason> _resultCallback;

	private EGuideJumpExitReason _exitReason;

	private bool _resultCallbackInvoked;

	private bool _invalidArguments;

	private bool _controlsApplied;

	private Vector3 _topPos;

	private float _riseTime;

	private float _duration;

	private float _currentTime;

	private float _lastTime;

	private ulong _uniqueId;

	private Vector3 _dir;

	private float _horizontalRotationSpeed = 5f;

	private Vector3 _tempVelocity;

	protected override void EnterDefaultPose()
	{
		GuideJumpStateArgs guideJumpStateArgs = blackBoard.guideJumpStateArgs;
		_uniqueId = guideJumpStateArgs.uniqueId;
		_startPos = guideJumpStateArgs.startPos;
		_endPos = guideJumpStateArgs.endPos;
		_landHeight = guideJumpStateArgs.landHeight;
		_gravity = guideJumpStateArgs.gravity;
		_callback = guideJumpStateArgs.callback;
		_resultCallback = guideJumpStateArgs.resultCallback;
		guideJumpStateArgs.callback = null;
		guideJumpStateArgs.resultCallback = null;
		if (!TryCalculateJumpPath())
		{
			_invalidArguments = true;
			_exitReason = EGuideJumpExitReason.InvalidArguments;
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.controlProperty.SetCanPopperPartySkill(canSkill: false);
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanSkillMove(canMove: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		entity.characterMovement.PauseGroundConstraint();
		entity.characterMovement.SetIgnoreNavMeshLimit(enable: true);
		entity.data.animator.lockState = true;
		_controlsApplied = true;
		entity.data.animator.CrossFade("Jump", 0.05f);
		if (!_dir.isZero())
		{
			entity.characterMovement.rotation = Quaternion.LookRotation(_dir);
		}
	}

	public void CalculateJumpPath()
	{
		TryCalculateJumpPath();
	}

	private bool TryCalculateJumpPath()
	{
		if (!IsFinite(_startPos) || !IsFinite(_endPos) || !float.IsFinite(_landHeight) || !float.IsFinite(_gravity) || _landHeight <= 0f || _gravity <= 0f)
		{
			return false;
		}
		float num = _endPos.y + _landHeight - _startPos.y;
		float num2 = _landHeight;
		if (_startPos.y > _endPos.y)
		{
			num = _landHeight;
			num2 = _startPos.y + _landHeight - _endPos.y;
		}
		if (num <= 0f || num2 <= 0f)
		{
			return false;
		}
		float num3 = Mathf.Sqrt(num);
		float num4 = Mathf.Sqrt(num2);
		_riseTime = num3 * Mathf.Sqrt(2f / _gravity);
		_duration = (num3 + num4) * Mathf.Sqrt(2f / _gravity);
		if (!float.IsFinite(_riseTime) || !float.IsFinite(_duration) || _duration <= Mathf.Epsilon)
		{
			return false;
		}
		_topPos = Vector3.Lerp(_startPos, _endPos, _riseTime / _duration);
		_topPos.y = _endPos.y + num2;
		_dir = (_endPos - _startPos).toXZ().normalized;
		return true;
	}

	public override void OnUpdate()
	{
		if (_invalidArguments)
		{
			m_entity.entity.state.ChangeState(EFsmStateType.Idle);
			return;
		}
		if (_currentTime >= _duration)
		{
			_exitReason = EGuideJumpExitReason.Completed;
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = _uniqueId;
			m_entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
			PlayableAnimator animator = m_entity.entity.data.animator;
			animator.lockState = false;
			animator.SetBool(AnimParamHash.Fall, value: true);
			animator.SetBool(AnimParamHash.OnGround, value: true);
			m_entity.entity.state.SetBool(m_entity.entity.state.globalData.OnGround, v: true);
			if (m_entity.entity.state.HasState(21))
			{
				if (animator.GetCurrentStateName(0) == "Jump_Loop")
				{
					animator.CrossFade("Fall", 0.05f);
					m_entity.entity.state.ChangeState(EFsmStateType.Fall);
				}
			}
			else
			{
				m_entity.entity.state.ChangeState(EFsmStateType.Idle);
			}
		}
		_lastTime = _currentTime;
		_currentTime += blackBoard.deltaTime;
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 velocity = CalcDesiredVelocity();
		SetVelocity(velocity);
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.GetPosition();
		Vector3 vector = _endPos;
		if (_currentTime < _duration)
		{
			if (_currentTime < _riseTime)
			{
				float num = (_riseTime - _currentTime) / _riseTime;
				vector = Vector3.Lerp(_topPos, _startPos, num);
				vector.y = Mathf.Lerp(_topPos.y, _startPos.y, num * num);
			}
			else
			{
				float num = (_currentTime - _riseTime) / (_duration - _riseTime);
				vector = Vector3.Lerp(_topPos, _endPos, num);
				vector.y = Mathf.Lerp(_topPos.y, _endPos.y, num * num);
				if (_lastTime < _riseTime)
				{
					m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Jump_Loop", 0.05f);
				}
			}
		}
		UpdateHorizontalRotation((vector - position).toXZ());
		return (vector - position) / blackBoard.deltaTime;
	}

	public override void Enter(IFsmArgs args)
	{
		_currentTime = 0f;
		_lastTime = 0f;
		_exitReason = EGuideJumpExitReason.Interrupted;
		_resultCallbackInvoked = false;
		_invalidArguments = false;
		_controlsApplied = false;
		_callback = null;
		_resultCallback = null;
		base.Enter(args);
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (_controlsApplied)
		{
			entity.data.controlProperty.SetCanPopperPartySkill(canSkill: true);
			entity.data.controlProperty.SetCanSkill(canSkill: true);
			entity.data.controlProperty.SetCanAttack(canAttack: true);
			entity.data.controlProperty.SetCanSkillMove(canMove: true);
			entity.data.controlProperty.SetCanRotate(canRotate: true);
			entity.data.controlProperty.SetCanMove(canMove: true);
			entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			entity.characterMovement.SetIgnoreNavMeshLimit(enable: false);
			entity.data.animator.lockState = false;
			_controlsApplied = false;
		}
		if (!_resultCallbackInvoked)
		{
			_resultCallbackInvoked = true;
			Action<EGuideJumpExitReason> resultCallback = _resultCallback;
			_resultCallback = null;
			resultCallback?.Invoke(_exitReason);
		}
		Action callback = _callback;
		_callback = null;
		callback?.Invoke();
	}

	public override void OnReset()
	{
		_callback = null;
		_resultCallback = null;
		_resultCallbackInvoked = false;
		_controlsApplied = false;
		_invalidArguments = false;
		_currentTime = 0f;
		_lastTime = 0f;
		base.OnReset();
	}

	private static bool IsFinite(Vector3 value)
	{
		if (float.IsFinite(value.x) && float.IsFinite(value.y))
		{
			return float.IsFinite(value.z);
		}
		return false;
	}

	private void UpdateHorizontalRotation(Vector3 faceDir)
	{
		if (!faceDir.isZero())
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				entity.characterMovement.rotation = Quaternion.LookRotation(faceDir.normalized, Vector3.up);
			}
		}
	}
}

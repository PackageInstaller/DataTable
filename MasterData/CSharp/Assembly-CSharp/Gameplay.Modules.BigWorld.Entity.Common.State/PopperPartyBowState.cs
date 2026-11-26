using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class PopperPartyBowState : BaseState
{
	private AnimationCurve _heightCurve;

	private AnimationCurve _forwardCurve;

	private AnimationCurve _horizontalCurve;

	private float _duration;

	private float _currentTime;

	private float _lastTime;

	private float _lastDistanceSpeed;

	private float _lastHeightSpeed;

	private ulong _uniqueId;

	private Vector3 _dir;

	private float _horizontalTime;

	private float _lastHorizontalTime;

	private float _horizontalRotationSpeed = 5f;

	private Vector3 _tempVelocity;

	protected override void EnterDefaultPose()
	{
		PopperPartyBowArgs popperPartyBowArgs = blackBoard.popperPartyBowArgs;
		_uniqueId = popperPartyBowArgs.uniqueId;
		_heightCurve = popperPartyBowArgs.heightCurve;
		_forwardCurve = popperPartyBowArgs.forwardCurve;
		_horizontalCurve = popperPartyBowArgs.horizonCurve;
		_dir = popperPartyBowArgs.direction;
		_duration = popperPartyBowArgs.heightCurve.keys[popperPartyBowArgs.heightCurve.length - 1].time;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Jump_Loop", 0.05f);
		m_entity.GetEntity<AliveEntity>().characterMovement.rotation = Quaternion.LookRotation(_dir);
	}

	public override void OnUpdate()
	{
		if (_currentTime > _duration)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = _uniqueId;
			m_entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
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

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		_tempVelocity = Vector3.zero;
		CalcForwardCurveVelocity(ref _tempVelocity);
		CalcHeightCurveVelocity(ref _tempVelocity);
		CalcHorizontalCurveVelocity(ref _tempVelocity);
		return _tempVelocity;
	}

	private void CalcForwardCurveVelocity(ref Vector3 velocity)
	{
		if (_forwardCurve != null && _forwardCurve.keys.Length != 0)
		{
			if (_currentTime <= _duration)
			{
				float num = _forwardCurve.Evaluate(_currentTime) - _forwardCurve.Evaluate(_lastTime);
				_lastDistanceSpeed = num / blackBoard.deltaTime;
			}
			velocity += _dir * _lastDistanceSpeed;
		}
	}

	private void CalcHeightCurveVelocity(ref Vector3 velocity)
	{
		if (_heightCurve != null && _heightCurve.keys.Length != 0)
		{
			float num = 0f;
			if (_currentTime <= _duration)
			{
				num = _heightCurve.Evaluate(_currentTime) - _heightCurve.Evaluate(_lastTime);
				_lastHeightSpeed = num / blackBoard.deltaTime;
			}
			velocity.y = _lastHeightSpeed;
		}
	}

	private void CalcHorizontalCurveVelocity(ref Vector3 velocity)
	{
		if (_horizontalCurve != null && _horizontalCurve.keys.Length != 0 && !(_currentTime > _duration))
		{
			Vector2 inputVector = m_entity.GetEntity<AliveEntity>().data.inputVector;
			int num = 0;
			if (Mathf.Abs(inputVector.x) > 0.01f)
			{
				num = ((Mathf.Sign(inputVector.x) > 0f) ? 1 : (-1));
			}
			_lastHorizontalTime = _horizontalTime;
			if (num != 0)
			{
				_horizontalTime += (float)num * blackBoard.deltaTime;
				_horizontalTime = Mathf.Clamp(_horizontalTime, 0f, _duration);
				UpdateHorizontalRotation(num);
			}
			float num2 = _horizontalCurve.Evaluate(_horizontalTime);
			float num3 = _horizontalCurve.Evaluate(_lastHorizontalTime);
			float num4 = (num2 - num3) / blackBoard.deltaTime;
			velocity += Vector3.Cross(_dir, Vector3.up).normalized * num4;
		}
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		_currentTime = 0f;
		_lastTime = 0f;
		_horizontalTime = _duration * 0.5f;
		_lastHorizontalTime = _horizontalTime;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
	}

	private void UpdateHorizontalRotation(int horizontalDir)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			float y = _horizontalRotationSpeed * blackBoard.deltaTime * (float)horizontalDir;
			Quaternion quaternion = Quaternion.Euler(0f, y, 0f);
			entity.characterMovement.rotation *= quaternion;
		}
	}
}

using System;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Pathfinding;
using Pathfinding.RVO;
using SpaceNavigation;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class RVOBehavior : SteeringBehavior
{
	private AliveData m_AliveData;

	private NNConstraint m_Constraint;

	private Vector3 m_LookVector = Vector3.zero;

	private float m_DirCrossValue;

	private float m_DirChangePassTime;

	private Vector3 m_LastRVODirection = Vector3.zero;

	private float m_RVODotThreshold = 0.96f;

	private float m_RVOMaxRotation = 90f;

	private float m_RVOMaxRotationDot;

	private Quaternion m_RVOMaxLeftRotation;

	private Quaternion m_RVOMaxRightRotation;

	private float m_RVOMaxSpeed = 2f;

	private float m_WildMonsterRVODotThreshold = 0.985f;

	private float m_WildMonsterAvoidBiasAngle = 20f;

	private float m_WildMonsterBiasHeadOnDot = 0.5f;

	private float m_WildMonsterStuckSpeedRatio = 0.3f;

	private float m_WildMonsterEscapeDelay = 1.2f;

	private float m_WildMonsterEscapeDuration = 1f;

	private float m_WildMonsterEscapeAngle = 70f;

	private float m_WildMonsterEscapeSpeedScale = 0.7f;

	private float m_WildMonsterDirDamp = 8f;

	private float m_WildMonsterSpeedDamp = 6f;

	private float m_WildMonsterSpeedDeadzone = 0.85f;

	private bool m_IsWildWorldMonster;

	private float m_WildMonsterStuckTime;

	private float m_WildMonsterEscapeTime;

	private Vector3 m_WildMonsterSmoothedDir = Vector3.zero;

	private float m_WildMonsterSmoothedSpeed;

	private Vector3 m_WildMonsterRawRVODir = Vector3.zero;

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_AliveData = entity.GetEntity<AliveEntity>().data;
		m_IsWildWorldMonster = m_AliveData is MonsterData monsterData && monsterData.IsWorldMonster;
		Priority = 150;
		m_RVOMaxRotationDot = Mathf.Cos(m_RVOMaxRotation * (MathF.PI / 180f));
		m_RVOMaxLeftRotation = Quaternion.Euler(0f, 0f - m_RVOMaxRotation, 0f);
		m_RVOMaxRightRotation = Quaternion.Euler(0f, m_RVOMaxRotation, 0f);
	}

	public override void Decorate(DoMoveState state)
	{
		if (m_entity.GetEntity<AliveEntity>().characterMovement.cMovementLod == EcMovementLod.HighLevel || m_entity.GetEntity<AliveEntity>().characterMovement.cMovementLod == EcMovementLod.NPC)
		{
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				UpdateState(state, m_AliveData.RVOCtrl);
			}
			else
			{
				Update3DState(state, m_AliveData.SpaceRVOAgent);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_DirChangePassTime = 0f;
		m_DirCrossValue = 0f;
		m_AliveData = null;
		m_LastRVODirection = Vector3.zero;
		m_IsWildWorldMonster = false;
		m_WildMonsterStuckTime = 0f;
		m_WildMonsterEscapeTime = 0f;
		m_WildMonsterSmoothedDir = Vector3.zero;
		m_WildMonsterSmoothedSpeed = 0f;
		m_WildMonsterRawRVODir = Vector3.zero;
	}

	private void UpdateState(DoMoveState state, RVOController rvoCtrl)
	{
		if (!(UnityEngine.Object)(object)rvoCtrl || !((Behaviour)(object)rvoCtrl).isActiveAndEnabled)
		{
			return;
		}
		float num = (m_IsWildWorldMonster ? m_WildMonsterRVODotThreshold : m_RVODotThreshold);
		Vector3 position = m_AliveData.transform.position;
		Vector3 position2 = ((Component)(object)rvoCtrl).transform.position;
		float num2 = 1f;
		float deltaTimeFrame = m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		Vector3 vector = position2 + state.TargetVelocity * num2;
		if (m_IsWildWorldMonster && rvoCtrl.AvoidingAnyAgents && state.TargetSpeed > 0.01f)
		{
			vector = WildMonsterBiasTargetPos(vector, position2, state, num2);
		}
		rvoCtrl.SetTarget(vector, state.TargetSpeed, state.TargetSpeed, GetEndOfPath());
		Vector3 vector2 = rvoCtrl.CalculateMovementDelta(position2, m_entity.GetEntity<AliveEntity>().deltaTimeFrame);
		if (!rvoCtrl.AvoidingAnyAgents)
		{
			m_DirCrossValue = 0f;
			m_DirChangePassTime = 0f;
			if (m_IsWildWorldMonster)
			{
				ResetWildMonsterAvoidState(state);
			}
			return;
		}
		Vector3 newDirection = vector2.normalized;
		float newSpeed = ((deltaTimeFrame > 0f) ? (vector2.magnitude / deltaTimeFrame) : 0f);
		if (m_IsWildWorldMonster)
		{
			m_WildMonsterRawRVODir = newDirection;
		}
		if (m_IsWildWorldMonster && WildMonsterUpdateStuckEscape(state, newSpeed, deltaTimeFrame))
		{
			return;
		}
		float num3 = Vector3.Dot(newDirection, state.TargetDirection);
		if (num3 > num)
		{
			if (m_IsWildWorldMonster)
			{
				WildMonsterApplySmallAngleFix(state, newSpeed, deltaTimeFrame);
				return;
			}
			m_DirCrossValue = 0f;
			m_DirChangePassTime = 0f;
			return;
		}
		float z = ((Component)(object)rvoCtrl).transform.localPosition.z;
		if (z > 0f)
		{
			newDirection = (position2 + newDirection * newSpeed * num2 - position).normalized;
			float num4 = state.CurrentSpeed * m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
			if (num4 < z)
			{
				newDirection = Vector3.Lerp(state.CurrentDirection, newDirection, num4 / z).normalized;
			}
		}
		num3 = Vector3.Dot(newDirection, state.TargetDirection);
		float y = Vector3.Cross(newDirection, state.TargetDirection).y;
		if (num3 > num)
		{
			m_DirCrossValue = 0f;
			m_DirChangePassTime = 0f;
			return;
		}
		if (num3 < m_RVOMaxRotationDot)
		{
			newDirection = ((y < 0f) ? (m_RVOMaxRightRotation * state.TargetDirection) : (m_RVOMaxLeftRotation * state.TargetDirection));
			num3 = m_RVOMaxRotationDot;
		}
		m_DirChangePassTime += m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (m_DirCrossValue * y < 0f)
		{
			if (m_DirChangePassTime < 1f && m_LastRVODirection != Vector3.zero)
			{
				state.TargetDirection = m_LastRVODirection;
				state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
				return;
			}
			m_DirChangePassTime = 0f;
		}
		m_DirCrossValue = y;
		m_LastRVODirection = newDirection;
		if (m_IsWildWorldMonster)
		{
			WildMonsterApplySmoothing(ref newDirection, ref newSpeed, state, deltaTimeFrame);
		}
		state.TargetDirection = newDirection;
		state.TargetSpeed = newSpeed;
		state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
	}

	private void ResetWildMonsterAvoidState(DoMoveState state)
	{
		m_WildMonsterStuckTime = 0f;
		m_WildMonsterEscapeTime = 0f;
		m_WildMonsterSmoothedDir = Vector3.zero;
		m_WildMonsterSmoothedSpeed = state.TargetSpeed;
		m_WildMonsterRawRVODir = Vector3.zero;
	}

	private Vector3 WildMonsterBiasTargetPos(Vector3 defaultTargetPos, Vector3 curRVOPos, DoMoveState state, float tempTime)
	{
		if (m_WildMonsterRawRVODir == Vector3.zero)
		{
			return defaultTargetPos;
		}
		Vector3 normalized = state.TargetVelocity.normalized;
		if (normalized == Vector3.zero)
		{
			return defaultTargetPos;
		}
		if (Vector3.Dot(m_WildMonsterRawRVODir, normalized) > m_WildMonsterBiasHeadOnDot)
		{
			return defaultTargetPos;
		}
		Vector3 vector = Quaternion.Euler(0f, m_WildMonsterAvoidBiasAngle, 0f) * normalized;
		return curRVOPos + vector * (state.TargetSpeed * tempTime);
	}

	private bool WildMonsterUpdateStuckEscape(DoMoveState state, float newSpeed, float deltaTime)
	{
		if (state.TargetSpeed <= 0.01f)
		{
			m_WildMonsterStuckTime = 0f;
			m_WildMonsterEscapeTime = 0f;
			return false;
		}
		if (m_WildMonsterEscapeTime > 0f)
		{
			m_WildMonsterEscapeTime -= deltaTime;
			if (newSpeed > state.TargetSpeed * m_WildMonsterSpeedDeadzone)
			{
				m_WildMonsterEscapeTime = 0f;
				return false;
			}
			Vector3 vector = ((state.TargetDirection == Vector3.zero) ? state.CurrentDirection : state.TargetDirection.normalized);
			Vector3 lastRVODirection = (state.TargetDirection = Quaternion.Euler(0f, m_WildMonsterEscapeAngle, 0f) * vector);
			state.TargetSpeed = Mathf.Max(newSpeed, state.TargetSpeed * m_WildMonsterEscapeSpeedScale);
			state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
			m_DirCrossValue = 0f;
			m_DirChangePassTime = 0f;
			m_LastRVODirection = lastRVODirection;
			return true;
		}
		if (newSpeed < state.TargetSpeed * m_WildMonsterStuckSpeedRatio)
		{
			m_WildMonsterStuckTime += deltaTime;
			if (m_WildMonsterStuckTime >= m_WildMonsterEscapeDelay)
			{
				m_WildMonsterStuckTime = 0f;
				m_WildMonsterEscapeTime = m_WildMonsterEscapeDuration;
			}
		}
		else
		{
			m_WildMonsterStuckTime = 0f;
		}
		return false;
	}

	private void WildMonsterApplySmallAngleFix(DoMoveState state, float newSpeed, float deltaTime)
	{
		newSpeed = WildMonsterApplySpeedDeadzone(newSpeed, state.TargetSpeed);
		float t = 1f - Mathf.Exp((0f - m_WildMonsterSpeedDamp) * deltaTime);
		m_WildMonsterSmoothedSpeed = Mathf.Lerp(m_WildMonsterSmoothedSpeed, newSpeed, t);
		m_WildMonsterSmoothedDir = state.TargetDirection;
		m_DirCrossValue = 0f;
		m_DirChangePassTime = 0f;
		state.TargetSpeed = m_WildMonsterSmoothedSpeed;
		state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
	}

	private void WildMonsterApplySmoothing(ref Vector3 newDirection, ref float newSpeed, DoMoveState state, float deltaTime)
	{
		if (m_WildMonsterSmoothedDir == Vector3.zero)
		{
			m_WildMonsterSmoothedDir = ((state.CurrentDirection == Vector3.zero) ? newDirection : state.CurrentDirection);
		}
		float t = 1f - Mathf.Exp((0f - m_WildMonsterDirDamp) * deltaTime);
		m_WildMonsterSmoothedDir = Vector3.Slerp(m_WildMonsterSmoothedDir, newDirection, t).normalized;
		newSpeed = WildMonsterApplySpeedDeadzone(newSpeed, state.TargetSpeed);
		float t2 = 1f - Mathf.Exp((0f - m_WildMonsterSpeedDamp) * deltaTime);
		m_WildMonsterSmoothedSpeed = Mathf.Lerp(m_WildMonsterSmoothedSpeed, newSpeed, t2);
		newDirection = m_WildMonsterSmoothedDir;
		newSpeed = m_WildMonsterSmoothedSpeed;
	}

	private float WildMonsterApplySpeedDeadzone(float newSpeed, float targetSpeed)
	{
		if (!(newSpeed > targetSpeed * m_WildMonsterSpeedDeadzone))
		{
			return newSpeed;
		}
		return targetSpeed;
	}

	private void Update3DState(DoMoveState state, SpaceRVOAgent rvoAgent)
	{
		if ((bool)rvoAgent && rvoAgent.isActiveAndEnabled && !(state.TargetSpeed <= 0f) && !(state.CurrentSpeed <= 0f))
		{
			rvoAgent.SetTarget(state.Destination, state.CurrentSpeed, state.CurrentSpeed);
			state.TargetDirection = rvoAgent.Velocity.normalized;
			state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
		}
	}

	private Vector3 GetEndOfPath()
	{
		if (m_AliveData.moveProperty.m_navPoint.Count > 0)
		{
			return m_AliveData.moveProperty.m_navPoint.Last();
		}
		return new Vector3(float.NaN, float.NaN, float.NaN);
	}
}

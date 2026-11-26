using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding.RVO;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitRVOBehaviour : BaseSteeringBehaviour
{
	private float m_DirCrossValue;

	private float m_DirChangePassTime;

	private Vector3 m_LastRVODirection = Vector3.zero;

	private float m_RVODotThreshold = 0.96f;

	private float m_RVOMaxRotation = 90f;

	private float m_RVOMaxRotationDot;

	private Quaternion m_RVOMaxLeftRotation;

	private Quaternion m_RVOMaxRightRotation;

	protected override void OnInit(VarList varList = null)
	{
		m_RVOMaxRotationDot = Mathf.Cos(m_RVOMaxRotation * (MathF.PI / 180f));
		m_RVOMaxLeftRotation = Quaternion.Euler(0f, 0f - m_RVOMaxRotation, 0f);
		m_RVOMaxRightRotation = Quaternion.Euler(0f, m_RVOMaxRotation, 0f);
	}

	protected override void OnUpdate(UnitMoveState moveState, float deltaTime)
	{
		if (m_Owner.WorldInstance is VATInstance vATInstance)
		{
			UpdateState(moveState, vATInstance.rvoCtrl, deltaTime);
		}
		else if (m_Owner.WorldInstance is WorldEntity worldEntity)
		{
			UpdateState(moveState, worldEntity.data.RVOCtrl, deltaTime);
		}
	}

	protected override void OnStart()
	{
	}

	protected override void OnStop()
	{
		m_DirCrossValue = 0f;
		m_DirChangePassTime = 0f;
		m_LastRVODirection = Vector3.zero;
	}

	private void UpdateState(UnitMoveState state, RVOController rvoCtrl, float deltaTime)
	{
		if (!(UnityEngine.Object)(object)rvoCtrl || !((Behaviour)(object)rvoCtrl).isActiveAndEnabled || state.TargetSpeed <= 0f || deltaTime <= Mathf.Epsilon)
		{
			return;
		}
		Vector3 currentPosition = state.CurrentPosition;
		float num = 1f;
		Vector3 pos = currentPosition + state.TargetVelocity * num;
		rvoCtrl.SetTarget(pos, state.TargetSpeed, state.TargetSpeed, state.EndOfPath);
		Vector3 vector = rvoCtrl.CalculateMovementDelta(currentPosition, deltaTime);
		if (!rvoCtrl.AvoidingAnyAgents)
		{
			m_DirCrossValue = 0f;
			m_DirChangePassTime = 0f;
			m_LastRVODirection = Vector3.zero;
		}
		else
		{
			if (vector.sqrMagnitude <= Mathf.Epsilon)
			{
				return;
			}
			Vector3 targetDirection = state.TargetDirection;
			Vector3 vector2 = vector.normalized;
			float num2 = Vector3.Dot(vector2, targetDirection);
			if (num2 > m_RVODotThreshold)
			{
				m_DirCrossValue = 0f;
				m_DirChangePassTime = 0f;
				m_LastRVODirection = Vector3.zero;
				return;
			}
			float y = Vector3.Cross(vector2, targetDirection).y;
			if (num2 < m_RVOMaxRotationDot)
			{
				vector2 = ((y < 0f) ? (m_RVOMaxRightRotation * targetDirection) : (m_RVOMaxLeftRotation * targetDirection));
				y = Vector3.Cross(vector2, targetDirection).y;
			}
			m_DirChangePassTime += deltaTime;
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
			float targetSpeed = vector.magnitude / deltaTime;
			state.TargetDirection = vector2;
			state.TargetSpeed = targetSpeed;
			state.TargetVelocity = state.TargetDirection * state.TargetSpeed;
			m_DirCrossValue = y;
			m_LastRVODirection = vector2;
		}
	}
}

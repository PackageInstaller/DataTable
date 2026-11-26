using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class EngageBehavior4 : MoveBehavior
{
	private Vector3 destination;

	private EntityHandle lookAtEntity;

	private float nearWaypointThresh = 0.6f;

	private bool actionDone;

	private Vector3 lastUpDownDir;

	private float lastUpDownDirThreshHold = 0.5f;

	private int m_modeId = -1;

	public Vector3 Destination
	{
		get
		{
			return destination;
		}
		set
		{
			destination = value;
		}
	}

	public EntityHandle LookAtEntity
	{
		get
		{
			return lookAtEntity;
		}
		set
		{
			lookAtEntity = value;
		}
	}

	public bool IsRootMotionMove { get; set; }

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 20;
	}

	public override void OnStart()
	{
		base.OnStart();
		lastUpDownDir = Vector3.zero;
	}

	public override void Decorate(DoMoveState state)
	{
		if (IsRootMotionMove && m_modeId == -1)
		{
			m_modeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.DoMoveSystem, EFsmStateType.Engage, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.RootMotion, EFsmRotationModeType.Custom);
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 normalized = (destination - position).toXZ().normalized;
		EntityHandle entityHandle = lookAtEntity;
		if (entityHandle == null || !entityHandle.IsValid() || !entityHandle.GetEntity<AliveEntity>().data.transform.IsTransformValid())
		{
			actionDone = true;
			return;
		}
		state.FsmStateType = EFsmStateType.Engage;
		base.Decorate(state);
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			Vector3 vector = Vector3.up;
			if (lastUpDownDir == Vector3.zero)
			{
				if (entityHandle.GetEntity<AliveEntity>().transform.position.y < m_entity.GetEntity<AliveEntity>().transform.position.y)
				{
					vector = -vector;
				}
				lastUpDownDir = vector;
			}
			else if (Math.Abs(entityHandle.GetEntity<AliveEntity>().transform.position.y - m_entity.GetEntity<AliveEntity>().transform.position.y) > lastUpDownDirThreshHold)
			{
				if (entityHandle.GetEntity<AliveEntity>().transform.position.y < m_entity.GetEntity<AliveEntity>().transform.position.y)
				{
					vector = -vector;
				}
				lastUpDownDir = vector;
			}
			else
			{
				vector = lastUpDownDir;
			}
			Vector3 targetVelocity = (normalized + vector) * state.TargetSpeed;
			state.TargetDirection = targetVelocity.normalized;
			state.TargetVelocity = targetVelocity;
		}
		else
		{
			state.TargetDirection = normalized;
			state.TargetVelocity = normalized * state.TargetSpeed;
		}
	}

	public override bool IsFinished()
	{
		if (base.IsFinished())
		{
			return true;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		if (!IsNearPoint(position, destination))
		{
			return actionDone;
		}
		return true;
	}

	private bool IsNearPoint(MyVector3 a, MyVector3 b)
	{
		return (a - b).sqrMagnitude < nearWaypointThresh * nearWaypointThresh;
	}

	public void ChangeDestination(Vector3 dest)
	{
		if (!(destination == dest))
		{
			destination = dest;
			OnStart();
		}
	}

	private void FindPath()
	{
		m_entity.GetEntity<AliveEntity>().data.moveProperty.m_navPoint.Clear();
		m_entity.GetEntity<AliveEntity>().data.moveProperty.m_navPoint.Add(destination);
	}

	public override void OnReset()
	{
		actionDone = false;
		lookAtEntity = null;
		if (IsRootMotionMove)
		{
			if (m_modeId != -1)
			{
				m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Engage, m_modeId);
				m_modeId = -1;
			}
			IsRootMotionMove = false;
		}
		base.OnReset();
	}
}

using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class EngageBehavior : MoveBehavior
{
	private Vector3 destination;

	private Vector3 direction;

	private float offest;

	private EntityHandle lookAtEntity;

	private int engageType = -1;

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

	public Vector3 Direction
	{
		get
		{
			return direction;
		}
		set
		{
			direction = value;
		}
	}

	public float Offest
	{
		get
		{
			return offest;
		}
		set
		{
			offest = value;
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

	public int EngageType
	{
		get
		{
			return engageType;
		}
		set
		{
			engageType = value;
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
		if (engageType == 1)
		{
			_ = m_entity.GetEntity<AliveEntity>().data.transform.position;
			EntityHandle entityHandle = lookAtEntity;
			if (entityHandle == null || !entityHandle.IsValid())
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
				Vector3 targetVelocity = (direction.normalized + vector) * state.TargetSpeed;
				state.TargetDirection = targetVelocity.normalized;
				state.TargetVelocity = targetVelocity;
			}
			else
			{
				state.TargetDirection = direction;
				state.TargetVelocity = direction * state.TargetSpeed;
			}
			return;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 normalized = (CalOffsetDestination(position, destination) - position).toXZ().normalized;
		EntityHandle entityHandle2 = lookAtEntity;
		if (entityHandle2 == null || entityHandle2.GetEntity<AliveEntity>().data == null || entityHandle2.GetEntity<AliveEntity>().data.transform == null)
		{
			actionDone = true;
			return;
		}
		state.FsmStateType = EFsmStateType.Engage;
		base.Decorate(state);
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			Vector3 vector2 = Vector3.up;
			if (entityHandle2.GetEntity<AliveEntity>().transform.position.y < m_entity.GetEntity<AliveEntity>().transform.position.y)
			{
				vector2 = -vector2;
			}
			float targetSpeed = state.TargetSpeed;
			Vector3 targetVelocity2 = normalized * state.TargetSpeed + vector2 * targetSpeed;
			state.TargetDirection = targetVelocity2.normalized;
			state.TargetVelocity = targetVelocity2;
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
		bool flag = false;
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 end = destination;
		end = CalOffsetDestination(position, end);
		if (IsNearPoint(position, end))
		{
			flag = true;
		}
		if (!flag)
		{
			return actionDone;
		}
		return true;
	}

	private Vector3 CalOffsetDestination(Vector3 start, Vector3 end)
	{
		if (Vector3.Distance(start, end) > offest)
		{
			Vector3 normalized = (start - end).normalized;
			return end + normalized * offest;
		}
		return start;
	}

	private bool IsNearPoint(Vector3 a, Vector3 b)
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

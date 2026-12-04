using System;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Server;

[Name("沿巡逻线巡逻", 0)]
[Category("行为树/移动")]
public class BTAT_PatrolSpline : BTAT_CharacterNavMeshMovement
{
	[Name("巡逻模式", 0)]
	public SplineFollower.Wrap SplineLoopMode = SplineFollower.Wrap.PingPong;

	private SplineComputer _spline;

	private SplineNavmeshFollower m_SplineNavMeshFollower;

	private float m_RemainingWaitTime;

	private Vector3 _destination;

	private bool m_PreAutoBreak;

	private NavMeshAgent _agent;

	protected int m_SplineIndex;

	private int moveDirection = 1;

	private SplineSample _sample;

	private int _indexOfPath;

	private Vector3 _direction;

	public float brakingRatio
	{
		get
		{
			if (!Context.Agent.IsPathFollowing())
			{
				return 1f;
			}
			return Mathf.InverseLerp(0f, 0.1f, Context.Agent.GetStoppingDistance());
		}
	}

	public BTAT_PatrolSpline()
	{
		EnableOccupyWaypoint.value = false;
	}

	protected virtual SplineComputer GetSpline()
	{
		IDispatchSpline spline = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, m_SplineIndex);
		if (spline != null)
		{
			return spline.Spline as SplineComputer;
		}
		return null;
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (Context.OwnerEntity == null || agent == null)
		{
			EndAction(success: false);
			return;
		}
		AIDispatchComponent component = Context.OwnerEntity.GetComponent<AIDispatchComponent>();
		m_SplineIndex = component.PatrolSplineIndex;
		_spline = GetSpline();
		if (_spline == null)
		{
			EndAction(success: false);
			return;
		}
		if (SplineLoopMode == SplineFollower.Wrap.Default && HasReachedEnd())
		{
			EndAction(success: true);
			return;
		}
		_agent = agent.GetComponent<NavMeshAgent>();
		_destination = AIUtility.InvalidLocation.ToVector3();
		MonsterInfoComponent component2 = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		m_SplineNavMeshFollower = agent.gameObject.AddComponent<SplineNavmeshFollower>();
		m_SplineNavMeshFollower.useTriggers = true;
		m_SplineNavMeshFollower.triggerGroup = component2.SpawnInfo.PatrolTriggerGroup;
		TriggerGroup[] triggerGroups = _spline.triggerGroups;
		for (int i = 0; i < triggerGroups.Length; i++)
		{
			SplineTrigger[] triggers = triggerGroups[i].triggers;
			for (int j = 0; j < triggers.Length; j++)
			{
				triggers[j].AddListener(OnTrigger);
			}
		}
		ArriveDistance = MonoUtility.GetRadius(Context.EntityActor.gameObject) / 2f;
		m_PreAutoBreak = _agent.autoBraking;
		if (SplineLoopMode == SplineFollower.Wrap.Default || SplineLoopMode == SplineFollower.Wrap.Loop)
		{
			moveDirection = 1;
		}
		_sample = _spline.Project(Context.EntityActor.transform.position);
		_indexOfPath = _spline.PercentToPointIndex(_sample.percent, (moveDirection <= 0) ? Spline.Direction.Forward : Spline.Direction.Backward);
		_destination = _spline.GetPointPosition(_indexOfPath);
		if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition))
		{
			_destination = samplePosition.ToVector3();
			if (MoveToDestination(_destination))
			{
				_agent.autoBraking = false;
			}
		}
		else
		{
			EndAction(success: false);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (_agent != null)
		{
			_agent.autoBraking = m_PreAutoBreak;
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (m_RemainingWaitTime > 0f)
		{
			m_RemainingWaitTime -= Time.deltaTime;
			Context.Agent.SetMovementDirection(float3.zero);
			return;
		}
		if (HasArrived())
		{
			int num = _indexOfPath + moveDirection;
			if (num < 0 || num >= _spline.pointCount)
			{
				if (SplineLoopMode == SplineFollower.Wrap.Default)
				{
					EndAction(success: true);
					return;
				}
				if (SplineLoopMode == SplineFollower.Wrap.Loop)
				{
					num = 0;
				}
				else if (SplineLoopMode == SplineFollower.Wrap.PingPong)
				{
					moveDirection = -moveDirection;
					num = _indexOfPath + moveDirection;
				}
			}
			try
			{
				_indexOfPath = Mathf.Clamp(num, 0, _spline.pointCount);
				_destination = _spline.GetPointPosition(_indexOfPath);
				_sample = _spline.Project(_destination);
				if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition))
				{
					_destination = samplePosition.ToVector3();
					MoveToDestination(_destination);
				}
				else
				{
					EndAction(success: false);
				}
				return;
			}
			catch (Exception)
			{
				EndAction(success: false);
				return;
			}
		}
		_direction = (_destination - Context.EntityActor.Position).normalized;
		if (!(Context.Agent.GetDesiredVelocity().ToVector3().magnitude <= 0f))
		{
			return;
		}
		if (Context.Agent.SamplePosition(Context.EntityActor.Position.ToFloat3(), out var samplePosition2))
		{
			Context.Agent.Warp(samplePosition2);
		}
		if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition3))
		{
			NavMeshPath path = new NavMeshPath();
			if (NavMesh.CalculatePath(samplePosition2.ToVector3(), samplePosition3.ToVector3(), 1 << NavMesh.GetAreaFromName("Walkable"), path))
			{
				_agent.SetPath(path);
			}
		}
	}

	protected override void OnStop(bool interrupted)
	{
		if (_spline != null && _spline.triggerGroups != null)
		{
			TriggerGroup[] triggerGroups = _spline.triggerGroups;
			for (int i = 0; i < triggerGroups.Length; i++)
			{
				SplineTrigger[] triggers = triggerGroups[i].triggers;
				for (int j = 0; j < triggers.Length; j++)
				{
					triggers[j].RemoveListener(OnTrigger);
				}
			}
		}
		if (m_SplineNavMeshFollower != null)
		{
			UnityEngine.Object.Destroy(m_SplineNavMeshFollower);
		}
		Context.Agent.SetMovementDirection(float3.zero);
		base.OnStop(interrupted);
	}

	private void OnTrigger(SplineUser splineUser, SplineTrigger trigger)
	{
		if (splineUser == m_SplineNavMeshFollower)
		{
			m_RemainingWaitTime = trigger.waitTime;
			if (trigger.overrideSpeed > 0f)
			{
				OverrideSpeed.value = trigger.overrideSpeed;
			}
		}
	}

	protected override bool HasArrived()
	{
		float sqrMagnitude = (_destination - Context.EntityActor.Position).sqrMagnitude;
		if (sqrMagnitude <= Context.Agent.GetStoppingDistance())
		{
			return true;
		}
		if (!IsPathPending() && Context.Agent.GetRemainingDistance() <= Context.Agent.GetStoppingDistance())
		{
			return true;
		}
		float3 velocity = Context.Agent.GetVelocity();
		if (IsWalkThrough(velocity.ToVector3(), _direction) && sqrMagnitude <= 1f)
		{
			_direction = Vector3.zero;
			return true;
		}
		return false;
	}

	public bool IsWalkThrough(Vector3 velocity, Vector3 moveDirection)
	{
		return Vector3.Dot(velocity.normalized, moveDirection.normalized) < 0f;
	}

	protected virtual Vector3 CalcMovementDirection(Vector3 desiredVelocity)
	{
		Vector3 planeNormal = Context.Agent.GetGravityDirection().ToVector3();
		Vector3 vector = Vector3.ProjectOnPlane(desiredVelocity, planeNormal) * brakingRatio;
		float num = 0f;
		if (vector.sqrMagnitude < num * num)
		{
			vector = vector.normalized * num;
		}
		return Vector3.ClampMagnitude(vector, ComputeAnalogInputModifier(vector));
	}

	protected virtual float ComputeAnalogInputModifier(Vector3 desiredVelocity)
	{
		float speed = _agent.speed;
		if (desiredVelocity.sqrMagnitude > 0f && speed > 1E-08f)
		{
			return Mathf.Clamp01(desiredVelocity.magnitude / speed);
		}
		return 0f;
	}

	protected bool HasReachedEnd()
	{
		SplineSample splineSample = _spline.Evaluate(1.0);
		if (GetNavMeshService().SamplePosition(splineSample.position.ToFloat3(), out var hitPosition) && Vector3.Magnitude(hitPosition.ToVector3() - Context.EntityActor.transform.position) < 0.1f)
		{
			return true;
		}
		return false;
	}
}

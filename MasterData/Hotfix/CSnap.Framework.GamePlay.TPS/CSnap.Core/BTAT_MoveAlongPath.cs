#define LOG_WARNING
#define LOG_PUBLISH
using System;
using CSnap.Math;
using CSnap.Server;
using CustomGamePlay;
using Dreamteck.Splines;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

[Name("沿兵线移动", 0)]
[Category("行为树/移动")]
public class BTAT_MoveAlongPath : BTAT_CharacterNavMeshMovement
{
	private SplineComputer _spline;

	private int _indexOfPath;

	private Vector3 _destination;

	private SplineSample _sample;

	private Vector3 _direction;

	private Transform transform;

	private NavMeshAgent _agent;

	protected override void OnExecute()
	{
		base.OnExecute();
		int patrolSplineIndex = Context.OwnerEntity.GetComponent<AIDispatchComponent>().PatrolSplineIndex;
		_spline = GetSpline(patrolSplineIndex);
		if (_spline == null)
		{
			EndAction(success: false);
			return;
		}
		if (HasReachedEnd())
		{
			EndAction(success: true);
			return;
		}
		transform = Context.EntityActor.transform;
		_sample = _spline.Project(Context.EntityActor.transform.position);
		_agent = Context.EntityActor.GetComponent<NavMeshAgent>();
		_indexOfPath = _spline.PercentToPointIndex(_sample.percent, Spline.Direction.Backward);
		_destination = _spline.GetPointPosition(_indexOfPath);
		_sample = _spline.Project(_destination);
		if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition))
		{
			_destination = samplePosition.ToVector3();
			if (MoveToDestination(_destination))
			{
				_agent.autoBraking = false;
				return;
			}
			Log.Warning($"[BTAT_MoveAlongPath]移动失败，目标点={_destination}, spline={patrolSplineIndex}");
			EndAction(success: false);
		}
		else
		{
			Log.Error($"[BTAT_MoveAlongPath]采样失败，当前spline = {patrolSplineIndex}，目标点不在导航网格上");
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (HasArrived())
		{
			MoveToNext();
			return;
		}
		_direction = (_destination - transform.position).normalized;
		if (!(Context.Agent.GetDesiredVelocity().ToVector3().magnitude <= 0f))
		{
			return;
		}
		if (Context.Agent.SamplePosition(transform.position.ToFloat3(), out var samplePosition))
		{
			Context.Agent.Warp(samplePosition);
		}
		if (!Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition2) || MoveToDestination(_destination))
		{
			return;
		}
		NavMeshPath navMeshPath = new NavMeshPath();
		if (!NavMesh.CalculatePath(samplePosition.ToVector3(), samplePosition2.ToVector3(), 1 << NavMesh.GetAreaFromName("Walkable"), navMeshPath) || navMeshPath.status != NavMeshPathStatus.PathComplete)
		{
			return;
		}
		if (!_agent.isOnNavMesh)
		{
			Log.Warning("[BTAT_MoveAlongPath]Agent 不在 NavMesh 上，尝试 Warp 到当前位置");
			if (Context.Agent.SamplePosition(transform.position.ToFloat3(), out var samplePosition3))
			{
				Context.Agent.Warp(samplePosition3);
			}
		}
		_agent.SetPath(navMeshPath);
		_agent.isStopped = false;
	}

	protected bool HasReachedEnd()
	{
		SplineSample splineSample = _spline.Evaluate(1.0);
		if (GetNavMeshService().SamplePosition(splineSample.position.ToFloat3(), out var hitPosition) && Vector3.Magnitude(hitPosition.ToVector3() - Context.EntityActor.transform.position) < 0.01f)
		{
			return true;
		}
		return false;
	}

	private void MoveToNext()
	{
		if (Mathf.Approximately((float)_sample.percent, 1f))
		{
			EndAction(success: true);
			return;
		}
		try
		{
			if (++_indexOfPath >= _spline.pointCount)
			{
				EndAction(success: true);
				return;
			}
			_destination = _spline.GetPointPosition(_indexOfPath);
			_sample = _spline.Project(_destination);
			if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition))
			{
				_destination = samplePosition.ToVector3();
				if (MoveToDestination(_destination))
				{
					if (_agent != null)
					{
						_agent.autoBraking = false;
					}
				}
				else
				{
					Log.Warning($"[MoveToNext]移动到下一个点失败，目标={_destination}, index={_indexOfPath}, spline={_spline.name}");
				}
			}
			else
			{
				Log.Error($"[MoveToNext]当前点({_destination})采样失败, spline = {_spline}");
				EndAction(success: false);
			}
		}
		catch (Exception ex)
		{
			Log.Error($"BTAT_MoveAlongPath index = {_indexOfPath}, spline = {_spline.name}, exception = {ex.ToString()}");
			EndAction(success: false);
		}
	}

	protected override bool HasArrived()
	{
		float stoppingDistance = Context.Agent.GetStoppingDistance();
		if ((_destination - transform.position).sqrMagnitude <= stoppingDistance * stoppingDistance)
		{
			return true;
		}
		if (!IsPathPending() && Context.Agent.GetRemainingDistance() <= Context.Agent.GetStoppingDistance())
		{
			return true;
		}
		float3 velocity = Context.Agent.GetVelocity();
		if (IsWalkThrough(velocity.ToVector3(), _direction) && Vector3.Distance(_destination, transform.position) <= 0.5f)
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

	protected override void OnStop()
	{
		base.OnStop();
		if ((bool)_agent)
		{
			_agent.autoBraking = true;
		}
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop(interrupted);
		if ((bool)_agent)
		{
			_agent.autoBraking = true;
		}
	}
}

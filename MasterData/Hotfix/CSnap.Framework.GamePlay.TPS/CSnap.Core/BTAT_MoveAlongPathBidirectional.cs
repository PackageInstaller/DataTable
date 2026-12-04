using System;
using CSnap.Math;
using CSnap.Server;
using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

[Name("沿路线移动（双向）", 0)]
[Category("行为树/移动")]
public class BTAT_MoveAlongPathBidirectional : BTAT_CharacterNavMeshMovement
{
	[Name("方向", 0)]
	public BBParameter<Spline.Direction> Direction = Spline.Direction.Backward;

	private SplineComputer _spline;

	private int _indexOfPath;

	private Vector3 _destination;

	private SplineSample _sample;

	private Vector3 _direction;

	private CombatActor combatActor;

	private NavMeshAgent _agent;

	protected override void OnExecute()
	{
		base.OnExecute();
		AIDispatchComponent component = Context.OwnerEntity.GetComponent<AIDispatchComponent>();
		int patrolSplineIndex = component.PatrolSplineIndex;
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
		combatActor = PawnUtil.GetCombatActor(Context.OwnerEntity);
		if (combatActor == null)
		{
			EndAction(success: false);
			return;
		}
		Context.Controller.SetRotationMode(RotationMode);
		_sample = _spline.Project(combatActor.GetLogicPos().ToVector3());
		_indexOfPath = _spline.PercentToPointIndex(_sample.percent, Direction.value);
		int pointCount = _spline.pointCount;
		if (pointCount <= 0)
		{
			EndAction(success: false);
			return;
		}
		float3 logicPos = combatActor.GetLogicPos();
		Vector3 vector = FindSegment(logicPos.ToVector3(), out var indexA, out var indexB);
		Vector3 pointPosition = _spline.GetPointPosition(indexA);
		Vector3 pointPosition2 = _spline.GetPointPosition(indexB);
		if (vector == pointPosition)
		{
			if (Direction.value == Spline.Direction.Backward)
			{
				_indexOfPath = math.clamp(indexA + 1, 0, pointCount - 1);
			}
			else
			{
				_indexOfPath = math.clamp(indexA - 1, 0, pointCount - 1);
			}
		}
		else if (vector == pointPosition2)
		{
			if (Direction.value == Spline.Direction.Backward)
			{
				_indexOfPath = math.clamp(indexB + 1, 0, pointCount - 1);
			}
			else
			{
				_indexOfPath = math.clamp(indexB - 1, 0, pointCount - 1);
			}
		}
		else if (Direction.value == Spline.Direction.Backward)
		{
			_indexOfPath = indexB;
		}
		else
		{
			_indexOfPath = indexA;
		}
		component.CurIndexOfPath = ((Direction.value == Spline.Direction.Forward) ? (_indexOfPath + 1) : (_indexOfPath - 1));
		component.NextIndexOfPath = _indexOfPath;
		_destination = _spline.GetPointPosition(_indexOfPath);
		_agent = Context.EntityActor.GetComponent<NavMeshAgent>();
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

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (HasArrived())
		{
			MoveToNext();
			return;
		}
		_direction = (_destination - combatActor.GetLogicPos().ToVector3()).normalized;
		if (!(Context.Agent.GetDesiredVelocity().ToVector3().magnitude <= 0f))
		{
			return;
		}
		if (_agent.enabled)
		{
			if (Context.Agent.SamplePosition(combatActor.GetLogicPos(), out var samplePosition))
			{
				Context.Agent.Warp(samplePosition);
			}
			if (Context.Agent.SamplePosition(_destination.ToFloat3(), out var samplePosition2))
			{
				NavMeshPath path = new NavMeshPath();
				if (NavMesh.CalculatePath(samplePosition.ToVector3(), samplePosition2.ToVector3(), 1 << NavMesh.GetAreaFromName("Walkable"), path))
				{
					_agent.SetPath(path);
				}
			}
		}
		else
		{
			MoveToDestination(_destination);
		}
	}

	protected bool HasReachedEnd()
	{
		float num = ((Direction.value == Spline.Direction.Forward) ? 0f : 1f);
		SplineSample splineSample = _spline.Evaluate(num);
		if (GetNavMeshService().SamplePosition(splineSample.position.ToFloat3(), out var hitPosition) && Vector3.Magnitude(hitPosition.ToVector3() - Context.EntityActor.transform.position) < 0.01f)
		{
			return true;
		}
		return false;
	}

	private void MoveToNext()
	{
		if (HasReachedEnd())
		{
			EndAction(success: true);
			return;
		}
		try
		{
			int indexOfPath = _indexOfPath;
			if (Direction.value == Spline.Direction.Backward)
			{
				_indexOfPath++;
			}
			else
			{
				_indexOfPath--;
			}
			AIDispatchComponent component = Context.OwnerEntity.GetComponent<AIDispatchComponent>();
			component.CurIndexOfPath = indexOfPath;
			component.NextIndexOfPath = _indexOfPath;
			if (_indexOfPath >= _spline.pointCount || _indexOfPath < 0)
			{
				EndAction(success: true);
				return;
			}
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
		}
		catch (Exception)
		{
			EndAction(success: false);
		}
	}

	protected override bool HasArrived()
	{
		if ((_destination - combatActor.GetLogicPos().ToVector3()).sqrMagnitude <= Context.Agent.GetStoppingDistance())
		{
			return true;
		}
		float3 velocity = Context.Agent.GetVelocity();
		if (IsWalkThrough(velocity.ToVector3(), _direction) && Vector3.Distance(_destination, combatActor.GetLogicPos().ToVector3()) < 0.2f)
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

	private Vector3 FindSegment(Vector3 Q, out int indexA, out int indexB)
	{
		float num = float.MaxValue;
		indexA = -1;
		indexB = -1;
		int pointCount = _spline.pointCount;
		Vector3 result = Vector3.zero;
		for (int i = 0; i < pointCount - 1; i++)
		{
			Vector3 pointPosition = _spline.GetPointPosition(i);
			Vector3 vector = _spline.GetPointPosition(i + 1) - pointPosition;
			float value = Vector3.Dot(Q - pointPosition, vector) / Vector3.Dot(vector, vector);
			value = Mathf.Clamp01(value);
			Vector3 vector2 = pointPosition + value * vector;
			float sqrMagnitude = (Q - vector2).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				indexA = i;
				indexB = i + 1;
				result = vector2;
			}
		}
		return result;
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class HomePetPathMoveBehavior : WorldMoveBehavior
{
	public delegate Vector3 GetDestination();

	private enum FindPathState
	{
		none,
		finding,
		succ,
		fail
	}

	private Vector3 destination;

	private AliveData m_aliveData;

	private List<Vector3> wayPoints = new List<Vector3>();

	private int wayPointIdx;

	private float curFindPathTime;

	private bool wayPointChange;

	private FindPathState findPathState;

	public GetDestination getDestFunc;

	private int findId;

	private Action<List<Vector3>> _onPathFinded;

	private Action _onPathFindFail;

	private float disNear = 1f;

	private float lastNear = 0.1f;

	private List<Vector3> wayPointsCopy = new List<Vector3>();

	private bool reachAllWayPoint;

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

	public bool IsFindPath { get; set; }

	public float FindPathInternalTime { get; set; }

	public override void OnReset()
	{
		IsFindPath = false;
		FindPathInternalTime = 0f;
		wayPointIdx = 0;
		wayPoints.Clear();
		reachAllWayPoint = false;
		curFindPathTime = 0f;
		wayPointChange = false;
		findPathState = FindPathState.none;
		if (findId > 0)
		{
			NavMeshManager.StopFind(findId);
		}
		findId = 0;
		m_aliveData = null;
		_onPathFinded = null;
		_onPathFindFail = null;
		base.OnReset();
	}

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_aliveData = entity.entity.data as AliveData;
		Priority = 1;
		_onPathFinded = onPathFinded;
		_onPathFindFail = onPathFindFail;
	}

	public override void OnStart()
	{
		base.OnStart();
		wayPoints.Clear();
		FindPath();
	}

	public override void Decorate(DoMoveState state)
	{
		state.FsmStateType = EFsmStateType.Run;
		if (IsFindPath && !reachAllWayPoint)
		{
			DrawFindPath(wayPoints);
			FindPath();
			if (wayPoints == null || wayPoints.Count <= 1)
			{
				return;
			}
			if (wayPointChange)
			{
				wayPointsCopy.Clear();
				wayPointsCopy.AddRange(wayPoints);
				wayPointChange = false;
				wayPointIdx = 1;
			}
			if (checkWayPointReach())
			{
				reachAllWayPoint = false;
				base.Decorate(state);
				Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
				Vector3 vector = wayPointsCopy.get_Item(wayPointIdx) - position;
				vector.y = 0f;
				vector.Normalize();
				state.TargetDirection = vector;
				state.TargetVelocity = vector * state.TargetSpeed;
				return;
			}
			reachAllWayPoint = true;
		}
		base.Decorate(state);
		Vector3 position2 = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 vector2 = destination - position2;
		vector2.y = 0f;
		vector2.Normalize();
		state.TargetDirection = vector2;
		state.TargetVelocity = vector2 * state.TargetSpeed;
	}

	private void navMeshFindPath()
	{
		if (getDestFunc != null)
		{
			Destination = getDestFunc();
		}
		if (Destination == Vector3.zero)
		{
			onPathFindFail();
			return;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		float num = TimeManager.globalTime - curFindPathTime;
		if (curFindPathTime <= 0f || num * 1000f > FindPathInternalTime)
		{
			curFindPathTime = TimeManager.globalTime;
			findPathState = FindPathState.finding;
			if (findId > 0)
			{
				NavMeshManager.StopFind(findId);
			}
			findId = NavMeshManager.CalculatePath(position, destination, _onPathFinded, _onPathFindFail, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, optimizedPath: false);
		}
	}

	private void onPathFinded(List<Vector3> path)
	{
		if (findId > 0)
		{
			findPathState = FindPathState.succ;
			wayPoints.Clear();
			wayPoints.AddRange(path);
			m_aliveData.moveProperty.m_navPoint.Clear();
			m_aliveData.moveProperty.m_navPoint.AddRange(wayPoints);
			wayPointChange = true;
			reachAllWayPoint = false;
		}
	}

	private bool checkWayPointReach()
	{
		wayPointIdx = Mathf.Max(wayPointIdx, 1);
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 vec = wayPointsCopy.get_Item(wayPointIdx);
		float num = disNear;
		if (wayPointIdx == wayPointsCopy.Count - 1)
		{
			num = lastNear;
		}
		if (Vector3.Distance(position.ToVector2XZ(), vec.ToVector2XZ()) < num)
		{
			int num2 = wayPointIdx + 1;
			wayPointIdx = num2;
			if (wayPointIdx >= wayPointsCopy.Count)
			{
				return false;
			}
		}
		return true;
	}

	private void onPathFindFail()
	{
		if (findId > 0)
		{
			findPathState = FindPathState.fail;
			m_aliveData.moveProperty.m_navPoint.Clear();
		}
	}

	private void FindPath()
	{
		if (IsFindPath)
		{
			navMeshFindPath();
		}
	}

	public override bool IsFinished()
	{
		bool result = base.IsFinished();
		if (findPathState == FindPathState.fail)
		{
			result = true;
		}
		if (reachAllWayPoint)
		{
			result = true;
		}
		return result;
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}
}

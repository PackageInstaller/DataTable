using CSnap.Core;
using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Server;

public abstract class BTAT_CharacterNavMeshMovement : BTAT_NavMeshMovement
{
	[Name("本次移动旋转模式", 0)]
	public AIRotationMode RotationMode;

	[Name("本次移动移动状态", 0)]
	public AIGait Gait;

	[Name("启用航点占有", 0)]
	public BBParameter<bool> EnableOccupyWaypoint = true;

	private bool m_WaypointTaken;

	protected override void OnExecute()
	{
		base.OnExecute();
		Context.Agent.SetGait(Gait);
		StopMovement();
		m_WaypointTaken = false;
	}

	protected override void OnUpdate()
	{
		Context.Agent.SetGait(Gait);
		base.OnUpdate();
	}

	protected override void OnPause()
	{
		base.OnPause();
		PauseMovement(paused: true);
	}

	protected override void OnResume()
	{
		base.OnResume();
		ResumeMovement();
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop(interrupted);
	}

	protected override bool MoveToDestination(Vector3 destination, NavMeshPathStatus status = NavMeshPathStatus.PathComplete)
	{
		bool flag = false;
		Vector3 vector = destination;
		flag = SamplePosition(destination, out var samplePosition);
		Context.Agent.SetStoppingDistance(ArriveDistance.value);
		if (flag)
		{
			destination = samplePosition;
			flag = Context.Agent.MoveToDestination(destination.ToFloat3(), (int)status);
		}
		if (flag)
		{
			AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent>();
			FCoverDataHandle coverDataHandle = FCoverDataHandle.CreateNew(Context.AttachedEntityWorld, component.CacheWaypointPosition);
			if (coverDataHandle.IsValid(Context.AttachedEntityWorld))
			{
				ExitWaypoint(component.CacheWaypointPosition);
				m_WaypointTaken = false;
				ServerCoverUtility.ReleaseCover(Context.AttachedEntityWorld, ref coverDataHandle);
			}
			if (EnableOccupyWaypoint.value)
			{
				FCoverDataHandle coverDataHandle2 = FCoverDataHandle.CreateNew(Context.AttachedEntityWorld, vector);
				if (coverDataHandle2.IsValid(Context.AttachedEntityWorld))
				{
					m_WaypointTaken = ServerCoverUtility.TakeCover(Context.AttachedEntityWorld, ref coverDataHandle2);
					EnterWaypoint(vector);
				}
			}
		}
		else
		{
			OnMoveFinish(success: false);
		}
		return flag;
	}

	protected override void OnMoveFinish(bool success)
	{
		base.OnMoveFinish(success);
	}

	protected override bool MoveToDestination(Transform destinationTransform, NavMeshPathStatus status = NavMeshPathStatus.PathComplete)
	{
		float radius = MonoUtility.GetRadius(destinationTransform.gameObject);
		Context.Agent.SetStoppingDistance(ArriveDistance.value + radius);
		return MoveToDestination(destinationTransform.position, status);
	}

	protected override void PauseMovement(bool paused)
	{
		Context.Agent.PauseMovement();
	}

	protected override void ResumeMovement()
	{
		Context.Agent.ResumeMovement();
	}

	protected override void StopMovement()
	{
		Context.Agent.StopMovement();
	}

	protected override bool HasArrived()
	{
		return Context.Agent.HasArrived();
	}

	protected override bool SamplePosition(Vector3 position, out Vector3 samplePosition)
	{
		samplePosition = position;
		bool flag = Context.Agent.SamplePosition(position.ToFloat3(), out var samplePosition2);
		if (flag)
		{
			samplePosition = samplePosition2.ToVector3();
		}
		return flag;
	}

	public void EnterWaypoint(Vector3 waypointPosition)
	{
		AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent>();
		if (m_WaypointTaken)
		{
			component.CacheWaypointPosition = waypointPosition;
			OnEnterWaypoint(waypointPosition);
		}
	}

	public void ExitWaypoint(Vector3 waypointPosition)
	{
		if (m_WaypointTaken)
		{
			OnExitWaypoint(waypointPosition);
		}
	}

	protected virtual void OnEnterWaypoint(Vector3 wayPointPosition)
	{
	}

	protected virtual void OnExitWaypoint(Vector3 wayPointPosition)
	{
	}

	protected INavMeshService GetNavMeshService()
	{
		return Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
	}

	protected SplineComputer GetSpline(int splineIndex)
	{
		return AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, splineIndex)?.Spline as SplineComputer;
	}
}

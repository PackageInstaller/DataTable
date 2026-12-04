using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Server;

public abstract class BTAT_NavMeshMovement : BT_ActionTask
{
	[Name("启用本次移动覆盖速度", 0)]
	public BBParameter<bool> UseOverrideSpeed = false;

	[Name("本次移动覆盖速度", 0)]
	public BBParameter<float> OverrideSpeed = 4f;

	[Name("判定到达距离", 0)]
	public BBParameter<float> ArriveDistance = 0.1f;

	protected float preSpeed;

	protected bool startSuccess;

	protected Vector3 EnterDestination;

	protected override void OnExecute()
	{
		base.OnExecute();
		preSpeed = Context.Agent.GetMaxSpeed();
		EnterDestination = CacheEnterDestination();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (UseOverrideSpeed.value)
		{
			Context.Agent.SetSpeed(OverrideSpeed.value);
		}
	}

	protected override void OnStop(bool interrupted)
	{
		Context.Agent.SetSpeed(preSpeed);
		StopMovement();
		base.OnStop(interrupted);
	}

	protected abstract bool MoveToDestination(Vector3 destination, NavMeshPathStatus status = NavMeshPathStatus.PathComplete);

	protected abstract bool MoveToDestination(Transform destination, NavMeshPathStatus status = NavMeshPathStatus.PathComplete);

	protected abstract void PauseMovement(bool paused);

	protected abstract void ResumeMovement();

	protected abstract void StopMovement();

	protected abstract bool HasArrived();

	protected abstract bool SamplePosition(Vector3 position, out Vector3 samplePosition);

	protected virtual bool IsPathPending()
	{
		return Context.Agent.IsPathPending();
	}

	protected virtual void OnMoveFinish(bool success)
	{
		Context.Agent.OnMoveFinish(success);
	}

	protected virtual bool IsPathFollowing()
	{
		return Context.Agent.IsPathFollowing();
	}

	public virtual Vector3 CacheEnterDestination()
	{
		return Vector3.positiveInfinity;
	}
}

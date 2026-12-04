using UnityEngine;
using UnityEngine.AI;

public class NavMovementComponent : MovementComponent
{
	[SerializeField]
	private NavMeshAgent m_NavMeshAgent;

	protected bool bUseFixedBrakingDistanceForPaths;

	protected float FixedPathBrakingDistance;

	[SerializeField]
	protected bool bUseAccelerationForPaths;

	public NavMeshAgent GetNavMeshAgent()
	{
		if (!m_NavMeshAgent)
		{
			m_NavMeshAgent = gameObject.GetComponent<NavMeshAgent>();
			if (m_NavMeshAgent == null)
			{
				m_NavMeshAgent = gameObject.AddComponent<NavMeshAgent>();
			}
		}
		return m_NavMeshAgent;
	}

	public void SetNavMeshAgent(NavMeshAgent inNavMeshAgent)
	{
		m_NavMeshAgent = inNavMeshAgent;
	}

	public virtual bool IsCrouching()
	{
		return false;
	}

	public virtual bool IsFalling()
	{
		return false;
	}

	public virtual bool IsMovingOnGround()
	{
		return false;
	}

	public virtual bool IsSwimming()
	{
		return false;
	}

	public virtual bool IsFlying()
	{
		return false;
	}

	public bool CanEverCrouch()
	{
		return true;
	}

	public bool UseAccelerationForPathFollowing()
	{
		return bUseAccelerationForPaths;
	}

	public virtual void StopActiveMovement()
	{
	}

	public virtual bool CanStopPathFollowing()
	{
		return true;
	}

	public virtual void RequestDirectMove(Vector3 MoveVelocity, bool bForceMaxSpeed)
	{
		Velocity = MoveVelocity;
	}

	public virtual void RequestPathMove(Vector3 MoveInput)
	{
	}

	public virtual float GetPathFollowingBrakingDistance(float MaxSpeed)
	{
		if (!bUseFixedBrakingDistanceForPaths)
		{
			return MaxSpeed;
		}
		return FixedPathBrakingDistance;
	}
}

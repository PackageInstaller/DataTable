using FAISystem;
using UnityEngine;

public class FAIMoveRequest
{
	private GameObject GoalActor;

	private Vector3 GoalLocation;

	private bool bInitialized;

	private bool bMoveToActor;

	private bool bUsePathfinding;

	private bool bAllowPartialPath;

	private bool bProjectGoalOnNavigation;

	private bool bReachTestIncludesAgentRadius;

	private bool bReachTestIncludesGoalRadius;

	private bool bCanStrafe;

	private float AcceptanceRadius;

	public FAIMoveRequest()
	{
		GoalActor = null;
		GoalLocation = AISystemDefine.InvalidLocation;
		bInitialized = false;
		bMoveToActor = false;
		bUsePathfinding = true;
		bAllowPartialPath = true;
		bProjectGoalOnNavigation = true;
		bReachTestIncludesAgentRadius = true;
		bReachTestIncludesGoalRadius = true;
		bCanStrafe = false;
		AcceptanceRadius = PathFollowingComponent.DefaultAcceptanceRadius;
	}

	public FAIMoveRequest(GameObject inGoalActor)
	{
		GoalActor = inGoalActor;
		GoalLocation = AISystemDefine.InvalidLocation;
		bInitialized = true;
		bMoveToActor = true;
		bUsePathfinding = true;
		bAllowPartialPath = true;
		bProjectGoalOnNavigation = true;
		bReachTestIncludesAgentRadius = true;
		bReachTestIncludesGoalRadius = true;
		bCanStrafe = false;
		AcceptanceRadius = PathFollowingComponent.DefaultAcceptanceRadius;
	}

	public FAIMoveRequest(Vector3 inGoalLocation)
	{
		GoalActor = null;
		GoalLocation = inGoalLocation;
		bInitialized = true;
		bMoveToActor = false;
		bUsePathfinding = true;
		bAllowPartialPath = true;
		bProjectGoalOnNavigation = true;
		bReachTestIncludesAgentRadius = true;
		bReachTestIncludesGoalRadius = true;
		bCanStrafe = false;
		AcceptanceRadius = PathFollowingComponent.DefaultAcceptanceRadius;
	}

	public void SetGoalActor(GameObject inGoalActor)
	{
		if (!bInitialized)
		{
			GoalActor = inGoalActor;
			bMoveToActor = true;
			bInitialized = true;
		}
	}

	public void SetGoalLocation(Vector3 inGoalLocation)
	{
		if (!bInitialized)
		{
			GoalLocation = inGoalLocation;
			bInitialized = true;
		}
	}

	public void SetAcceptanceRadius(float Radius)
	{
		AcceptanceRadius = Radius;
	}

	public void SetReachTestIncludesAgentRadius(bool bIncludeRadius)
	{
		bReachTestIncludesAgentRadius = bIncludeRadius;
	}

	public float GetAcceptanceRadius()
	{
		return AcceptanceRadius;
	}

	public GameObject GetGoalActor()
	{
		if (!bMoveToActor)
		{
			return null;
		}
		return GoalActor;
	}

	public Vector3 GetGoalLocation()
	{
		return GoalLocation;
	}

	public bool IsReachTestIncludingAgentRadius()
	{
		return bReachTestIncludesAgentRadius;
	}

	public bool IsReachTestIncludingGoalRadius()
	{
		return bReachTestIncludesGoalRadius;
	}
}

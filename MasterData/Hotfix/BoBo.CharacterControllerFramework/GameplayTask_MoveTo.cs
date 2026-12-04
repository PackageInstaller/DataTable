using System;
using BoBo.CharacterControllerFramework.GameplayTasks;
using EAIOptionFlag;
using EPathFollowingResult;
using EPathFollowingStatus;
using FAISystem;
using FPathFollowingResultFlags;
using UnityEngine;
using UnityEngine.AI;

public class GameplayTask_MoveTo : GameplayTask
{
	public delegate void MoveToTaskCompletedSignature(EPathFollowingResult.Type Result, Controller controller);

	public GenericGameplayTaskDelegate OnRequestFailed;

	public MoveToTaskCompletedSignature OnMoveFinished;

	protected Controller OwnerController;

	protected FAIMoveRequest MoveRequest;

	protected bool bUseContinuousTracking;

	protected EPathFollowingResult.Type MoveResult;

	public GameplayTask_MoveTo()
	{
		bUseContinuousTracking = false;
	}

	public static GameplayTask_MoveTo MoveTo(Controller Controller, Vector3 GoalLocation, GameObject GoalActor = null, float AcceptanceRadius = 0.01f, EAIOptionFlag.Type StopOnOverlap = EAIOptionFlag.Type.Default, EAIOptionFlag.Type AcceptPartialPath = EAIOptionFlag.Type.Default, bool bUsePathfinding = true, bool bLockAILogic = true, bool bUseContinuosGoalTracking = false, EAIOptionFlag.Type ProjectGoalOnNavigation = EAIOptionFlag.Type.Default)
	{
		if (Controller == null || Controller.GetPawn() == null)
		{
			return null;
		}
		GameplayTasksComponent gameplayTasksComponent = null;
		if (gameplayTasksComponent == null)
		{
			gameplayTasksComponent = Controller.GetPawn().GetComponent<GameplayTasksComponent>();
		}
		if (gameplayTasksComponent == null)
		{
			return null;
		}
		GameplayTask_MoveTo gameplayTask_MoveTo = GameplayTask.NewTask<GameplayTask_MoveTo>(gameplayTasksComponent);
		if (gameplayTasksComponent == null)
		{
			return null;
		}
		FAIMoveRequest fAIMoveRequest = new FAIMoveRequest();
		if ((bool)GoalActor)
		{
			fAIMoveRequest.SetGoalActor(GoalActor);
		}
		else
		{
			fAIMoveRequest.SetGoalLocation(GoalLocation);
		}
		fAIMoveRequest.SetAcceptanceRadius(AcceptanceRadius);
		fAIMoveRequest.SetReachTestIncludesAgentRadius(AISystemDefine.PickAIOption(StopOnOverlap, fAIMoveRequest.IsReachTestIncludingAgentRadius()));
		gameplayTask_MoveTo.SetUp(Controller, fAIMoveRequest);
		gameplayTask_MoveTo.SetContinuousGoalTracking(bUseContinuosGoalTracking);
		return gameplayTask_MoveTo;
	}

	public void SetUp(Controller Controller, FAIMoveRequest InMoveRequest)
	{
		OwnerController = Controller;
		MoveRequest = InMoveRequest;
	}

	public void SetContinuousGoalTracking(bool bEnable)
	{
		bUseContinuousTracking = bEnable;
	}

	public void ConditionalPerformMove()
	{
		PerformMove();
	}

	protected override void Activate()
	{
		base.Activate();
		ConditionalPerformMove();
	}

	protected override void OnDestroy(bool bOwnerFinished)
	{
		PathFollowingComponent component = OwnerController.GetPawn().GetComponent<PathFollowingComponent>();
		if ((bool)component && component.GetStatus() != EPathFollowingStatus.Type.Idle)
		{
			component.AbortMove(FPathFollowingResultFlags.Type.OwnerFinished);
		}
		base.OnDestroy(bOwnerFinished);
	}

	protected override void Pause()
	{
		base.Pause();
	}

	protected override void Resume()
	{
		base.Resume();
	}

	protected virtual void PerformMove()
	{
		if (OwnerController == null || OwnerController.GetPawn() == null)
		{
			FinishMoveTask(EPathFollowingResult.Type.Invalid);
			return;
		}
		PathFollowingComponent component = OwnerController.GetPawn().GetComponent<PathFollowingComponent>();
		if (component == null)
		{
			FinishMoveTask(EPathFollowingResult.Type.Invalid);
			return;
		}
		if (component.GetStatus() != EPathFollowingStatus.Type.Idle)
		{
			component.AbortMove(FPathFollowingResultFlags.Type.NewRequest | FPathFollowingResultFlags.Type.ForcedScript);
		}
		NavMeshAgent navMeshAgent = OwnerController.GetCharacter().GetMovementComponent().GetNavMeshAgent();
		NavMeshPath navMeshPath = new NavMeshPath();
		if (!navMeshAgent.isOnNavMesh)
		{
			FinishMoveTask(EPathFollowingResult.Type.Invalid);
		}
		else if (navMeshAgent.CalculatePath(MoveRequest.GetGoalLocation(), navMeshPath) && navMeshPath.status != NavMeshPathStatus.PathInvalid)
		{
			component.RequestMove(MoveRequest, navMeshPath);
			component.OnRequestFinished = (PathFollowingComponent.OnMoveCompleteDelegate)Delegate.Combine(component.OnRequestFinished, new PathFollowingComponent.OnMoveCompleteDelegate(OnRequestFinished));
		}
		else
		{
			FinishMoveTask(EPathFollowingResult.Type.Invalid);
		}
	}

	protected void ConditionalUpdatePath()
	{
	}

	protected virtual void OnRequestFinished(FPathFollowingResult Result)
	{
		FinishMoveTask(Result.Code);
	}

	protected void FinishMoveTask(EPathFollowingResult.Type InResult)
	{
		MoveResult = InResult;
		EndTask();
		if (InResult == EPathFollowingResult.Type.Invalid)
		{
			OnRequestFailed?.Invoke();
		}
		else
		{
			OnMoveFinished?.Invoke(InResult, OwnerController);
		}
	}
}

namespace Azur.Gameplay.KiboDuelArena;

public abstract class BaseStage : IKiboDuelStage
{
	public abstract EKiboDuelStageType StageType { get; }

	public bool IsRunning { get; protected set; }

	public EKiboDuelStageStatus Status { get; protected set; }

	protected BaseStage()
	{
		Status = EKiboDuelStageStatus.NotStarted;
	}

	public virtual void OnEnter()
	{
		IsRunning = true;
		Status = EKiboDuelStageStatus.Running;
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnExit()
	{
		IsRunning = false;
		if (Status == EKiboDuelStageStatus.Running)
		{
			Status = EKiboDuelStageStatus.Completed;
		}
	}

	public virtual bool CanTransition()
	{
		return Status == EKiboDuelStageStatus.Success;
	}

	public bool IsStageFinished()
	{
		if (Status != EKiboDuelStageStatus.Success && Status != EKiboDuelStageStatus.Failed)
		{
			return Status == EKiboDuelStageStatus.Completed;
		}
		return true;
	}

	public bool IsStageSuccess()
	{
		return Status == EKiboDuelStageStatus.Success;
	}

	protected void SetStatusSuccess()
	{
		Status = EKiboDuelStageStatus.Success;
	}

	protected void SetStatusFailed()
	{
		Status = EKiboDuelStageStatus.Failed;
	}
}

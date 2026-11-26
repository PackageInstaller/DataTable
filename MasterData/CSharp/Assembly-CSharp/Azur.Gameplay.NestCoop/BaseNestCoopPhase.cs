namespace Azur.Gameplay.NestCoop;

public abstract class BaseNestCoopPhase : INestCoopPhase
{
	protected IPhaseTransition m_Transition;

	protected IPhaseDataAccess m_DataAccess;

	public abstract ENestCoopPhaseType PhaseType { get; }

	public bool IsRunning { get; protected set; }

	public ENestCoopPhaseStatus Status { get; protected set; }

	protected BaseNestCoopPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
	{
		m_Transition = transition;
		m_DataAccess = dataAccess;
		Status = ENestCoopPhaseStatus.NotStarted;
	}

	public virtual void OnEnter()
	{
		IsRunning = true;
		Status = ENestCoopPhaseStatus.Running;
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnExit()
	{
		IsRunning = false;
		if (Status == ENestCoopPhaseStatus.Running)
		{
			Status = ENestCoopPhaseStatus.Completed;
		}
	}

	public virtual bool CanTransition()
	{
		return Status == ENestCoopPhaseStatus.Success;
	}

	public bool IsPhaseFinished()
	{
		if (Status != ENestCoopPhaseStatus.Success && Status != ENestCoopPhaseStatus.Failed)
		{
			return Status == ENestCoopPhaseStatus.Completed;
		}
		return true;
	}

	public bool IsPhaseSuccess()
	{
		return Status == ENestCoopPhaseStatus.Success;
	}

	protected void SetStatusSuccess()
	{
		Status = ENestCoopPhaseStatus.Success;
	}

	protected void SetStatusFailed()
	{
		Status = ENestCoopPhaseStatus.Failed;
	}

	protected void RequestTransition(ENestCoopPhaseType targetPhase)
	{
		m_Transition?.RequestTransition(targetPhase);
	}
}

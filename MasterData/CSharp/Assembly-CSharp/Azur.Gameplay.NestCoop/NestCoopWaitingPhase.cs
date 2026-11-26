namespace Azur.Gameplay.NestCoop;

public class NestCoopWaitingPhase : BaseNestCoopPhase
{
	private bool m_CanStartPerformance;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Waiting;

	public NestCoopWaitingPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_CanStartPerformance = false;
		PerformWaiting();
	}

	private void PerformWaiting()
	{
	}

	public void SetCanStartPerformance()
	{
		m_CanStartPerformance = true;
	}

	public override bool CanTransition()
	{
		if (m_CanStartPerformance)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}

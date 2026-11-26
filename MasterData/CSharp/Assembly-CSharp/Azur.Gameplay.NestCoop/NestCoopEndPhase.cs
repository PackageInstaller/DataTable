namespace Azur.Gameplay.NestCoop;

public class NestCoopEndPhase : BaseNestCoopPhase
{
	private bool m_EndComplete;

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.End;

	public NestCoopEndPhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_EndComplete = false;
		PerformEnd();
	}

	private void PerformEnd()
	{
	}

	public void SetEndComplete()
	{
		m_EndComplete = true;
	}

	public override bool CanTransition()
	{
		return false;
	}
}

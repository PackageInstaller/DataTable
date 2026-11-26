namespace Azur.Gameplay.NestCoop;

public class NestCoopFlowController
{
	private NestCoopManager m_Manager;

	public NestCoopFlowController(NestCoopManager manager)
	{
		m_Manager = manager;
	}

	public void Update(float deltaTime)
	{
		INestCoopPhase currentPhase = m_Manager.GetCurrentPhase();
		if (currentPhase == null)
		{
			return;
		}
		currentPhase.OnUpdate(deltaTime);
		if (currentPhase.IsPhaseFinished())
		{
			if (currentPhase.IsPhaseSuccess())
			{
				TransitionToNextPhase();
				return;
			}
			_ = currentPhase.Status;
			_ = 3;
		}
		else if (currentPhase.CanTransition())
		{
			TransitionToNextPhase();
		}
	}

	public void TransitionToNextPhase()
	{
		INestCoopPhase currentPhase = m_Manager.GetCurrentPhase();
		if (currentPhase != null)
		{
			ENestCoopPhaseType nextPhaseType = GetNextPhaseType(currentPhase.PhaseType);
			if (nextPhaseType != currentPhase.PhaseType)
			{
				m_Manager.TransitionToPhase(nextPhaseType);
			}
		}
	}

	public ENestCoopPhaseType GetNextPhaseType(ENestCoopPhaseType currentPhase)
	{
		return currentPhase switch
		{
			ENestCoopPhaseType.Init => ENestCoopPhaseType.Waiting, 
			ENestCoopPhaseType.Waiting => ENestCoopPhaseType.Performance, 
			ENestCoopPhaseType.Performance => ENestCoopPhaseType.Battle, 
			ENestCoopPhaseType.Battle => ENestCoopPhaseType.Result, 
			ENestCoopPhaseType.Result => ENestCoopPhaseType.StarSettle, 
			ENestCoopPhaseType.StarSettle => ENestCoopPhaseType.Reward, 
			ENestCoopPhaseType.Reward => ENestCoopPhaseType.End, 
			_ => currentPhase, 
		};
	}
}

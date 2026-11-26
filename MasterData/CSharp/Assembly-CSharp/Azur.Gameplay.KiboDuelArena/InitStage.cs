namespace Azur.Gameplay.KiboDuelArena;

public class InitStage : BaseStage
{
	private bool m_InitComplete;

	public override EKiboDuelStageType StageType => EKiboDuelStageType.Init;

	public override void OnEnter()
	{
		base.OnEnter();
		m_InitComplete = false;
		PerformInit();
	}

	private void PerformInit()
	{
		m_InitComplete = true;
	}

	public override bool CanTransition()
	{
		if (m_InitComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}

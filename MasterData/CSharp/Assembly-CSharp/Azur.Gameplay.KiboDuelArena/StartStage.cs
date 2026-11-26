namespace Azur.Gameplay.KiboDuelArena;

public class StartStage : BaseStage
{
	public override EKiboDuelStageType StageType => EKiboDuelStageType.Start;

	public override void OnEnter()
	{
		base.OnEnter();
		PerformStart();
	}

	private void PerformStart()
	{
		SetStatusSuccess();
	}
}

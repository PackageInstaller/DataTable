namespace BlackJack.ProjectU.Battle;

public class PreCutSceneState : CutSceneState
{
	public override EBattleStateType battleStateType => EBattleStateType.PreCutScene;

	protected override bool isSkipNeedLoading => true;

	protected override BattleStateLoader CreateLoader()
	{
		return new PreCutSceneLoader();
	}
}

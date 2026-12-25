namespace BlackJack.ProjectU.Battle;

public class PostCutSceneState : CutSceneState
{
	public override EBattleStateType battleStateType => EBattleStateType.PostCutScene;

	protected override bool needShowLoadViewOnExit => false;

	protected override BattleStateLoader CreateLoader()
	{
		return new PostCutSceneLoader();
	}

	protected override void OnPostEnter(object[] p1)
	{
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		BattleLocalManager.Instance.IsReplaying = false;
		base.OnPostEnter(p1);
	}
}

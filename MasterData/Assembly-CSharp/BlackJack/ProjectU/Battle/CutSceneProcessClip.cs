namespace BlackJack.ProjectU.Battle;

public class CutSceneProcessClip : ProcessClip
{
	public bool isBegin;

	protected override void OnStartClip()
	{
		if (isBegin)
		{
			Singleton<GameCutSceneManager>.Instance.ExecuteCutSceneBegin();
		}
		else
		{
			Singleton<GameCutSceneManager>.Instance.ExecuteCutSceneEnd();
			if (BattleStaticVar.isInMainBattleState)
			{
				BattleActorInfoManager.Instance.UpdateActorInfoPerTeam();
			}
		}
		End();
	}
}

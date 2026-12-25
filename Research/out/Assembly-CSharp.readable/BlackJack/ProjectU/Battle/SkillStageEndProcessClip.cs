using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SkillStageEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (!SkillStageHelper.PlaySkillStageOnStartOrEndDrama(p1: false, this, m_actionProcess, (int p1, int p2) =>
		{
			if (p2 == p1)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actionProcess.m_owner._0024wgC());
				if ((bool)sceneActor)
				{
					sceneActor.PlayAnimation("Idle.NormalIdle");
				}
			}
			End();
		}))
		{
			End();
		}
	}
}

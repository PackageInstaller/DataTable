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
		else if (!SkillStageHelper.PlaySkillStageOnStartOrEndDrama(_1: false, this, m_actionProcess, (int num2, int num) =>
		{
			if (num == num2)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actionProcess.m_owner._0024EbC());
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

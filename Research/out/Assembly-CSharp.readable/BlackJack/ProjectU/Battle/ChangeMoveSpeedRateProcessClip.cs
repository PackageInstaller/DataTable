using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ChangeMoveSpeedRateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessChangeMoveSpeedRate actionProcessChangeMoveSpeedRate)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessChangeMoveSpeedRate.m_actorId);
			if (sceneActor != null)
			{
				sceneActor.SetMoveSpeedRate(actionProcessChangeMoveSpeedRate.m_rate);
			}
		}
		End();
	}
}

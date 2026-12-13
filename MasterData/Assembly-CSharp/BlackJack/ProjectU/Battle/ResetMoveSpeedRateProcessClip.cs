using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ResetMoveSpeedRateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessResetMoveSpeedRate actionProcessResetMoveSpeedRate)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessResetMoveSpeedRate.m_actorId);
			if (sceneActor != null)
			{
				sceneActor.ResetMoveSpeedRate();
			}
		}
		End();
	}
}

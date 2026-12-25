using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ResetOverrideAnimProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessResetOverrideAnim actionProcessResetOverrideAnim)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessResetOverrideAnim.m_actorId);
			if (sceneActor != null)
			{
				sceneActor.ResetClipOverrideName(actionProcessResetOverrideAnim.m_originAnimClipName, EIdleOverridePriority.Event);
			}
		}
		End();
	}
}

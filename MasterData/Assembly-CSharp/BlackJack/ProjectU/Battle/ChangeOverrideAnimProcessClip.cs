using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ChangeOverrideAnimProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessChangeOverrideAnim actionProcessChangeOverrideAnim)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessChangeOverrideAnim.m_actorId);
			if (sceneActor != null)
			{
				sceneActor.SetClipOverrideName(actionProcessChangeOverrideAnim.m_originAnimClipName, EIdleOverridePriority.Event, actionProcessChangeOverrideAnim.m_overrideAnimClipName);
			}
		}
		End();
	}
}

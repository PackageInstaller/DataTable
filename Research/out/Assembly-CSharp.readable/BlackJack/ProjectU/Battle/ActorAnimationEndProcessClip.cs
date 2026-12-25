using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActorAnimationEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessActorAnimationEnd actionProcessActorAnimationEnd = m_actionProcess as ActionProcessActorAnimationEnd;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessActorAnimationEnd.m_actorId);
		if (sceneActor != null)
		{
			sceneActor.PlayAnimation("Idle.NormalIdle");
		}
		End();
	}
}

using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class MorphAnimationQueueProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessMorphAnimationQueue actionProcessMorphAnimationQueue = m_actionProcess as ActionProcessMorphAnimationQueue;
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessMorphAnimationQueue.m_actorId) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			battleSceneActor.SetMorphEventQueue(actionProcessMorphAnimationQueue.m_eventStr);
		}
		End();
	}
}

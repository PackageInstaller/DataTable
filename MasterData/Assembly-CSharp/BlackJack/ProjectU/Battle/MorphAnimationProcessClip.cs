using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class MorphAnimationProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (BattleSceneActorManager.Instance == null)
		{
			End();
			return;
		}
		ActionProcessMorphAnimation actionProcessMorphAnimation = m_actionProcess as ActionProcessMorphAnimation;
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessMorphAnimation.m_actorId) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			battleSceneActor.PlayMorphAnimation(actionProcessMorphAnimation.m_res, (float)actionProcessMorphAnimation.m_fadeTime / 1000f);
		}
		End();
	}
}

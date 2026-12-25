using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FacilitieChangeStateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessFacilitieChangeState actionProcessFacilitieChangeState)
		{
			int p = actionProcessFacilitieChangeState.m_owner._0024wgC();
			if (actionProcessFacilitieChangeState.m_owner is BattleActorFacilitie battleActorFacilitie)
			{
				SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(p, ActorType.Facilitie);
				if (sceneActorByType != null && sceneActorByType.gameObject.activeSelf && !string.IsNullOrEmpty(battleActorFacilitie.CurrentState.Config.Animation))
				{
					sceneActorByType.PlayAnimation(battleActorFacilitie.CurrentState.Config.Animation);
				}
				if (sceneActorByType != null)
				{
					((BattleSceneFacilitie)sceneActorByType).UpdateVisible();
				}
			}
		}
		End();
	}
}

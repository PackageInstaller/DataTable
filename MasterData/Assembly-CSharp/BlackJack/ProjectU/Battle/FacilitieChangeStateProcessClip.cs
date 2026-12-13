using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FacilitieChangeStateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessFacilitieChangeState actionProcessFacilitieChangeState)
		{
			int num = actionProcessFacilitieChangeState.m_owner._0024AFC();
			if (actionProcessFacilitieChangeState.m_owner is BattleActorFacilitie battleActorFacilitie)
			{
				SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(num, ActorType.Facilitie);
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

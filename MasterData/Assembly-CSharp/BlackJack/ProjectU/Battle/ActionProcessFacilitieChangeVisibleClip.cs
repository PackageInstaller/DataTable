using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActionProcessFacilitieChangeVisibleClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessFacilitieChangeVisible actionProcessFacilitieChangeVisible))
		{
			End();
			return;
		}
		int num = actionProcessFacilitieChangeVisible.m_owner._0024AFC();
		if (!(actionProcessFacilitieChangeVisible.m_owner is BattleActorFacilitie battleActorFacilitie))
		{
			End();
			return;
		}
		SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(num, ActorType.Facilitie);
		if (sceneActorByType == null)
		{
			End();
			return;
		}
		((BattleSceneFacilitie)sceneActorByType).ShowOrHideActor(actionProcessFacilitieChangeVisible.IsVisible, _1: true);
		if (actionProcessFacilitieChangeVisible.IsVisible && !string.IsNullOrEmpty(battleActorFacilitie.CurrentState.Config.Animation))
		{
			sceneActorByType.PlayAnimation(battleActorFacilitie.CurrentState.Config.Animation);
		}
		End();
	}
}

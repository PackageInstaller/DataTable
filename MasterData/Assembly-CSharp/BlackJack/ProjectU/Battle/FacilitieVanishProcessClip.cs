using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FacilitieVanishProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessFacilitieVanish actionProcessFacilitieVanish))
		{
			End();
			return;
		}
		int num = actionProcessFacilitieVanish.m_owner._0024EbC();
		if (!(actionProcessFacilitieVanish.m_owner is BattleActorFacilitie))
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
		((BattleSceneFacilitie)sceneActorByType).gameObject.SetActiveSafely(_1: true);
		End();
	}
}

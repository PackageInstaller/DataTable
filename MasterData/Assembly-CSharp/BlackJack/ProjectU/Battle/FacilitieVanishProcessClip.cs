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
		int p = actionProcessFacilitieVanish.m_owner._0024wgC();
		if (!(actionProcessFacilitieVanish.m_owner is BattleActorFacilitie))
		{
			End();
			return;
		}
		SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(p, ActorType.Facilitie);
		if (sceneActorByType == null)
		{
			End();
			return;
		}
		((BattleSceneFacilitie)sceneActorByType).gameObject.SetActiveSafely(p2: true);
		End();
	}
}

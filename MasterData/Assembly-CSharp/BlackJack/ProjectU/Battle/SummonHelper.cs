using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public static class SummonHelper
{
	public static void OnSummonEnd(ActionProcessSummon p1)
	{
		if (p1 != null && !p1.m_actor._0024dGC())
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.m_actor._0024wgC());
			if (!(sceneActor == null))
			{
				sceneActor.SceneActorMaterialHandle.IsActionEnd = true;
			}
		}
	}
}

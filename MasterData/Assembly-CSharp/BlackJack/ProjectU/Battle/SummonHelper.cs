using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public static class SummonHelper
{
	public static void OnSummonEnd(ActionProcessSummon _1)
	{
		if (_1 != null && !_1.m_actor._0024LbC())
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.m_actor._0024EbC());
			if (!(sceneActor == null))
			{
				sceneActor.SceneActorMaterialHandle.IsActionEnd = true;
			}
		}
	}
}

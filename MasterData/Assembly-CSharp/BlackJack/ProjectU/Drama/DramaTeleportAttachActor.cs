using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaTeleportAttachActor : DramaActorAttachBase
{
	protected override void OnStart()
	{
		base.OnStart();
		for (int i = 0; i < m_actorPosMap.Count; i++)
		{
			KeyValuePair<int, Grid2D> keyValuePair = m_actorPosMap.get_Item(i);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(keyValuePair.Key);
			Grid2D value = keyValuePair.Value;
			sceneActor.BattleActorInfo.RawLocation = value;
			sceneActor.BattleActorInfo._0024Ntb(value);
			sceneActor.ResumeActorNormalPosition();
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(sceneActor.ActorId);
		}
		mbCheckEnd = true;
	}
}

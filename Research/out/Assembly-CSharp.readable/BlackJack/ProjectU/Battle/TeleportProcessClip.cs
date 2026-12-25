using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class TeleportProcessClip : ActionProcessClip
{
	public bool isHandledBefore;

	public override void OnRelease()
	{
		base.OnRelease();
		isHandledBefore = false;
	}

	protected override void OnStartClip()
	{
		ActionProcessTeleport actionProcessTeleport = m_actionProcess as ActionProcessTeleport;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessTeleport.m_owner._0024wgC());
		if (sceneActor == null || isHandledBefore)
		{
			End();
			return;
		}
		sceneActor.BattleActorInfo.RawLocation = actionProcessTeleport.m_destLocation;
		sceneActor.BattleActorInfo._0024vTb(sceneActor.BattleActorInfo.RawLocation);
		sceneActor.SetActorPosition(actionProcessTeleport.m_destLocation);
		sceneActor.BattleActorInfo._0024gUb();
		Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(sceneActor.ActorId);
		sceneActor.SceneActorMaterialHandle.InFogState = (sceneActor.IsVisible ? SceneActorMaterialHandle.FogState.ImmediatelyOutFog : SceneActorMaterialHandle.FogState.ImmediatelyInFog);
		if (sceneActor.IsVisible && actionProcessTeleport.m_cameraFocus)
		{
			float p = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(actionProcessTeleport.m_destLocation, p2: false);
			DelayEnd(p);
		}
		else
		{
			End();
		}
	}
}

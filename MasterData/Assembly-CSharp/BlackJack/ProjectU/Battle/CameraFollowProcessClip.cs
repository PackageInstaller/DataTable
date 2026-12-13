using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CameraFollowProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessCameraFollow actionProcessCameraFollow)
		{
			if (actionProcessCameraFollow.m_followActorId != 0)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessCameraFollow.m_followActorId);
				if (sceneActor != null)
				{
					MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(sceneActor.transform, CameraFollowMode.Follow);
				}
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(null);
			}
		}
		End();
	}
}

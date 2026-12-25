using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SemiTransparentClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int p = m_actionProcess.m_owner._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p);
		if (sceneActor == null)
		{
			Debug.LogError("[Error] SemiTransparentClip: Can't Find Actor: " + p);
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessSemiTransparent actionProcessSemiTransparent))
		{
			Debug.LogError("[Error] SemiTransparentClip: process异常 ");
			End();
			return;
		}
		SceneActorMaterialHandle.TransparentType p2 = SceneActorMaterialHandle.TransparentType.SemiTransparent;
		SceneActorMaterialHandle.TransparentStruct transparent = new SceneActorMaterialHandle.TransparentStruct(p2, (float)actionProcessSemiTransparent.m_fadeDuration / 1000f);
		transparent.m_transValue = actionProcessSemiTransparent.m_transparentValue;
		sceneActor.SceneActorMaterialHandle.TransparentValue = transparent.m_transValue;
		sceneActor.SceneActorMaterialHandle.Transparent = transparent;
		DelayEnd((float)actionProcessSemiTransparent.m_eventDuration / 1000f);
	}
}

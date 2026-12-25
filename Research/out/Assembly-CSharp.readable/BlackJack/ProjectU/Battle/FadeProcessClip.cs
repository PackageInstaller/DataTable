using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FadeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int p = m_actionProcess.m_owner._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p);
		if (sceneActor != null)
		{
			if (m_actionProcess.Type == ProcessType.ProcessType_FadeIn)
			{
				if (m_actionProcess is ActionProcessFadeIn actionProcessFadeIn)
				{
					SceneActorMaterialHandle.TransparentType p2 = SceneActorMaterialHandle.TransparentType.GraduallyShow;
					sceneActor.SceneActorMaterialHandle.Transparent = new SceneActorMaterialHandle.TransparentStruct(p2, (float)actionProcessFadeIn.m_fadeDuration / 1000f);
					DelayEnd((float)actionProcessFadeIn.m_eventDuration / 1000f);
				}
				else
				{
					Debug.LogError("[Error] FadeProcessClip: process异常 ");
					End();
				}
			}
			else if (m_actionProcess is ActionProcessFadeOut actionProcessFadeOut)
			{
				SceneActorMaterialHandle.TransparentType p3 = SceneActorMaterialHandle.TransparentType.GraduallyHide;
				sceneActor.SceneActorMaterialHandle.Transparent = new SceneActorMaterialHandle.TransparentStruct(p3, (float)actionProcessFadeOut.m_fadeDuration / 1000f);
				DelayEnd((float)actionProcessFadeOut.m_eventDuration / 1000f);
			}
			else
			{
				Debug.LogError("[Error] FadeProcessClip: process异常 ");
				End();
			}
		}
		else
		{
			Debug.LogError("[Error] FadeProcessClip: Can't Find Actor: " + p);
			End();
		}
	}
}

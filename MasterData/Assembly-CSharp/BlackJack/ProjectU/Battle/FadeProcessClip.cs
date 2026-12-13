using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FadeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024AFC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null)
		{
			if (m_actionProcess.Type == ProcessType.ProcessType_FadeIn)
			{
				if (m_actionProcess is ActionProcessFadeIn actionProcessFadeIn)
				{
					SceneActorMaterialHandle.TransparentType transparentType = SceneActorMaterialHandle.TransparentType.GraduallyShow;
					sceneActor.SceneActorMaterialHandle.Transparent = new SceneActorMaterialHandle.TransparentStruct(transparentType, (float)actionProcessFadeIn.m_fadeDuration / 1000f);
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
				SceneActorMaterialHandle.TransparentType transparentType2 = SceneActorMaterialHandle.TransparentType.GraduallyHide;
				sceneActor.SceneActorMaterialHandle.Transparent = new SceneActorMaterialHandle.TransparentStruct(transparentType2, (float)actionProcessFadeOut.m_fadeDuration / 1000f);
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
			Debug.LogError("[Error] FadeProcessClip: Can't Find Actor: " + num);
			End();
		}
	}
}

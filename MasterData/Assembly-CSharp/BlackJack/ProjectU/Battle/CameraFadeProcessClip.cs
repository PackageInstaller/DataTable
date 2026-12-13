using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class CameraFadeProcessClip : ActionProcessClip
{
	public override bool canStart => !isInstant;

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (m_actionProcess is ActionProcessCameraFadeIn actionProcessCameraFadeIn)
		{
			BattlePerformUITask.Instance.ScreenFade(actionProcessCameraFadeIn.m_blackFlag, _1: true, actionProcessCameraFadeIn.m_isOnTop, End);
		}
		else if (m_actionProcess is ActionProcessCameraFadeOut actionProcessCameraFadeOut)
		{
			BattlePerformUITask.Instance.ScreenFade(actionProcessCameraFadeOut.m_blackFlag, _1: false, _1: true, End);
		}
		else
		{
			End();
		}
	}
}

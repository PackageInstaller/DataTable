using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CameraShakeProcessClip : ActionProcessClip
{
	public override bool canStart => !isInstant;

	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessCameraShake actionProcessCameraShake)
		{
			VirtualCameraShake.Shake(actionProcessCameraShake.m_duration / 1000f, actionProcessCameraShake.m_amplitude / 1000f, (float)actionProcessCameraShake.m_frequency / 1000f);
		}
		End();
	}
}

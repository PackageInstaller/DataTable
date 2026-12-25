using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class PlaySoundProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		ActionProcessPlaySound actionProcessPlaySound = (ActionProcessPlaySound)m_actionProcess;
		if (!isInstant)
		{
			AudioPlayUtility.PlaySoundIndependently(actionProcessPlaySound.m_resName);
		}
		End();
	}
}

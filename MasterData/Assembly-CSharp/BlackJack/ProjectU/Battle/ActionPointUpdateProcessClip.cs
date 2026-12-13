using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ActionPointUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessActionPointUpdate actionProcessActionPointUpdate))
		{
			End();
			return;
		}
		int num = actionProcessActionPointUpdate.m_owner._0024EbC();
		Singleton<EventManager>.Instance._0024sNb(EventID.UpdateSceneActorBloodValue, num);
		End();
	}
}

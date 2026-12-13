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
		int num = actionProcessActionPointUpdate.m_owner._0024AFC();
		Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, num);
		End();
	}
}

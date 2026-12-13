using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ShieldLifeTimeUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessShieldLifeTimeUpdate actionProcessShieldLifeTimeUpdate)
		{
			int num = actionProcessShieldLifeTimeUpdate.m_owner._0024EbC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
			if (actor != null)
			{
				actor._0024Htb(actionProcessShieldLifeTimeUpdate.m_curShieldHp);
				Singleton<EventManager>.Instance._0024sNb(EventID.UpdateSceneActorBloodValue, num);
			}
		}
		End();
	}
}

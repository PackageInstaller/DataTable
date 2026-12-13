using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ShieldLifeTimeUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessShieldLifeTimeUpdate actionProcessShieldLifeTimeUpdate)
		{
			int num = actionProcessShieldLifeTimeUpdate.m_owner._0024AFC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
			if (actor != null)
			{
				actor._0024mtb(actionProcessShieldLifeTimeUpdate.m_curShieldHp);
				Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, num);
			}
		}
		End();
	}
}

using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class HpMaxUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessHpMaxUpdate actionProcessHpMaxUpdate)
		{
			int num = actionProcessHpMaxUpdate.m_owner._0024wgC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
			if (actor != null)
			{
				actor._0024tTb(actionProcessHpMaxUpdate.m_hpCur, actionProcessHpMaxUpdate.m_hpMax, actionProcessHpMaxUpdate.m_hpShieldCur, actionProcessHpMaxUpdate.m_hpShieldMax);
				Singleton<EventManager>.Instance._0024BOb(EventID.UpdateSceneActorBloodValue, num);
			}
		}
		End();
	}
}

using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleActorSignChangeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessBattleActorSignChange actionProcessBattleActorSignChange))
		{
			End();
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(actionProcessBattleActorSignChange.m_actorId);
		if (actor != null && actionProcessBattleActorSignChange.m_changeedSign.HasValue)
		{
			actor._0024ktb(_1: false, actionProcessBattleActorSignChange.m_changeedSign.Value);
			Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodState, actionProcessBattleActorSignChange.m_actorId);
		}
		End();
	}
}

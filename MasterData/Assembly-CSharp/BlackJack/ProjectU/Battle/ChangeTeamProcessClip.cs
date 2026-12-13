using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ChangeTeamProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessChangeTeam { m_owner: not null } actionProcessChangeTeam)
		{
			int num = actionProcessChangeTeam.m_owner._0024AFC();
			BattleActorInfoManager.Instance.GetActor(num)?._0024ktb(_1: false);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
			if (sceneActor != null)
			{
				sceneActor.UpdateTeamCampInfo();
			}
			Singleton<EventManager>.Instance._0024VNb(EventID.BattleEvent_TeamChanged, num);
		}
		End();
	}
}

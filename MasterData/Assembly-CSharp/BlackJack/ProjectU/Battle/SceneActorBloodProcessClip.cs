using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SceneActorBloodProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessSceneActorBlood actionProcessSceneActorBlood)
		{
			List<int> list = null;
			if (actionProcessSceneActorBlood.m_actorIds.Count > 0)
			{
				list = actionProcessSceneActorBlood.m_actorIds;
			}
			BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(actionProcessSceneActorBlood.m_isShowSceneBlood, list);
		}
		End();
	}
}

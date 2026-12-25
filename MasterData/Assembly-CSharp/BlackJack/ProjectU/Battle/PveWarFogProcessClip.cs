using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class PveWarFogProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessPveWarFog actionProcessPveWarFog)
		{
			List<Grid2D> p = SceneFogOfWarHandler.Convert2Grid2D(actionProcessPveWarFog.m_visualFieldGridListNow);
			BattleActorInfoManager.Instance.UpdateBattleActorVisibleState(p);
			Singleton<EventManager>.Instance._0024BOb(EventID.BattleSceneFogOfWarUpdate, isInstant);
			Singleton<BattleSceneManager>.Instance.UpdateFogOfWarWithGrid2D(p, isInstant);
		}
		End();
	}
}

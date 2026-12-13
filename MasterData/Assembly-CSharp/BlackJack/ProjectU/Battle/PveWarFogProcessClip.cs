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
			List<Grid2D> list = SceneFogOfWarHandler.Convert2Grid2D(actionProcessPveWarFog.m_visualFieldGridListNow);
			BattleActorInfoManager.Instance.UpdateBattleActorVisibleState(list);
			Singleton<EventManager>.Instance._0024VNb(EventID.BattleSceneFogOfWarUpdate, isInstant);
			Singleton<BattleSceneManager>.Instance.UpdateFogOfWarWithGrid2D(list, isInstant);
		}
		End();
	}
}

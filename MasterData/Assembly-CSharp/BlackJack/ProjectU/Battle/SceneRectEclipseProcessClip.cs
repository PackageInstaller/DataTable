using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SceneRectEclipseProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessSceneRectEclipse actionProcessSceneRectEclipse)
		{
			Singleton<BattleSceneManager>.Instance.UpdateSceneEclipse(actionProcessSceneRectEclipse.m_startGrid, actionProcessSceneRectEclipse.m_endGrid, _1: true, 1);
		}
		End();
	}
}

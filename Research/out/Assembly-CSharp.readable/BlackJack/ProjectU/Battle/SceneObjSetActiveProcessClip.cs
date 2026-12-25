using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SceneObjSetActiveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessSceneObjSetActive actionProcessSceneObjSetActive = m_actionProcess as ActionProcessSceneObjSetActive;
		if (BattleSceneTask.Instance != null && actionProcessSceneObjSetActive.m_idList != null)
		{
			foreach (int id in actionProcessSceneObjSetActive.m_idList)
			{
				BattleSceneTask.Instance.SetSceneObjActive(id, actionProcessSceneObjSetActive.m_active);
			}
		}
		End();
	}
}

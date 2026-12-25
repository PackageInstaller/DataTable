using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class SceneObjSetPositionProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessSceneObjSetPosition actionProcessSceneObjSetPosition = m_actionProcess as ActionProcessSceneObjSetPosition;
		if (BattleSceneTask.Instance != null && actionProcessSceneObjSetPosition.m_idList != null)
		{
			foreach (int id in actionProcessSceneObjSetPosition.m_idList)
			{
				BattleSceneTask.Instance.SetSceneObjPostion(id, new Vector3(actionProcessSceneObjSetPosition.m_x, actionProcessSceneObjSetPosition.m_y, actionProcessSceneObjSetPosition.m_z));
			}
		}
		End();
	}
}

using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class SceneObjSetRotationProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessSceneObjSetRotation actionProcessSceneObjSetRotation = m_actionProcess as ActionProcessSceneObjSetRotation;
		if (BattleSceneTask.Instance != null && actionProcessSceneObjSetRotation.m_idList != null)
		{
			foreach (int id in actionProcessSceneObjSetRotation.m_idList)
			{
				BattleSceneTask.Instance.SetSceneObjRotation(id, new Vector3(actionProcessSceneObjSetRotation.m_x, actionProcessSceneObjSetRotation.m_y, actionProcessSceneObjSetRotation.m_z));
			}
		}
		End();
	}
}

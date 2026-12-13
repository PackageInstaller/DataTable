using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BindFaceTargetProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessBindFaceTarget actionProcessBindFaceTarget = m_actionProcess as ActionProcessBindFaceTarget;
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actionProcess.m_owner._0024AFC()) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			if (actionProcessBindFaceTarget != null)
			{
				battleSceneActor.FocuGrid(actionProcessBindFaceTarget.m_targetLocation);
				battleSceneActor.UpdateActorPhysicalDir(Vector3.zero, 0, _1: true);
			}
			else
			{
				battleSceneActor.FocuGrid(null);
			}
		}
		else
		{
			Debug.LogError("找不到 BindFaceTarget 的目标");
		}
		End();
	}
}

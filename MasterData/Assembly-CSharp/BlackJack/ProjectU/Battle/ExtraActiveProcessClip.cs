using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ExtraActiveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024AFC();
		if (m_actionProcess.m_owner._0024GFC() == TeamUtility.GetHostTeam())
		{
			BattleStaticVar.extraActiveProcess = m_actionProcess as ActionProcessExtraActive;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.IsActionEnd = false;
		}
		if (actor != null)
		{
			actor._0024Ntb(actor.RawLocation);
			actor._0024ktb(false, ActorSign.ActorSign_Unknow, false, false);
			actor._0024Ktb(_1: false);
			Singleton<EventManager>.Instance._0024VNb(EventID.UIAttachActorBuf, actor.ActorId);
		}
		Singleton<EventManager>.Instance._0024VNb(EventID.CombatFlow_OnActorExtraActive, num);
		End();
	}
}

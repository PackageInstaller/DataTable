using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ExtraActiveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024EbC();
		if (m_actionProcess.m_owner._0024KbC() == TeamUtility.GetHostTeam())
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
			actor._0024jtb(actor.RawLocation);
			actor._0024Ftb(false, ActorSign.ActorSign_Unknow, false, false);
			actor._0024gtb(_1: false);
			Singleton<EventManager>.Instance._0024sNb(EventID.UIAttachActorBuf, actor.ActorId);
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.CombatFlow_OnActorExtraActive, num);
		End();
	}
}

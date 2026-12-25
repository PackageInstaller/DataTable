using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ExtraActiveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024wgC();
		if (m_actionProcess.m_owner._0024cGC() == TeamUtility.GetHostTeam())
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
			actor._0024vTb(actor.RawLocation);
			actor._0024RTb(p1: false, ActorSign.ActorSign_Unknow, p3: false, p4: false);
			actor._0024sTb(p1: false);
			Singleton<EventManager>.Instance._0024BOb(EventID.UIAttachActorBuf, actor.ActorId);
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.CombatFlow_OnActorExtraActive, num);
		End();
	}
}

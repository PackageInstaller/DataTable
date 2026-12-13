using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExtraActionProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		BattleStaticVar.extraActionProcess = m_actionProcess as ActionProcessExtraAction;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_actionProcess.m_owner._0024AFC());
		if (actor != null)
		{
			actor._0024ktb(_1: false);
			actor._0024Ktb();
			Singleton<EventManager>.Instance._0024VNb(EventID.UIAttachActorBuf, actor.ActorId);
			Singleton<EventManager>.Instance._0024VNb(EventID.BattleEvent_ExtraAction, actor.ActorId);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		End();
	}
}

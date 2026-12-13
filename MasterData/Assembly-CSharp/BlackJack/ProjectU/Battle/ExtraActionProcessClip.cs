using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExtraActionProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		BattleStaticVar.extraActionProcess = m_actionProcess as ActionProcessExtraAction;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_actionProcess.m_owner._0024EbC());
		if (actor != null)
		{
			actor._0024Ftb(_1: false);
			actor._0024gtb();
			Singleton<EventManager>.Instance._0024sNb(EventID.UIAttachActorBuf, actor.ActorId);
			Singleton<EventManager>.Instance._0024sNb(EventID.BattleEvent_ExtraAction, actor.ActorId);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		End();
	}
}

using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExtraActionProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		BattleStaticVar.extraActionProcess = m_actionProcess as ActionProcessExtraAction;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_actionProcess.m_owner._0024wgC());
		if (actor != null)
		{
			actor._0024RTb(p1: false);
			actor._0024sTb();
			Singleton<EventManager>.Instance._0024BOb(EventID.UIAttachActorBuf, actor.ActorId);
			Singleton<EventManager>.Instance._0024BOb(EventID.BattleEvent_ExtraAction, actor.ActorId);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		End();
	}
}

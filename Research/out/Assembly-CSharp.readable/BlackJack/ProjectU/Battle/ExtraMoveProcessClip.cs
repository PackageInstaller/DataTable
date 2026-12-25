using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExtraMoveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		BattleStaticVar.extraMoveProcess = m_actionProcess as ActionProcessExtraMove;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_actionProcess.m_owner._0024wgC());
		if (actor != null)
		{
			actor._0024RTb(p1: false, ActorSign.ActorSign_Unknow, p3: false, p4: false);
			actor._0024sTb(p1: false);
			Singleton<EventManager>.Instance._0024BOb(EventID.UIAttachActorBuf, actor.ActorId);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		End();
	}
}

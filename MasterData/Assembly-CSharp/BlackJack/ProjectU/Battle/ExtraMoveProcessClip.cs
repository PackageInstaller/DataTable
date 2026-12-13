using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExtraMoveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		BattleStaticVar.extraMoveProcess = m_actionProcess as ActionProcessExtraMove;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_actionProcess.m_owner._0024AFC());
		if (actor != null)
		{
			actor._0024ktb(false, ActorSign.ActorSign_Unknow, false, false);
			actor._0024Ktb(_1: false);
			Singleton<EventManager>.Instance._0024VNb(EventID.UIAttachActorBuf, actor.ActorId);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		End();
	}
}

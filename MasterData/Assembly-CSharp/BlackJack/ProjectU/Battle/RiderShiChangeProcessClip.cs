using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class RiderShiChangeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessRiderShiChange actionProcessRiderShiChange))
		{
			End();
			return;
		}
		BattleActorInfoManager.Instance.UpdateRiderShi(actionProcessRiderShiChange.m_actorId, actionProcessRiderShiChange.m_riderShiChangeValue, actionProcessRiderShiChange.m_riderShiTotalValue);
		Singleton<EventManager>.Instance._0024sNb(EventID.SceneActorRiderShiChange, actionProcessRiderShiChange.m_actorId);
		Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcessRiderShiChange, null);
		End();
	}
}

using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using ProjectU.LogicBase.Battle.Process;

namespace BlackJack.ProjectU.Battle;

public class HealProcessClip : ActionProcessClip
{
	public bool isHandledBefore;

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessHeal actionProcessHeal))
		{
			End();
			return;
		}
		if (isHandledBefore)
		{
			Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcessHeal, null);
		}
		else if (isInstant)
		{
			BattleActorInfoManager.Instance.UpdateActorHp(actionProcessHeal.m_owner._0024EbC(), actionProcessHeal.m_heal, actionProcessHeal.m_shieldHeal);
			Singleton<EventManager>.Instance._0024sNb(EventID.UpdateSceneActorBloodState, actionProcessHeal.m_owner._0024EbC());
		}
		else
		{
			BattleActorInfoManager.Instance.UpdateActorHp(actionProcessHeal.m_owner._0024EbC(), actionProcessHeal.m_heal, actionProcessHeal.m_shieldHeal);
			Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcessHeal, null);
			ActorDamageParam actorDamageParam = new ActorDamageParam
			{
				m_actorId = actionProcessHeal.m_owner._0024EbC(),
				m_value = actionProcessHeal.m_showHeal,
				m_isDamage = false,
				m_restraint = 0,
				m_isCritical = false
			};
			if (actionProcessHeal.m_showShieldHeal > 0)
			{
				actorDamageParam.m_shieldRestore = true;
				actorDamageParam.m_value = actionProcessHeal.m_showShieldHeal;
			}
			Singleton<EventManager>.Instance._0024sNb(EventID.SceneBloodValueChange, actorDamageParam);
		}
		End();
	}

	public override void OnRelease()
	{
		isHandledBefore = false;
		base.OnRelease();
	}
}

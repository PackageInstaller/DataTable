using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ShieldBrokenProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessShieldBroken actionProcessShieldBroken))
		{
			End();
		}
		else if (actionProcessShieldBroken.m_brokenStage == 0)
		{
			int num = actionProcessShieldBroken.m_owner._0024AFC();
			ActorDamageParam actorDamageParam = new ActorDamageParam
			{
				m_actorId = num,
				m_value = actionProcessShieldBroken.m_hpChange,
				m_isDamage = true,
				m_restraint = 0,
				m_isCritical = false,
				m_shieldRestore = true
			};
			BattleActorInfoManager.Instance.UpdateActorHp(num, 0, actionProcessShieldBroken.m_hpChange);
			Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, num);
			if (isInstant)
			{
				End();
				return;
			}
			Singleton<EventManager>.Instance._0024VNb(EventID.SceneBloodValueChange, actorDamageParam);
			Singleton<EventManager>.Instance._0024wNb<ActionProcess, Action>(EventID.CombatUIShowDetail, m_actionProcess, null);
			DelayEnd(BattlePipelineTimeSetting.Instance.m_buffRemoveSheildTime);
		}
		else if (actionProcessShieldBroken.m_brokenStage == 1)
		{
			int num2 = actionProcessShieldBroken.m_owner._0024AFC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num2);
			if (actor != null)
			{
				actor._0024mtb(null);
				Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, num2);
			}
			End();
		}
	}
}

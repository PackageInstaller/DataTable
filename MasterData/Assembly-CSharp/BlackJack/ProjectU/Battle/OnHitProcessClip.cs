using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class OnHitProcessClip : ActionProcessClip
{
	public int skillId;

	public bool isHandledBefore;

	public bool skipWaitPerformance;

	public AttackBaseProcessAdapter attackAdapter;

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessOnHit actionProcessOnHit))
		{
			End();
			return;
		}
		if (!isHandledBefore)
		{
			DamageInfo damageInfo = actionProcessOnHit.m_damageInfo;
			int num = actionProcessOnHit.m_owner._0024EbC();
			BattleActorInfoManager.Instance.UpdateActorHp(num, -damageInfo.m_damage, -damageInfo.m_shieldDamage);
			if (damageInfo.m_damage != 0 || damageInfo.m_shieldDamage != 0)
			{
				Singleton<EventManager>.Instance._0024sNb(EventID.UpdateSceneActorBloodValue, num);
			}
			if (!isInstant)
			{
				BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(num) as BattleSceneActor;
				if (battleSceneActor != null)
				{
					MotionParams valueSafely = battleSceneActor.CharacterMotionParams.m_onHitActs.GetValueSafely(0);
					if (valueSafely != null && valueSafely.m_anmationClip != null)
					{
						battleSceneActor.PlayDummyAnimation(valueSafely.m_anmationClip.name, _1: false, 0f, EDummyReturnType.Blend);
					}
				}
			}
		}
		if (isInstant)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.UpdateSceneActorBloodState, actionProcessOnHit.m_owner._0024EbC());
			End();
			return;
		}
		if (skillId <= 0 || !isHandledBefore)
		{
			int actorId = actionProcessOnHit.m_owner._0024EbC();
			int value = -actionProcessOnHit.m_damageInfo.m_showDamage;
			bool isCritical = (actionProcessOnHit.m_damageInfo.m_damageFlag & 1) != 0;
			ActorDamageParam actorDamageParam = new ActorDamageParam
			{
				m_actorId = actorId,
				m_value = value,
				m_isDamage = true,
				m_restraint = ((actionProcessOnHit.m_damageInfo.m_damgeType != DamageInfo.DamageType.Absolute) ? actionProcessOnHit.m_damageInfo.m_signRestraint : 0),
				m_isCritical = isCritical
			};
			Singleton<EventManager>.Instance._0024sNb(EventID.SceneBloodValueChange, actorDamageParam);
		}
		if (skipWaitPerformance)
		{
			Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcessOnHit, null);
			End();
		}
		else
		{
			Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcessOnHit, End);
		}
	}

	public override void OnRelease()
	{
		skillId = 0;
		isHandledBefore = false;
		attackAdapter = null;
		skipWaitPerformance = false;
		base.OnRelease();
	}
}

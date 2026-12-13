using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DamageToMonsterRefinerProcessClip : ActionProcessClip
{
	private bool m_actorEffectEnd;

	private bool m_handUIEffectEnd;

	private long m_effectInstanceId;

	public override void OnRelease()
	{
		base.OnRelease();
		m_actorEffectEnd = false;
		m_handUIEffectEnd = false;
		m_effectInstanceId = 0L;
	}

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessDamageToMonsterRefiner actionProcessDamageToMonsterRefiner))
		{
			Debug.LogError("DamageToMonsterRefinerProcessClip process is null");
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else if (actionProcessDamageToMonsterRefiner.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			End();
		}
		else
		{
			PlayActorEffect(actionProcessDamageToMonsterRefiner);
			PlayHandUIEffect();
		}
	}

	private void PlayActorEffect(ActionProcessDamageToMonsterRefiner _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024BqC(_1.m_controllerId);
		m_effectInstanceId = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = _1.m_effectId,
			ActorId = battleActorSouShenMonsterRefiner._0024EbC(),
			Offset = Vector3.zero
		});
		Singleton<TimerManager>.Instance.Start(_1.m_effectDuration, OnActorEffectEnd);
	}

	private void OnActorEffectEnd()
	{
		if (Singleton<BattleSceneEffectManager>.Instance.IsSurvival(m_effectInstanceId))
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_effectInstanceId);
		}
		m_actorEffectEnd = true;
		TryEnd();
	}

	private void PlayHandUIEffect()
	{
		Singleton<EventManager>.Instance._0024sNb<Action>(EventID.SouShenBattleDamageToRefiner, OnHandUIEffectEnd);
	}

	private void OnHandUIEffectEnd()
	{
		m_handUIEffectEnd = true;
		TryEnd();
	}

	private void TryEnd()
	{
		if (m_handUIEffectEnd && m_actorEffectEnd)
		{
			End();
		}
	}
}

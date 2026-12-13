using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class OnHitDodgeHandler : OnHitCombatHandler
{
	public int restraint;

	public bool isSwitchCamp;

	public bool isScenePerformance;

	public BloodChangeWrap bloodChangeWrap;

	public HitBehaviourInfo hitBehaviourInfo;

	private bool m_needDefToAtt;

	private SceneActorBase m_hitter;

	private float m_moveLength;

	public ProcessType nextBattleProcessType;

	protected override string DramaTag => "Dodge_";

	public OnHitDodgeHandler(DramaBase _1)
		: base(_1)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		m_hitter = BattleSceneActorManager.Instance.GetSceneActor(targetId);
		HandleBloodChange(bloodChangeWrap);
		if (m_hitter == null)
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
			return;
		}
		m_moveLength = hitBehaviourInfo.motionUnit.m_motionDistance;
		m_needDefToAtt = m_isLastHit && isSwitchCamp && nextBattleProcessType == ProcessType.ProcessType_NormalFightBack;
		AnimationClip randomHitAnimationClip = GetRandomHitAnimationClip(bloodChangeWrap.IsScenePerformance);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = m_hitter.DramaContainer._0024oub((randomHitAnimationClip != null) ? randomHitAnimationClip.name : string.Empty);
		if (dramaSequenceAnimationWrap == null)
		{
			dramaSequenceAnimationWrap = m_hitter.DramaContainer._0024oub(ConstDefine.m_hitAnimationClipName);
		}
		if (dramaSequenceAnimationWrap == null)
		{
			IsEnd = true;
			Debug.LogError($"{m_hitter.name} Drama Dont Exist");
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(m_hitter);
		MuteUnrelatedDrama(dramaTimeline);
		InitDramaMorph(dramaTimeline, m_hitter, "Dodge");
		if (m_isFirstHit)
		{
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleDuration(ETimeScaleId.Dodge, BattlePipelineTimeSetting.Instance.m_dodgeSlowMotionSpeed, BattlePipelineTimeSetting.Instance.m_dodgeSlowMotionTime);
			if (m_hitter != null && m_hitter.BattleActorInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = m_hitter.BattleActorInfo.CharacterShowInfo;
				if (characterShowInfo != null)
				{
					string dodgeVoice = characterShowInfo.DodgeVoice;
					if (!string.IsNullOrEmpty(dodgeVoice))
					{
						AudioPlayUtility.Play3DSound(dodgeVoice, m_hitter.soundRoot);
					}
				}
			}
		}
		dramaTimeline.FindDramas<DramaScaleTime>().ForEach((DramaScaleTime dramaScaleTime) =>
		{
			dramaScaleTime.Set("mute", _1: true);
			dramaScaleTime.ParseData();
		});
		List<DramaPlayAnimation> list = dramaTimeline.FindDramas<DramaPlayAnimation>();
		if (list != null)
		{
			foreach (DramaPlayAnimation item in list)
			{
				if (!item.isMute)
				{
					item.actor = m_hitter;
					item.path = ConstDefine.m_dummyStateName;
					item.replaceName = ((randomHitAnimationClip != null) ? randomHitAnimationClip.name : string.Empty);
					item.xzRatioRootMotion = ((!m_needDefToAtt) ? hitBehaviourInfo.motionUnit.m_motionDistance : 1f);
					item.blendIdleTrigger = true;
				}
			}
		}
		List<DramaPlayEfx> list2 = dramaTimeline.FindDramas<DramaPlayEfx>();
		if (list2 != null)
		{
			foreach (DramaPlayEfx item2 in list2)
			{
				if (!item2.isMute)
				{
					item2.AddActorId(m_hitter.ActorId);
				}
			}
		}
		dramaTimeline.Start(() =>
		{
			IsEnd = true;
		});
	}

	private AnimationClip GetRandomHitAnimationClip(bool _1)
	{
		CharacterMotionsSetting characterMotionParams = m_hitter.CharacterMotionParams;
		List<MotionParams> list;
		if (_1)
		{
			list = characterMotionParams.m_dodgeSceneActs;
		}
		else if (m_moveLength < 0f)
		{
			list = characterMotionParams.m_dragActs;
		}
		else
		{
			list = (m_needDefToAtt ? characterMotionParams.m_dodgeStrikeActs : characterMotionParams.m_dodgeActs);
		}
		if (list.Count > 0)
		{
			int randonIndex = GetRandonIndex(list.Count);
			MotionParams motionParams = list.get_Item(randonIndex);
			if (motionParams != null)
			{
				return motionParams.m_anmationClip;
			}
		}
		return null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class OnHitDamageHandler(DramaBase _1) : OnHitCombatHandler(_1)
{
	public int attackerId;

	public int restraint;

	public ActorSign attackSign;

	public bool isSwitchCamp;

	public ProcessType nextBattleProcessType;

	public Func<bool> funcOnTickHitCursorAndCheckLastHit;

	public bool needStopTimelineLastHit;

	public bool needEndImmediately;

	public bool needSkipLastHitPerformance;

	public bool isScenePerformance;

	public BloodChangeWrap bloodChangeWrap;

	public HitBehaviourInfo hitBehaviourInfo;

	public HitBehaviourInfo preHitBehaviourInfo;

	private bool m_needDefToAtt;

	private bool m_isAir;

	private float m_time;

	private Vector3 m_startPos;

	private float m_startYOffset;

	private List<AudioPlayUtility.AudioState> m_switchList = new List<AudioPlayUtility.AudioState>();

	private SceneActorBase m_hitter;

	private SceneActorBase m_attacker;

	private float m_moveLength;

	private bool isGroundedHandled;

	public DramaTimeline diagnosticTimeline { get; private set; }

	protected override string DramaTag => "OnHit_";

	public override void OnStart()
	{
		base.OnStart();
		m_hitter = BattleSceneActorManager.Instance.GetSceneActor(targetId) as BattleSceneActor;
		m_attacker = BattleSceneActorManager.Instance.GetSceneActor(attackerId) as BattleSceneActor;
		if (m_hitter == null)
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
			return;
		}
		if (disableAllPerformance)
		{
			IsEnd = true;
			return;
		}
		bool flag = false;
		if (bloodChangeWrap.ShowBloodChange + bloodChangeWrap.ShowShieldChange == 0)
		{
			if (disableDamageZero)
			{
				flag = true;
			}
			if (disableDamageZeroFriend && TeamUtility.IsSameTeam(originAttackerId, m_hitter.ActorId))
			{
				flag = true;
			}
		}
		if (flag)
		{
			IsEnd = true;
			return;
		}
		HandleBloodChange(bloodChangeWrap);
		m_needDefToAtt = m_isLastHit && isSwitchCamp && nextBattleProcessType == ProcessType.ProcessType_NormalFightBack;
		m_moveLength = hitBehaviourInfo.motionUnit.m_motionDistance;
		if (needSkipLastHitPerformance && m_isLastHit && !isScenePerformance)
		{
			m_moveLength = m_hitter.CharacterMotionParams.m_deadActualDistance;
		}
		m_isAir = hitBehaviourInfo.motionUnit.m_motionAirFrame > 0f && m_hitter.CanAirOnHit();
		if (needSkipLastHitPerformance && m_isLastHit && (double)preHitBehaviourInfo.motionUnit.m_motionAirDistance < 0.0001)
		{
			m_isAir = false;
		}
		m_startPos = m_hitter.transform.position;
		if ((double)preHitBehaviourInfo.motionUnit.m_motionAirDistance < 0.0001 && m_isAir)
		{
			m_startYOffset = BattlePipelineTimeSetting.Instance.m_airOnHitStartHeight;
		}
		if (!isScenePerformance)
		{
			if (m_isFirstHit)
			{
				if (!m_hitter.canPushBack && m_attacker != null)
				{
					m_attacker.SetRootMotionDisable();
				}
				m_hitter.SetRootMotionEnable();
			}
			if (restraint > 0)
			{
				Singleton<BattleSceneManager>.Instance.EnableSceneOverlay(1.8f, 0.02f, 0.2f, 1.1f);
			}
		}
		if (needSkipLastHitPerformance && m_isLastHit && !m_isAir)
		{
			IsEnd = true;
		}
		PlayHitSound();
		PlayDrama();
	}

	public override void Tick()
	{
		if (!m_isAir || m_needDefToAtt)
		{
			return;
		}
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(targetId) as BattleSceneActor;
		if (battleSceneActor == null)
		{
			return;
		}
		MotionInterruptUnit motionUnit = hitBehaviourInfo.motionUnit;
		m_time += Time.deltaTime;
		float num = (motionUnit.m_motionAirFrame - 1f) / 30f;
		float num2 = 0f - (9.8f + motionUnit.m_motionGravityFactory);
		float num3 = motionUnit.m_motionAirDistance - preHitBehaviourInfo.motionUnit.m_motionAirDistance - m_startYOffset;
		if ((double)motionUnit.m_motionMaxAirDistance > 0.0001)
		{
			float num4 = motionUnit.m_motionMaxAirDistance - preHitBehaviourInfo.motionUnit.m_motionAirDistance - m_startYOffset;
			float num5 = motionUnit.m_motionAirDistance - motionUnit.m_motionMaxAirDistance - m_startYOffset;
			float num6 = num / (Mathf.Sqrt(Mathf.Abs(num4 / num5)) + 1f);
			num2 = 2f * num5 / num6 / num6;
		}
		float num7 = motionUnit.m_motionAirDistance - m_startYOffset;
		float moveLength = m_moveLength;
		float num8 = (num3 - 0.5f * num2 * num * num) / num;
		bool flag = m_time >= num && (double)num7 < 0.0001;
		battleSceneActor.SetAnimatorParam("VelocityY", Mathf.Min(0f, num8 + num2 * m_time));
		battleSceneActor.SetAnimatorParam("IsGround", flag);
		if (m_time > num)
		{
			m_time = num;
		}
		float num9 = Mathf.Abs(moveLength) * m_time / num;
		float y = num8 * m_time + 0.5f * num2 * m_time * m_time;
		Vector3 vector = battleSceneActor.transform.TransformPoint(new Vector3(0f, y, 0f - num9)) - battleSceneActor.transform.position;
		if (CheckCurrentHit())
		{
			battleSceneActor.transform.position = m_startPos + vector + Vector3.up * m_startYOffset;
		}
		if (flag)
		{
			if (!isGroundedHandled)
			{
				isGroundedHandled = true;
				PlayDownSound();
				if (needSkipLastHitPerformance && m_isLastHit)
				{
					IsEnd = true;
				}
				if (m_isLastHit && needStopTimelineLastHit)
				{
					IsEnd = true;
					m_dramaBase.Seq.Timeline.CallActionOnTimeLineEnd();
				}
			}
			if (m_isLastHit && (battleSceneActor.IsCurAnimatorStateName("Idle.Combat_Idle", 0) || battleSceneActor.IsCurAnimatorStateName("Idle.NormalIdle", 0) || battleSceneActor.IsCurAnimatorStateName("Idle.Stun", 0)))
			{
				IsEnd = true;
			}
		}
		if (!m_isLastHit && m_time >= num)
		{
			IsEnd = true;
		}
	}

	private void PlayDrama()
	{
		AnimationClip randomHitAnimationClip = GetRandomHitAnimationClip();
		if (m_needDefToAtt && randomHitAnimationClip == null)
		{
			m_needDefToAtt = false;
			randomHitAnimationClip = GetRandomHitAnimationClip();
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = m_hitter.DramaContainer._0024oub((randomHitAnimationClip != null) ? randomHitAnimationClip.name : string.Empty);
		if (dramaSequenceAnimationWrap == null)
		{
			if (restraint < 0)
			{
				dramaSequenceAnimationWrap = m_hitter.DramaContainer._0024oub(ConstDefine.m_hitBlockAnimationClipName);
			}
			if (dramaSequenceAnimationWrap == null)
			{
				dramaSequenceAnimationWrap = m_hitter.DramaContainer._0024oub(ConstDefine.m_hitAnimationClipName);
			}
		}
		if (dramaSequenceAnimationWrap == null)
		{
			IsEnd = true;
			return;
		}
		DramaTimeline dramaTimeline = (diagnosticTimeline = dramaSequenceAnimationWrap.Register(m_hitter));
		MuteUnrelatedDrama(dramaTimeline);
		InitDramaMorph(dramaTimeline, m_hitter, (restraint >= 0) ? "Hit" : "Block");
		DramaCharacterChangeMaterial dramaCharacterChangeMaterial = dramaTimeline.FindDrama<DramaCharacterChangeMaterial>();
		if (dramaCharacterChangeMaterial != null)
		{
			if (restraint > 0)
			{
				dramaCharacterChangeMaterial.SetActorSign(attackSign);
			}
			else
			{
				dramaCharacterChangeMaterial.Set("mute", _1: true);
				dramaCharacterChangeMaterial.ParseData();
			}
		}
		foreach (DramaPlayEfx item in dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			item.isScenePerformance = isScenePerformance;
			if (ConstDefine.SmokeTagNameArray.Contains(item.Tag))
			{
				item.Set("efxId", ConfigDataLoader.Instance.GetConfigDataConfigableConst(12).Value);
			}
			else if (!item.isSpecific)
			{
				if (disableEffect)
				{
					item.isMute = true;
				}
				else
				{
					BattleHelper._0024AUb(item, hitBehaviourInfo.hitEffect);
				}
			}
			item.AddActorId(targetId);
			item.ParseData();
		}
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			HandleDramaPlayAnim(dramaPlayAnimation, randomHitAnimationClip);
		}
		if (needEndImmediately)
		{
			dramaTimeline.Start(() =>
			{
				if (m_hitter is BattleSceneActor)
				{
					(m_hitter as BattleSceneActor).PlayMorphAnimation(string.Empty, 0.2f);
				}
			});
			if (m_needDefToAtt || !m_isAir)
			{
				m_dramaBase.Seq.Timeline.CallActionOnTimeLineEnd();
			}
			IsEnd = true;
			return;
		}
		dramaTimeline.Start(() =>
		{
			if (m_isLastHit && needStopTimelineLastHit && (m_needDefToAtt || !m_isAir))
			{
				m_dramaBase.Seq.Timeline.CallActionOnTimeLineEnd();
			}
			if (m_hitter is BattleSceneActor)
			{
				(m_hitter as BattleSceneActor).PlayMorphAnimation(string.Empty, 0.2f);
			}
			if (!m_isAir || m_needDefToAtt)
			{
				IsEnd = true;
			}
		});
	}

	private void HandleDramaPlayAnim(DramaPlayAnimation _1, AnimationClip _1)
	{
		if (disableAnim)
		{
			_1.isMute = true;
			return;
		}
		_1.actor = m_hitter;
		if (needSkipLastHitPerformance && m_isLastHit)
		{
			_1.isMute = true;
		}
		else if (m_isLastHit)
		{
			switch (nextBattleProcessType)
			{
			case ProcessType.ProcessType_NormalDoubleHit:
				if (m_attacker != null)
				{
					_1.validTime = 1f / 30f * m_attacker.CharacterMotionParams.m_doubleAttackAfterHitTime;
				}
				m_hitter.SetAnimatorSpeed(EActorAnimSpeedPriority.Double, BattlePipelineTimeSetting.Instance.m_attackDoubleSlowMotionSpeed);
				break;
			case ProcessType.ProcessType_NormalChasingStrike:
				if (m_attacker != null)
				{
					_1.validTime = 1f / 30f * (isSwitchCamp ? m_attacker : m_hitter).CharacterMotionParams.m_chasingAttackAfterHitTime;
					SceneActorBase sceneActorBase = (isSwitchCamp ? m_attacker : m_hitter);
					if (sceneActorBase != null)
					{
						sceneActorBase.SetAnimatorSpeed(EActorAnimSpeedPriority.ChasingStrike, BattlePipelineTimeSetting.Instance.m_attackChasingSlowMotionSpeed);
					}
				}
				break;
			}
		}
		else
		{
			_1.validTime = 0f;
		}
		if (m_isAir && !m_needDefToAtt)
		{
			_1.path = "OnHitAir.OnHitAir";
		}
		else
		{
			_1.path = ConstDefine.m_dummyStateName;
			_1.replaceName = ((_1 != null) ? _1.name : string.Empty);
		}
		if (!m_needDefToAtt)
		{
			_1.blendIdleTrigger = true;
			_1.xzRatioRootMotion = (m_hitter.canPushBack ? m_moveLength : 0f);
		}
		else if (m_hitter.CharacterMotionParams.m_airActualHeight > 0f)
		{
			_1.yRatioRootMotion = m_hitter.transform.position.y / m_hitter.CharacterMotionParams.m_airActualHeight;
		}
	}

	private AnimationClip GetRandomHitAnimationClip()
	{
		CharacterMotionsSetting characterMotionParams = m_hitter.CharacterMotionParams;
		List<MotionParams> list = null;
		if (m_moveLength < 0f)
		{
			list = characterMotionParams.m_dragActs;
			if (list.Count > 0)
			{
				m_moveLength = 0f - m_moveLength;
			}
		}
		if (list == null || list.Count == 0)
		{
			if (m_isAir)
			{
				list = (m_needDefToAtt ? characterMotionParams.m_airStrikeActs : characterMotionParams.m_airActs);
			}
			else if (isScenePerformance)
			{
				list = characterMotionParams.m_onHitActs;
			}
			else if (restraint < 0)
			{
				list = (m_needDefToAtt ? characterMotionParams.m_defenseStrikeActs : characterMotionParams.m_defenseActs);
			}
			else
			{
				list = (m_needDefToAtt ? characterMotionParams.m_restrainStrikeActs : characterMotionParams.m_restrainActs);
			}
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

	private void PlayHitSound()
	{
		m_switchList.Clear();
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorWeapon(hitBehaviourInfo.weaponType));
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorSign(attackSign));
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorSignRelation(restraint));
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorAttackAngle(hitBehaviourInfo.attackAngleType));
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorAttackStrength(hitBehaviourInfo.attackStrengthType));
		AudioPlayUtility.Play3DSound("CB_OnHit", m_hitter.soundRoot, m_switchList);
	}

	private void PlayDownSound()
	{
		CharBodyType bodyType = m_hitter.BattleActorInfo.CharacterShowInfo.BodyType;
		m_switchList.Clear();
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorBody(bodyType));
		AudioPlayUtility.Play3DSound("CB_Combat_Down", m_hitter.soundRoot, m_switchList);
	}

	public string GetDiagnosticState()
	{
		return $"        attacker={attackerId}, firstHit={m_isFirstHit}, lastHit={m_isLastHit}, hitIndex={m_curHit}, air={m_isAir}, airSeconds={m_time}, groundedHandled={isGroundedHandled}, needDefToAtt={m_needDefToAtt}, stopTimelineLastHit={needStopTimelineLastHit}, needEndImmediately={needEndImmediately}, hitterMissing={m_hitter == null}";
	}
}

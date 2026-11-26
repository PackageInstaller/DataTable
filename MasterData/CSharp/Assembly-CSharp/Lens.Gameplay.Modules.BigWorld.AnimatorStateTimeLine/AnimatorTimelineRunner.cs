using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineRunner : IClass
{
	private EntityHandle m_entity;

	private List<IAnimatorTimelineBehavior> m_behaviors = new List<IAnimatorTimelineBehavior>(36);

	private List<AnimatorTimelineBehaviorData> m_behaviorData = new List<AnimatorTimelineBehaviorData>(36);

	private float m_remainder;

	private bool m_preStop;

	public int m_curFrame;

	public double m_normalizedTime;

	public RuntimeStateMotion state;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int CurFrame => m_curFrame;

	public double NormalizedTime => m_normalizedTime;

	public bool Running { get; private set; }

	public string stateName { get; private set; }

	public string audioGroupId { get; private set; }

	public AnimatorTimelineAudioGroupScope audioGroupScope { get; private set; }

	public void Initialize(EntityHandle entity, RuntimeAnimatorTimelineData data, string _stateName, AnimatorTimelineAudioGroupRuntimeContextSet audioGroupContexts)
	{
		m_entity = entity;
		stateName = _stateName;
		audioGroupId = data.audioGroupId;
		audioGroupScope = data.audioGroupScope;
		state = m_entity.GetEntity<AliveEntity>()?.data.animator.GetState(stateName);
		for (int i = 0; i < data.behaviorDataList.Count; i++)
		{
			AnimatorTimelineBehaviorData animatorTimelineBehaviorData = data.behaviorDataList.get_Item(i);
			IAnimatorTimelineBehavior animatorTimelineBehavior = ClassManagerExtension.Get(AnimatorTimelineUtility.GetBehaviorClass(animatorTimelineBehaviorData.behaviorType)) as IAnimatorTimelineBehavior;
			if (animatorTimelineBehavior == null)
			{
				animatorTimelineBehavior = ClassManager.Get(typeof(EmptyBehavior)) as IAnimatorTimelineBehavior;
			}
			animatorTimelineBehavior.startFrame = animatorTimelineBehaviorData.startFrame;
			animatorTimelineBehavior.isStart = false;
			animatorTimelineBehavior.endFrame = animatorTimelineBehaviorData.startFrame + animatorTimelineBehaviorData.frameCount;
			animatorTimelineBehavior.Initialize(entity, animatorTimelineBehaviorData);
			if (animatorTimelineBehavior is IAnimatorTimelineAudioGroupContext animatorTimelineAudioGroupContext)
			{
				animatorTimelineAudioGroupContext.SetAudioGroupContext(audioGroupScope, audioGroupId, audioGroupContexts);
			}
			m_behaviors.Add(animatorTimelineBehavior);
			m_behaviorData.Add(animatorTimelineBehaviorData);
		}
	}

	public void Start()
	{
		Running = true;
		m_preStop = false;
		m_curFrame = 0;
		m_normalizedTime = 0.0;
		OnStart();
	}

	private void OnStart()
	{
		bool flag = false;
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (behavior is AnimatorTimelineEmoteBehavior)
			{
				flag = true;
			}
			UpdateBehaviors(behavior);
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || flag || (entity.data.entityType != EEntityType.Pet && entity.data.entityType != EEntityType.KiBo && entity.data.entityType != EEntityType.KiBoMonster && entity.data.entityType != EEntityType.Monster && entity.data.entityType != EEntityType.NPC && entity.data.entityType != EEntityType.HomePet))
		{
			return;
		}
		KiboExpression kiboExpression = entity.model.Get<KiboExpression>();
		if (kiboExpression == null)
		{
			return;
		}
		List<AvatarEmoteConfig> avatarEmoteConfigList = BattleConfigManager.GetCharacterCommonControlConfig().avatarEmoteConfigList;
		for (int i = 0; i < avatarEmoteConfigList.Count; i++)
		{
			if (avatarEmoteConfigList.get_Item(i).stateName == stateName)
			{
				kiboExpression.SetEyeAndMouth((int)avatarEmoteConfigList.get_Item(i).emoteIndex, KiboExpression.EEmoteLayer.AnimatorLineDefault);
				kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimTimeline);
				break;
			}
		}
	}

	public void OnModelActiveChange()
	{
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (behavior is IAnimatorTimelineModelActiveChange animatorTimelineModelActiveChange)
			{
				animatorTimelineModelActiveChange.OnModelActiveChange();
			}
		}
	}

	public void Update(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo animatorStateInfo)
	{
		double num = animatorStateInfo.normalizedTime * (double)animatorStateInfo.length;
		if (double.IsNaN(num))
		{
			MJLog.LogError("time is NaN! animatorStateInfo name: {0}, animatorStateInfo.normalizedTime: {1},  animatorStateInfo.length :{2}", animatorStateInfo.name, animatorStateInfo.normalizedTime, animatorStateInfo.length);
			return;
		}
		int num2 = Mathf.FloorToInt((float)num * 60f);
		int count = m_behaviors.Count;
		int num3;
		if (m_normalizedTime > animatorStateInfo.normalizedTime)
		{
			if (!animatorStateInfo.isLooping)
			{
				return;
			}
			for (int i = 0; i < count; i++)
			{
				IAnimatorTimelineBehavior animatorTimelineBehavior = m_behaviors.get_Item(i);
				if (animatorTimelineBehavior.startFrame >= m_curFrame && Mathf.Abs(animatorTimelineBehavior.startFrame - m_curFrame) <= 1 && animatorTimelineBehavior.IsDomain(m_entity, state))
				{
					animatorTimelineBehavior.isStart = true;
					StartBehavior(animatorTimelineBehavior);
				}
			}
			m_curFrame = 0;
			m_normalizedTime = 0.0;
			num3 = num2;
			StopOnceBehaviors();
		}
		else
		{
			num3 = num2 - m_curFrame;
			m_normalizedTime = animatorStateInfo.normalizedTime;
		}
		for (int j = 0; j < num3; j++)
		{
			m_curFrame++;
			for (int k = 0; k < count; k++)
			{
				IAnimatorTimelineBehavior animatorTimelineBehavior = m_behaviors.get_Item(k);
				UpdateBehaviors(animatorTimelineBehavior);
			}
		}
	}

	public void OnReset()
	{
		Running = false;
		m_preStop = false;
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			ClassManager.Free(behavior);
		}
		m_behaviors.Clear();
		m_behaviorData.Clear();
		m_entity = null;
		audioGroupId = null;
		audioGroupScope = AnimatorTimelineAudioGroupScope.Global;
	}

	private void UpdateBehaviors(IAnimatorTimelineBehavior behavior)
	{
		if (behavior.startFrame <= m_curFrame && behavior.endFrame >= m_curFrame)
		{
			if (!m_preStop && !behavior.isStart && GetStateWeight() >= behavior.data.canStartWeight)
			{
				if (m_curFrame - behavior.startFrame > behavior.data.delayEffectFrame)
				{
					behavior.isStart = true;
				}
				if (behavior.IsDomain(m_entity, state))
				{
					behavior.isStart = true;
					StartBehavior(behavior);
				}
			}
			else if (behavior.isStart)
			{
				if (behavior.IsDomain(m_entity, state))
				{
					behavior.Update(m_curFrame);
				}
				if (behavior.data.canStopWeight > 0f && GetStateWeight() < behavior.data.canStopWeight)
				{
					behavior.isStart = false;
					behavior.End();
				}
			}
		}
		else if (behavior.isStart && !behavior.isLoop)
		{
			behavior.isStart = false;
			behavior.End();
		}
		if (behavior.isStart && behavior.isLoop && (GetStateWeight() < behavior.data.canStopWeight || !behavior.IsDomain(m_entity, state)))
		{
			behavior.isStart = false;
			behavior.End();
		}
	}

	private void StartBehavior(IAnimatorTimelineBehavior behavior)
	{
		if (behavior is IAnimatorTimelineFrameSync animatorTimelineFrameSync)
		{
			animatorTimelineFrameSync.SyncCurrentFrame(m_curFrame);
		}
		behavior.Start();
	}

	public void PreStop()
	{
		if (!Running)
		{
			return;
		}
		m_preStop = true;
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (behavior.isStart)
			{
				behavior.PreStop();
			}
		}
	}

	public void Stop()
	{
		if (!Running)
		{
			return;
		}
		Running = false;
		m_preStop = false;
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (behavior.isStart)
			{
				behavior.isStart = false;
				behavior.Stop();
			}
		}
	}

	public void StopOnceBehaviors()
	{
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (!behavior.isLoop)
			{
				if (behavior.isStart)
				{
					behavior.End();
				}
				behavior.isStart = false;
			}
		}
	}

	private float GetStateWeight()
	{
		return (state?.runtimeMotion?.weight).GetValueOrDefault();
	}

	public void Evaluate(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo animatorStateInfo)
	{
		int curFrame = Mathf.FloorToInt((float)(animatorStateInfo.normalizedTime * (double)animatorStateInfo.length) * 60f);
		m_curFrame = curFrame;
		m_normalizedTime = animatorStateInfo.normalizedTime;
		foreach (IAnimatorTimelineBehavior behavior in m_behaviors)
		{
			if (behavior is AnimatorTimelineEffectBehavior animatorTimelineEffectBehavior)
			{
				animatorTimelineEffectBehavior.evaluatingUpdate = true;
			}
			UpdateBehaviors(behavior);
			behavior.Evaluate(m_curFrame);
		}
	}
}

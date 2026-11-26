using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterAnimationMixer : PlayableBehaviour
{
	private struct ActiveAnimationData
	{
		public float baseTime;

		public float timeScale;
	}

	private enum StoryFrameState
	{
		kReturnToStart,
		kNormal,
		kSeek,
		kSeekReback
	}

	[NonSerialized]
	public DormProcessCharacterAnimationControl control;

	private List<ScriptPlayable<DormProcessCharacterAnimationAsset>> m_PlayingClips = new List<ScriptPlayable<DormProcessCharacterAnimationAsset>>();

	private Dictionary<string, ActiveAnimationData> m_ActiveAnimations = new Dictionary<string, ActiveAnimationData>();

	private HashSet<string> m_CurrentFrameKeys = new HashSet<string>();

	private List<string> m_KeysToRemove = new List<string>();

	[NonSerialized]
	private List<AnimationClip> m_OverrideClips;

	private AnimancerState m_OverrideState;

	private float m_lastSeekTime;

	private float m_curSeekTime;

	private StoryFrameState CheckFrameState(Playable playable, FrameData info)
	{
		m_lastSeekTime = m_curSeekTime;
		m_curSeekTime = (float)playable.GetTime();
		if (info.seekOccurred)
		{
			if (Mathf.Approximately(m_curSeekTime, 0f))
			{
				return StoryFrameState.kReturnToStart;
			}
			if (m_curSeekTime > m_lastSeekTime)
			{
				return StoryFrameState.kSeek;
			}
			return StoryFrameState.kSeekReback;
		}
		return StoryFrameState.kNormal;
	}

	private void AddPlayingClip(ScriptPlayable<DormProcessCharacterAnimationAsset> clip)
	{
		if (m_PlayingClips.Contains(clip))
		{
			DormProcessLog.LogError("可播放clip中已包含clip:" + clip.GetBehaviour().clips.get_Item(0)?.name);
		}
		else
		{
			m_PlayingClips.Add(clip);
		}
	}

	private void TryFindOverrideClip(Playable playable)
	{
		bool flag = false;
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			Playable input = playable.GetInput(i);
			if (!input.IsValid() || !(input.GetPlayableType() != typeof(DormProcessCharacterAnimationAsset)))
			{
				continue;
			}
			input.SetDone(value: true);
			playable.DisconnectInput(i);
			Playable playable2 = input;
			while (playable2.IsValid() && playable2.GetInputCount() > 0)
			{
				playable2 = playable2.GetInput(playable2.GetInputCount() - 1);
				if (playable2.GetPlayableType() == typeof(AnimationClipPlayable))
				{
					break;
				}
			}
			if (!(playable2.GetPlayableType() == typeof(AnimationClipPlayable)))
			{
				continue;
			}
			AnimationClip animationClip = ((AnimationClipPlayable)playable2).GetAnimationClip();
			if (animationClip != null)
			{
				if (!flag)
				{
					flag = true;
					m_OverrideClips?.Clear();
				}
				if (m_OverrideClips == null)
				{
					m_OverrideClips = new List<AnimationClip>();
				}
				m_OverrideClips.Add(animationClip);
			}
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		m_OverrideClips?.Clear();
		m_OverrideClips = null;
		if (m_OverrideState != null)
		{
			m_OverrideState = null;
		}
	}

	public override void OnGraphStart(Playable playable)
	{
		if (control == null || control.PlayableAnimancer == null)
		{
			return;
		}
		TryFindOverrideClip(playable);
		if (m_OverrideClips != null && m_OverrideClips.Count > 0)
		{
			control.PlayFade(m_OverrideClips, 0.25f, 0f, 1f, 0, 1f, 1);
			string key = DormProcessMultiClipTransition.GetKey(m_OverrideClips);
			if (!control.PlayableAnimancer.States.TryGet(key, out m_OverrideState))
			{
				m_OverrideState = null;
			}
		}
		else
		{
			control.PlayFadeOut(1, Application.isPlaying ? 0.25f : 0f);
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		m_PlayingClips.Clear();
		if (control != null && control.PlayableAnimancer != null)
		{
			AnimancerComponent playableAnimancer = control.PlayableAnimancer;
			foreach (KeyValuePair<string, ActiveAnimationData> activeAnimation in m_ActiveAnimations)
			{
				if (playableAnimancer.States.TryGet(activeAnimation.Key, out var state))
				{
					state.Speed = activeAnimation.Value.timeScale;
				}
			}
		}
		m_ActiveAnimations.Clear();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!(control == null) && !(control.PlayableAnimancer == null) && m_OverrideState != null)
		{
			AnimancerUtilities.IsValid(m_OverrideState);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			OnRuntimeProcessFrame(playable, info, playerData);
		}
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (control == null)
		{
			return;
		}
		double time = playable.GetTime();
		int inputCount = playable.GetInputCount();
		AnimancerComponent playableAnimancer = control.PlayableAnimancer;
		if (playableAnimancer == null)
		{
			return;
		}
		m_CurrentFrameKeys.Clear();
		for (int i = 0; i < inputCount; i++)
		{
			DormProcessCharacterAnimationAsset validInput = GetValidInput(playable, i, time, out var _);
			if (validInput != null)
			{
				string key = DormProcessMultiClipTransition.GetKey(validInput.clips);
				m_CurrentFrameKeys.Add(key);
				ProcessAnimationInput(playableAnimancer, validInput, key, time);
			}
		}
		CleanupInactiveAnimations(playableAnimancer);
	}

	private void ProcessAnimationInput(AnimancerComponent animancer, DormProcessCharacterAnimationAsset input, string key, double currentTime)
	{
		float endTimeNormalized = CalcEndTimeNormalized(input);
		float num = (float)(currentTime - input.clip.start + input.clip.clipIn) * (float)input.clip.timeScale;
		float num2 = 0f;
		bool flag = !m_ActiveAnimations.TryGetValue(key, out var _);
		float num3 = num + num2;
		if (flag)
		{
			float fadeTime = 0f;
			if (input.IsEnableIdleFadeToAnimation)
			{
				float num4 = (float)input.clip.mixInDuration;
				fadeTime = (Mathf.Approximately(num4, 0f) ? 0.25f : num4);
			}
			m_ActiveAnimations.set_Item(key, new ActiveAnimationData
			{
				baseTime = num2,
				timeScale = (float)input.clip.timeScale
			});
			float startTimeNormalized = num3 / input.MaxDurationWithTimeScale;
			control.PlayFade(input.clips, fadeTime, startTimeNormalized, endTimeNormalized, input.clip.GetHashCode(), 0f);
			control.SetRootMotion(input.IsEnableRootMotion);
		}
		if (animancer.States.TryGet(key, out var state))
		{
			state.Speed = 0f;
			state.Time = num3;
		}
	}

	private void CleanupInactiveAnimations(AnimancerComponent animancer)
	{
		m_KeysToRemove.Clear();
		foreach (KeyValuePair<string, ActiveAnimationData> activeAnimation in m_ActiveAnimations)
		{
			if (!m_CurrentFrameKeys.Contains(activeAnimation.Key))
			{
				m_KeysToRemove.Add(activeAnimation.Key);
			}
		}
		int i = 0;
		for (int count = m_KeysToRemove.Count; i < count; i++)
		{
			string key = m_KeysToRemove.get_Item(i);
			if (animancer.States.TryGet(key, out var state))
			{
				state.Speed = m_ActiveAnimations.get_Item(key).timeScale;
			}
			m_ActiveAnimations.Remove(key);
		}
	}

	private DormProcessCharacterAnimationAsset GetValidInput(Playable playable, int index, double currentTime, out float inputWeight)
	{
		inputWeight = 0f;
		Playable input = playable.GetInput(index);
		if (!input.IsValid())
		{
			return null;
		}
		if (input.GetPlayableType() != typeof(DormProcessCharacterAnimationAsset))
		{
			return null;
		}
		inputWeight = playable.GetInputWeight(index);
		if (Mathf.Approximately(inputWeight, 0f))
		{
			return null;
		}
		DormProcessCharacterAnimationAsset behaviour = ((ScriptPlayable<DormProcessCharacterAnimationAsset>)input).GetBehaviour();
		if (behaviour == null || behaviour.clip == null)
		{
			return null;
		}
		if (currentTime >= behaviour.clip.end)
		{
			return null;
		}
		return behaviour;
	}

	private float CalcEndTimeNormalized(DormProcessCharacterAnimationAsset input)
	{
		if (!input.IsEnableLoopMotionRightCut)
		{
			return 1f;
		}
		float num = input.MaxDurationWithTimeScale - (float)input.clip.clipIn;
		if (num <= 0f)
		{
			return 1f;
		}
		return Mathf.Min(1f, (float)input.clip.duration / num);
	}

	private static bool HasLoopingClip(IList<AnimationClip> clips)
	{
		int i = 0;
		for (int count = clips.Count; i < count; i++)
		{
			if (clips.get_Item(i) != null && clips.get_Item(i).isLooping)
			{
				return true;
			}
		}
		return false;
	}

	private float CalcNormalizedTime(double currentTime, DormProcessCharacterAnimationAsset input)
	{
		float num = (float)(currentTime - input.clip.start + input.clip.clipIn) / input.MaxDurationWithTimeScale;
		float num2 = CalcEndTimeNormalized(input);
		if (HasLoopingClip(input.clips) && num > num2)
		{
			num %= num2;
		}
		return Mathf.Clamp(num, 0f, num2);
	}
}

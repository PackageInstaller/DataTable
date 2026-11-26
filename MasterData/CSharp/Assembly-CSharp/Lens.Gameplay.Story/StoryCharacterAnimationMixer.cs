using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Animancer;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryCharacterAnimationMixer : PlayableBehaviour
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
	public StoryCharacterAnimationControl control;

	private List<ScriptPlayable<StoryCharacterAnimationAsset>> m_PlayingClips = new List<ScriptPlayable<StoryCharacterAnimationAsset>>();

	private Dictionary<string, ActiveAnimationData> m_ActiveAnimations = new Dictionary<string, ActiveAnimationData>();

	private HashSet<string> m_CurrentFrameKeys = new HashSet<string>();

	private HashSet<string> m_LastFrameKeys = new HashSet<string>();

	private List<string> m_KeysToRemove = new List<string>();

	private float m_lastSeekTime;

	private float m_curSeekTime;

	private HashSet<string> m_LastFrameActiveClips = new HashSet<string>();

	private HashSet<string> m_CurrentFrameActiveClips = new HashSet<string>();

	private bool m_HasClipChanged;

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

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
	}

	public override void OnGraphStart(Playable playable)
	{
		if (!(control == null) && !(control.PlayableAnimancer == null))
		{
			m_LastFrameActiveClips.Clear();
			m_CurrentFrameActiveClips.Clear();
			m_LastFrameKeys.Clear();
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
		m_LastFrameActiveClips.Clear();
		m_CurrentFrameActiveClips.Clear();
		m_LastFrameKeys.Clear();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!(control == null) && !(control.PlayableAnimancer == null))
		{
			m_LastFrameActiveClips.Clear();
			m_CurrentFrameActiveClips.Clear();
			m_LastFrameKeys.Clear();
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
		HashSet<string> currentFrameKeys = m_CurrentFrameKeys;
		HashSet<string> lastFrameKeys = m_LastFrameKeys;
		m_LastFrameKeys = currentFrameKeys;
		m_CurrentFrameKeys = lastFrameKeys;
		m_CurrentFrameKeys.Clear();
		bool flag = false;
		for (int i = 0; i < inputCount; i++)
		{
			StoryCharacterAnimationAsset validInput = GetValidInput(playable, i, time, out var _);
			if (validInput != null)
			{
				List<AnimationClip> list = AzurCollectionPool<List<AnimationClip>, AnimationClip>.Get();
				GetPlayClips(validInput, list);
				string key = StoryMultiClipTransition.GetKey(list);
				AzurCollectionPool<List<AnimationClip>, AnimationClip>.Release(list);
				m_CurrentFrameKeys.Add(key);
				if (validInput.IsResetRootMotionTransform && !m_LastFrameKeys.Contains(key))
				{
					flag = true;
				}
				ProcessAnimationInput(playableAnimancer, validInput, key, time);
			}
		}
		CleanupInactiveAnimations(playableAnimancer);
		if (flag)
		{
			control.ResetRootMotionTransform();
		}
	}

	private void ProcessAnimationInput(AnimancerComponent animancer, StoryCharacterAnimationAsset input, string key, double currentTime)
	{
		float endTimeNormalized = CalcEndTimeNormalized(input);
		float num = (float)(currentTime - input.clip.start + input.clip.clipIn) * (float)input.clip.timeScale;
		float num2 = 0f;
		bool flag = !m_ActiveAnimations.TryGetValue(key, out var value);
		if (flag)
		{
			if (animancer.States.TryGet(key, out var state) && state.IsPlaying)
			{
				num2 = state.Time;
			}
		}
		else
		{
			num2 = value.baseTime;
		}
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
			List<AnimationClip> list = AzurCollectionPool<List<AnimationClip>, AnimationClip>.Get();
			GetPlayClips(input, list);
			float startTimeNormalized = num3 / input.MaxDurationWithTimeScale;
			control.PlayFade(list, fadeTime, startTimeNormalized, endTimeNormalized, input.clip.GetHashCode(), 0f);
			control.SetRootMotion(input.IsEnableRootMotion);
			AzurCollectionPool<List<AnimationClip>, AnimationClip>.Release(list);
		}
		if (animancer.States.TryGet(key, out var state2))
		{
			state2.Speed = 0f;
			state2.Time = num3;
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

	private StoryCharacterAnimationAsset GetValidInput(Playable playable, int index, double currentTime, out float inputWeight)
	{
		inputWeight = 0f;
		Playable input = playable.GetInput(index);
		if (!input.IsValid())
		{
			return null;
		}
		if (input.GetPlayableType() != typeof(StoryCharacterAnimationAsset))
		{
			return null;
		}
		inputWeight = playable.GetInputWeight(index);
		if (Mathf.Approximately(inputWeight, 0f))
		{
			return null;
		}
		StoryCharacterAnimationAsset behaviour = ((ScriptPlayable<StoryCharacterAnimationAsset>)input).GetBehaviour();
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

	private float CalcEndTimeNormalized(StoryCharacterAnimationAsset input)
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

	private void GetPlayClips(StoryCharacterAnimationAsset input, List<AnimationClip> playClips)
	{
		AnimationClip animationClip = null;
		if (control != null && control.CharacterActor != null && input != null && input.clip != null && input.clip.asset is StoryCharacterAnimationClip storyCharacterAnimationClip)
		{
			if (control.CharacterActor.isMainPlayer)
			{
				if (storyCharacterAnimationClip.relationExpressionClipFace != null && storyCharacterAnimationClip.relationExpressionClipFace.config.clip != null)
				{
					animationClip = storyCharacterAnimationClip.relationExpressionClipFace.config.clip;
					if (Application.isPlaying && AzurWorld.StoryMgr?.Section != null)
					{
						animationClip = StoryRuntimeHelper.GetAniClip(AzurWorld.StoryMgr.Section.isMale, "1", animationClip.name, StoryRuntimeHelper.AniType.Face);
					}
				}
			}
			else if (storyCharacterAnimationClip.relationExpressionClipHead != null && storyCharacterAnimationClip.relationExpressionClipHead.config.clip != null)
			{
				animationClip = storyCharacterAnimationClip.relationExpressionClipHead.config.clip;
			}
		}
		playClips.Clear();
		playClips.AddRange(input.clips);
		if (animationClip != null)
		{
			playClips.Add(animationClip);
		}
	}
}

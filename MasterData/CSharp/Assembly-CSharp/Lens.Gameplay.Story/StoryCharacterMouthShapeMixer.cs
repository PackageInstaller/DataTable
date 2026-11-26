using System.Collections.Generic;
using Lens.Framework.Animancer;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryCharacterMouthShapeMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	private struct ActiveMouthAnimationData
	{
		public AnimationClip clip;

		public float timeScale;
	}

	public StoryCharacterAnimationControl control;

	private Dictionary<StoryCharacterMouthShapeAsset, bool> m_dicIsPlay = new Dictionary<StoryCharacterMouthShapeAsset, bool>();

	private PlayableBehaviour m_CurInput;

	private PlayableDirector m_Director;

	private Dictionary<int, ActiveMouthAnimationData> m_ActiveMouthAnimations = new Dictionary<int, ActiveMouthAnimationData>();

	private HashSet<int> m_CurrentFrameKeys = new HashSet<int>();

	private List<int> m_KeysToRemove = new List<int>();

	private StoryCharacterAnimationControl.BlendShapeSource MouthShapeSource => StoryCharacterAnimationControl.BlendShapeSource.MouthShape;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		CheckAndStopAnimatorMouthLayer();
		m_dicIsPlay.Clear();
		m_ActiveMouthAnimations.Clear();
		m_CurInput = null;
		m_Director = null;
		control?.ReleaseAllBlendShapeBySource(StoryCharacterAnimationControl.BlendShapeSource.MouthShape);
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_dicIsPlay.Clear();
		m_ActiveMouthAnimations.Clear();
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_dicIsPlay.Clear();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (control == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		double time = playable.GetTime();
		AnimancerComponent playableAnimancer = control.PlayableAnimancer;
		bool flag = false;
		m_CurrentFrameKeys.Clear();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			if (Mathf.Approximately(inputWeight, 0f))
			{
				continue;
			}
			flag = true;
			StoryCharacterMouthShapeAsset behaviour = ((ScriptPlayable<StoryCharacterMouthShapeAsset>)playable.GetInput(i)).GetBehaviour();
			if (Mathf.Approximately(inputWeight, 1f))
			{
				m_CurInput = behaviour;
				if (behaviour.IsOverrideClip)
				{
					UpdateBsShapeValue(behaviour);
					if (!m_dicIsPlay.ContainsKey(behaviour))
					{
						m_dicIsPlay.Add(behaviour, value: true);
					}
				}
				else if (!(behaviour.clip == null))
				{
					int hashCode = behaviour.clip.GetHashCode();
					m_CurrentFrameKeys.Add(hashCode);
					TimelineClip timelineClip = behaviour.timelineClip;
					float num = ((timelineClip != null) ? ((float)timelineClip.clipIn) : 0f);
					double num2 = timelineClip?.start ?? 0.0;
					float timeScale = ((timelineClip != null) ? ((float)timelineClip.timeScale) : 1f);
					float num3 = (float)(time - num2 + (double)num) / behaviour.clip.length;
					if (behaviour.clip.isLooping && num3 > 1f)
					{
						num3 %= 1f;
					}
					num3 = Mathf.Clamp01(num3);
					if (!m_ActiveMouthAnimations.ContainsKey(hashCode))
					{
						StartMouthShapeAnimation();
						control.AddAdditiveClipToPlay(behaviour.clip, 10, -1f, num3);
						m_ActiveMouthAnimations.set_Item(hashCode, new ActiveMouthAnimationData
						{
							clip = behaviour.clip,
							timeScale = timeScale
						});
						m_dicIsPlay.set_Item(behaviour, true);
					}
					if (playableAnimancer != null && playableAnimancer.States.TryGet(behaviour.clip, out var state))
					{
						state.Speed = 0f;
						state.NormalizedTime = num3;
					}
				}
			}
			else if (m_dicIsPlay.ContainsKey(behaviour) && behaviour.IsOverrideClip)
			{
				m_CurInput = null;
			}
		}
		m_KeysToRemove.Clear();
		foreach (KeyValuePair<int, ActiveMouthAnimationData> activeMouthAnimation in m_ActiveMouthAnimations)
		{
			if (!m_CurrentFrameKeys.Contains(activeMouthAnimation.Key))
			{
				m_KeysToRemove.Add(activeMouthAnimation.Key);
			}
		}
		int j = 0;
		for (int count = m_KeysToRemove.Count; j < count; j++)
		{
			int key = m_KeysToRemove.get_Item(j);
			ActiveMouthAnimationData activeMouthAnimationData = m_ActiveMouthAnimations.get_Item(key);
			if (playableAnimancer != null && playableAnimancer.States.TryGet(activeMouthAnimationData.clip, out var state2))
			{
				state2.Speed = activeMouthAnimationData.timeScale;
			}
			m_ActiveMouthAnimations.Remove(key);
			EndMouthShapeAnimation();
		}
		if (!flag)
		{
			CheckAndStopAnimatorMouthLayer();
			m_dicIsPlay.Clear();
			m_ActiveMouthAnimations.Clear();
			m_CurInput = null;
		}
	}

	private void UpdateBsShapeValue(PlayableBehaviour info)
	{
		if (!(control == null) && info != null)
		{
			StoryCharacterMouthShapeAsset storyCharacterMouthShapeAsset = info as StoryCharacterMouthShapeAsset;
			StoryCharacterAnimationControl.BlendShapeSource source = StoryCharacterAnimationControl.BlendShapeSource.MouthShape;
			if (storyCharacterMouthShapeAsset.isChangeEyebrow_anger)
			{
				control.SetBlendShapeValueWithSource("eyebrow_anger", storyCharacterMouthShapeAsset.eyebrow_anger, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyebrow_happy)
			{
				control.SetBlendShapeValueWithSource("eyebrow_happy", storyCharacterMouthShapeAsset.eyebrow_happy, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyebrow_sad)
			{
				control.SetBlendShapeValueWithSource("eyebrow_sad", storyCharacterMouthShapeAsset.eyebrow_sad, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyebrow_level)
			{
				control.SetBlendShapeValueWithSource("eyebrow_level", storyCharacterMouthShapeAsset.eyebrow_level, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_close_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_close_l", storyCharacterMouthShapeAsset.eyelash_close_l, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_close_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_close_r", storyCharacterMouthShapeAsset.eyelash_close_r, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_none_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_none_l", storyCharacterMouthShapeAsset.eyelash_none_l, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_none_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_none_r", storyCharacterMouthShapeAsset.eyelash_none_r, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_wink_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_wink_l", storyCharacterMouthShapeAsset.eyelash_wink_l, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_wink_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_wink_r", storyCharacterMouthShapeAsset.eyelash_wink_r, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_up_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_up_l", storyCharacterMouthShapeAsset.eyelash_up_l, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_up_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_up_r", storyCharacterMouthShapeAsset.eyelash_up_r, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_down_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_down_l", storyCharacterMouthShapeAsset.eyelash_down_l, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_down_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_down_r", storyCharacterMouthShapeAsset.eyelash_down_r, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_anger)
			{
				control.SetBlendShapeValueWithSource("eyelash_anger", storyCharacterMouthShapeAsset.eyelash_anger, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeEyelash_squint)
			{
				control.SetBlendShapeValueWithSource("eyelash_squint", storyCharacterMouthShapeAsset.eyelash_squint, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_a)
			{
				control.SetBlendShapeValueWithSource("mouth_a", storyCharacterMouthShapeAsset.mouth_a, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_big)
			{
				control.SetBlendShapeValueWithSource("mouth_big", storyCharacterMouthShapeAsset.mouth_big, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_none)
			{
				control.SetBlendShapeValueWithSource("mouth_none", storyCharacterMouthShapeAsset.mouth_none, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_o)
			{
				control.SetBlendShapeValueWithSource("mouth_o", storyCharacterMouthShapeAsset.mouth_o, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_i)
			{
				control.SetBlendShapeValueWithSource("mouth_i", storyCharacterMouthShapeAsset.mouth_i, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_sad)
			{
				control.SetBlendShapeValueWithSource("mouth_sad", storyCharacterMouthShapeAsset.mouth_sad, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_happy)
			{
				control.SetBlendShapeValueWithSource("mouth_happy", storyCharacterMouthShapeAsset.mouth_happy, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_smile)
			{
				control.SetBlendShapeValueWithSource("mouth_smile", storyCharacterMouthShapeAsset.mouth_smile, source);
			}
			if (storyCharacterMouthShapeAsset.isChangeMouth_amaze)
			{
				control.SetBlendShapeValueWithSource("mouth_amaze", storyCharacterMouthShapeAsset.mouth_amaze, source);
			}
		}
	}

	void IStoryFragmentLifecycle.OnFragmentPreEnd(StoryFragment fragment)
	{
		if (m_Director == null || control == null || !m_Director.playableGraph.IsValid() || !(m_CurInput is StoryCharacterMouthShapeAsset { timelineClip: not null } storyCharacterMouthShapeAsset))
		{
			return;
		}
		double start = storyCharacterMouthShapeAsset.timelineClip.start;
		double end = storyCharacterMouthShapeAsset.timelineClip.end;
		double time = m_Director.time;
		if (time < start || time >= end)
		{
			return;
		}
		if (storyCharacterMouthShapeAsset.IsOverrideClip && storyCharacterMouthShapeAsset.timelineClip.curves != null)
		{
			StoryCharacterMouthShapeAsset info = TimelineUtility.SeekTimelineCurves(storyCharacterMouthShapeAsset.timelineClip.curves, storyCharacterMouthShapeAsset, storyCharacterMouthShapeAsset.timelineClip.duration);
			UpdateBsShapeValue(info);
		}
		else
		{
			if (storyCharacterMouthShapeAsset.IsOverrideClip)
			{
				return;
			}
			AnimancerComponent playableAnimancer = control.PlayableAnimancer;
			int num = 10;
			if (playableAnimancer != null && num < playableAnimancer.Layers.Count)
			{
				AnimancerState currentState = playableAnimancer.Layers.get_Item(num).CurrentState;
				if (currentState != null && currentState.Clip != null)
				{
					currentState.Speed = 0f;
					currentState.NormalizedTime = 1f;
					playableAnimancer.Evaluate();
				}
			}
		}
	}

	private void CheckAndStopAnimatorMouthLayer()
	{
		if (control == null)
		{
			return;
		}
		bool flag = false;
		foreach (StoryCharacterMouthShapeAsset key in m_dicIsPlay.Keys)
		{
			if (!key.IsOverrideClip)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			EndMouthShapeAnimation();
			control.DestroyAllStates(10);
		}
	}

	private float GetEasyDuration(bool isIn)
	{
		if (!(m_CurInput is StoryCharacterMouthShapeAsset storyCharacterMouthShapeAsset))
		{
			return 0f;
		}
		float num = (isIn ? storyCharacterMouthShapeAsset.easyInDuration : storyCharacterMouthShapeAsset.easyOutDuration);
		if (!(num > 0f))
		{
			return 0f;
		}
		return num;
	}

	private void StartMouthShapeAnimation()
	{
		if (!(control == null) && m_CurInput is StoryCharacterMouthShapeAsset storyCharacterMouthShapeAsset)
		{
			StoryCharacterAnimationControl.BlendShapeSource mouthShapeSource = MouthShapeSource;
			control.SetBlendShapeValueWithSource("mouth_big", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_sad", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_happy", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_smile", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_amaze", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_anger", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			bool ignoreMinValue = storyCharacterMouthShapeAsset.animAioType == 0;
			float easyDuration = GetEasyDuration(isIn: true);
			control.SetBlendShapeValueWithSource("mouth_daily", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.BlendTimeDefault, ignoreMinValue, easyDuration);
			control.SetBlendShapeValueWithSource("mouth_a", -1f, mouthShapeSource);
			control.SetBlendShapeValueWithSource("mouth_i", -1f, mouthShapeSource);
			control.SetBlendShapeValueWithSource("mouth_o", -1f, mouthShapeSource);
		}
	}

	private void EndMouthShapeAnimation()
	{
		if (!(control == null))
		{
			StoryCharacterAnimationControl.BlendShapeSource mouthShapeSource = MouthShapeSource;
			float easyDuration = GetEasyDuration(isIn: false);
			control.ReleaseBlendShapeSource("mouth_daily", mouthShapeSource, easyDuration);
			control.ReleaseAllBlendShapeBySource(mouthShapeSource);
		}
	}
}

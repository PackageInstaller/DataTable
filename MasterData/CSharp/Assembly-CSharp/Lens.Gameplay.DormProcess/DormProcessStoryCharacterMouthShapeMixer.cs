using System.Collections.Generic;
using Lens.Framework.Animancer;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessStoryCharacterMouthShapeMixer : PlayableBehaviour, IDormProcessFragmentLifeCycle
{
	private struct ActiveMouthAnimationData
	{
		public AnimationClip clip;

		public float timeScale;
	}

	public DormProcessCharacterAnimationControl control;

	private Dictionary<DormProcessCharacterMouthShapeAsset, bool> m_dicIsPlay = new Dictionary<DormProcessCharacterMouthShapeAsset, bool>();

	private PlayableBehaviour m_CurInput;

	private PlayableDirector m_Director;

	private Dictionary<int, ActiveMouthAnimationData> m_ActiveMouthAnimations = new Dictionary<int, ActiveMouthAnimationData>();

	private HashSet<int> m_CurrentFrameKeys = new HashSet<int>();

	private List<int> m_KeysToRemove = new List<int>();

	private DormProcessCharacterAnimationControl.BlendShapeSource MouthShapeSource => DormProcessCharacterAnimationControl.BlendShapeSource.MouthShape;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		CheckAndStopAnimatorMouthLayer();
		m_dicIsPlay.Clear();
		m_ActiveMouthAnimations.Clear();
		m_CurInput = null;
		m_Director = null;
		control?.ReleaseAllBlendShapeBySource(DormProcessCharacterAnimationControl.BlendShapeSource.MouthShape);
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_dicIsPlay.Clear();
		m_ActiveMouthAnimations.Clear();
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		AzurWorld.DormProcessMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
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
			DormProcessCharacterMouthShapeAsset behaviour = ((ScriptPlayable<DormProcessCharacterMouthShapeAsset>)playable.GetInput(i)).GetBehaviour();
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
			DormProcessCharacterMouthShapeAsset dormProcessCharacterMouthShapeAsset = info as DormProcessCharacterMouthShapeAsset;
			DormProcessCharacterAnimationControl.BlendShapeSource source = DormProcessCharacterAnimationControl.BlendShapeSource.MouthShape;
			if (dormProcessCharacterMouthShapeAsset.isChangeEyebrow_anger)
			{
				control.SetBlendShapeValueWithSource("eyebrow_anger", dormProcessCharacterMouthShapeAsset.eyebrow_anger, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyebrow_happy)
			{
				control.SetBlendShapeValueWithSource("eyebrow_happy", dormProcessCharacterMouthShapeAsset.eyebrow_happy, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyebrow_sad)
			{
				control.SetBlendShapeValueWithSource("eyebrow_sad", dormProcessCharacterMouthShapeAsset.eyebrow_sad, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyebrow_level)
			{
				control.SetBlendShapeValueWithSource("eyebrow_level", dormProcessCharacterMouthShapeAsset.eyebrow_level, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_close_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_close_l", dormProcessCharacterMouthShapeAsset.eyelash_close_l, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_close_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_close_r", dormProcessCharacterMouthShapeAsset.eyelash_close_r, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_none_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_none_l", dormProcessCharacterMouthShapeAsset.eyelash_none_l, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_none_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_none_r", dormProcessCharacterMouthShapeAsset.eyelash_none_r, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_wink_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_wink_l", dormProcessCharacterMouthShapeAsset.eyelash_wink_l, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_wink_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_wink_r", dormProcessCharacterMouthShapeAsset.eyelash_wink_r, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_up_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_up_l", dormProcessCharacterMouthShapeAsset.eyelash_up_l, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_up_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_up_r", dormProcessCharacterMouthShapeAsset.eyelash_up_r, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_down_l)
			{
				control.SetBlendShapeValueWithSource("eyelash_down_l", dormProcessCharacterMouthShapeAsset.eyelash_down_l, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_down_r)
			{
				control.SetBlendShapeValueWithSource("eyelash_down_r", dormProcessCharacterMouthShapeAsset.eyelash_down_r, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_anger)
			{
				control.SetBlendShapeValueWithSource("eyelash_anger", dormProcessCharacterMouthShapeAsset.eyelash_anger, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeEyelash_squint)
			{
				control.SetBlendShapeValueWithSource("eyelash_squint", dormProcessCharacterMouthShapeAsset.eyelash_squint, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_a)
			{
				control.SetBlendShapeValueWithSource("mouth_a", dormProcessCharacterMouthShapeAsset.mouth_a, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_big)
			{
				control.SetBlendShapeValueWithSource("mouth_big", dormProcessCharacterMouthShapeAsset.mouth_big, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_none)
			{
				control.SetBlendShapeValueWithSource("mouth_none", dormProcessCharacterMouthShapeAsset.mouth_none, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_o)
			{
				control.SetBlendShapeValueWithSource("mouth_o", dormProcessCharacterMouthShapeAsset.mouth_o, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_i)
			{
				control.SetBlendShapeValueWithSource("mouth_i", dormProcessCharacterMouthShapeAsset.mouth_i, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_sad)
			{
				control.SetBlendShapeValueWithSource("mouth_sad", dormProcessCharacterMouthShapeAsset.mouth_sad, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_happy)
			{
				control.SetBlendShapeValueWithSource("mouth_happy", dormProcessCharacterMouthShapeAsset.mouth_happy, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_smile)
			{
				control.SetBlendShapeValueWithSource("mouth_smile", dormProcessCharacterMouthShapeAsset.mouth_smile, source);
			}
			if (dormProcessCharacterMouthShapeAsset.isChangeMouth_amaze)
			{
				control.SetBlendShapeValueWithSource("mouth_amaze", dormProcessCharacterMouthShapeAsset.mouth_amaze, source);
			}
		}
	}

	void IDormProcessFragmentLifeCycle.OnFragmentPreEnd(DormProcessFragment fragment)
	{
		if (m_Director == null || control == null || !m_Director.playableGraph.IsValid() || !(m_CurInput is DormProcessCharacterMouthShapeAsset { timelineClip: not null } dormProcessCharacterMouthShapeAsset))
		{
			return;
		}
		double start = dormProcessCharacterMouthShapeAsset.timelineClip.start;
		double end = dormProcessCharacterMouthShapeAsset.timelineClip.end;
		double time = m_Director.time;
		if (time < start || time >= end)
		{
			return;
		}
		if (dormProcessCharacterMouthShapeAsset.IsOverrideClip && dormProcessCharacterMouthShapeAsset.timelineClip.curves != null)
		{
			DormProcessCharacterMouthShapeAsset info = TimelineUtility.SeekTimelineCurves(dormProcessCharacterMouthShapeAsset.timelineClip.curves, dormProcessCharacterMouthShapeAsset, dormProcessCharacterMouthShapeAsset.timelineClip.duration);
			UpdateBsShapeValue(info);
		}
		else
		{
			if (dormProcessCharacterMouthShapeAsset.IsOverrideClip)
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
		foreach (DormProcessCharacterMouthShapeAsset key in m_dicIsPlay.Keys)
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
		if (!(m_CurInput is DormProcessCharacterMouthShapeAsset dormProcessCharacterMouthShapeAsset))
		{
			return 0f;
		}
		float num = (isIn ? dormProcessCharacterMouthShapeAsset.easyInDuration : dormProcessCharacterMouthShapeAsset.easyOutDuration);
		if (!(num > 0f))
		{
			return 0f;
		}
		return num;
	}

	private void StartMouthShapeAnimation()
	{
		if (!(control == null) && m_CurInput is DormProcessCharacterMouthShapeAsset dormProcessCharacterMouthShapeAsset)
		{
			DormProcessCharacterAnimationControl.BlendShapeSource mouthShapeSource = MouthShapeSource;
			control.SetBlendShapeValueWithSource("mouth_big", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_sad", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_happy", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_smile", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_amaze", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			control.SetBlendShapeValueWithSource("mouth_anger", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeSlowly);
			bool ignoreMinValue = dormProcessCharacterMouthShapeAsset.animAioType == 0;
			float easyDuration = GetEasyDuration(isIn: true);
			control.SetBlendShapeValueWithSource("mouth_daily", 0f, mouthShapeSource, autoReset: false, forcedCrossFade: false, DormProcessCharacterAnimationControl.EBlendType.BlendTimeDefault, ignoreMinValue, easyDuration);
			control.SetBlendShapeValueWithSource("mouth_a", -1f, mouthShapeSource);
			control.SetBlendShapeValueWithSource("mouth_i", -1f, mouthShapeSource);
			control.SetBlendShapeValueWithSource("mouth_o", -1f, mouthShapeSource);
		}
	}

	private void EndMouthShapeAnimation()
	{
		if (!(control == null))
		{
			DormProcessCharacterAnimationControl.BlendShapeSource mouthShapeSource = MouthShapeSource;
			float easyDuration = GetEasyDuration(isIn: false);
			control.ReleaseBlendShapeSource("mouth_daily", mouthShapeSource, easyDuration);
			control.ReleaseAllBlendShapeBySource(mouthShapeSource);
		}
	}
}

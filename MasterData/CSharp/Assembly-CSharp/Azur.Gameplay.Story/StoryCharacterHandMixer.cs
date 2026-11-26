using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Lens.Framework.Animancer;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

public class StoryCharacterHandMixer : PlayableBehaviour
{
	public StoryCharacterAnimationControl control;

	public const float FORCE_SET_WEIGHT_TOLERANCE = 0.1f;

	private Dictionary<StoryCharacterHandAsset, AnimancerState> m_PlayingStateDic = new Dictionary<StoryCharacterHandAsset, AnimancerState>();

	private bool m_IsInit;

	private StringBuilder m_Builder;

	private static readonly int m_BothLayerIndex = 13;

	private static readonly int m_LeftLayerIndex = 14;

	private static readonly int m_RightLayerIndex = 15;

	public override void OnGraphStop(Playable playable)
	{
		StopAllPlayingClips();
		Dispose();
	}

	public override void OnGraphStart(Playable playable)
	{
		if ((bool)control)
		{
			Init();
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if ((bool)control)
		{
			Init();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		StopAllPlayingClips();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!control)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0 || !control.PlayableAnimancer)
		{
			return;
		}
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			StoryCharacterHandAsset behaviour = ((ScriptPlayable<StoryCharacterHandAsset>)playable.GetInput(i)).GetBehaviour();
			if (!behaviour.clip)
			{
				if (m_PlayingStateDic.ContainsKey(behaviour))
				{
					MJLog.LogError("角色手部动画发现一个播放中但AnimationClip为空的剧情手部动画clip!{0},将移除该手部动画", behaviour, ELogModule.Story);
					m_PlayingStateDic.Remove(behaviour);
				}
				continue;
			}
			int num = -1;
			if (behaviour.playOnLeftHand && behaviour.playOnRightHand)
			{
				num = m_BothLayerIndex;
			}
			else if (behaviour.playOnLeftHand)
			{
				num = m_LeftLayerIndex;
			}
			else if (behaviour.playOnRightHand)
			{
				num = m_RightLayerIndex;
			}
			if (Mathf.Approximately(inputWeight, 0f))
			{
				if (m_PlayingStateDic.TryGetValue(behaviour, out var value))
				{
					if (value.TargetWeight == 0f)
					{
						m_PlayingStateDic.Remove(behaviour);
					}
					else
					{
						value.Stop();
					}
				}
				continue;
			}
			if (!m_PlayingStateDic.TryGetValue(behaviour, out var value2))
			{
				if (num > 0)
				{
					value2 = control.AddAdditiveClipToPlay(behaviour.clip, num, info.deltaTime / inputWeight);
					m_PlayingStateDic.Add(behaviour, value2);
				}
				continue;
			}
			if (Mathf.Abs(value2.Weight - inputWeight) > 0.1f)
			{
				if (inputWeight > value2.Weight)
				{
					value2.Weight = inputWeight;
				}
				else if (value2.TargetWeight != 0f)
				{
					value2.StartFade(0f, info.deltaTime / Mathf.Abs(value2.Weight - inputWeight));
				}
			}
			if (value2.Layer.Index != num && value2.TargetWeight > 0f)
			{
				control.PlayableAnimancer.Layers.get_Item(num).Play(value2);
			}
		}
		if (m_PlayingStateDic.Count == 0)
		{
			control.DestroyAllStates(m_LeftLayerIndex);
			control.DestroyAllStates(m_RightLayerIndex);
			control.DestroyAllStates(m_BothLayerIndex);
		}
	}

	private void StopAllPlayingClips()
	{
		if (m_PlayingStateDic.Count > 0)
		{
			control?.DestroyAllStates(m_LeftLayerIndex);
			control?.DestroyAllStates(m_RightLayerIndex);
			control?.DestroyAllStates(m_BothLayerIndex);
			m_PlayingStateDic.Clear();
		}
	}

	private void Init()
	{
		if ((bool)control && !m_IsInit)
		{
			control.SetDefaultLayerMask(m_BothLayerIndex);
			control.SetDefaultLayerMask(m_LeftLayerIndex);
			control.SetDefaultLayerMask(m_RightLayerIndex);
			control.SetLayerAdditive(m_BothLayerIndex, isAdditive: false);
			control.SetLayerAdditive(m_LeftLayerIndex, isAdditive: false);
			control.SetLayerAdditive(m_RightLayerIndex, isAdditive: false);
			m_IsInit = true;
		}
	}

	private void Dispose()
	{
		m_IsInit = false;
	}
}

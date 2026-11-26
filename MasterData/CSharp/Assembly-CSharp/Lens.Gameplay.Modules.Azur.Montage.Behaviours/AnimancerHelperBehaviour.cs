using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Animancer;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage.Behaviours;

[RequireComponent(typeof(AnimancerComponent))]
public class AnimancerHelperBehaviour : MonoBehaviour
{
	public AnimancerComponent m_animancerComponent;

	private HashSet<AnimancerStateHelperInfo> m_CurFrameStates = new HashSet<AnimancerStateHelperInfo>();

	private List<AnimancerLayerHelperInfo> m_LayerHelperInfos = new List<AnimancerLayerHelperInfo>();

	private Dictionary<AnimationClip, AnimancerStateHelperInfo> m_Clip2StateHelperInfos = new Dictionary<AnimationClip, AnimancerStateHelperInfo>();

	public void Awake()
	{
	}

	public void OnEnable()
	{
		foreach (AnimancerStateHelperInfo value in m_Clip2StateHelperInfos.Values)
		{
			value.state.Speed = value.speed;
			value.state.Time = value.time;
			value.state.Weight = value.weight;
		}
	}

	public void OnDestroy()
	{
		foreach (AnimancerLayerHelperInfo layerHelperInfo in m_LayerHelperInfos)
		{
			ClassManager.Free(layerHelperInfo);
		}
		foreach (AnimancerStateHelperInfo value in m_Clip2StateHelperInfos.Values)
		{
			ClassManager.Free(value);
		}
		m_LayerHelperInfos.Clear();
		m_Clip2StateHelperInfos.Clear();
		m_CurFrameStates.Clear();
	}

	public void InitAnimancer()
	{
		Animator component = gameObject.GetComponent<Animator>();
		PlayableAnimator component2 = gameObject.GetComponent<PlayableAnimator>();
		if ((bool)component2)
		{
			component2.enabled = false;
		}
		m_animancerComponent = gameObject.GetOrAddComponent<AnimancerComponent>();
		if (m_animancerComponent.Animator != component)
		{
			m_animancerComponent.Animator = component;
		}
	}

	public void ResumeGraph()
	{
		m_animancerComponent.Playable.UnpauseGraph();
	}

	public void PauseGraph()
	{
		m_animancerComponent.Playable.PauseGraph();
	}

	public void Evaluate()
	{
		m_animancerComponent.Evaluate();
	}

	public void ClearCurFrameStateCache()
	{
		m_CurFrameStates.Clear();
		for (int i = 0; i < m_LayerHelperInfos.Count; i++)
		{
			m_LayerHelperInfos.get_Item(i).stateSumWeight = 0f;
		}
	}

	public void ResetNoRunningState()
	{
		foreach (AnimancerStateHelperInfo value in m_Clip2StateHelperInfos.Values)
		{
			if (!m_CurFrameStates.Contains(value))
			{
				if (GetAnimancerLayerHelperInfo(value.layerIndex).stateSumWeight > 0f)
				{
					value.weight = 0f;
					value.state.Weight = 0f;
				}
				if (value.state.IsPlaying)
				{
					value.state.Stop();
				}
			}
		}
	}

	public void Play(AnimationClip animationClip, float time, int layerIndex = 0, float weight = 1f, float speed = 1f, EMontageAnimationUpdateMode updateMode = EMontageAnimationUpdateMode.Normal, bool forceUpdateTime = false)
	{
		if (updateMode == EMontageAnimationUpdateMode.ManualSpeed)
		{
			speed = 0f;
		}
		AnimancerStateHelperInfo animancerStateHelperInfo = GetAnimancerStateHelperInfo(animationClip, layerIndex);
		if (!WorldHelper.SingleEquals(animancerStateHelperInfo.speed, speed))
		{
			animancerStateHelperInfo.speed = speed;
			animancerStateHelperInfo.state.Speed = speed;
		}
		if (!WorldHelper.SingleEquals(animancerStateHelperInfo.weight, weight))
		{
			animancerStateHelperInfo.weight = weight;
			animancerStateHelperInfo.state.Weight = weight;
		}
		if (updateMode != EMontageAnimationUpdateMode.Normal)
		{
			animancerStateHelperInfo.time = time;
			animancerStateHelperInfo.state.Time = time;
		}
		else
		{
			if ((time < animancerStateHelperInfo.time) | forceUpdateTime)
			{
				animancerStateHelperInfo.state.Time = time;
			}
			animancerStateHelperInfo.time = time;
		}
		if (!animancerStateHelperInfo.state.IsPlaying)
		{
			animancerStateHelperInfo.state.Play();
			animancerStateHelperInfo.weight = weight;
			animancerStateHelperInfo.state.Weight = weight;
		}
		AnimancerLayerHelperInfo animancerLayerHelperInfo = GetAnimancerLayerHelperInfo(layerIndex);
		if (!WorldHelper.SingleEquals(animancerLayerHelperInfo.layer.Weight, 1f))
		{
			animancerLayerHelperInfo.layer.Weight = 1f;
		}
		animancerLayerHelperInfo.stateSumWeight += weight;
		m_CurFrameStates.Add(animancerStateHelperInfo);
	}

	public void Pause(AnimationClip animationClip, int layerIndex = 0)
	{
		AnimancerStateHelperInfo animancerStateHelperInfo = GetAnimancerStateHelperInfo(animationClip, layerIndex);
		animancerStateHelperInfo.state.Speed = 0f;
		animancerStateHelperInfo.speed = 0f;
	}

	public void SetLayerAdditive(int layerIndex, bool isAdditive)
	{
		GetAnimancerLayerHelperInfo(layerIndex).SetAdditive(isAdditive);
	}

	public AnimancerStateHelperInfo GetAnimancerStateHelperInfo(AnimationClip animationClip, int layerIndex)
	{
		if (!m_Clip2StateHelperInfos.TryGetValue(animationClip, out var value))
		{
			value = ClassManager.Get<AnimancerStateHelperInfo>();
			m_Clip2StateHelperInfos.set_Item(animationClip, value);
			AnimancerLayerHelperInfo animancerLayerHelperInfo = GetAnimancerLayerHelperInfo(layerIndex);
			AnimancerState orCreateState = animancerLayerHelperInfo.layer.GetOrCreateState(animationClip);
			orCreateState.Play();
			value.state = orCreateState;
			value.weight = orCreateState.Weight;
			value.time = orCreateState.Time;
			value.speed = orCreateState.Speed;
			value.isLooping = orCreateState.IsLooping;
			value.layerIndex = layerIndex;
			value.animationClip = animationClip;
			animancerLayerHelperInfo.states.Add(value);
		}
		else if (value.layerIndex != layerIndex)
		{
			GetAnimancerLayerHelperInfo(value.layerIndex).states.Remove(value);
			AnimancerLayerHelperInfo animancerLayerHelperInfo2 = GetAnimancerLayerHelperInfo(layerIndex);
			animancerLayerHelperInfo2.states.Add(value);
			animancerLayerHelperInfo2.layer.AddChild(value.state);
			value.state.Play();
			value.layerIndex = layerIndex;
		}
		return value;
	}

	public AnimancerLayerHelperInfo GetAnimancerLayerHelperInfo(int layerIndex)
	{
		if (layerIndex >= m_LayerHelperInfos.Count)
		{
			int num = layerIndex + 1;
			if (m_animancerComponent.Layers.Count < num)
			{
				m_animancerComponent.Layers.Count = num;
			}
			AnimancerLayer layer = m_animancerComponent.Layers.GetLayer(layerIndex);
			AnimancerLayerHelperInfo animancerLayerHelperInfo = ClassManager.Get<AnimancerLayerHelperInfo>();
			layer.Weight = 1f;
			animancerLayerHelperInfo.layerIndex = layerIndex;
			animancerLayerHelperInfo.layer = layer;
			animancerLayerHelperInfo.isAdditive = layer.IsAdditive;
			m_LayerHelperInfos.Add(animancerLayerHelperInfo);
		}
		return m_LayerHelperInfos.get_Item(layerIndex);
	}
}

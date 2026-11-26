using Lens.Framework.Animancer;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[ExecuteInEditMode]
public class StoryControlAnimation : MonoBehaviour
{
	private AnimancerComponent m_Animancer;

	private Playable m_MotionXPlayable;

	private void Awake()
	{
		m_Animancer = gameObject.GetOrAddComponent<AnimancerComponent>();
		m_Animancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
	}

	public void Stop(bool destroy = true)
	{
		if (m_Animancer == null)
		{
			return;
		}
		m_Animancer.Stop();
		if (destroy)
		{
			for (int i = 0; i < m_Animancer.Layers.Count; i++)
			{
				DestroyNonPlayingState(i);
			}
		}
		if (m_Animancer.IsPlayableInitialized && m_Animancer.Playable.IsGraphPlaying)
		{
			m_Animancer.Playable.IsGraphPlaying = false;
		}
	}

	private void EnsureMotionXToDelta()
	{
		if (!m_MotionXPlayable.IsValid())
		{
			AnimancerPlayable playable = m_Animancer.Playable;
			m_MotionXPlayable = AnimationInternalPlayableBridge.CreateMotionXToDeltaPlayable(playable.Graph, absoluteMotion: true);
			playable.InsertOutputPlayable(m_MotionXPlayable);
		}
	}

	public void Play(StoryControlAnimationBehaviour.AnimationData[] animationDatas, float fadeTime = 0f, float startTimeAdd = 0f, float speed = 1f)
	{
		if (m_Animancer == null || animationDatas == null)
		{
			return;
		}
		EnsureMotionXToDelta();
		if (!m_Animancer.Playable.IsGraphPlaying)
		{
			m_Animancer.Playable.IsGraphPlaying = true;
		}
		if (m_Animancer.Layers.Count < animationDatas.Length)
		{
			m_Animancer.Layers.Count = animationDatas.Length;
		}
		for (int i = 0; i < m_Animancer.Layers.Count; i++)
		{
			AnimancerLayer animancerLayer = m_Animancer.Layers.get_Item(i);
			if (i < animationDatas.Length)
			{
				StoryControlAnimationBehaviour.AnimationData animationData = animationDatas[i];
				if (animationData.clip == null)
				{
					animancerLayer.Stop();
					DestroyNonPlayingState(i);
					continue;
				}
				AnimancerState orCreate = m_Animancer.States.GetOrCreate(new StoryControlTransition(animationData.clip, animationData.posOffset, Quaternion.Euler(animationData.rotOffset)));
				animancerLayer.Stop();
				DestroyNonPlayingState(i, orCreate);
				orCreate.LayerIndex = i;
				orCreate.TargetWeight = 1f;
				animancerLayer.IsAdditive = false;
				animancerLayer.Play(orCreate, fadeTime);
				orCreate.Time = 0f - animationData.startTime + startTimeAdd;
				orCreate.Speed = speed;
			}
			else
			{
				animancerLayer.Stop();
				DestroyNonPlayingState(i);
			}
		}
	}

	public void Stop(StoryControlAnimationBehaviour.AnimationData[] animationDatas)
	{
		if (m_Animancer == null || animationDatas == null)
		{
			return;
		}
		for (int i = 0; i < animationDatas.Length; i++)
		{
			StoryControlAnimationBehaviour.AnimationData animationData = animationDatas[i];
			if (!(animationData.clip == null) && i < m_Animancer.Layers.Count && m_Animancer.States.TryGet(animationData.clip, out var state))
			{
				state.Stop();
			}
		}
	}

	public float GetCurTime(StoryControlAnimationBehaviour.AnimationData[] animationDatas)
	{
		if (m_Animancer == null)
		{
			return 0f;
		}
		if (animationDatas == null)
		{
			return 0f;
		}
		foreach (StoryControlAnimationBehaviour.AnimationData animationData in animationDatas)
		{
			if (!(animationData.clip == null) && m_Animancer.States.TryGet(animationData.clip, out var state))
			{
				return animationData.startTime + state.Time;
			}
		}
		return 0f;
	}

	public void SetSpeed(float speed)
	{
		if (!(m_Animancer == null))
		{
			m_Animancer.Playable.Speed = speed;
		}
	}

	private void DestroyNonPlayingState(int layerIndex, AnimancerState exceptState = null)
	{
		if (m_Animancer == null || layerIndex < 0 || layerIndex >= m_Animancer.Layers.Count)
		{
			return;
		}
		AnimancerLayer animancerLayer = m_Animancer.Layers.get_Item(layerIndex);
		for (int num = animancerLayer.ChildCount - 1; num >= 0; num--)
		{
			AnimancerState child = animancerLayer.GetChild(num);
			if (child != null && child != exceptState && !child.IsPlaying)
			{
				child.Destroy();
			}
		}
	}
}

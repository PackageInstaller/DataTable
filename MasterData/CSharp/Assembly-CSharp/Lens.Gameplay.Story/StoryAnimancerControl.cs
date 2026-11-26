using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryAnimancerControl : MonoBehaviour
{
	public AnimancerComponent animancer;

	private Dictionary<int, AnimationClip> m_clipToNextClip = new Dictionary<int, AnimationClip>();

	private void Awake()
	{
		if (animancer == null)
		{
			animancer = GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		}
	}

	public void ResetNextClip()
	{
		m_clipToNextClip.Clear();
	}

	public void SetNextClip(int clipHash, AnimationClip nextClip)
	{
		if (nextClip == null)
		{
			m_clipToNextClip.Remove(clipHash);
			return;
		}
		if (!m_clipToNextClip.ContainsKey(clipHash))
		{
			m_clipToNextClip.Add(clipHash, nextClip);
		}
		m_clipToNextClip.set_Item(clipHash, nextClip);
	}

	private void OnAnimEnd(int clipHash)
	{
		if (clipHash != 0 && m_clipToNextClip.TryGetValue(clipHash, out var value) && value != null)
		{
			Play(value);
		}
	}

	public void Play(AnimationClip clip, float fadeTime = 0.25f, float startTimeNormalized = 0f, float speed = 1f)
	{
		if (clip == null || animancer == null)
		{
			return;
		}
		AnimancerLayer animancerLayer = animancer.Layers.get_Item(0);
		AnimancerState orCreate = animancer.States.GetOrCreate(clip);
		bool flag = animancerLayer.CurrentState == orCreate;
		if (flag && fadeTime == 0f && orCreate.FadeSpeed > 0f)
		{
			orCreate.Stop();
			flag = false;
		}
		if (!flag)
		{
			orCreate.Speed = speed;
			orCreate.NormalizedTime = startTimeNormalized;
			DestroyNonPlayingState(orCreate);
			animancer.Play(orCreate, fadeTime);
			int clipHash = clip.GetHashCode();
			orCreate.Events.OnEnd = () =>
			{
				OnAnimEnd(clipHash);
			};
		}
	}

	private void DestroyNonPlayingState(AnimancerState exceptState = null)
	{
		AnimancerLayer animancerLayer = animancer.Layers.get_Item(0);
		for (int num = animancerLayer.ChildCount - 1; num >= 0; num--)
		{
			AnimancerState child = animancerLayer.GetChild(num);
			if (child != null && child != exceptState && !child.IsPlaying)
			{
				child.Destroy();
			}
		}
	}

	public void Stop()
	{
		if (!(animancer == null))
		{
			animancer.Stop();
		}
	}

	public void Pause()
	{
		if (!(animancer == null) && animancer.Playable.IsValid)
		{
			animancer.Playable.PauseGraph();
		}
	}

	public void Resume()
	{
		if (!(animancer == null) && animancer.Playable.IsValid)
		{
			animancer.Playable.UnpauseGraph();
		}
	}

	public void SetSpeed(float playSpeed)
	{
		if (!(animancer == null) && animancer.Playable.IsValid)
		{
			animancer.Playable.Speed = playSpeed;
		}
	}
}

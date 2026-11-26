using System.Collections.Generic;
using Lens.Framework.Animancer;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCameraAnimancerControl : MonoBehaviour
{
	public AnimancerComponent PlayableAnimancer;

	private Dictionary<int, AnimationClip> m_clipToNextClip = new Dictionary<int, AnimationClip>();

	private bool m_isInit;

	public DormProcessDormCameraActor TargetActor;

	private void Init()
	{
		if (m_isInit)
		{
			return;
		}
		if (TargetActor == null)
		{
			TargetActor = gameObject.GetComponentInChildren<DormProcessDormCameraActor>(includeInactive: true);
		}
		Animator orAddComponent = gameObject.GetOrAddComponent<Animator>();
		if (PlayableAnimancer == null)
		{
			PlayableAnimancer = gameObject.GetComponentInChildren<AnimancerComponent>(includeInactive: true);
			if (PlayableAnimancer == null)
			{
				PlayableAnimancer = gameObject.AddComponent<AnimancerComponent>();
			}
			PlayableAnimancer.Animator = orAddComponent;
		}
		if (PlayableAnimancer != null)
		{
			PlayableAnimancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
		}
		if (PlayableAnimancer != null)
		{
			m_isInit = true;
		}
		OnChangeCameraActive(active: false);
	}

	public void ResetInit()
	{
		m_isInit = false;
		Init();
	}

	private void Awake()
	{
		if (PlayableAnimancer == null)
		{
			PlayableAnimancer = GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		}
		OnChangeCameraActive(active: false);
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
		if (clip == null || PlayableAnimancer == null)
		{
			return;
		}
		OnChangeCameraActive(active: true);
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(0);
		AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(clip);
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
			PlayableAnimancer.Play(orCreate, fadeTime);
			if (startTimeNormalized == 0f)
			{
				PlayableAnimancer.Evaluate();
			}
			int clipHash = clip.GetHashCode();
			orCreate.Events.OnEnd = () =>
			{
				OnAnimEnd(clipHash);
			};
		}
	}

	private void DestroyNonPlayingState(AnimancerState exceptState = null)
	{
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(0);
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
		if (!(PlayableAnimancer == null))
		{
			PlayableAnimancer.Stop();
			OnChangeCameraActive(active: false);
		}
	}

	public void OnChangeCameraActive(bool active)
	{
		TargetActor?.OnChangeCameraActive(active);
	}

	public void Pause()
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.PauseGraph();
		}
	}

	public void Resume()
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.UnpauseGraph();
		}
	}

	public void SetSpeed(float playSpeed)
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.Speed = playSpeed;
		}
	}

	public void CheckActorLoaded()
	{
		if (Application.isPlaying && !(TargetActor == null))
		{
			if (TargetActor.IsLoadCompleted)
			{
				Init();
			}
			else
			{
				TargetActor.AddLoadCompleteAction(OnTargetActorLoadComplete_Init);
			}
		}
	}

	private void OnTargetActorLoadComplete_Init()
	{
		TargetActor?.RemoveLoadCompleteAction(OnTargetActorLoadComplete_Init);
		Init();
	}
}

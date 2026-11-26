using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryDialogGifBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public string hideAnimName = "anim_dialog_gif_hide";

	public int hideDelayMs = 240;

	[NonSerialized]
	private GameObject m_Instance;

	[NonSerialized]
	private Animation m_Animation;

	[NonSerialized]
	private Animation[] m_Animations;

	[NonSerialized]
	private AnimationClip m_HideClip;

	[NonSerialized]
	private double m_HideTriggerTime;

	[NonSerialized]
	private double m_HideStartTime;

	[NonSerialized]
	private bool m_HideTriggered;

	[NonSerialized]
	private AnimationClip m_ShowClip;

	[NonSerialized]
	private double m_ShowDuration;

	[NonSerialized]
	private Transform rootRawParent;

	[NonSerialized]
	private bool m_ScreenMaskTurnedOn;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		GameObject gameObject = info.output.GetUserData() as GameObject;
		if (!(gameObject == null))
		{
			m_Instance = gameObject;
			m_Instance.SetActive(value: true);
			Transform parent = m_Instance.transform.parent;
			Transform transform = ((parent != null && parent.name == "content") ? parent.parent : parent);
			rootRawParent = ((transform != null) ? transform.parent : null);
			if (Application.isPlaying && transform != null)
			{
				StoryManager.SetStory2DParent(transform, Story2DRenderOrder.kGif);
				StoryManager.StoryScreenMaskOn();
				m_ScreenMaskTurnedOn = true;
			}
			m_Animations = m_Instance.GetComponentsInChildren<Animation>(includeInactive: true);
			m_Animation = ((m_Animations != null && m_Animations.Length != 0) ? m_Animations[0] : null);
			m_ShowClip = ((m_Animation != null) ? m_Animation.clip : null);
			m_ShowDuration = ((m_ShowClip != null) ? m_ShowClip.length : 0f);
			m_HideClip = GetHideClip(m_Animation, hideAnimName);
			m_HideTriggered = false;
			m_HideStartTime = 0.0;
			int num = hideDelayMs;
			int clipLengthMs = GetClipLengthMs(m_HideClip);
			if (clipLengthMs > 0)
			{
				num = clipLengthMs;
			}
			double duration = playable.GetDuration();
			float num2 = (float)num * 0.001f;
			m_HideTriggerTime = duration - (double)num2;
			if (m_HideTriggerTime < 0.0)
			{
				m_HideTriggerTime = 0.0;
			}
			if (transform != null)
			{
				StoryRuntimeHelper.SetFullScreen(transform.GetComponent<RectTransform>());
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (m_Instance == null)
		{
			return;
		}
		double time = playable.GetTime();
		if (!m_HideTriggered)
		{
			if (time >= m_HideTriggerTime)
			{
				PlayHideAnimation(time);
				m_HideTriggered = true;
			}
			else
			{
				PreviewShowAnimation(time);
			}
		}
		else
		{
			PreviewHideAnimation(time);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_Instance == null)
		{
			return;
		}
		PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		StorySection storySection = AzurWorld.StoryMgr?.Section;
		if (Application.isPlaying && storySection != null && storySection.controlDirector != null && playableDirector == storySection.controlDirector)
		{
			double time = playable.GetTime();
			double duration = playable.GetDuration();
			if (duration > 0.0 && time < duration - 0.001)
			{
				return;
			}
		}
		DeactivateInstance();
		m_HideTriggered = false;
		m_Animation = null;
		m_Animations = null;
		m_ShowClip = null;
		m_HideClip = null;
	}

	private void TryResetRootParent()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Transform transform = m_Instance?.transform?.parent;
		if (!(transform == null))
		{
			Transform transform2 = ((transform.name == "content") ? transform.parent : transform);
			if (!(transform2 == null) && !(transform2.parent == rootRawParent))
			{
				transform2.SetParent(rootRawParent);
			}
		}
	}

	private void DeactivateInstance()
	{
		if (!(m_Instance == null))
		{
			if (Application.isPlaying && m_ScreenMaskTurnedOn)
			{
				StoryManager.StoryScreenMaskOff();
				m_ScreenMaskTurnedOn = false;
			}
			TryResetRootParent();
			m_Instance.SetActive(value: false);
			m_Instance = null;
		}
	}

	private static AnimationClip GetHideClip(Animation animation, string animName)
	{
		if (animation == null || string.IsNullOrEmpty(animName))
		{
			return null;
		}
		foreach (AnimationState item in animation)
		{
			AnimationClip animationClip = item?.clip;
			if (animationClip != null && animationClip.name == animName)
			{
				return animationClip;
			}
		}
		return null;
	}

	private static int GetClipLengthMs(AnimationClip clip)
	{
		if (clip == null || clip.length <= 0f)
		{
			return 0;
		}
		return Mathf.RoundToInt(clip.length * 1000f);
	}

	private void PlayHideAnimation(double curTime)
	{
		m_HideStartTime = curTime;
		if (!string.IsNullOrEmpty(hideAnimName) && m_Animation != null && m_HideClip != null)
		{
			m_Animation.Play(m_HideClip.name);
		}
	}

	private void PreviewShowAnimation(double curTime)
	{
	}

	private void PreviewHideAnimation(double curTime)
	{
	}

	private GameObject GetChildInstance()
	{
		if (m_Instance == null || m_Instance.transform.childCount == 0)
		{
			return null;
		}
		return m_Instance.transform.GetChild(0).gameObject;
	}
}

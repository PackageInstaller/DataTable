using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class WorldItemEffectPlayAnimBehaviour : PlayableBehaviour
{
	private const float kEpsilon = 0.0001f;

	private GameObject m_BoundObject;

	private bool m_RuntimePlaying;

	public WorldItemEffectPlayAnimClip clipAsset { get; set; }

	public GameObject owner { get; set; }

	public override void OnGraphStop(Playable playable)
	{
		if (Application.isPlaying && m_RuntimePlaying)
		{
			StopAnimation();
			m_RuntimePlaying = false;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!m_BoundObject)
		{
			m_BoundObject = ResolveBoundObject(playerData);
		}
		if (Application.isPlaying)
		{
			OnRuntimeProcessFrame(playable, info);
		}
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info)
	{
		if (clipAsset == null || !m_BoundObject)
		{
			return;
		}
		if (info.seekOccurred && IsSeekToOrPastClipEnd(playable))
		{
			ForceAnimationToEndFrameRuntime();
			m_RuntimePlaying = false;
		}
		else if (Mathf.Approximately(info.weight, 0f) || (float)playable.GetTime() < float.Epsilon)
		{
			if (m_RuntimePlaying)
			{
				StopAnimation();
				m_RuntimePlaying = false;
			}
		}
		else if (!m_RuntimePlaying)
		{
			PlayAnimation();
			m_RuntimePlaying = true;
		}
	}

	public void CompensateToClipEnd(object playerData)
	{
		if (!(clipAsset == null))
		{
			if (!m_BoundObject)
			{
				m_BoundObject = ResolveBoundObject(playerData);
			}
			if ((bool)m_BoundObject && Application.isPlaying)
			{
				ForceAnimationToEndFrameRuntime();
				m_RuntimePlaying = false;
			}
		}
	}

	private static bool IsSeekToOrPastClipEnd(Playable playable)
	{
		float num = (float)playable.GetDuration();
		if (num <= 0f)
		{
			return false;
		}
		return (float)playable.GetTime() >= num - 0.0001f;
	}

	private void ForceAnimationToEndFrameRuntime()
	{
		GameObject boundObject = m_BoundObject;
		if (!boundObject || clipAsset == null)
		{
			return;
		}
		EffectControl component = boundObject.GetComponent<EffectControl>();
		ItemEffectControl component2 = boundObject.GetComponent<ItemEffectControl>();
		if ((bool)component)
		{
			Animation component3 = boundObject.GetComponent<Animation>();
			if ((bool)component3)
			{
				string text = clipAsset.animName;
				AnimationState animationState = ((!string.IsNullOrEmpty(text)) ? component3.get_Item(text) : null);
				if (animationState == null && component3.clip != null)
				{
					text = component3.clip.name;
					animationState = component3.get_Item(text);
				}
				if (!(animationState == null))
				{
					component3.Play(text);
					animationState.speed = 0f;
					animationState.normalizedTime = 1f;
					component3.Sample();
				}
			}
		}
		else if ((bool)component2)
		{
			component2.PlayAnimation(clipAsset.animName, sampleLastFrame: true);
		}
	}

	private static GameObject ResolveBoundObject(object playerData)
	{
		if (playerData is GameObject result)
		{
			return result;
		}
		if (playerData is Component component)
		{
			return component.gameObject;
		}
		return null;
	}

	private void PlayAnimation()
	{
		if (clipAsset == null)
		{
			return;
		}
		GameObject boundObject = m_BoundObject;
		if ((bool)boundObject)
		{
			EffectControl component = boundObject.GetComponent<EffectControl>();
			ItemEffectControl component2 = boundObject.GetComponent<ItemEffectControl>();
			if ((bool)component)
			{
				PlayAnimationWhenUseEffectControl(component, clipAsset.animName);
			}
			else if ((bool)component2)
			{
				PlayAnimationWhenUseItemEffectControl(component2, clipAsset.animName);
			}
			else
			{
				MJLog.LogError("物件特效播放动画: PlayAnimation: 没有找到EffectControl或ItemEffectControl组件, bindObject: {0}", boundObject.name, ELogModule.WorldItem);
			}
		}
	}

	private void StopAnimation()
	{
		if (clipAsset == null)
		{
			return;
		}
		GameObject boundObject = m_BoundObject;
		if ((bool)boundObject)
		{
			EffectControl component = boundObject.GetComponent<EffectControl>();
			ItemEffectControl component2 = boundObject.GetComponent<ItemEffectControl>();
			if ((bool)component)
			{
				StopAnimationWhenUseEffectControl(component, clipAsset.animName);
			}
			else if ((bool)component2)
			{
				StopAnimationWhenUseItemEffectControl(component2, clipAsset.animName);
			}
			else
			{
				MJLog.LogError("物件特效播放动画: StopAnimation: 没有找到EffectControl或ItemEffectControl组件, bindObject: {0}", boundObject.name, ELogModule.WorldItem);
			}
		}
	}

	private void PlayAnimationWhenUseEffectControl(EffectControl effectControl, string animName)
	{
		if ((bool)effectControl)
		{
			Animation component = effectControl.GetComponent<Animation>();
			if ((bool)component)
			{
				component.Play(animName);
			}
			else
			{
				MJLog.LogError("物件特效播放动画: PlayAnimationWhenUseEffectControl: 没有找到Animation组件, bindObject: {0}", effectControl.name, ELogModule.WorldItem);
			}
		}
	}

	private void PlayAnimationWhenUseItemEffectControl(ItemEffectControl itemEffectControl, string animName)
	{
		if ((bool)itemEffectControl)
		{
			itemEffectControl.PlayAnimation(animName);
		}
	}

	private void StopAnimationWhenUseEffectControl(EffectControl effectControl, string animName)
	{
		if ((bool)effectControl)
		{
			Animation component = effectControl.GetComponent<Animation>();
			if ((bool)component)
			{
				component.Stop(animName);
			}
			else
			{
				MJLog.LogError("物件特效播放动画: StopAnimationWhenUseEffectControl: 没有找到Animation组件, bindObject: {0}", effectControl.name, ELogModule.WorldItem);
			}
		}
	}

	private void StopAnimationWhenUseItemEffectControl(ItemEffectControl itemEffectControl, string animName)
	{
		if ((bool)itemEffectControl)
		{
			itemEffectControl.StopAnimation(animName);
		}
	}
}

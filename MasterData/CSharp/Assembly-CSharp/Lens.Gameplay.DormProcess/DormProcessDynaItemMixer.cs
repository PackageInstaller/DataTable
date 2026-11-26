using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessDynaItemMixer : PlayableBehaviour
{
	[NonSerialized]
	public DormProcessDynaItemControl ItemControl;

	private AnimationClip m_DrivenClip;

	private float m_DrivenClipSpeed;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		if (ItemControl == null)
		{
			return;
		}
		if (m_DrivenClip != null && ItemControl.PlayableAnimancer != null)
		{
			if (ItemControl.PlayableAnimancer.States.TryGet(m_DrivenClip, out var state))
			{
				state.Speed = m_DrivenClipSpeed;
			}
			m_DrivenClip = null;
		}
		if (Application.isPlaying)
		{
			ItemControl.HandleNoActiveClip();
		}
		else
		{
			ItemControl.DestroyDynaItem();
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
		if (ItemControl == null)
		{
			return;
		}
		DormProcessDynaItemAsset dormProcessDynaItemAsset = null;
		float num = 0f;
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			if (!(inputWeight <= 0f) && !(inputWeight < num))
			{
				DormProcessDynaItemAsset behaviour = ((ScriptPlayable<DormProcessDynaItemAsset>)playable.GetInput(i)).GetBehaviour();
				if (behaviour != null && behaviour.applyData != null && behaviour.applyData.IsValid())
				{
					dormProcessDynaItemAsset = behaviour;
					num = inputWeight;
					float fadeTime = 0f;
					int num2 = 0;
					ItemControl.Play(behaviour.applyData.AnimClip, fadeTime, num2, (float)behaviour.timelineClip.timeScale);
				}
			}
		}
		if (dormProcessDynaItemAsset == null)
		{
			ItemControl.HandleNoActiveClip();
			return;
		}
		if (!ItemControl.TryApplyConfig(dormProcessDynaItemAsset.applyData))
		{
			ItemControl.HandleNoActiveClip();
			return;
		}
		AnimationClip animClip = dormProcessDynaItemAsset.applyData.AnimClip;
		if (animClip != null && ItemControl.PlayableAnimancer != null && ItemControl.PlayableAnimancer.States.TryGet(animClip, out var state))
		{
			float num3 = (float)(playable.GetTime() - dormProcessDynaItemAsset.timelineClip.start + dormProcessDynaItemAsset.timelineClip.clipIn);
			state.Time = num3 * (float)dormProcessDynaItemAsset.timelineClip.timeScale;
			if (m_DrivenClip != animClip)
			{
				m_DrivenClipSpeed = (float)dormProcessDynaItemAsset.timelineClip.timeScale;
				m_DrivenClip = animClip;
			}
			state.Speed = 0f;
		}
	}
}

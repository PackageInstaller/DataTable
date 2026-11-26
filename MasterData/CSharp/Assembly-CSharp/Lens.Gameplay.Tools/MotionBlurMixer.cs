using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class MotionBlurMixer : PlayableBehaviour
{
	internal PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	internal MotionBlurRenderFeature m_MotionBlurRenderFeature;

	private bool isVersion1 = true;

	private bool isError;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Enable(isEnable: false);
	}

	public void CheckClipVersion()
	{
		bool flag = false;
		bool flag2 = false;
		foreach (TimelineClip clip in m_Clips)
		{
			if (clip.asset is MotionBlurClip)
			{
				flag = true;
			}
			if (clip.asset is MotionBlurClipV2)
			{
				flag2 = true;
			}
		}
		isVersion1 = flag;
		if (flag & flag2)
		{
			isError = true;
			MJLog.LogError("MotionBlurClip 和 MotionBlurClipV2 不支持同时添加，请选择其中一个");
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int num = 0;
		bool isEnable = false;
		foreach (TimelineClip clip in m_Clips)
		{
			if (isVersion1)
			{
				MotionBlurAsset behaviour = ((ScriptPlayable<MotionBlurAsset>)playable.GetInput(num)).GetBehaviour();
				if (behaviour == null)
				{
					continue;
				}
				MotionBlurClip motionBlurClip = clip.asset as MotionBlurClip;
				float inputWeight = playable.GetInputWeight(num);
				if (m_Director.time >= clip.end || m_Director.time <= clip.start)
				{
					if (motionBlurClip.IsClipPlaying)
					{
						motionBlurClip.Stop();
					}
				}
				else
				{
					if (!motionBlurClip.IsClipPlaying)
					{
						motionBlurClip.Play();
					}
					MotionBlurManager.SetLayerMask(behaviour.LayerMask);
					MotionBlurManager.SetProps(behaviour.Props);
					isEnable = true;
					if (inputWeight > 0f)
					{
						behaviour.UpdateProps(clip.duration);
					}
				}
				num++;
				continue;
			}
			MotionBlurAssetV2 behaviour2 = ((ScriptPlayable<MotionBlurAssetV2>)playable.GetInput(num)).GetBehaviour();
			if (behaviour2 == null)
			{
				continue;
			}
			MotionBlurClipV2 motionBlurClipV = clip.asset as MotionBlurClipV2;
			float inputWeight2 = playable.GetInputWeight(num);
			if (m_Director.time >= clip.end || m_Director.time <= clip.start)
			{
				if (motionBlurClipV.IsClipPlaying)
				{
					motionBlurClipV.Stop();
				}
			}
			else
			{
				if (!motionBlurClipV.IsClipPlaying)
				{
					motionBlurClipV.Play();
				}
				MotionBlurManager.SetLayerMask(behaviour2.LayerMask);
				MotionBlurManager.SetProps(behaviour2.Props);
				isEnable = true;
				if (inputWeight2 > 0f)
				{
					behaviour2.UpdateProps(clip.duration);
				}
			}
			num++;
		}
		Enable(isEnable);
	}

	private void Enable(bool isEnable)
	{
		if (isEnable)
		{
			MotionBlurManager.AddFeature(m_MotionBlurRenderFeature);
		}
		else
		{
			MotionBlurManager.RemoveFeature();
		}
	}
}
public class MotionblurMixer : PlayableBehaviour
{
	private MotionblurAsset m_value = new MotionblurAsset();

	public VolumeTimelineContainer container;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		m_value.Reset();
		if (container == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			MotionblurAsset behaviour = ((ScriptPlayable<MotionblurAsset>)playable.GetInput(i)).GetBehaviour();
			if (behaviour != null && !Mathf.Approximately(inputWeight, 0f))
			{
				flag = true;
				m_value.Add(behaviour, inputWeight);
			}
		}
		if (flag)
		{
			m_value.Apply(container);
		}
	}
}

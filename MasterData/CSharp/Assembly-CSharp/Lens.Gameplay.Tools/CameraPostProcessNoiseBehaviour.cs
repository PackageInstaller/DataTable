using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
[DisplayName("纹理参数")]
public class CameraPostProcessNoiseBehaviour : TimelineSpanBehaviour
{
	public bool scratchEnable = true;

	public bool useScratchPreset;

	public int scratchPreset;

	public TimelinePhotoFilterController.FilterColor scratchColor;

	[Range(0f, 1f)]
	public float lineDensity = 0.07f;

	[Range(0f, 360f)]
	public float lineRotation;

	[Range(0f, 1f)]
	public float pointDensity = 0.01f;

	[Range(0f, 1f)]
	public float size = 0.01f;

	[Range(0f, 5f)]
	public float speed = 1.5f;

	[Range(0f, 1f)]
	public float strength = 0.7f;

	public float fadeInTime;

	public float fadeOutTime;

	[NonSerialized]
	private float startFadeOutTime;

	public override void OnActionStart()
	{
		if (!scratchEnable)
		{
			SceneEffectHelper.ShowCameraPPsNoise(show: false, default);
			return;
		}
		SceneEffectHelper.ShowCameraPPsNoise(show: true, GetParam());
		startFadeOutTime = (float)(m_duration - (double)fadeOutTime);
	}

	public override void OnActionStop()
	{
		SceneEffectHelper.ShowCameraPPsNoise(show: false, default);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (scratchEnable)
		{
			base.ProcessFrame(playable, info, playerData);
			float num = (float)playable.GetTime();
			bool flag = m_ActionEnd == EStoryTimelineActionEnd.ClipEnd;
			if (fadeInTime > 0f && num <= fadeInTime)
			{
				SceneEffectHelper.SetStrength(Mathf.Lerp(0f, strength, 1f - (fadeInTime - num) / fadeInTime));
			}
			else if (flag && fadeOutTime > 0f && num >= startFadeOutTime)
			{
				SceneEffectHelper.SetStrength(Mathf.Lerp(0f, strength, 1f - (num - startFadeOutTime) / fadeOutTime));
			}
			else
			{
				SceneEffectHelper.SetStrength(strength);
			}
		}
	}

	private SceneEffectHelper.SCameraPPsNoiseParam GetParam()
	{
		return new SceneEffectHelper.SCameraPPsNoiseParam
		{
			useScratchPreset = useScratchPreset,
			scratchPreset = scratchPreset,
			scratchColor = scratchColor,
			lineDensity = lineDensity,
			lineRotation = lineRotation,
			pointDensity = pointDensity,
			size = size,
			speed = speed,
			strength = strength
		};
	}
}

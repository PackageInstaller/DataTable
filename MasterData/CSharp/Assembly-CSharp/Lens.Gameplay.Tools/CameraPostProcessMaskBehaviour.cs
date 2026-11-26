using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
[DisplayName("蒙版参数")]
public class CameraPostProcessMaskBehaviour : TimelineSpanBehaviour
{
	public bool vignetteEnable = true;

	public bool useVignettePreset;

	public int vignettePreset;

	public TimelinePhotoFilterController.FilterColor vignetteColor;

	[Range(0f, 1f)]
	public float vignetteIntensity;

	[Range(0f, 1f)]
	public float vignetteSmoothness;

	[Range(0f, 1f)]
	public float vignetteThreshold;

	public float fadeInTime;

	public float fadeOutTime;

	[NonSerialized]
	private float startFadeOutTime;

	public override void OnActionStart()
	{
		if (!vignetteEnable)
		{
			SceneEffectHelper.ShowCameraPPsMask(show: false, default);
			return;
		}
		SceneEffectHelper.ShowCameraPPsMask(show: true, GetParam());
		startFadeOutTime = (float)(m_duration - (double)fadeOutTime);
	}

	public override void OnActionStop()
	{
		SceneEffectHelper.ShowCameraPPsMask(show: false, default);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (vignetteEnable)
		{
			base.ProcessFrame(playable, info, playerData);
			float num = (float)playable.GetTime();
			bool flag = m_ActionEnd == EStoryTimelineActionEnd.ClipEnd;
			if (fadeInTime > 0f && num <= fadeInTime)
			{
				SceneEffectHelper.SetVignetteIntensity(Mathf.Lerp(0f, vignetteIntensity, 1f - (fadeInTime - num) / fadeInTime));
			}
			else if (flag && fadeOutTime > 0f && num >= startFadeOutTime)
			{
				SceneEffectHelper.SetVignetteIntensity(Mathf.Lerp(0f, vignetteIntensity, 1f - (num - startFadeOutTime) / fadeOutTime));
			}
			else
			{
				SceneEffectHelper.SetVignetteIntensity(vignetteIntensity);
			}
		}
	}

	private SceneEffectHelper.SCameraPPsMaskParam GetParam()
	{
		return new SceneEffectHelper.SCameraPPsMaskParam
		{
			useVignettePreset = useVignettePreset,
			vignettePreset = vignettePreset,
			vignetteIntensity = vignetteIntensity,
			vignetteSmoothness = vignetteSmoothness,
			vignetteThreshold = vignetteThreshold,
			vignetteColor = vignetteColor
		};
	}
}

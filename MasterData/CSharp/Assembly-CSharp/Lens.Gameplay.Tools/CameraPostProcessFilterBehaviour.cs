using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
[DisplayName("滤镜参数")]
public class CameraPostProcessFilterBehaviour : TimelineSpanBehaviour
{
	public bool filterEnable = true;

	public bool useFilterPreset = true;

	public TimelinePhotoFilterController.PreFilter preFilter = TimelinePhotoFilterController.PreFilter.YellowingPaper;

	[Range(0f, 1f)]
	public float preFilterIntensity = 1f;

	[Range(-1f, 1f)]
	public float temperature;

	[Range(-1f, 1f)]
	public float whitebalancetint;

	public float fadeInTime;

	public float fadeOutTime;

	[NonSerialized]
	private float startFadeOutTime;

	public override void OnActionStart()
	{
		if (!filterEnable)
		{
			SceneEffectHelper.ShowCameraPPsFilter(show: false, default);
			return;
		}
		SceneEffectHelper.ShowCameraPPsFilter(show: true, GetParam());
		startFadeOutTime = (float)(m_duration - (double)fadeOutTime);
	}

	public override void OnActionStop()
	{
		SceneEffectHelper.ShowCameraPPsFilter(show: false, default);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (filterEnable)
		{
			base.ProcessFrame(playable, info, playerData);
			float num = (float)playable.GetTime();
			bool flag = m_ActionEnd == EStoryTimelineActionEnd.ClipEnd;
			if (fadeInTime > 0f && num <= fadeInTime)
			{
				SceneEffectHelper.SetPreFilterIntensity(Mathf.Lerp(0f, preFilterIntensity, 1f - (fadeInTime - num) / fadeInTime));
			}
			else if (flag && fadeOutTime > 0f && num >= startFadeOutTime)
			{
				SceneEffectHelper.SetPreFilterIntensity(Mathf.Lerp(0f, preFilterIntensity, 1f - (num - startFadeOutTime) / fadeOutTime));
			}
			else
			{
				SceneEffectHelper.SetPreFilterIntensity(preFilterIntensity);
			}
		}
	}

	private SceneEffectHelper.SCameraPPsFilterParam GetParam()
	{
		return new SceneEffectHelper.SCameraPPsFilterParam
		{
			useFilterPreset = useFilterPreset,
			preFilter = preFilter,
			preFilterIntensity = preFilterIntensity,
			temperature = temperature,
			whitebalancetint = whitebalancetint
		};
	}
}

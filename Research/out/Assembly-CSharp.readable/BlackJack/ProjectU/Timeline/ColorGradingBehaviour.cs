using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ColorGradingBehaviour : PlayableBehaviour
{
	[NonSerialized]
	public PostProcessVolume volume;

	public float postExposure;

	public float contrast;

	public float saturation;

	public float hueShift;

	public bool colorGradingEnable;

	public AnimationCurve blendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private ColorGrading colorGrading;

	private float originalPostExposure;

	private float originalContrast;

	private float originalSaturation;

	private float originalHueShift;

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		if (null != volume)
		{
			volume.profile.TryGetSettings<ColorGrading>(out colorGrading);
			if (null == colorGrading && colorGradingEnable)
			{
				colorGrading = volume.profile.AddSettings<ColorGrading>();
			}
			if (null != colorGrading)
			{
				colorGrading.enabled.value = colorGradingEnable;
				colorGrading.active = colorGradingEnable;
				originalPostExposure = colorGrading.postExposure.value;
				originalContrast = colorGrading.contrast.value;
				originalSaturation = colorGrading.saturation.value;
				originalHueShift = colorGrading.hueShift.value;
				colorGrading.postExposure.overrideState = true;
				colorGrading.contrast.overrideState = true;
				colorGrading.saturation.overrideState = true;
				colorGrading.hueShift.overrideState = true;
				colorGrading.m_runtimeRegenerate.overrideState = true;
				colorGrading.m_runtimeRegenerate.value = true;
			}
		}
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
	}

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		if (!(volume == null) && !(colorGrading == null) && colorGradingEnable)
		{
			float weight = p2.weight;
			float num = blendCurve.Evaluate((float)(p1.GetTime() / p1.GetDuration()));
			float t = weight * num;
			colorGrading.postExposure.value = Mathf.Lerp(originalPostExposure, postExposure, t);
			colorGrading.contrast.value = Mathf.Lerp(originalContrast, contrast, t);
			colorGrading.saturation.value = Mathf.Lerp(originalSaturation, saturation, t);
			colorGrading.hueShift.value = Mathf.Lerp(originalHueShift, hueShift, t);
		}
	}
}

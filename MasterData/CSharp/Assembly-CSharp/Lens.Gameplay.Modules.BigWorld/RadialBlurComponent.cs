using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class RadialBlurComponent : CameraComponent
{
	private float time;

	private float currentTime;

	private RadialBlur.BlurType blurType;

	private int blurIterations = 1;

	private float blurScale = 1f;

	private RadialBlur.RadialBlurDir radialBlurDir;

	private int radialBlurIteration = 1;

	private float radialBlurScale;

	private float range1;

	private float range2;

	private float range1FallOff;

	private float range2FallOff;

	private float intensity = 1f;

	private Vector3 m_center;

	private ConfigMyCurve blurCurve;

	private AnimationCurve curve;

	private AnimationCurve raidalCurve;

	private bool free = true;

	private Camera camera;

	private RadialBlur radialBlurVolume;

	private int _RadialBlurCenter { get; } = Shader.PropertyToID("_RadialBlurCenter");

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		(option as Volume).sharedProfile.TryGet<RadialBlur>(out radialBlurVolume);
		radialBlurVolume.isEnabled.value = false;
		camera = CameraManager.mainCamera;
	}

	public void UpdateRadialBlurParam()
	{
		if (!free)
		{
			if (currentTime > time)
			{
				Stop();
				return;
			}
			Shader.SetGlobalVector(_RadialBlurCenter, camera.WorldToViewportPoint(m_center));
			currentTime += Time.deltaTime;
			radialBlurVolume.Range1.value = range1;
			radialBlurVolume.Range2.value = range2;
			radialBlurVolume.Range1FallOff.value = range1FallOff;
			radialBlurVolume.Range2FallOff.value = range2FallOff;
			radialBlurVolume.Intensity.value = intensity;
			radialBlurVolume.radialBlurDir.value = radialBlurDir;
			radialBlurVolume.RadialBlurScale.value = radialBlurScale * ((raidalCurve == null) ? 1f : raidalCurve.Evaluate(currentTime / time));
			radialBlurVolume.RadialBlurIteration.value = radialBlurIteration;
			radialBlurVolume.blurType.value = blurType;
			radialBlurVolume.BlurIteration.value = blurIterations;
			radialBlurVolume.BlurScale.value = blurScale;
			MyFloat myFloat = intensity * blurCurve.Evaluate(currentTime / time);
			radialBlurVolume.Intensity.value = myFloat;
		}
	}

	public void Stop()
	{
		if ((bool)radialBlurVolume)
		{
			radialBlurVolume.isEnabled.value = false;
		}
		curve = null;
		raidalCurve = null;
		free = true;
	}

	public float GetCurrentRate(List<float> curveList, float currentTime, float totalTime)
	{
		if (curve != null)
		{
			return curve.Evaluate(this.currentTime / totalTime);
		}
		int b = Mathf.RoundToInt(currentTime / totalTime * 29f);
		b = Mathf.Min(curveList.Count - 1, b);
		b = Mathf.Max(0, b);
		return curveList.get_Item(b);
	}

	public void StartRadialBlur(RadialBlurInfo blurInfo, AnimationCurve curve, AnimationCurve raidalBlurCurve)
	{
		StartRadialBlur(blurInfo);
		this.curve = curve;
		raidalCurve = raidalBlurCurve;
	}

	public void StartRadialBlur(RadialBlurInfo blurInfo)
	{
		radialBlurVolume.isEnabled.value = true;
		range1 = blurInfo.range1;
		range2 = blurInfo.range2;
		range1FallOff = blurInfo.range1FallOff;
		range2FallOff = blurInfo.range2FallOff;
		intensity = blurInfo.intensity;
		radialBlurDir = (RadialBlur.RadialBlurDir)blurInfo.radialBlurDir;
		radialBlurIteration = blurInfo.radialBlurIteration;
		radialBlurScale = blurInfo.radialBlurScale;
		blurType = (RadialBlur.BlurType)blurInfo.blurType;
		blurIterations = blurInfo.blurIterations;
		blurScale = blurInfo.blurScale;
		time = blurInfo.time;
		m_center = blurInfo.center.ToVector3();
		curve = null;
		raidalCurve = null;
		if (blurInfo.blurCurve != null)
		{
			blurCurve = blurInfo.blurCurve;
		}
		currentTime = 0f;
		free = false;
		currentTime = 0f;
		if ((bool)radialBlurVolume)
		{
			radialBlurVolume.isEnabled.value = true;
		}
	}

	public override void Dispose()
	{
		curve = null;
		free = true;
		raidalCurve = null;
		if ((bool)radialBlurVolume)
		{
			radialBlurVolume.isEnabled.value = false;
		}
	}
}

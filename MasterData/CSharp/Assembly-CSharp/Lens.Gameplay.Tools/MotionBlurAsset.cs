using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
[Obsolete("旧MotionBlurAsset,无法K帧，请使用MotionBlurAssetV2")]
public class MotionBlurAsset : PlayableBehaviour
{
	[SerializeField]
	private MotionBlurParamsV3 props;

	[SerializeField]
	public LayerMask LayerMask;

	[SerializeField]
	[Header("Blur Radius Curve")]
	public AnimationCurve blurRadiusCurve = new AnimationCurve(new Keyframe(0f, 0.15f), new Keyframe(1f, 0.15f));

	private ScriptableRenderer m_renderer;

	private bool m_inited;

	[HideInInspector]
	public double currentTime;

	public MotionBlurParamsV3 Props => props;

	public void UpdateProps(double duration)
	{
		props.blurRadius = GetBlurRadius(duration);
	}

	private float GetBlurRadius(double duration)
	{
		float result = 0f;
		if (duration > 0.0)
		{
			float time = (float)(currentTime / duration);
			result = blurRadiusCurve.Evaluate(time);
		}
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		currentTime = playable.GetTime();
	}
}
[Serializable]
public class MotionblurAsset : PlayableBehaviour
{
	public float intensity;

	public void Reset()
	{
		intensity = 0f;
	}

	public void Add(MotionblurAsset value, float weight)
	{
		intensity += value.intensity * weight;
	}

	public void Apply(VolumeTimelineContainer container)
	{
		if (container.comps.TryGetValue(typeof(MotionBlur), out var value))
		{
			MotionBlur motionBlur = value as MotionBlur;
			if (motionBlur != null)
			{
				motionBlur.intensity.value = intensity;
			}
		}
	}
}

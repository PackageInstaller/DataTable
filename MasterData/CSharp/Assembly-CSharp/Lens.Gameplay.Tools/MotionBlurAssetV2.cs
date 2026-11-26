using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class MotionBlurAssetV2 : PlayableBehaviour
{
	[HideInInspector]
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

	[Header("Blur params")]
	public Downsampling downsampling = Downsampling.None;

	[Tooltip("Downsample used for blur target textures")]
	[Range(0f, 4f)]
	public int blurredDownSample;

	[HideInInspector]
	public float blurRadius = 0.15f;

	[Tooltip("Whether use speedScaler set by script or blur by camera movement")]
	public bool useSpeedScaler = true;

	[Tooltip("Property to control blur on different speed, i.e. to disable blur by mouse look")]
	[Range(0f, 1f)]
	public float speedScaler = 1f;

	[HideInInspector]
	[Range(1f, 4f)]
	public int blurStepsCount = 2;

	[Tooltip("Use depth to blur more close objects and less far objects (skybox is the farthest)")]
	public bool depthAwareBlur;

	[Tooltip("Amount of shifting of depth zero-point (far plane, horizon) - blur factor for skybox")]
	[Range(0f, 1f)]
	public float depthShift;

	[NonSerialized]
	[Tooltip("Power of blur on screen edges in relation to center")]
	public float sideToCenterRatio;

	[NonSerialized]
	[Tooltip("Screen center blur factor (minimum)")]
	[Range(0f, 1f)]
	public float blurCenterFactor = 0.5f;

	[NonSerialized]
	[Tooltip("Shape factor of blur ellipse")]
	[Range(0f, 2f)]
	public float blurSquareRatio = 1f;

	[Tooltip("Scaler to multiply blur radius by camera movement")]
	public float cameraMovementScaler = 100f;

	[Header("Static blur - dynamic disabled")]
	public bool useStaticBlur;

	public float staticBlurRadius;

	[Range(-0.5f, 0.5f)]
	public float xOffset;

	[Range(-0.5f, 0.5f)]
	public float yOffset;

	[Range(0f, 1f)]
	public float smoothFactor = 0.025f;

	public MotionBlurParamsV3 Props => props;

	public void UpdateProps(double duration)
	{
		props.blurRadius = GetBlurRadius(duration);
		UpdateMotionBlurParam();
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

	private void UpdateMotionBlurParam()
	{
		props.downsampling = downsampling;
		props.blurredDownSample = blurredDownSample;
		props.useSpeedScaler = useSpeedScaler;
		props.speedScaler = speedScaler;
		props.blurStepsCount = blurStepsCount;
		props.depthAwareBlur = depthAwareBlur;
		props.depthShift = depthShift;
		props.sideToCenterRatio = sideToCenterRatio;
		props.blurCenterFactor = blurCenterFactor;
		props.blurSquareRatio = blurSquareRatio;
		props.cameraMovementScaler = cameraMovementScaler;
		props.useStaticBlur = useStaticBlur;
		props.staticBlurRadius = staticBlurRadius;
		props.xOffset = xOffset;
		props.yOffset = yOffset;
		props.smoothFactor = smoothFactor;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		currentTime = playable.GetTime();
	}
}
[Serializable]
public class MotionblurAssetV2 : PlayableBehaviour
{
	[Range(0f, 10f)]
	public float intensity;

	public MotionBlurQuality quality;

	private VolumeProfile m_volumeProfile;

	private int m_ProfileHandleId;

	private bool m_IsSetupPorfile;

	private bool m_init;

	private MotionBlur m_motionBlur;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Release();
	}

	public void SetVolumeProfile(VolumeProfile volumeProfile)
	{
		m_volumeProfile = volumeProfile;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (!m_init)
		{
			m_init = true;
		}
		if (!m_IsSetupPorfile && m_volumeProfile != null)
		{
			m_IsSetupPorfile = true;
			m_ProfileHandleId = VolumeProfileManager.Add(m_volumeProfile, TrackUtility.CheckVolumeType(m_volumeProfile));
			m_volumeProfile.TryGet<MotionBlur>(out m_motionBlur);
		}
		if (m_motionBlur != null)
		{
			if (m_motionBlur.quality.value != quality)
			{
				m_motionBlur.quality = new MotionBlurQualityParameter(quality);
			}
			m_motionBlur.intensity.value = intensity;
		}
	}

	private void Release()
	{
		if (m_init)
		{
			m_init = false;
		}
		if (m_ProfileHandleId > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandleId);
			m_ProfileHandleId = 0;
		}
		m_IsSetupPorfile = false;
	}
}

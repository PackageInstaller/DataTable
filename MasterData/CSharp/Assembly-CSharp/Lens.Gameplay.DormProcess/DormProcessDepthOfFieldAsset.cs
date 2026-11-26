using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDepthOfFieldAsset : PlayableBehaviour
{
	public DepthOfFieldMode mode;

	[Range(0f, 10f)]
	public float gaussianStart = 1f;

	[Range(0f, 150f)]
	public float gaussianEnd = 30f;

	[Range(0.01f, 3f)]
	public float gaussianMaxRadius = 1f;

	public bool highQualitySampling;

	[Range(0f, 100f)]
	public float focusDistance = 10f;

	[Range(1f, 64f)]
	public float aperture = 10f;

	[Range(1f, 300f)]
	public float focalLength = 10f;

	[Range(3f, 9f)]
	public int bladeCount = 5;

	[Range(0f, 1f)]
	public float bladeCurvature = 1f;

	[Range(-180f, 180f)]
	public float bladeRotation;

	public float nearFocusStart;

	public float nearFocusEnd = 5f;

	public float farFocusStart = 10f;

	public float farFocusEnd = 20f;

	[Range(3f, 3f)]
	public int nearSampleCount = 3;

	[Range(0f, 8f)]
	public float nearMaxRadius = 4f;

	[Range(3f, 3f)]
	public int farSampleCount = 3;

	[Range(0f, 16f)]
	public float farMaxRadius = 8f;

	public bool isEnableAdvanceParam;

	[Range(1f, 3f)]
	public int iterNum = 2;

	[Range(0.01f, 100f)]
	public float transit = 1f;

	private const float DefaultTransit = 1f;

	private const int DefaultIterNum = 2;

	private VolumeProfile m_VolumeProfile;

	private int m_ProfileHandle;

	private DepthOfField m_DepthOfField;

	private bool IsAutoRelease => false;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (IsAutoRelease)
		{
			Release();
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		if (IsAutoRelease)
		{
			Release();
		}
	}

	public void SetVolumeProfile(VolumeProfile volumeProfile)
	{
		m_VolumeProfile = volumeProfile;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		InitVolumeProfile();
		if (m_ProfileHandle > 0 && m_DepthOfField == null)
		{
			m_VolumeProfile.TryGet<DepthOfField>(out m_DepthOfField);
		}
		if (!(m_DepthOfField == null))
		{
			m_DepthOfField.active = true;
			SetParameter(m_DepthOfField.mode, mode);
			SetParameter(m_DepthOfField.gaussianStart, gaussianStart);
			SetParameter(m_DepthOfField.gaussianEnd, gaussianEnd);
			SetParameter(m_DepthOfField.gaussianMaxRadius, gaussianMaxRadius);
			SetParameter(m_DepthOfField.highQualitySampling, highQualitySampling);
			SetParameter(m_DepthOfField.focusDistance, focusDistance);
			SetParameter(m_DepthOfField.aperture, aperture);
			SetParameter(m_DepthOfField.bladeCount, bladeCount);
			SetParameter(m_DepthOfField.focalLength, focalLength);
			SetParameter(m_DepthOfField.bladeCurvature, bladeCurvature);
			SetParameter(m_DepthOfField.bladeRotation, bladeRotation);
			SetParameter(m_DepthOfField.transit, isEnableAdvanceParam ? transit : 1f);
			SetParameter(m_DepthOfField.iterNum, isEnableAdvanceParam ? iterNum : 2);
			SetParameter(m_DepthOfField.nearFocusStart, nearFocusStart);
			SetParameter(m_DepthOfField.nearFocusEnd, nearFocusEnd);
			SetParameter(m_DepthOfField.farFocusStart, farFocusStart);
			SetParameter(m_DepthOfField.farFocusEnd, farFocusEnd);
			SetParameter(m_DepthOfField.nearSampleCount, nearSampleCount);
			SetParameter(m_DepthOfField.nearMaxBlur, nearMaxRadius);
			SetParameter(m_DepthOfField.farSampleCount, farSampleCount);
			SetParameter(m_DepthOfField.farMaxBlur, farMaxRadius);
		}
	}

	private void InitVolumeProfile()
	{
		if (m_ProfileHandle == 0 && m_VolumeProfile != null)
		{
			m_ProfileHandle = VolumeProfileManager.Add(m_VolumeProfile, TrackUtility.CheckVolumeType(m_VolumeProfile));
		}
	}

	private static void SetParameter<T>(VolumeParameter<T> parameter, T value)
	{
		parameter.overrideState = true;
		parameter.value = value;
	}

	private void Release()
	{
		if (m_ProfileHandle > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandle);
		}
		m_ProfileHandle = 0;
		m_DepthOfField = null;
	}
}

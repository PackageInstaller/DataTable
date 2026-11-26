using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class DepthOfFieldMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	private struct BlendedParameters
	{
		private float m_GaussianStart;

		private float m_GaussianEnd;

		private float m_GaussianMaxRadius;

		private float m_FocusDistance;

		private float m_Aperture;

		private float m_FocalLength;

		private float m_BladeCurvature;

		private float m_BladeRotation;

		private float m_Transit;

		private float m_NearFocusStart;

		private float m_NearFocusEnd;

		private float m_FarFocusStart;

		private float m_FarFocusEnd;

		private float m_NearMaxRadius;

		private float m_FarMaxRadius;

		public void Add(DepthOfFieldAsset asset, float weight)
		{
			m_GaussianStart += asset.gaussianStart * weight;
			m_GaussianEnd += asset.gaussianEnd * weight;
			m_GaussianMaxRadius += asset.gaussianMaxRadius * weight;
			m_FocusDistance += asset.focusDistance * weight;
			m_Aperture += asset.aperture * weight;
			m_FocalLength += asset.focalLength * weight;
			m_BladeCurvature += asset.bladeCurvature * weight;
			m_BladeRotation += asset.bladeRotation * weight;
			m_Transit += asset.transit * weight;
			m_NearFocusStart += asset.nearFocusStart * weight;
			m_NearFocusEnd += asset.nearFocusEnd * weight;
			m_FarFocusStart += asset.farFocusStart * weight;
			m_FarFocusEnd += asset.farFocusEnd * weight;
			m_NearMaxRadius += asset.nearMaxRadius * weight;
			m_FarMaxRadius += asset.farMaxRadius * weight;
		}

		public void ApplyTo(DepthOfField depthOfField, DepthOfFieldAsset primary, float totalWeight)
		{
			float num = 1f / totalWeight;
			depthOfField.active = true;
			SetParameter(depthOfField.mode, primary.mode);
			SetParameter(depthOfField.gaussianStart, m_GaussianStart * num);
			SetParameter(depthOfField.gaussianEnd, m_GaussianEnd * num);
			SetParameter(depthOfField.gaussianMaxRadius, m_GaussianMaxRadius * num);
			SetParameter(depthOfField.highQualitySampling, primary.highQualitySampling);
			SetParameter(depthOfField.focusDistance, m_FocusDistance * num);
			SetParameter(depthOfField.aperture, m_Aperture * num);
			SetParameter(depthOfField.bladeCount, primary.bladeCount);
			SetParameter(depthOfField.focalLength, m_FocalLength * num);
			SetParameter(depthOfField.bladeCurvature, m_BladeCurvature * num);
			SetParameter(depthOfField.bladeRotation, m_BladeRotation * num);
			SetParameter(depthOfField.transit, primary.isEnableAdvanceParam ? (m_Transit * num) : 1f);
			SetParameter(depthOfField.iterNum, primary.isEnableAdvanceParam ? primary.iterNum : 2);
			SetParameter(depthOfField.nearFocusStart, m_NearFocusStart * num);
			SetParameter(depthOfField.nearFocusEnd, m_NearFocusEnd * num);
			SetParameter(depthOfField.farFocusStart, m_FarFocusStart * num);
			SetParameter(depthOfField.farFocusEnd, m_FarFocusEnd * num);
			SetParameter(depthOfField.nearSampleCount, primary.nearSampleCount);
			SetParameter(depthOfField.nearMaxBlur, m_NearMaxRadius * num);
			SetParameter(depthOfField.farSampleCount, primary.farSampleCount);
			SetParameter(depthOfField.farMaxBlur, m_FarMaxRadius * num);
		}

		private static void SetParameter<T>(VolumeParameter<T> parameter, T value)
		{
			parameter.overrideState = true;
			parameter.value = value;
		}
	}

	internal VolumeProfile m_DepthOfFieldVolumeProfile;

	private int m_ProfileHandle;

	private DepthOfField m_depthOfField;

	private BlendedParameters m_LastAppliedParameters;

	private DepthOfFieldAsset m_LastAppliedPrimary;

	private float m_LastAppliedTotalWeight;

	private bool m_HasLastAppliedParameters;

	private double m_LastProcessedTime = double.NegativeInfinity;

	private bool isFragmentRegister;

	public override void OnGraphStart(Playable playable)
	{
		StoryFragment storyFragment = AzurWorld.StoryMgr?.Section?.CurrentFragment;
		if ((bool)storyFragment)
		{
			storyFragment.RegisterLifecycle(this);
			isFragmentRegister = true;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (m_ProfileHandle <= 0 && !(m_DepthOfFieldVolumeProfile == null))
		{
			m_ProfileHandle = VolumeProfileManager.Add(m_DepthOfFieldVolumeProfile, TrackUtility.CheckVolumeType(m_DepthOfFieldVolumeProfile));
			Volume volume = VolumeProfileManager.GetVolume(m_ProfileHandle);
			if (volume != null && volume.profile != null)
			{
				volume.profile.TryGet<DepthOfField>(out m_depthOfField);
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_depthOfField == null)
		{
			return;
		}
		double time = playable.GetTime();
		if (time < m_LastProcessedTime)
		{
			ClearLastAppliedParameters();
		}
		m_LastProcessedTime = time;
		BlendedParameters parameters = default;
		DepthOfFieldAsset depthOfFieldAsset = null;
		float num = 0f;
		float num2 = float.MinValue;
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			if (Mathf.Approximately(inputWeight, 0f))
			{
				continue;
			}
			DepthOfFieldAsset behaviour = ((ScriptPlayable<DepthOfFieldAsset>)playable.GetInput(i)).GetBehaviour();
			if (behaviour != null)
			{
				parameters.Add(behaviour, inputWeight);
				num += inputWeight;
				if (inputWeight >= num2)
				{
					depthOfFieldAsset = behaviour;
					num2 = inputWeight;
				}
			}
		}
		if (depthOfFieldAsset == null || Mathf.Approximately(num, 0f))
		{
			if (m_HasLastAppliedParameters)
			{
				m_LastAppliedParameters.ApplyTo(m_depthOfField, m_LastAppliedPrimary, m_LastAppliedTotalWeight);
			}
			else
			{
				ResetDepthOfFieldOverrides();
			}
		}
		else
		{
			parameters.ApplyTo(m_depthOfField, depthOfFieldAsset, num);
			CacheLastAppliedParameters(parameters, depthOfFieldAsset, num);
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (!isFragmentRegister)
		{
			ReleaseDepthOfField();
		}
		else if (!Application.isPlaying)
		{
			ReleaseDepthOfField();
		}
	}

	private void ResetDepthOfFieldOverrides()
	{
		if (!(m_depthOfField == null))
		{
			m_depthOfField.active = false;
			m_depthOfField.mode.overrideState = false;
			m_depthOfField.gaussianStart.overrideState = false;
			m_depthOfField.gaussianEnd.overrideState = false;
			m_depthOfField.gaussianMaxRadius.overrideState = false;
			m_depthOfField.highQualitySampling.overrideState = false;
			m_depthOfField.focusDistance.overrideState = false;
			m_depthOfField.aperture.overrideState = false;
			m_depthOfField.bladeCount.overrideState = false;
			m_depthOfField.focalLength.overrideState = false;
			m_depthOfField.bladeCurvature.overrideState = false;
			m_depthOfField.bladeRotation.overrideState = false;
			m_depthOfField.transit.overrideState = false;
			m_depthOfField.iterNum.overrideState = false;
			m_depthOfField.nearFocusStart.overrideState = false;
			m_depthOfField.nearFocusEnd.overrideState = false;
			m_depthOfField.farFocusStart.overrideState = false;
			m_depthOfField.farFocusEnd.overrideState = false;
			m_depthOfField.nearSampleCount.overrideState = false;
			m_depthOfField.nearMaxBlur.overrideState = false;
			m_depthOfField.farSampleCount.overrideState = false;
			m_depthOfField.farMaxBlur.overrideState = false;
		}
	}

	private void ReleaseDepthOfField()
	{
		ResetDepthOfFieldOverrides();
		if (m_ProfileHandle > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandle);
		}
		m_ProfileHandle = 0;
		m_depthOfField = null;
		ClearLastAppliedParameters();
	}

	private void CacheLastAppliedParameters(BlendedParameters parameters, DepthOfFieldAsset primary, float totalWeight)
	{
		m_LastAppliedParameters = parameters;
		m_LastAppliedPrimary = primary;
		m_LastAppliedTotalWeight = totalWeight;
		m_HasLastAppliedParameters = true;
	}

	private void ClearLastAppliedParameters()
	{
		m_LastAppliedParameters = default;
		m_LastAppliedPrimary = null;
		m_LastAppliedTotalWeight = 0f;
		m_HasLastAppliedParameters = false;
		m_LastProcessedTime = double.NegativeInfinity;
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		ReleaseDepthOfField();
	}
}

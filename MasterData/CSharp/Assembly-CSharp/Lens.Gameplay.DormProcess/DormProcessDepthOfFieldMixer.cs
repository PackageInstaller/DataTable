using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.DormProcess;

public class DormProcessDepthOfFieldMixer : PlayableBehaviour
{
	internal VolumeProfile m_DepthOfFieldVolumeProfile;

	private DepthOfField m_depthOfField;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			playable.GetInputWeight(i);
			((ScriptPlayable<DormProcessDepthOfFieldAsset>)playable.GetInput(i)).GetBehaviour()?.SetVolumeProfile(m_DepthOfFieldVolumeProfile);
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
	}

	private void ResetDepthOfFieldOverrides()
	{
		if (!(m_DepthOfFieldVolumeProfile == null) && (!(m_depthOfField == null) || m_DepthOfFieldVolumeProfile.TryGet<DepthOfField>(out m_depthOfField)))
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
}

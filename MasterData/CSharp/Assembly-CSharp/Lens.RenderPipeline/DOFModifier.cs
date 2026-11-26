using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class DOFModifier : MonoBehaviour
{
	public Volume volume;

	public DepthOfFieldMode mode;

	public float gaussianStart = 10f;

	public float gaussianEnd = 30f;

	[Range(0.5f, 1.5f)]
	public float gaussianMaxRadius = 1f;

	public bool highQualitySampling;

	public float focusDistance = 10f;

	[Range(1f, 32f)]
	public float aperture = 5.6f;

	[Range(1f, 300f)]
	public float focusLength = 50f;

	[Range(3f, 9f)]
	public int bladeCount = 5;

	[Range(0f, 1f)]
	public float bladeCurvature = 1f;

	[Range(-180f, 180f)]
	public float bladeRotation;

	[Range(1f, 5f)]
	public int iterNum = 2;

	[Range(0.01f, 100f)]
	public float transit = 1f;

	private DepthOfField dofProfile;

	private void OnEnable()
	{
		if (volume == null)
		{
			TryGetComponent<Volume>(out volume);
		}
		if ((bool)volume && (bool)volume.Profile)
		{
			volume.Profile.TryGet<DepthOfField>(out dofProfile);
			if ((bool)dofProfile)
			{
				mode = dofProfile.mode.value;
				gaussianStart = dofProfile.gaussianStart.value;
				gaussianEnd = dofProfile.gaussianEnd.value;
				gaussianMaxRadius = dofProfile.gaussianMaxRadius.value;
				highQualitySampling = dofProfile.highQualitySampling.value;
				focusDistance = dofProfile.focusDistance.value;
				aperture = dofProfile.aperture.value;
				focusLength = dofProfile.focalLength.value;
				bladeCount = dofProfile.bladeCount.value;
				bladeCurvature = dofProfile.bladeCurvature.value;
				bladeRotation = dofProfile.bladeRotation.value;
				iterNum = dofProfile.iterNum.value;
				transit = dofProfile.transit.value;
			}
		}
	}

	private void OnDisable()
	{
		volume = null;
		dofProfile = null;
	}

	private void Update()
	{
		if (!(dofProfile == null))
		{
			dofProfile.mode.value = mode;
			dofProfile.gaussianStart.value = gaussianStart;
			dofProfile.gaussianEnd.value = gaussianEnd;
			dofProfile.gaussianMaxRadius.value = gaussianMaxRadius;
			dofProfile.highQualitySampling.value = highQualitySampling;
			dofProfile.focusDistance.value = focusDistance;
			dofProfile.aperture.value = aperture;
			dofProfile.focalLength.value = focusLength;
			dofProfile.bladeCount.value = bladeCount;
			dofProfile.bladeCurvature.value = bladeCurvature;
			dofProfile.bladeRotation.value = bladeRotation;
			dofProfile.iterNum.value = iterNum;
			dofProfile.transit.value = transit;
		}
	}
}

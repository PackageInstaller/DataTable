using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class RadialBlurModifier : MonoBehaviour
{
	public Volume volume;

	public bool isEnabled;

	[Header("Blur")]
	public RadialBlur.BlurType blurType = RadialBlur.BlurType.GaussianBlur;

	[Range(1f, 8f)]
	public int blurIteration = 3;

	[Range(0f, 5f)]
	public float blurScale = 1f;

	[Header("Radial Blur")]
	public RadialBlur.RadialBlurDir radialBlurDir = RadialBlur.RadialBlurDir.Out;

	public bool affectCenter;

	[Range(1f, 16f)]
	public int radialBlurIteration = 3;

	[Range(0f, 3f)]
	public float radialBlurScale = 0.1f;

	[Header("Range")]
	[Range(0f, 1f)]
	public float range1;

	[Range(0f, 2f)]
	public float range1FallOff;

	[Range(0f, 1f)]
	public float range2 = 1f;

	[Range(0f, 1f)]
	public float range2FallOff;

	[Range(0f, 1f)]
	public float intensity = 1f;

	private RadialBlur profile;

	private void OnEnable()
	{
		if (volume == null)
		{
			TryGetComponent<Volume>(out volume);
		}
		if ((bool)volume && (bool)volume.sharedProfile)
		{
			volume.sharedProfile.TryGet<RadialBlur>(out profile);
			if ((bool)profile)
			{
				isEnabled = profile.isEnabled.value;
				blurType = profile.blurType.value;
				blurIteration = profile.BlurIteration.value;
				blurScale = profile.BlurScale.value;
				radialBlurDir = profile.radialBlurDir.value;
				affectCenter = profile.affectCenter.value;
				radialBlurIteration = profile.RadialBlurIteration.value;
				radialBlurScale = profile.RadialBlurScale.value;
				range1 = profile.Range1.value;
				range1FallOff = profile.Range1FallOff.value;
				range2 = profile.Range2.value;
				range2FallOff = profile.Range2FallOff.value;
				intensity = profile.Intensity.value;
			}
		}
	}

	private void OnDisable()
	{
		if ((bool)profile)
		{
			profile.isEnabled.value = false;
		}
		volume = null;
		profile = null;
	}

	private void Update()
	{
		if (!(profile == null))
		{
			profile.isEnabled.value = isEnabled;
			profile.blurType.value = blurType;
			profile.BlurIteration.value = blurIteration;
			profile.BlurScale.value = blurScale;
			profile.radialBlurDir.value = radialBlurDir;
			profile.affectCenter.value = affectCenter;
			profile.RadialBlurIteration.value = radialBlurIteration;
			profile.RadialBlurScale.value = radialBlurScale;
			profile.Range1.value = range1;
			profile.Range1FallOff.value = range1FallOff;
			profile.Range2.value = range2;
			profile.Range2FallOff.value = range2FallOff;
			profile.Intensity.value = intensity;
		}
	}
}

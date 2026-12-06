using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[RequireComponent(typeof(Volume))]
public class PostEffectAnimation : SerializedMonoBehaviour
{
	[SerializeField]
	public ChromaticAberrationSetting chromaticAberrationSetting;

	[SerializeField]
	public RadialBlurSetting radialBlurSetting;

	[SerializeField]
	public BarrelDistortionSetting barrelDistortionSetting;

	private Volume NGIIIJKBPKB;

	private ChromaticAberration PCJGEKCKLMP;

	private RadialBlur LADIGPKCLHG;

	private BarrelDistortion DAAGOLIGIIP;

	private void MAPHGEFAJPE()
	{
		if ((bool)PCJGEKCKLMP && chromaticAberrationSetting.isActive.value)
		{
			if (chromaticAberrationSetting.isActive.isEnabled)
			{
				PCJGEKCKLMP.active = chromaticAberrationSetting.isActive.value;
			}
			if (chromaticAberrationSetting.intensity.isEnabled)
			{
				PCJGEKCKLMP.intensity.Override(chromaticAberrationSetting.intensity.value);
			}
		}
	}

	private void CKGEDCOPOEB()
	{
		if ((bool)LADIGPKCLHG && radialBlurSetting.isActive.value)
		{
			if (radialBlurSetting.isActive.isEnabled)
			{
				LADIGPKCLHG.active = radialBlurSetting.isActive.value;
			}
			if (radialBlurSetting.intensity.isEnabled)
			{
				LADIGPKCLHG.intensity.Override(radialBlurSetting.intensity.value);
			}
			if (radialBlurSetting.center.isEnabled)
			{
				Vector2 x = new Vector2(radialBlurSetting.center.x, radialBlurSetting.center.y);
				LADIGPKCLHG.center.Override(x);
			}
		}
	}

	private void FOLHHCNGIMJ()
	{
		if ((bool)DAAGOLIGIIP && barrelDistortionSetting.isActive.value)
		{
			if (barrelDistortionSetting.isActive.isEnabled)
			{
				DAAGOLIGIIP.active = barrelDistortionSetting.isActive.value;
			}
			if (barrelDistortionSetting.enabled.isEnabled)
			{
				DAAGOLIGIIP.enabled.Override(barrelDistortionSetting.enabled.value);
			}
			if (barrelDistortionSetting.intensity.isEnabled)
			{
				DAAGOLIGIIP.intensity.Override(barrelDistortionSetting.intensity.value);
			}
			if (barrelDistortionSetting.keepWidth.isEnabled)
			{
				DAAGOLIGIIP.keepWidth.Override(barrelDistortionSetting.keepWidth.value);
			}
			if (barrelDistortionSetting.k1.isEnabled)
			{
				DAAGOLIGIIP.k1.Override(barrelDistortionSetting.k1.value);
			}
			if (barrelDistortionSetting.k2.isEnabled)
			{
				DAAGOLIGIIP.k2.Override(barrelDistortionSetting.k2.value);
			}
			if (barrelDistortionSetting.k3.isEnabled)
			{
				DAAGOLIGIIP.k3.Override(barrelDistortionSetting.k3.value);
			}
		}
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<ChromaticAberration>(out PCJGEKCKLMP);
			NGIIIJKBPKB.profile.TryGet<RadialBlur>(out LADIGPKCLHG);
			NGIIIJKBPKB.profile.TryGet<BarrelDistortion>(out DAAGOLIGIIP);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<ChromaticAberration>(out PCJGEKCKLMP);
			NGIIIJKBPKB.sharedProfile.TryGet<RadialBlur>(out LADIGPKCLHG);
			NGIIIJKBPKB.sharedProfile.TryGet<BarrelDistortion>(out DAAGOLIGIIP);
		}
	}

	private void Update()
	{
		MAPHGEFAJPE();
		CKGEDCOPOEB();
		FOLHHCNGIMJ();
	}
}

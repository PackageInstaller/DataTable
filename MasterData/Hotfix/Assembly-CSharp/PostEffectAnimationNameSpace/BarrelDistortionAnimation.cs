using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[RequireComponent(typeof(Volume))]
[AddComponentMenu("PostEffectAnimation/BarrelDistortionAnimation")]
public class BarrelDistortionAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private BarrelDistortion DAAGOLIGIIP;

	[SerializeField]
	public BarrelDistortionSetting barrelDistortionSetting;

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
			NGIIIJKBPKB.profile.TryGet<BarrelDistortion>(out DAAGOLIGIIP);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<BarrelDistortion>(out DAAGOLIGIIP);
		}
	}

	private void Update()
	{
		FOLHHCNGIMJ();
	}
}

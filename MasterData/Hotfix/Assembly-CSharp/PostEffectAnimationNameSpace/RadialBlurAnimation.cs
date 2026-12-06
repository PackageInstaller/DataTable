using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[AddComponentMenu("PostEffectAnimation/RadialBlurAnimation")]
[RequireComponent(typeof(Volume))]
[ExecuteInEditMode]
public class RadialBlurAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private RadialBlur LADIGPKCLHG;

	[SerializeField]
	public RadialBlurSetting radialBlurSetting;

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<RadialBlur>(out LADIGPKCLHG);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<RadialBlur>(out LADIGPKCLHG);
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

	private void Update()
	{
		CKGEDCOPOEB();
	}
}

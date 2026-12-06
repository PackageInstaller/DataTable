using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[AddComponentMenu("PostEffectAnimation/ColorAdjustmentsAnimation")]
[RequireComponent(typeof(Volume))]
public class ColorAdjustmentsAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private ColorAdjustments FIKPLDOHGLF;

	[SerializeField]
	public ColorAdjustmentsSetting colorAdjustmentsSetting;

	private void OKANFBNMDKC()
	{
		if ((bool)FIKPLDOHGLF && colorAdjustmentsSetting.isActive.value)
		{
			if (colorAdjustmentsSetting.isActive.isEnabled)
			{
				FIKPLDOHGLF.active = colorAdjustmentsSetting.isActive.value;
			}
			if (colorAdjustmentsSetting.postExposure.isEnabled)
			{
				FIKPLDOHGLF.postExposure.Override(colorAdjustmentsSetting.postExposure.value);
			}
			if (colorAdjustmentsSetting.contrast.isEnabled)
			{
				FIKPLDOHGLF.contrast.Override(colorAdjustmentsSetting.contrast.value);
			}
			if (colorAdjustmentsSetting.colorFilter.isEnabled)
			{
				FIKPLDOHGLF.colorFilter.Override(colorAdjustmentsSetting.colorFilter.value);
			}
			if (colorAdjustmentsSetting.hueShift.isEnabled)
			{
				FIKPLDOHGLF.hueShift.Override(colorAdjustmentsSetting.hueShift.value);
			}
			if (colorAdjustmentsSetting.saturation.isEnabled)
			{
				FIKPLDOHGLF.saturation.Override(colorAdjustmentsSetting.saturation.value);
			}
		}
	}

	private void Update()
	{
		OKANFBNMDKC();
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<ColorAdjustments>(out FIKPLDOHGLF);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<ColorAdjustments>(out FIKPLDOHGLF);
		}
	}
}

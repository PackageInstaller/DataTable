using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[AddComponentMenu("PostEffectAnimation/LensDistortionAnimation")]
[RequireComponent(typeof(Volume))]
public class LensDistortionAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private LensDistortion ONENDLFDHIC;

	[SerializeField]
	public LensDistortionSetting lensDistortionSetting;

	private void Update()
	{
		NJLEABAAIMD();
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<LensDistortion>(out ONENDLFDHIC);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<LensDistortion>(out ONENDLFDHIC);
		}
	}

	private void NJLEABAAIMD()
	{
		if ((bool)ONENDLFDHIC && lensDistortionSetting.isActive.value)
		{
			if (lensDistortionSetting.isActive.isEnabled)
			{
				ONENDLFDHIC.active = lensDistortionSetting.isActive.value;
			}
			if (lensDistortionSetting.intensity.isEnabled)
			{
				ONENDLFDHIC.intensity.Override(lensDistortionSetting.intensity.value);
			}
			if (lensDistortionSetting.xMultiplier.isEnabled)
			{
				ONENDLFDHIC.xMultiplier.Override(lensDistortionSetting.xMultiplier.value);
			}
			if (lensDistortionSetting.yMultiplier.isEnabled)
			{
				ONENDLFDHIC.yMultiplier.Override(lensDistortionSetting.yMultiplier.value);
			}
			if (lensDistortionSetting.center.isEnabled)
			{
				ONENDLFDHIC.center.Override(lensDistortionSetting.center.value);
			}
			if (lensDistortionSetting.scale.isEnabled)
			{
				ONENDLFDHIC.scale.Override(lensDistortionSetting.scale.value);
			}
		}
	}
}

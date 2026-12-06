using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[RequireComponent(typeof(Volume))]
[AddComponentMenu("PostEffectAnimation/SplitScreenAnimation")]
public class SplitScreenAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private VolumeProfile EMFHHFBJIBH;

	private SplitScreen OCMGOJDHIPI;

	[SerializeField]
	public SplitScreenSetting splitScreenSetting = new SplitScreenSetting
	{
		isActive = new BoolParam
		{
			value = true
		},
		leftZoom = new Vector1Param
		{
			value = 1f
		},
		rightZoom = new Vector1Param
		{
			value = 1f
		},
		splitPosition = new Vector2Param
		{
			x = 50f,
			y = 50f
		},
		angle = new Vector1Param
		{
			value = 15f
		},
		lineWidth = new Vector1Param
		{
			value = 4f
		},
		lineColor = new ColorParam
		{
			color = Color.black
		}
	};

	private void Update()
	{
		AFKMJOLEIJH();
		DKMIEKOHHHL();
	}

	private void DKMIEKOHHHL()
	{
		if (!OCMGOJDHIPI)
		{
			return;
		}
		if (splitScreenSetting.isActive.isEnabled)
		{
			OCMGOJDHIPI.active = splitScreenSetting.isActive.value;
		}
		if (OCMGOJDHIPI.active)
		{
			if (splitScreenSetting.intensity.isEnabled)
			{
				OCMGOJDHIPI.intensity.Override(Mathf.Clamp01(splitScreenSetting.intensity.value));
			}
			if (splitScreenSetting.leftZoom.isEnabled)
			{
				OCMGOJDHIPI.leftZoom.Override(Mathf.Max(1f, splitScreenSetting.leftZoom.value));
			}
			if (splitScreenSetting.leftPan.isEnabled)
			{
				Vector2 x = new Vector2(0.25f, 0.5f) - splitScreenSetting.leftPan.value / (100f * Mathf.Max(1f, OCMGOJDHIPI.leftZoom.value));
				OCMGOJDHIPI.leftCenter.Override(x);
			}
			if (splitScreenSetting.rightZoom.isEnabled)
			{
				OCMGOJDHIPI.rightZoom.Override(Mathf.Max(1f, splitScreenSetting.rightZoom.value));
			}
			if (splitScreenSetting.rightPan.isEnabled)
			{
				Vector2 x2 = new Vector2(0.75f, 0.5f) - splitScreenSetting.rightPan.value / (100f * Mathf.Max(1f, OCMGOJDHIPI.rightZoom.value));
				OCMGOJDHIPI.rightCenter.Override(x2);
			}
			if (splitScreenSetting.splitPosition.isEnabled)
			{
				OCMGOJDHIPI.splitPosition.Override(splitScreenSetting.splitPosition.value / 100f);
			}
			if (splitScreenSetting.angle.isEnabled)
			{
				OCMGOJDHIPI.angle.Override(Mathf.Clamp(splitScreenSetting.angle.value, -89f, 89f));
			}
			if (splitScreenSetting.lineWidth.isEnabled)
			{
				OCMGOJDHIPI.lineWidth.Override(Mathf.Max(0f, splitScreenSetting.lineWidth.value));
			}
			if (splitScreenSetting.lineColor.isEnabled)
			{
				OCMGOJDHIPI.lineColor.Override(splitScreenSetting.lineColor.color);
			}
			if (splitScreenSetting.feather.isEnabled)
			{
				OCMGOJDHIPI.feather.Override(Mathf.Max(0f, splitScreenSetting.feather.value));
			}
		}
	}

	private void AFKMJOLEIJH()
	{
		if (!NGIIIJKBPKB)
		{
			return;
		}
		VolumeProfile volumeProfile = (Application.isPlaying ? NGIIIJKBPKB.profile : NGIIIJKBPKB.sharedProfile);
		if (!(EMFHHFBJIBH == volumeProfile) || !OCMGOJDHIPI)
		{
			EMFHHFBJIBH = volumeProfile;
			OCMGOJDHIPI = null;
			if ((bool)EMFHHFBJIBH)
			{
				EMFHHFBJIBH.TryGet<SplitScreen>(out OCMGOJDHIPI);
			}
		}
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		AFKMJOLEIJH();
	}
}

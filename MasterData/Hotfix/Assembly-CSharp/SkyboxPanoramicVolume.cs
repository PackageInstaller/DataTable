using System;
using UnityEngine;
using UnityEngine.Rendering;

public class SkyboxPanoramicVolume : MonoBehaviour
{
	[Serializable]
	public class SkyboxPanoramicData
	{
		public BoolParameter meshRendererMode;

		public Vector2Parameter fogAngleFade;

		public ColorParameter fogColor;

		public ColorParameter tint;

		public FloatParameter exposure;

		public FloatParameter saturation;

		public FloatParameter contrast;

		public FloatParameter sunSize;

		public FloatParameter sunSharp;

		public FloatParameter sunSizeConvergence;

		public FloatParameter rotation;

		public ICLEAOBIKKN sunOrMoon;

		public Vector3Parameter lightRotation;

		public FloatParameter lightIntensity;

		public Vector3Parameter mainLightRotation;

		public SkyboxPanoramicData(GFForSkyboxPanoramic IMJEPJKHLDA)
		{
			meshRendererMode = new BoolParameter(IMJEPJKHLDA.MeshRendererMode, overrideState: true);
			fogAngleFade = new Vector2Parameter(IMJEPJKHLDA.FogAngleFade, overrideState: true);
			fogColor = new ColorParameter(IMJEPJKHLDA.FogColor, overrideState: true);
			tint = new ColorParameter(IMJEPJKHLDA._Tint, overrideState: true);
			exposure = new FloatParameter(IMJEPJKHLDA._Exposure, overrideState: true);
			saturation = new FloatParameter(IMJEPJKHLDA._Saturation, overrideState: true);
			contrast = new FloatParameter(IMJEPJKHLDA._Contrast, overrideState: true);
			sunSize = new FloatParameter(IMJEPJKHLDA._SunSize, overrideState: true);
			sunSharp = new FloatParameter(IMJEPJKHLDA._SunSharp, overrideState: true);
			sunSizeConvergence = new FloatParameter(IMJEPJKHLDA._SunSizeConvergence, overrideState: true);
			rotation = new FloatParameter(IMJEPJKHLDA._Rotation, overrideState: true);
			sunOrMoon = new ICLEAOBIKKN(IMJEPJKHLDA.SunOrMoon, DOIKELMHJOD: true);
			Vector3 value = Vector3.zero;
			float value2 = 0f;
			if (IMJEPJKHLDA.sunLight != null)
			{
				value = IMJEPJKHLDA.sunLight.transform.localRotation.eulerAngles;
				value2 = IMJEPJKHLDA.sunLight.intensity;
			}
			lightRotation = new Vector3Parameter(value, overrideState: true);
			lightIntensity = new FloatParameter(value2, overrideState: true);
			GameObject gameObject = GameObject.Find("main_light");
			if (gameObject != null)
			{
				Light component = gameObject.GetComponent<Light>();
				if (gameObject != null)
				{
					mainLightRotation = new Vector3Parameter(component.transform.localRotation.eulerAngles, overrideState: true);
				}
			}
		}

		public void KHHAIAPMDAF(GFForSkyboxPanoramic IEELGIJIDAL)
		{
			if (meshRendererMode != null && meshRendererMode.overrideState)
			{
				IEELGIJIDAL.MeshRendererMode = meshRendererMode.value;
			}
			if (fogAngleFade != null && fogAngleFade.overrideState)
			{
				IEELGIJIDAL.FogAngleFade = fogAngleFade.value;
			}
			if (fogColor != null && fogColor.overrideState)
			{
				IEELGIJIDAL.FogColor = fogColor.value;
			}
			if (tint != null && tint.overrideState)
			{
				IEELGIJIDAL._Tint = tint.value;
			}
			if (exposure != null && exposure.overrideState)
			{
				IEELGIJIDAL._Exposure = exposure.value;
			}
			if (saturation != null && saturation.overrideState)
			{
				IEELGIJIDAL._Saturation = saturation.value;
			}
			if (contrast != null && contrast.overrideState)
			{
				IEELGIJIDAL._Contrast = contrast.value;
			}
			if (sunSize != null && sunSize.overrideState)
			{
				IEELGIJIDAL._SunSize = sunSize.value;
			}
			if (sunSharp != null && sunSharp.overrideState)
			{
				IEELGIJIDAL._SunSharp = sunSharp.value;
			}
			if (sunSizeConvergence != null && sunSizeConvergence.overrideState)
			{
				IEELGIJIDAL._SunSizeConvergence = sunSizeConvergence.value;
			}
			if (rotation != null && rotation.overrideState)
			{
				IEELGIJIDAL._Rotation = rotation.value;
			}
			if (sunOrMoon != null && sunOrMoon.overrideState)
			{
				IEELGIJIDAL.SunOrMoon = sunOrMoon.value;
			}
			if (lightRotation != null && lightRotation.overrideState)
			{
				Vector3 value = lightRotation.value;
				if (IEELGIJIDAL.sunLight != null)
				{
					IEELGIJIDAL.sunLight.transform.localRotation = Quaternion.Euler(value);
				}
			}
			if (lightIntensity != null && lightIntensity.overrideState && IEELGIJIDAL.sunLight != null)
			{
				IEELGIJIDAL.sunLight.intensity = lightIntensity.value;
			}
			if (mainLightRotation != null && mainLightRotation.overrideState)
			{
				GameObject gameObject = GameObject.Find("main_light");
				if (gameObject != null)
				{
					Light component = gameObject.GetComponent<Light>();
					if (gameObject != null)
					{
						component.transform.localRotation = Quaternion.Euler(mainLightRotation.value);
					}
				}
			}
			IEELGIJIDAL.MNEKCHKEIJP();
		}
	}

	public class ICLEAOBIKKN : VolumeParameter<GFForSkyboxPanoramic.CHNEOCDKBFL>
	{
		public ICLEAOBIKKN(GFForSkyboxPanoramic.CHNEOCDKBFL IMBDBDFDNLH, bool DOIKELMHJOD = false)
			: base(IMBDBDFDNLH, DOIKELMHJOD)
		{
		}
	}

	public SkyboxPanoramicData skyboxPanoramicData;

	private SkyboxPanoramicData AEJLFNEDOJE;

	private GFForSkyboxPanoramic JKLMLNPNGKI;

	private void OnEnable()
	{
		AEJLFNEDOJE = null;
		JKLMLNPNGKI = null;
		GFForSkyboxPanoramic gFForSkyboxPanoramic = UnityEngine.Object.FindObjectOfType<GFForSkyboxPanoramic>();
		if (gFForSkyboxPanoramic != null && skyboxPanoramicData != null)
		{
			AEJLFNEDOJE = new SkyboxPanoramicData(gFForSkyboxPanoramic);
			JKLMLNPNGKI = gFForSkyboxPanoramic;
			skyboxPanoramicData.KHHAIAPMDAF(JKLMLNPNGKI);
		}
	}

	private void OnDisable()
	{
		if (AEJLFNEDOJE != null && JKLMLNPNGKI != null)
		{
			AEJLFNEDOJE.KHHAIAPMDAF(JKLMLNPNGKI);
		}
		AEJLFNEDOJE = null;
		JKLMLNPNGKI = null;
	}

	public SkyboxPanoramicVolume()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class LightingInADayChar : MonoBehaviour
{
	public GameObject lightSetting;

	public GameObject gfLightSetting;

	public Light charLight;

	public LightingInADay LInADay;

	public ShaderLightSetting SLightSetting;

	public List<float> charLRotationX = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> charLRotationY = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> charLRotationZ = new List<float> { 0f, 0f, 0f, 0f };

	public List<Color> globalCol = new List<Color>
	{
		Color.black,
		Color.black,
		Color.black,
		Color.black
	};

	public List<Color> globalCelCol = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> globalHDCol = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<float> globalBloomSize = new List<float> { 1f, 1f, 1f, 1f };

	public List<Color> stdRampR = new List<Color>
	{
		Color.black,
		Color.black,
		Color.black,
		Color.black
	};

	public List<Color> stdRampG = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> stdRampB = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<float> celLightIntensity = new List<float> { 0f, 0f, 0f, 0f };

	public List<Color> celRampDecay = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	private float IBCMAMDGPPA;

	private int HCCCBNCAPOO;

	private int JFNPEHAGDKH = 1;

	private float FFKJBANHPAG;

	private float NBLLLMKIMAH;

	private float BCMDLGHHJIN;

	private void OnEnable()
	{
		if (lightSetting != null)
		{
			LInADay = lightSetting.GetComponent<LightingInADay>();
		}
		if (gfLightSetting != null)
		{
			SLightSetting = gfLightSetting.GetComponent<ShaderLightSetting>();
		}
	}

	private void Update()
	{
		if (LInADay != null && SLightSetting != null)
		{
			IBCMAMDGPPA = LInADay.passedTimeRation;
			HCCCBNCAPOO = LInADay.timePeriodInd1;
			JFNPEHAGDKH = LInADay.timePeriodInd2;
			if (charLight != null)
			{
				FFKJBANHPAG = Mathf.Lerp(charLRotationX.get_Item(HCCCBNCAPOO), charLRotationX.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
				NBLLLMKIMAH = Mathf.Lerp(charLRotationY.get_Item(HCCCBNCAPOO), charLRotationY.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
				BCMDLGHHJIN = Mathf.Lerp(charLRotationZ.get_Item(HCCCBNCAPOO), charLRotationZ.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
				charLight.transform.eulerAngles = new Vector3(FFKJBANHPAG, NBLLLMKIMAH, BCMDLGHHJIN);
			}
			SLightSetting.charGlobalColor = Color.Lerp(globalCol.get_Item(HCCCBNCAPOO), globalCol.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalCelColor = Color.Lerp(globalCelCol.get_Item(HCCCBNCAPOO), globalCelCol.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charHeightDecayColor = Color.Lerp(globalHDCol.get_Item(HCCCBNCAPOO), globalHDCol.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalBloomSize = Mathf.Clamp01(Mathf.Lerp(globalBloomSize.get_Item(HCCCBNCAPOO), globalBloomSize.get_Item(JFNPEHAGDKH), IBCMAMDGPPA));
			SLightSetting.charGlobalStdRampR = Color.Lerp(stdRampR.get_Item(HCCCBNCAPOO), stdRampR.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalStdRampG = Color.Lerp(stdRampG.get_Item(HCCCBNCAPOO), stdRampG.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalStdRampB = Color.Lerp(stdRampB.get_Item(HCCCBNCAPOO), stdRampB.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalCelIndirectLightIntensity = Mathf.Lerp(celLightIntensity.get_Item(HCCCBNCAPOO), celLightIntensity.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
			SLightSetting.charGlobalCelRampDecay = Color.Lerp(celRampDecay.get_Item(HCCCBNCAPOO), celRampDecay.get_Item(JFNPEHAGDKH), IBCMAMDGPPA);
		}
	}
}

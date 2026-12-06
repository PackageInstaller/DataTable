using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class LightingInADay : MonoBehaviour
{
	[Serializable]
	public struct FloatArr
	{
		public float[] theFloatArray;
	}

	[Serializable]
	public struct ColorArr
	{
		public Color[] theColorArray;
	}

	public static float globalTime;

	public bool transitionOn;

	public GameObject targetLightSetting;

	public float transitionTime = 8f;

	public float transPassedTime;

	public float transPassedRatio;

	public float gameTimeSpeed = 60f;

	public bool customizedTime;

	[Range(0f, 24f)]
	public float currentTime = 6f;

	public List<float> periodStart = new List<float> { 21.5f, 3.5f, 9.5f, 15.5f };

	public List<float> periodEnd = new List<float> { 2.5f, 8.5f, 14.5f, 20.5f };

	public List<Light> dirLights = new List<Light>();

	public List<FloatArr> rotationXLists = new List<FloatArr>();

	public List<FloatArr> rotationYLists = new List<FloatArr>();

	public List<FloatArr> rotationZLists = new List<FloatArr>();

	public List<FloatArr> dirLIntensityLists = new List<FloatArr>();

	public List<ColorArr> dirLColorLists = new List<ColorArr>();

	public List<FloatArr> dirLShadowIntLists = new List<FloatArr>();

	public List<Light> pLights = new List<Light>();

	public List<FloatArr> pLIntensity = new List<FloatArr>();

	public List<FloatArr> pLRange = new List<FloatArr>();

	public List<ColorArr> pLColor = new List<ColorArr>();

	public List<GameObject> fxGameObjects = new List<GameObject>();

	public List<FloatArr> fxRotationX = new List<FloatArr>();

	public List<FloatArr> fxRotationY = new List<FloatArr>();

	public List<FloatArr> fxRotationZ = new List<FloatArr>();

	public List<FloatArr> fxPositionX = new List<FloatArr>();

	public List<FloatArr> fxPositionY = new List<FloatArr>();

	public List<FloatArr> fxPositionZ = new List<FloatArr>();

	public List<FloatArr> fxScaleX = new List<FloatArr>();

	public List<FloatArr> fxScaleY = new List<FloatArr>();

	public List<FloatArr> fxScaleZ = new List<FloatArr>();

	public GameObject postEffect;

	public List<string> period = new List<string> { "Night", "Morning", "Noon", "Dusk" };

	public List<string> periodStartRange = new List<string> { "<24", "", "", "<24" };

	public List<string> periodEndRange = new List<string> { ">0", "", "", "<24 " };

	public List<float> rotationX = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> rotationY = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> rotationZ = new List<float> { 0f, 0f, 0f, 0f };

	public List<Color> dirLColor = new List<Color>
	{
		Color.blue,
		Color.yellow,
		Color.white,
		Color.red
	};

	public List<float> dirLIntensity = new List<float> { 0.5f, 1f, 1f, 1f };

	public List<Color> ambientSkyColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> ambientEquatorColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> ambientGroundColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> fogColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<float> fogStart = new List<float> { 15f, 15f, 15f, 15f };

	public List<float> fogEnd = new List<float> { 35f, 35f, 35f, 35f };

	public Material skyMaterial;

	public List<Color> skyHorizonColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> skyZenithColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<Color> skyCloudColor = new List<Color>
	{
		Color.white,
		Color.white,
		Color.white,
		Color.white
	};

	public List<float> horizonFalloff = new List<float> { 0.5f, 0.5f, 0.5f, 0.5f };

	public List<float> skyOpacity = new List<float> { 1f, 1f, 1f, 1f };

	public List<float> cloudRotation = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> cloudOpacity = new List<float> { 1f, 1f, 1f, 1f };

	public List<float> sunPositionX = new List<float> { 1f, 1f, 1f, 1f };

	public List<float> sunPositionY = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> sunPositionZ = new List<float> { 0f, 0f, 0f, 0f };

	public List<float> starsBrightness = new List<float> { 1f, 1f, 1f, 1f };

	public List<Light> morningRoomLights = new List<Light>();

	public List<float> morningRLIntensity = new List<float>();

	public List<Light> morningPLightsOld = new List<Light>();

	public List<Light> noonRoomLights = new List<Light>();

	public List<float> noonRLIntensity = new List<float>();

	public List<Light> noonPLightsOld = new List<Light>();

	public List<Light> duskRoomLights = new List<Light>();

	public List<float> duskRLIntensity = new List<float>();

	public List<Light> duskPLightsOld = new List<Light>();

	public List<Light> nightRoomLights = new List<Light>();

	public List<float> nightRLIntensity = new List<float>();

	public List<Light> nightPLightsOld = new List<Light>();

	public List<Material> envMaterials = new List<Material>();

	public List<ColorArr> matEmissionCol = new List<ColorArr>();

	public List<Material> unlitMaterials = new List<Material>();

	public List<ColorArr> matAlbedoCol = new List<ColorArr>();

	public List<Material> fxMaterials = new List<Material>();

	public List<ColorArr> matFixCol = new List<ColorArr>();

	public List<Color> vignetteColor = new List<Color>
	{
		Color.grey,
		Color.grey,
		Color.grey,
		Color.grey
	};

	public List<float> vignetteIntensity = new List<float> { 0.5f, 0.5f, 0.5f, 0.5f };

	public List<float> vignetteSmoothness = new List<float> { 0.5f, 0.5f, 0.5f, 0.5f };

	public List<Color> shadowColor = new List<Color>
	{
		new Color(0.5f, 0.5f, 0.5f, 0.5f),
		new Color(0.5f, 0.5f, 0.5f, 0.5f),
		new Color(0.5f, 0.5f, 0.5f, 0.5f),
		new Color(0.5f, 0.5f, 0.5f, 0.5f)
	};

	public List<Color> midtoneColor = new List<Color>
	{
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f)
	};

	public List<Color> highLightColor = new List<Color>
	{
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f),
		new Color(1f, 1f, 1f, 0.5f)
	};

	public List<float> colAdjContrast = new List<float> { 1f, 1f, 1f, 1f };

	public List<float> colAdjSaturation = new List<float> { 1f, 1f, 1f, 1f };

	public GameObject reflProbeObj;

	public ReflectionProbe reflProbeComp;

	public List<Cubemap> reflCubeMap = new List<Cubemap> { null, null, null, null };

	public List<float> reflProbeIntensity = new List<float> { 1.2f, 1.2f, 1.2f, 1.2f };

	public int timePeriodInd1;

	public int timePeriodInd1Old;

	public int timePeriodInd2 = 1;

	public float passedTimeRation = 1f;

	public float passedTimeRationOld;

	private LightingInADay DFBAMFLMLNA;

	private float FFKJBANHPAG;

	private float NBLLLMKIMAH;

	private float BCMDLGHHJIN;

	private float KAOCLAGNMOM;

	private float IPNPJIMPFFF;

	private float OPEKEEIJMOA;

	private float EJCJKDFACOA;

	private float HNCEBIPLMFD;

	private float HBEHOGDNIFC;

	private float PLEONDFFICE;

	private float JNMDPMJKDHD;

	private float FKCBKIJDDGI;

	private float AGNNLDDBGMI;

	private float DOMCODAODBC;

	private float EFNMCLGIIBF;

	private float NAAMKKNCLNJ;

	private float CACCKGPCGDG;

	private float BHBKMEAHLEN;

	private float MMGIPPEBJED;

	private float LJNLLKLFNPE;

	private float KACLMKJNNED;

	private float BCCJCMHOLBL;

	private float MPHBMIDIPCA;

	private bool JJDOLAALCLH = true;

	private bool BPLHFIKMMIK = true;

	private bool OCFFLDBIPKB = true;

	private bool POGPGOGLMAC = true;

	public Vignette vig;

	public ColorAdjustments colAdj;

	public SceneColorLookup colLookup;

	public List<Texture2D> lutTex = new List<Texture2D> { null, null, null, null };

	public List<float> contribution = new List<float> { 1f, 1f, 1f, 1f };

	public SceneShadowsMidtonesHighlights shadowMidtone;

	public Volume volume;

	public bool showDirLight = true;

	public bool showPLights = true;

	public bool showRoomLights = true;

	public bool showEnvLighting = true;

	public bool showSkyMat = true;

	public bool showPostProcessing = true;

	public bool showReflProbe = true;

	public bool showMaterials = true;

	public bool showFog = true;

	private float BBOFNDFCEOL;

	private float CHLMDPFEOGI;

	private void ONKKNMGJKNK(List<Light> AHBDFEJEJBP, List<float> BHCGKACPHII, List<Light> GOCGBMFFGNN, List<float> KKBHJNBPGPJ, float IBCMAMDGPPA)
	{
		if ((AHBDFEJEJBP.Count == BHCGKACPHII.Count) & (AHBDFEJEJBP.Count != 0))
		{
			for (int i = 0; i < AHBDFEJEJBP.Count; i++)
			{
				if (AHBDFEJEJBP.get_Item(i) != null)
				{
					AHBDFEJEJBP.get_Item(i).intensity = Mathf.Lerp(0f, BHCGKACPHII.get_Item(i), IBCMAMDGPPA);
				}
			}
		}
		if (!((GOCGBMFFGNN.Count == KKBHJNBPGPJ.Count) & (GOCGBMFFGNN.Count != 0)))
		{
			return;
		}
		for (int j = 0; j < GOCGBMFFGNN.Count; j++)
		{
			if (GOCGBMFFGNN.get_Item(j) != null)
			{
				GOCGBMFFGNN.get_Item(j).intensity = Mathf.Lerp(KKBHJNBPGPJ.get_Item(j), 0f, IBCMAMDGPPA);
			}
		}
	}

	private void CBIPIAKLNHG(List<Light> FBLEBFHOJGC, ref bool GIECOBGCLFI)
	{
		if (FBLEBFHOJGC.Count != 0)
		{
			for (int i = 0; i < FBLEBFHOJGC.Count; i++)
			{
				if (FBLEBFHOJGC.get_Item(i) != null)
				{
					FBLEBFHOJGC.get_Item(i).enabled = true;
					FBLEBFHOJGC.get_Item(i).intensity = 0f;
				}
			}
		}
		GIECOBGCLFI = true;
	}

	private void BDGJPHPDGEC()
	{
		if (reflProbeComp != null)
		{
			if (passedTimeRation > 0.5f)
			{
				reflProbeComp.customBakedTexture = reflCubeMap.get_Item(timePeriodInd2);
				reflProbeComp.intensity = Mathf.Lerp(0.8f, reflProbeIntensity.get_Item(timePeriodInd2), (passedTimeRation - 0.5f) * 2f);
			}
			else
			{
				reflProbeComp.customBakedTexture = reflCubeMap.get_Item(timePeriodInd1);
				reflProbeComp.intensity = Mathf.Lerp(reflProbeIntensity.get_Item(timePeriodInd1), 0.8f, passedTimeRation * 2f);
			}
		}
	}

	private void FFONLCOLKAF(List<Light> GOCGBMFFGNN, List<float> KKBHJNBPGPJ, ref bool GIECOBGCLFI)
	{
		if ((GOCGBMFFGNN.Count == KKBHJNBPGPJ.Count) & (GOCGBMFFGNN.Count != 0))
		{
			for (int i = 0; i < GOCGBMFFGNN.Count; i++)
			{
				if (GOCGBMFFGNN.get_Item(i) != null && GOCGBMFFGNN.get_Item(i).enabled)
				{
					GOCGBMFFGNN.get_Item(i).intensity = 0f;
					GOCGBMFFGNN.get_Item(i).enabled = false;
				}
			}
		}
		GIECOBGCLFI = false;
	}

	private void Update()
	{
		currentTime = ((float)DateTime.Now.Hour + (float)DateTime.Now.Minute / 60f + (float)DateTime.Now.Second / 3600f + (float)DateTime.Now.Millisecond / 3600000f) * gameTimeSpeed % 24f;
		if (currentTime > periodEnd.get_Item(3))
		{
			timePeriodInd1 = 3;
		}
		else if (currentTime <= periodEnd.get_Item(0))
		{
			timePeriodInd1 = 3;
		}
		else if (currentTime <= periodEnd.get_Item(1))
		{
			timePeriodInd1 = 0;
		}
		else if (currentTime <= periodEnd.get_Item(2))
		{
			timePeriodInd1 = 1;
		}
		else if (currentTime <= periodEnd.get_Item(3))
		{
			timePeriodInd1 = 2;
		}
		timePeriodInd2 = (timePeriodInd1 + 1) % 4;
		if (currentTime > periodEnd.get_Item(0))
		{
			passedTimeRation = (currentTime - periodEnd.get_Item(timePeriodInd1)) / (periodStart.get_Item(timePeriodInd2) - periodEnd.get_Item(timePeriodInd1));
		}
		else
		{
			passedTimeRation = 1f;
		}
		passedTimeRation = Mathf.Clamp(passedTimeRation, 0f, 1f);
		JPDOKNODCEJ();
	}

	private void KOGGGNOHNII()
	{
		if (envMaterials.Count == matEmissionCol.Count)
		{
			for (int i = 0; i < envMaterials.Count; i++)
			{
				if (envMaterials.get_Item(i) != null)
				{
					envMaterials.get_Item(i).SetColor("_EmissionColor", Color.Lerp(matEmissionCol.get_Item(i).theColorArray[timePeriodInd1], matEmissionCol.get_Item(i).theColorArray[timePeriodInd2], passedTimeRation));
				}
			}
		}
		if (unlitMaterials.Count == matAlbedoCol.Count)
		{
			for (int j = 0; j < unlitMaterials.Count; j++)
			{
				if (unlitMaterials.get_Item(j) != null)
				{
					unlitMaterials.get_Item(j).SetColor("_BaseColor", Color.Lerp(matAlbedoCol.get_Item(j).theColorArray[timePeriodInd1], matAlbedoCol.get_Item(j).theColorArray[timePeriodInd2], passedTimeRation));
				}
			}
		}
		if (fxMaterials.Count == matFixCol.Count)
		{
			for (int k = 0; k < fxMaterials.Count; k++)
			{
				if (fxMaterials.get_Item(k) != null)
				{
					fxMaterials.get_Item(k).SetColor("_MainColor", Color.Lerp(matFixCol.get_Item(k).theColorArray[timePeriodInd1], matFixCol.get_Item(k).theColorArray[timePeriodInd2], passedTimeRation));
				}
			}
		}
		if (fxGameObjects.Count == fxPositionX.Count)
		{
			for (int l = 0; l < fxGameObjects.Count; l++)
			{
				if (fxGameObjects.get_Item(l) != null)
				{
					AGNNLDDBGMI = Mathf.Lerp(fxPositionX.get_Item(l).theFloatArray[timePeriodInd1], fxPositionX.get_Item(l).theFloatArray[timePeriodInd2], passedTimeRation);
					DOMCODAODBC = Mathf.Lerp(fxPositionY.get_Item(l).theFloatArray[timePeriodInd1], fxPositionY.get_Item(l).theFloatArray[timePeriodInd2], passedTimeRation);
					EFNMCLGIIBF = Mathf.Lerp(fxPositionZ.get_Item(l).theFloatArray[timePeriodInd1], fxPositionZ.get_Item(l).theFloatArray[timePeriodInd2], passedTimeRation);
					fxGameObjects.get_Item(l).transform.localPosition = new Vector3(AGNNLDDBGMI, DOMCODAODBC, EFNMCLGIIBF);
				}
			}
		}
		if (fxGameObjects.Count == fxRotationX.Count)
		{
			for (int m = 0; m < fxGameObjects.Count; m++)
			{
				if (fxGameObjects.get_Item(m) != null)
				{
					PLEONDFFICE = Mathf.Lerp(fxRotationX.get_Item(m).theFloatArray[timePeriodInd1], fxRotationX.get_Item(m).theFloatArray[timePeriodInd2], passedTimeRation);
					JNMDPMJKDHD = Mathf.Lerp(fxRotationY.get_Item(m).theFloatArray[timePeriodInd1], fxRotationY.get_Item(m).theFloatArray[timePeriodInd2], passedTimeRation);
					FKCBKIJDDGI = Mathf.Lerp(fxRotationZ.get_Item(m).theFloatArray[timePeriodInd1], fxRotationZ.get_Item(m).theFloatArray[timePeriodInd2], passedTimeRation);
					fxGameObjects.get_Item(m).transform.localEulerAngles = new Vector3(PLEONDFFICE, JNMDPMJKDHD, FKCBKIJDDGI);
				}
			}
		}
		if (fxGameObjects.Count != fxScaleX.Count)
		{
			return;
		}
		for (int n = 0; n < fxGameObjects.Count; n++)
		{
			if (fxGameObjects.get_Item(n) != null)
			{
				NAAMKKNCLNJ = Mathf.Lerp(fxScaleX.get_Item(n).theFloatArray[timePeriodInd1], fxScaleX.get_Item(n).theFloatArray[timePeriodInd2], passedTimeRation);
				CACCKGPCGDG = Mathf.Lerp(fxScaleY.get_Item(n).theFloatArray[timePeriodInd1], fxScaleY.get_Item(n).theFloatArray[timePeriodInd2], passedTimeRation);
				BHBKMEAHLEN = Mathf.Lerp(fxScaleZ.get_Item(n).theFloatArray[timePeriodInd1], fxScaleZ.get_Item(n).theFloatArray[timePeriodInd2], passedTimeRation);
				fxGameObjects.get_Item(n).transform.localScale = new Vector3(NAAMKKNCLNJ, CACCKGPCGDG, BHBKMEAHLEN);
			}
		}
	}

	private void JPDOKNODCEJ()
	{
		if (dirLights.Count == rotationXLists.Count)
		{
			for (int i = 0; i < dirLights.Count; i++)
			{
				if (dirLights.get_Item(i) != null)
				{
					if (!transitionOn)
					{
						FFKJBANHPAG = Mathf.Lerp(rotationXLists.get_Item(i).theFloatArray[timePeriodInd1], rotationXLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						NBLLLMKIMAH = Mathf.Lerp(rotationYLists.get_Item(i).theFloatArray[timePeriodInd1], rotationYLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						BCMDLGHHJIN = Mathf.Lerp(rotationZLists.get_Item(i).theFloatArray[timePeriodInd1], rotationZLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						transPassedTime = -2f;
					}
					else
					{
						transPassedTime += Time.deltaTime;
						transPassedRatio = transPassedTime / 4f;
						Transform transform = targetLightSetting.transform.Find("dayLighting");
						DFBAMFLMLNA = transform.gameObject.GetComponent<LightingInADay>();
						KAOCLAGNMOM = Mathf.Lerp(rotationXLists.get_Item(i).theFloatArray[timePeriodInd1], rotationXLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						IPNPJIMPFFF = Mathf.Lerp(rotationYLists.get_Item(i).theFloatArray[timePeriodInd1], rotationYLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						OPEKEEIJMOA = Mathf.Lerp(rotationZLists.get_Item(i).theFloatArray[timePeriodInd1], rotationZLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						EJCJKDFACOA = Mathf.Lerp(DFBAMFLMLNA.rotationXLists.get_Item(i).theFloatArray[timePeriodInd1], DFBAMFLMLNA.rotationXLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						HNCEBIPLMFD = Mathf.Lerp(DFBAMFLMLNA.rotationYLists.get_Item(i).theFloatArray[timePeriodInd1], DFBAMFLMLNA.rotationYLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						HBEHOGDNIFC = Mathf.Lerp(DFBAMFLMLNA.rotationZLists.get_Item(i).theFloatArray[timePeriodInd1], DFBAMFLMLNA.rotationZLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
						FFKJBANHPAG = Mathf.Lerp(KAOCLAGNMOM, EJCJKDFACOA, transPassedRatio);
						NBLLLMKIMAH = Mathf.Lerp(IPNPJIMPFFF, HNCEBIPLMFD, transPassedRatio);
						BCMDLGHHJIN = Mathf.Lerp(OPEKEEIJMOA, HBEHOGDNIFC, transPassedRatio);
					}
				}
				dirLights.get_Item(i).intensity = Mathf.Lerp(dirLIntensityLists.get_Item(i).theFloatArray[timePeriodInd1], dirLIntensityLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
				dirLights.get_Item(i).transform.eulerAngles = new Vector3(FFKJBANHPAG, NBLLLMKIMAH, BCMDLGHHJIN);
				dirLights.get_Item(i).color = Color.Lerp(dirLColorLists.get_Item(i).theColorArray[timePeriodInd1], dirLColorLists.get_Item(i).theColorArray[timePeriodInd2], passedTimeRation);
				dirLights.get_Item(i).shadowStrength = Mathf.Lerp(dirLShadowIntLists.get_Item(i).theFloatArray[timePeriodInd1], dirLShadowIntLists.get_Item(i).theFloatArray[timePeriodInd2], passedTimeRation);
			}
		}
		if (pLights.Count == pLIntensity.Count)
		{
			for (int j = 0; j < pLights.Count; j++)
			{
				if (pLights.get_Item(j) != null)
				{
					pLights.get_Item(j).intensity = Mathf.Lerp(pLIntensity.get_Item(j).theFloatArray[timePeriodInd1], pLIntensity.get_Item(j).theFloatArray[timePeriodInd2], passedTimeRation);
					pLights.get_Item(j).range = Mathf.Lerp(pLRange.get_Item(j).theFloatArray[timePeriodInd1], pLRange.get_Item(j).theFloatArray[timePeriodInd2], passedTimeRation);
					pLights.get_Item(j).color = Color.Lerp(pLColor.get_Item(j).theColorArray[timePeriodInd1], pLColor.get_Item(j).theColorArray[timePeriodInd2], passedTimeRation);
				}
			}
		}
		RenderSettings.ambientSkyColor = Color.Lerp(ambientSkyColor.get_Item(timePeriodInd1), ambientSkyColor.get_Item(timePeriodInd2), passedTimeRation);
		RenderSettings.ambientEquatorColor = Color.Lerp(ambientEquatorColor.get_Item(timePeriodInd1), ambientEquatorColor.get_Item(timePeriodInd2), passedTimeRation);
		RenderSettings.ambientGroundColor = Color.Lerp(ambientGroundColor.get_Item(timePeriodInd1), ambientGroundColor.get_Item(timePeriodInd2), passedTimeRation);
		RenderSettings.fogColor = Color.Lerp(fogColor.get_Item(timePeriodInd1), fogColor.get_Item(timePeriodInd2), passedTimeRation);
		RenderSettings.fogStartDistance = Mathf.Lerp(fogStart.get_Item(timePeriodInd1), fogStart.get_Item(timePeriodInd2), passedTimeRation);
		RenderSettings.fogEndDistance = Mathf.Lerp(fogEnd.get_Item(timePeriodInd1), fogEnd.get_Item(timePeriodInd2), passedTimeRation);
		if (skyMaterial != null)
		{
			skyMaterial.SetColor("_HorizonColor", Color.Lerp(skyHorizonColor.get_Item(timePeriodInd1), skyHorizonColor.get_Item(timePeriodInd2), passedTimeRation));
			skyMaterial.SetColor("_ZenithColor", Color.Lerp(skyZenithColor.get_Item(timePeriodInd1), skyZenithColor.get_Item(timePeriodInd2), passedTimeRation));
			skyMaterial.SetColor("_CloudColor", Color.Lerp(skyCloudColor.get_Item(timePeriodInd1), skyCloudColor.get_Item(timePeriodInd2), passedTimeRation));
			skyMaterial.SetFloat("_HorizonFalloff", Mathf.Lerp(horizonFalloff.get_Item(timePeriodInd1), horizonFalloff.get_Item(timePeriodInd2), passedTimeRation));
			BCCJCMHOLBL = skyMaterial.GetFloat("_CloudRotation");
			MPHBMIDIPCA = Mathf.Lerp(cloudRotation.get_Item(timePeriodInd1), cloudRotation.get_Item(timePeriodInd2), passedTimeRation);
			skyMaterial.SetFloat("_SkyOpacity", Mathf.Lerp(skyOpacity.get_Item(timePeriodInd1), skyOpacity.get_Item(timePeriodInd2), passedTimeRation));
			skyMaterial.SetFloat("_CloudRotation", BCCJCMHOLBL + MPHBMIDIPCA * Time.deltaTime / 1000f);
			skyMaterial.SetFloat("_CloudOpacity", Mathf.Lerp(cloudOpacity.get_Item(timePeriodInd1), cloudOpacity.get_Item(timePeriodInd2), passedTimeRation));
			skyMaterial.SetFloat("_StarsBrightness", Mathf.Lerp(starsBrightness.get_Item(timePeriodInd1), starsBrightness.get_Item(timePeriodInd2), passedTimeRation));
			MMGIPPEBJED = Mathf.Lerp(sunPositionX.get_Item(timePeriodInd1), sunPositionX.get_Item(timePeriodInd2), passedTimeRation);
			LJNLLKLFNPE = Mathf.Lerp(sunPositionY.get_Item(timePeriodInd1), sunPositionY.get_Item(timePeriodInd2), passedTimeRation);
			KACLMKJNNED = Mathf.Lerp(sunPositionZ.get_Item(timePeriodInd1), sunPositionZ.get_Item(timePeriodInd2), passedTimeRation);
			skyMaterial.SetVector("_MainLightPositionCustom", new Vector4(MMGIPPEBJED, LJNLLKLFNPE, KACLMKJNNED, 0f));
		}
		switch (timePeriodInd1)
		{
		case 0:
			if (!JJDOLAALCLH)
			{
				CBIPIAKLNHG(morningRoomLights, ref JJDOLAALCLH);
			}
			if (!POGPGOGLMAC)
			{
				CBIPIAKLNHG(nightRoomLights, ref POGPGOGLMAC);
			}
			if (OCFFLDBIPKB)
			{
				FFONLCOLKAF(duskRoomLights, duskRLIntensity, ref OCFFLDBIPKB);
			}
			if (BPLHFIKMMIK)
			{
				FFONLCOLKAF(noonRoomLights, noonRLIntensity, ref BPLHFIKMMIK);
			}
			ONKKNMGJKNK(morningRoomLights, morningRLIntensity, nightRoomLights, nightRLIntensity, passedTimeRation);
			break;
		case 1:
			if (!JJDOLAALCLH)
			{
				CBIPIAKLNHG(morningRoomLights, ref JJDOLAALCLH);
			}
			if (!BPLHFIKMMIK)
			{
				CBIPIAKLNHG(noonRoomLights, ref BPLHFIKMMIK);
			}
			if (OCFFLDBIPKB)
			{
				FFONLCOLKAF(duskRoomLights, duskRLIntensity, ref OCFFLDBIPKB);
			}
			if (POGPGOGLMAC)
			{
				FFONLCOLKAF(nightRoomLights, nightRLIntensity, ref POGPGOGLMAC);
			}
			ONKKNMGJKNK(noonRoomLights, noonRLIntensity, morningRoomLights, morningRLIntensity, passedTimeRation);
			break;
		case 2:
			if (!OCFFLDBIPKB)
			{
				CBIPIAKLNHG(duskRoomLights, ref OCFFLDBIPKB);
			}
			if (!BPLHFIKMMIK)
			{
				CBIPIAKLNHG(noonRoomLights, ref BPLHFIKMMIK);
			}
			if (POGPGOGLMAC)
			{
				FFONLCOLKAF(nightRoomLights, nightRLIntensity, ref POGPGOGLMAC);
			}
			if (JJDOLAALCLH)
			{
				FFONLCOLKAF(morningRoomLights, morningRLIntensity, ref JJDOLAALCLH);
			}
			ONKKNMGJKNK(duskRoomLights, duskRLIntensity, noonRoomLights, noonRLIntensity, passedTimeRation);
			break;
		case 3:
			if (!POGPGOGLMAC)
			{
				CBIPIAKLNHG(nightRoomLights, ref POGPGOGLMAC);
			}
			if (!OCFFLDBIPKB)
			{
				CBIPIAKLNHG(duskRoomLights, ref OCFFLDBIPKB);
			}
			if (JJDOLAALCLH)
			{
				FFONLCOLKAF(morningRoomLights, morningRLIntensity, ref JJDOLAALCLH);
			}
			if (BPLHFIKMMIK)
			{
				FFONLCOLKAF(noonRoomLights, noonRLIntensity, ref BPLHFIKMMIK);
			}
			ONKKNMGJKNK(nightRoomLights, nightRLIntensity, duskRoomLights, duskRLIntensity, passedTimeRation);
			break;
		}
		if (postEffect != null)
		{
			if (vig != null)
			{
				vig.color.value = Color.Lerp(vignetteColor.get_Item(timePeriodInd1), vignetteColor.get_Item(timePeriodInd2), passedTimeRation);
				vig.intensity.value = Mathf.Lerp(vignetteIntensity.get_Item(timePeriodInd1), vignetteIntensity.get_Item(timePeriodInd2), passedTimeRation);
				vig.smoothness.value = Mathf.Lerp(vignetteSmoothness.get_Item(timePeriodInd1), vignetteSmoothness.get_Item(timePeriodInd2), passedTimeRation);
			}
			if (colAdj != null)
			{
				colAdj.contrast.value = Mathf.Lerp(colAdjContrast.get_Item(timePeriodInd1), colAdjContrast.get_Item(timePeriodInd2), passedTimeRation);
				colAdj.saturation.value = Mathf.Lerp(colAdjSaturation.get_Item(timePeriodInd1), colAdjSaturation.get_Item(timePeriodInd2), passedTimeRation);
			}
			if (shadowMidtone != null)
			{
				shadowMidtone.shadows.value = BPNDFJAJOBJ(shadowColor.get_Item(timePeriodInd1), shadowColor.get_Item(timePeriodInd2));
				shadowMidtone.midtones.value = BPNDFJAJOBJ(midtoneColor.get_Item(timePeriodInd1), midtoneColor.get_Item(timePeriodInd2));
				shadowMidtone.highlights.value = BPNDFJAJOBJ(highLightColor.get_Item(timePeriodInd1), highLightColor.get_Item(timePeriodInd2));
			}
		}
		BDGJPHPDGEC();
		KOGGGNOHNII();
		timePeriodInd1Old = timePeriodInd1;
		passedTimeRationOld = passedTimeRation;
	}

	private void OnEnable()
	{
		passedTimeRation = 1f;
		passedTimeRationOld = 0f;
		if (postEffect != null)
		{
			volume = postEffect.GetComponent<Volume>();
			volume.profile.TryGet<Vignette>(out vig);
			volume.profile.TryGet<ColorAdjustments>(out colAdj);
			volume.profile.TryGet<SceneShadowsMidtonesHighlights>(out shadowMidtone);
		}
		currentTime = globalTime;
	}

	private Vector4 BPNDFJAJOBJ(Vector4 JCABMPANOIB, Vector4 CAAPEIEHHME)
	{
		Vector4 vector = new Vector4(0f, 0f, 0f, 0f);
		vector = Vector4.Lerp(JCABMPANOIB, CAAPEIEHHME, passedTimeRation);
		vector.w = Mathf.Lerp(JCABMPANOIB.w - 0.5f, CAAPEIEHHME.w - 0.5f, passedTimeRation) * 2f;
		return vector;
	}
}

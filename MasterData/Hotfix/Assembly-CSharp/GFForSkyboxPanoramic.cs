using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class GFForSkyboxPanoramic : MonoBehaviour
{
	public enum CHNEOCDKBFL
	{
		None,
		Sun,
		Moon
	}

	private sealed class GKOOKGBKBIB
	{
		public Material KKGEHCPMFDC;

		public Material AAFCEDKPNEI;

		public int FDADICAIGDD;

		public GKOOKGBKBIB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

	public bool MeshRendererMode;

	[PMDFLGNELHJ(-1f, 1f)]
	public Vector2 FogAngleFade = new Vector2(0f, 1f);

	public Color FogColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	public Color _Tint = new Color(0.5f, 0.5f, 0.5f, 1f);

	[Range(0f, 8f)]
	public float _Exposure = 1f;

	[Range(-1f, 1f)]
	public float _Saturation;

	[Range(-1f, 1f)]
	public float _Contrast;

	[Range(0f, 1f)]
	public float _SunSize = 0.04f;

	[Range(0f, 1f)]
	public float _SunSharp = 0.04f;

	[Range(0f, 10f)]
	public float _SunSizeConvergence = 5f;

	[Range(0f, 360f)]
	public float _Rotation;

	public CHNEOCDKBFL SunOrMoon;

	public Light sunLight;

	private Transform ALGBPKPJJMJ;

	private Material GBHHJDCNCLH;

	private static List<GFForSkyboxPanoramic> LMJLBGBPDBP = new List<GFForSkyboxPanoramic>();

	private static readonly Dictionary<Material, GKOOKGBKBIB> ACNGDBLBHBB = new Dictionary<Material, GKOOKGBKBIB>();

	private GKOOKGBKBIB DNKPNNMCCBG;

	private void Update()
	{
	}

	private void OnEnable()
	{
		if (LMJLBGBPDBP.Count == 0)
		{
			SceneManager.activeSceneChanged += JCFINBNFDLM;
		}
		LMJLBGBPDBP.Add(this);
		MNEKCHKEIJP();
	}

	private void COHKNHBNCKC()
	{
		GKOOKGBKBIB dNKPNNMCCBG = DNKPNNMCCBG;
		DNKPNNMCCBG = null;
		if (dNKPNNMCCBG == null || --dNKPNNMCCBG.FDADICAIGDD != 0)
		{
			return;
		}
		ACNGDBLBHBB.Remove(dNKPNNMCCBG.KKGEHCPMFDC);
		if (dNKPNNMCCBG.KKGEHCPMFDC != null && dNKPNNMCCBG.AAFCEDKPNEI != null)
		{
			dNKPNNMCCBG.KKGEHCPMFDC.CopyPropertiesFromMaterial(dNKPNNMCCBG.AAFCEDKPNEI);
			dNKPNNMCCBG.KKGEHCPMFDC.shaderKeywords = dNKPNNMCCBG.AAFCEDKPNEI.shaderKeywords;
		}
		if (dNKPNNMCCBG.AAFCEDKPNEI != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(dNKPNNMCCBG.AAFCEDKPNEI);
			}
			else
			{
				Object.DestroyImmediate(dNKPNNMCCBG.AAFCEDKPNEI);
			}
		}
	}

	private void Start()
	{
		MNEKCHKEIJP();
	}

	public void MNEKCHKEIJP()
	{
		MMCJNPILOEA();
		if (!MeshRendererMode)
		{
			NPCEMIFOCNL();
		}
		else
		{
			IKFDGFDNGMG();
		}
	}

	private static void MMCJNPILOEA()
	{
		NCIKBEEOEMC.PONOLPNFKHG();
		Material skybox = RenderSettings.skybox;
		foreach (GFForSkyboxPanoramic item in LMJLBGBPDBP)
		{
			if (item.DNKPNNMCCBG != null && (!item.LKHBIPPJKGD() || item.sunLight == null || item.DNKPNNMCCBG.KKGEHCPMFDC != skybox))
			{
				item.COHKNHBNCKC();
			}
		}
	}

	private void IBDPEIHMPML()
	{
		Volume volume = Object.FindObjectOfType<Volume>();
		if (volume == null)
		{
			Debug.LogError("volume 未找到");
			return;
		}
		foreach (VolumeComponent component in volume.profile.components)
		{
			if (component is ExponentialHeightFog)
			{
				ExponentialHeightFog exponentialHeightFog = component as ExponentialHeightFog;
				FogColor = exponentialHeightFog.FogInScatteringColor.value;
				FogColor.a = exponentialHeightFog.FogMaxOpacity.value;
				FogAngleFade.x = Mathf.Max(exponentialHeightFog.FogHeight.value / 500f - 0.2f, -1f);
				FogAngleFade.y = Mathf.Min(exponentialHeightFog.FogHeight.value / 500f + 0.2f, 1f);
				FogAngleFade.x = Mathf.Lerp(FogAngleFade.x, FogAngleFade.x + 0.2f, exponentialHeightFog.FogHeightFalloff.value / 5f);
				FogAngleFade.y = Mathf.Lerp(FogAngleFade.y, FogAngleFade.y - 0.2f, exponentialHeightFog.FogHeightFalloff.value / 5f);
			}
		}
	}

	private void NPCEMIFOCNL()
	{
		if (!LKHBIPPJKGD())
		{
			return;
		}
		GBHHJDCNCLH = RenderSettings.skybox;
		if (!(GBHHJDCNCLH == null) && !(sunLight == null))
		{
			CJDOFPLGNJC(GBHHJDCNCLH);
			ALGBPKPJJMJ = sunLight.transform;
			Vector4 vector = -ALGBPKPJJMJ.localToWorldMatrix.GetColumn(2);
			Vector4 value = new Vector4(vector.x, vector.y, vector.z, 0f);
			GBHHJDCNCLH.SetVector("_sunPos", value);
			Vector4 vector2 = sunLight.color.linear;
			vector2 *= sunLight.intensity;
			vector2.w = sunLight.intensity;
			GBHHJDCNCLH.SetVector("TOD_LocalSunDirection", value);
			GBHHJDCNCLH.SetColor("TOD_LocalSunColor", vector2);
			GBHHJDCNCLH.SetVector("_sunColor", vector2);
			GBHHJDCNCLH.SetColor("_CustomFog", FogColor);
			GBHHJDCNCLH.SetFloat("_FogMinAngleFade", FogAngleFade.x);
			GBHHJDCNCLH.SetFloat("_FogMaxAngleFade", FogAngleFade.y);
			GBHHJDCNCLH.SetColor("_Tint", _Tint);
			GBHHJDCNCLH.SetFloat("_Exposure", _Exposure);
			GBHHJDCNCLH.SetFloat("_Saturation", _Saturation);
			GBHHJDCNCLH.SetFloat("_Contrast", _Contrast);
			GBHHJDCNCLH.SetFloat("_Rotation", _Rotation);
			GBHHJDCNCLH.SetFloat("_SunSize", _SunSize);
			GBHHJDCNCLH.SetFloat("_SunSharp", _SunSharp);
			GBHHJDCNCLH.SetFloat("_SunSizeConvergence", _SunSizeConvergence);
			if (SunOrMoon == CHNEOCDKBFL.Sun)
			{
				GBHHJDCNCLH.EnableKeyword("_SUN");
				GBHHJDCNCLH.DisableKeyword("_MOON");
			}
			else if (SunOrMoon == CHNEOCDKBFL.Moon)
			{
				GBHHJDCNCLH.DisableKeyword("_SUN");
				GBHHJDCNCLH.EnableKeyword("_MOON");
			}
			else
			{
				GBHHJDCNCLH.DisableKeyword("_SUN");
				GBHHJDCNCLH.DisableKeyword("_MOON");
			}
		}
	}

	private void IKFDGFDNGMG()
	{
		MeshRenderer component = transform.GetComponent<MeshRenderer>();
		if (component != null && component.sharedMaterial != null)
		{
			GBHHJDCNCLH = component.sharedMaterial;
			GBHHJDCNCLH.SetColor("_CustomFog", FogColor);
			GBHHJDCNCLH.SetFloat("_FogMinAngleFade", FogAngleFade.x);
			GBHHJDCNCLH.SetFloat("_FogMaxAngleFade", FogAngleFade.y);
			GBHHJDCNCLH.SetColor("_Tint", _Tint);
		}
	}

	public float KODBICPPLJG(float IMBDBDFDNLH, float DJFPGHJPIFI, float CLJOEGFOCNC, float CJCNGAPOCLM, float KMNBGOLIOCI)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		//IL_000d: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0005: Stack underflow*/ > (float)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)(double)(long)(ulong)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ < (int)(short)/*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_0010: Stack underflow*/;
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private bool LKHBIPPJKGD()
	{
		if (isActiveAndEnabled && !MeshRendererMode)
		{
			return gameObject.scene == SceneManager.GetActiveScene();
		}
		return false;
	}

	private void OnDestroy()
	{
		COHKNHBNCKC();
	}

	private void OnDisable()
	{
		LMJLBGBPDBP.Remove(this);
		COHKNHBNCKC();
		foreach (GFForSkyboxPanoramic item in LMJLBGBPDBP)
		{
			item.MNEKCHKEIJP();
		}
		GBHHJDCNCLH = null;
		if (LMJLBGBPDBP.Count == 0)
		{
			SceneManager.activeSceneChanged -= JCFINBNFDLM;
		}
	}

	private void CJDOFPLGNJC(Material IEELGIJIDAL)
	{
		if (Application.isPlaying && DNKPNNMCCBG == null)
		{
			if (!ACNGDBLBHBB.TryGetValue(IEELGIJIDAL, out DNKPNNMCCBG))
			{
				DNKPNNMCCBG = new GKOOKGBKBIB
				{
					KKGEHCPMFDC = IEELGIJIDAL,
					AAFCEDKPNEI = new Material(IEELGIJIDAL)
					{
						hideFlags = HideFlags.HideAndDontSave
					}
				};
				ACNGDBLBHBB.Add(IEELGIJIDAL, DNKPNNMCCBG);
			}
			DNKPNNMCCBG.FDADICAIGDD++;
		}
	}

	private static void JCFINBNFDLM(Scene EEFOLGDBFGN, Scene AJHOHMNKFJH)
	{
		MMCJNPILOEA();
		foreach (GFForSkyboxPanoramic item in LMJLBGBPDBP)
		{
			item.MNEKCHKEIJP();
		}
	}
}

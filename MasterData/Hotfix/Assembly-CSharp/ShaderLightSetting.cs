using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class ShaderLightSetting : MonoBehaviour
{
	private static class HPNAHKNONJH
	{
		public static readonly int EOKLPGDGKOB = Shader.PropertyToID("_CharMainLightPos");

		public static readonly int FKEACEIDIAM = Shader.PropertyToID("_CharMainLightColor");

		public static readonly int JBJGJCIKJMG = Shader.PropertyToID("_CharLightPos");

		public static readonly int JJBHDKIBPCK = Shader.PropertyToID("_CharRimLightPos");

		public static readonly int EHCLELIJLCO = Shader.PropertyToID("_CharLightColor");

		public static readonly int OFCNPBLCPDL = Shader.PropertyToID("_CharGlobalColor");

		public static readonly int BEPJMBCPBNK = Shader.PropertyToID("_CharGlobalCelColor");

		public static readonly int PLDKKPEGENE = Shader.PropertyToID("_CharHeightDecayColor");

		public static readonly int DOAGCJMDICJ = Shader.PropertyToID("_CharGlobalStdRampR");

		public static readonly int BIBKDCOHENL = Shader.PropertyToID("_CharGlobalStdRampG");

		public static readonly int LMHBJKMAMAB = Shader.PropertyToID("_CharGlobalStdRampB");

		public static readonly int NNIGMOCLCDJ = Shader.PropertyToID("_CharGlobalCelIndirectLightIntensity");

		public static readonly int DCEPDCFMHEG = Shader.PropertyToID("_CharGlobalCelRampDecay");

		public static readonly int OIDMKFCBAIB = Shader.PropertyToID("_CharGlobalBloomSize");

		public static readonly int HHNAKIHKFPC = Shader.PropertyToID("_CharGlobalCelRamp");

		public static readonly int CBPHNGLIEGH = Shader.PropertyToID("_CharGlobalCelSpecRamp");

		public static readonly int ECFGJHOJIAE = Shader.PropertyToID("_CharGlobalStdRamp");

		public static readonly int BFNKLJBEKCN = Shader.PropertyToID("_CharShadowOffset");

		public static readonly int HKHJJMGDNCI = Shader.PropertyToID("_CharOutlineMaxWidth");

		public static readonly int CIJPJNHGNPO = Shader.PropertyToID("_EnvironmentCube");

		public static readonly int EMNMAPPBPEJ = Shader.PropertyToID("_EnvironmentRotate");

		public static readonly int KKMHOACKPFL = Shader.PropertyToID("_EnvironmentColor");
	}

	public bool autoDirect;

	public float directionSpeed = 0.03f;

	public bool charLightOffset = true;

	public bool follow;

	public Transform followTarget;

	[Range(0f, 60f)]
	public float directionAngle = 0.2f;

	[ColorUsage(true, true)]
	public Color charGlobalColor = new Color(1f, 1f, 1f, 1f);

	[ColorUsage(true, false)]
	public Color charGlobalCelColor = new Color(1f, 1f, 1f, 1f);

	[ColorUsage(true, true)]
	public Color charHeightDecayColor = new Color(1f, 1f, 1f, 0f);

	[Range(0f, 1f)]
	public float charGlobalBloomSize = 0.05f;

	public CharacterShadowCaster shadowCaster;

	[Tooltip("角色Cel Ramp")]
	public Texture2D mCharCelRampTex;

	[Tooltip("角色Cel Spec Ramp")]
	public Texture2D mCharCelSpecRampTex;

	[Tooltip("Std Ramp")]
	public Texture2D mCharStdRampTex;

	[ColorUsage(false, false)]
	public Color charGlobalStdRampR = new Color(0.95f, 0.95f, 0.95f, 1f);

	[ColorUsage(false, false)]
	public Color charGlobalStdRampG = new Color(0.72f, 0.72f, 0.72f, 1f);

	[ColorUsage(false, false)]
	public Color charGlobalStdRampB = new Color(0.9f, 0.9f, 0.9f, 1f);

	[ColorUsage(false, false)]
	public Color charGlobalCelRampDecay = new Color(1f, 1f, 1f, 1f);

	[Range(0f, 1f)]
	[Tooltip("角色Cel间接光强度")]
	public float charGlobalCelIndirectLightIntensity = 1f;

	[Tooltip("角色反射球")]
	public Cubemap charReflectionCube;

	[Range(0f, 360f)]
	[Tooltip("角色反射球旋转")]
	public float charReflectionCubeRotate;

	[ColorUsage(true, true)]
	[Tooltip("角色反射球颜色")]
	public Color charReflectionCubeColor = new Color(1f, 1f, 1f);

	[Range(0f, 1f)]
	[Tooltip("角色上帝模式下的对比度")]
	public float charSaturationInGod;

	[Tooltip("角色描边最大宽度")]
	[Range(0.1f, 5f)]
	public float charOutlineMaxWidth = 2f;

	private List<Vector4> NMLIODKNHIF = new List<Vector4>();

	[ColorUsage(true, true)]
	private Color[] MEIBAGNGOFN = new Color[2]
	{
		new Color(0.031f, 0.556f, 0.736f, 0.149f),
		new Color(0.887f, 0.471f, 0.464f, 0.235f)
	};

	private Color[] NEAJCCGLPKB = new Color[2]
	{
		new Color(0.024f, 0.545f, 0.639f, 1f),
		new Color(1f, 0.286f, 0.286f, 1f)
	};

	private List<Vector4> CLNOFENEKLA = new List<Vector4>();

	private static List<ShaderLightSetting> CDNKEMDCOFD = new List<ShaderLightSetting>();

	private static ShaderLightSetting GHGGFJLAGBH = null;

	[Tooltip("角色辅光")]
	public Light charLight;

	[Tooltip("角色主光")]
	public Light mainCharLight;

	[Tooltip("扩展角色辅光")]
	public Light[] extCharLights;

	[Tooltip("扩展角色主光")]
	public Light[] extMainCharLights;

	[Tooltip("角色Global Color")]
	[ColorUsage(true, true)]
	public Color[] extCharGlobalColors;

	[Tooltip("角色Global Cel Color")]
	[ColorUsage(true, true)]
	public Color[] extCharGlobalCelColors;

	private Transform KLKKEPDBJDP;

	private Transform IEDBAJKHMCE;

	private Vector4[] AFIMKCAGOFN = new Vector4[4];

	private Vector4[] OPBPIBOMIIO = new Vector4[4];

	[Range(0f, 3f)]
	public float lightRotationVelocity = 1f;

	private bool ILIMOGCAIPB;

	private bool AODFOCAIJGO;

	private Camera NKAPEHMHMDB;

	private void JNABKDAHMBP()
	{
		if (mainCharLight != null)
		{
			if (mainCharLight.transform.childCount >= 0 && IEDBAJKHMCE == null)
			{
				IEDBAJKHMCE = mainCharLight.transform.Find("OffsetTrans");
			}
			if (IEDBAJKHMCE != null)
			{
				AFIMKCAGOFN[0] = -IEDBAJKHMCE.forward.normalized;
			}
			else
			{
				AFIMKCAGOFN[0] = -mainCharLight.transform.forward.normalized;
			}
			OPBPIBOMIIO[0] = mainCharLight.color * mainCharLight.intensity;
		}
		BGHOPAAPIHN(extMainCharLights);
		Shader.SetGlobalVectorArray(HPNAHKNONJH.EOKLPGDGKOB, AFIMKCAGOFN);
	}

	private void OnRenderObject()
	{
		if (!Application.isPlaying && GHGGFJLAGBH == this)
		{
			COPDHIACDBJ();
		}
	}

	private Camera GNDHGKKJGJJ()
	{
		if (Application.isPlaying)
		{
			if (NKAPEHMHMDB == null)
			{
				NKAPEHMHMDB = Camera.main;
			}
			return NKAPEHMHMDB;
		}
		return Camera.main;
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, FJJILBMMCDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221011u, PCPIFGAGDPM);
		LLECPPGJJMG();
	}

	private void OnDisable()
	{
		LLECPPGJJMG();
	}

	public void Start()
	{
		base.transform.localEulerAngles = Vector3.zero;
		base.transform.localPosition = Vector3.zero;
		autoDirect = false;
		charLight = GetComponent<Light>();
		if (charLight == null)
		{
			Debug.LogError("找不到角色辅光源！");
			return;
		}
		charLight.cullingMask = 0;
		charLightOffset = true;
		if (mainCharLight == null || mainCharLight.name != "MCharLight")
		{
			mainCharLight = null;
			Transform transform = base.transform.Find("MCharLight");
			if (transform != null)
			{
				mainCharLight = transform.GetComponent<Light>();
			}
			if (mainCharLight == null)
			{
				Light[] lights = Light.GetLights(LightType.Directional, KBEBLHEANKM.JMFLNCCFENO);
				if (lights != null)
				{
					for (int i = 0; i < lights.Length; i++)
					{
						if (lights[i].name == "MCharLight")
						{
							mainCharLight = lights[i];
							break;
						}
					}
				}
			}
			if (mainCharLight == null)
			{
				LoggerHelper.Error("找不到角色主光源！！");
			}
			else
			{
				mainCharLight.shadowStrength = 1f;
			}
		}
		if (mCharCelRampTex == null)
		{
			mCharCelRampTex = (Texture2D)APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eCelRamp);
		}
		if (mCharCelSpecRampTex == null)
		{
			mCharCelSpecRampTex = (Texture2D)APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eCelSpecRamp);
		}
		if (mCharStdRampTex == null)
		{
			mCharStdRampTex = (Texture2D)APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eStdRamp);
		}
		AODFOCAIJGO = true;
		COPDHIACDBJ();
		Singleton<MessageSystemEx>.Instance.AddListener(610u, FJJILBMMCDP);
		Singleton<MessageSystemEx>.Instance.AddListener(221011u, PCPIFGAGDPM);
	}

	private void PCPIFGAGDPM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ILIMOGCAIPB = (BBBBFBEABIE)IHIJNGMLPPK.PGLIFEADPLM == BBBBFBEABIE.God;
		BPEGAALMPHM();
	}

	private void BGHOPAAPIHN(Light[] FEIGMFNLENB)
	{
		int i = 0;
		if (FEIGMFNLENB != null)
		{
			for (int num = Mathf.Min(FEIGMFNLENB.Length, AFIMKCAGOFN.Length - 1); i < num; i++)
			{
				if (FEIGMFNLENB[i] != null)
				{
					AFIMKCAGOFN[i + 1] = -FEIGMFNLENB[i].transform.forward.normalized;
					OPBPIBOMIIO[i + 1] = FEIGMFNLENB[i].color * FEIGMFNLENB[i].intensity;
				}
			}
		}
		for (; i < AFIMKCAGOFN.Length - 1; i++)
		{
			AFIMKCAGOFN[i + 1] = AFIMKCAGOFN[0];
			OPBPIBOMIIO[i + 1] = OPBPIBOMIIO[0];
		}
	}

	private void DABHGLGIFCK()
	{
		if (GHGGFJLAGBH == null || !GHGGFJLAGBH.isActiveAndEnabled)
		{
			GHGGFJLAGBH = this;
			return;
		}
		if (!CDNKEMDCOFD.Contains(GHGGFJLAGBH))
		{
			CDNKEMDCOFD.Add(GHGGFJLAGBH);
		}
		GHGGFJLAGBH = this;
	}

	private void DDMPNNNDKEC(Color[] FCCBAOGFLFI)
	{
		int i = 0;
		if (FCCBAOGFLFI != null)
		{
			for (int num = Mathf.Min(FCCBAOGFLFI.Length, OPBPIBOMIIO.Length - 1); i < num; i++)
			{
				_ = ref FCCBAOGFLFI[i];
				OPBPIBOMIIO[i + 1] = FCCBAOGFLFI[i];
			}
		}
		for (; i < OPBPIBOMIIO.Length - 1; i++)
		{
			OPBPIBOMIIO[i + 1] = OPBPIBOMIIO[0];
		}
	}

	private void ABIOJHHFEIH(Light AKGFJPOGHIF)
	{
		OPBPIBOMIIO[0] = charGlobalColor;
		DDMPNNNDKEC(extCharGlobalColors);
		Shader.SetGlobalVectorArray(HPNAHKNONJH.OFCNPBLCPDL, OPBPIBOMIIO);
		OPBPIBOMIIO[0] = charGlobalCelColor;
		DDMPNNNDKEC(extCharGlobalCelColors);
		Shader.SetGlobalVectorArray(HPNAHKNONJH.BEPJMBCPBNK, OPBPIBOMIIO);
		Shader.SetGlobalColor(HPNAHKNONJH.PLDKKPEGENE, new Vector4(charHeightDecayColor.r, charHeightDecayColor.g, charHeightDecayColor.b, charHeightDecayColor.a));
		Shader.SetGlobalColor(HPNAHKNONJH.DOAGCJMDICJ, charGlobalStdRampR);
		Shader.SetGlobalColor(HPNAHKNONJH.BIBKDCOHENL, charGlobalStdRampG);
		Shader.SetGlobalColor(HPNAHKNONJH.LMHBJKMAMAB, charGlobalStdRampB);
		Shader.SetGlobalFloat(HPNAHKNONJH.NNIGMOCLCDJ, charGlobalCelIndirectLightIntensity);
		Shader.SetGlobalColor(HPNAHKNONJH.DCEPDCFMHEG, charGlobalCelRampDecay);
		Shader.SetGlobalFloat(HPNAHKNONJH.OIDMKFCBAIB, charGlobalBloomSize);
		Shader.SetGlobalTexture(HPNAHKNONJH.HHNAKIHKFPC, mCharCelRampTex);
		Shader.SetGlobalTexture(HPNAHKNONJH.CBPHNGLIEGH, mCharCelSpecRampTex);
		Shader.SetGlobalTexture(HPNAHKNONJH.ECFGJHOJIAE, mCharStdRampTex);
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		Shader.SetGlobalFloat(HPNAHKNONJH.BFNKLJBEKCN, 0.7f / universalRenderPipelineAsset.shadowDistance);
		PBHNFMLPAHJ();
		JNABKDAHMBP();
		if (charReflectionCube == null)
		{
			charReflectionCube = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eCharReflectionCube) as Cubemap;
		}
		Shader.SetGlobalTexture(HPNAHKNONJH.CIJPJNHGNPO, charReflectionCube);
		float f = (AKGFJPOGHIF.transform.localEulerAngles.y + charReflectionCubeRotate) * (float)Math.PI * 2f / 360f;
		Shader.SetGlobalVector(HPNAHKNONJH.EMNMAPPBPEJ, new Vector4(Mathf.Cos(f), Mathf.Sin(f), 0f, 0f));
		charReflectionCubeColor.a = 1f;
		Shader.SetGlobalColor(HPNAHKNONJH.KKMHOACKPFL, charReflectionCubeColor);
	}

	private void OnEnable()
	{
		if (charLight != null)
		{
			ABIOJHHFEIH(charLight);
		}
		DABHGLGIFCK();
	}

	private void LLECPPGJJMG()
	{
		if (CDNKEMDCOFD.Contains(this))
		{
			CDNKEMDCOFD.Remove(this);
		}
		if (!(GHGGFJLAGBH == this))
		{
			return;
		}
		GHGGFJLAGBH = null;
		for (int num = CDNKEMDCOFD.Count - 1; num >= 0; num--)
		{
			ShaderLightSetting shaderLightSetting = CDNKEMDCOFD.get_Item(num);
			if (shaderLightSetting != null && shaderLightSetting.isActiveAndEnabled)
			{
				GHGGFJLAGBH = shaderLightSetting;
				CDNKEMDCOFD.RemoveAt(num);
				break;
			}
			CDNKEMDCOFD.RemoveAt(num);
		}
		if (GHGGFJLAGBH != null)
		{
			GHGGFJLAGBH.AODFOCAIJGO = true;
		}
	}

	public void COPDHIACDBJ()
	{
		Camera camera = GNDHGKKJGJJ();
		if (follow)
		{
			if (followTarget == null)
			{
				followTarget = ((Camera.main != null) ? Camera.main.transform : null);
			}
			if (followTarget != null)
			{
				transform.eulerAngles = followTarget.eulerAngles;
			}
		}
		if (followTarget == null && autoDirect && camera != null && Mathf.Abs(camera.transform.eulerAngles.y - gameObject.transform.eulerAngles.y) > directionAngle)
		{
			AIMOOIHNNEH(camera);
		}
		float num = ((camera != null) ? camera.fieldOfView : 30f);
		Shader.SetGlobalFloat(HPNAHKNONJH.HKHJJMGDNCI, charOutlineMaxWidth * (30f / num));
		HNKNEOONLLJ(charLight);
	}

	public void HNKNEOONLLJ(Light AKGFJPOGHIF)
	{
		if (AKGFJPOGHIF == null)
		{
			return;
		}
		if (lightRotationVelocity > 0f)
		{
			Vector3 localEulerAngles = AKGFJPOGHIF.transform.localEulerAngles;
			localEulerAngles.y += lightRotationVelocity;
			AKGFJPOGHIF.transform.localEulerAngles = localEulerAngles;
		}
		Vector3 zero = Vector3.zero;
		if (charLightOffset)
		{
			if (KLKKEPDBJDP == null)
			{
				if (transform.childCount == 0)
				{
					GameObject gameObject = new GameObject("OffsetTrans");
					KLKKEPDBJDP = gameObject.transform;
					KLKKEPDBJDP.SetParent(transform);
					KLKKEPDBJDP.localPosition = Vector3.zero;
					KLKKEPDBJDP.localEulerAngles = new Vector3(0f, -30f, 0f);
					KLKKEPDBJDP.localScale = Vector3.one;
				}
				else
				{
					KLKKEPDBJDP = transform.GetChild(0);
				}
			}
			AFIMKCAGOFN[0] = -KLKKEPDBJDP.forward.normalized;
		}
		else
		{
			AFIMKCAGOFN[0] = -AKGFJPOGHIF.transform.forward.normalized;
		}
		if (shadowCaster != null)
		{
			shadowCaster.COPDHIACDBJ(AKGFJPOGHIF, zero);
		}
		if (AKGFJPOGHIF != null)
		{
			OPBPIBOMIIO[0] = AKGFJPOGHIF.color * AKGFJPOGHIF.intensity;
		}
		BGHOPAAPIHN(extCharLights);
		Shader.SetGlobalVectorArray(HPNAHKNONJH.JBJGJCIKJMG, AFIMKCAGOFN);
		Shader.SetGlobalVectorArray(HPNAHKNONJH.EHCLELIJLCO, OPBPIBOMIIO);
		if (AODFOCAIJGO)
		{
			ABIOJHHFEIH(AKGFJPOGHIF);
			AODFOCAIJGO = false;
		}
	}

	private void FJJILBMMCDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BPEGAALMPHM();
	}

	private void BPEGAALMPHM(bool ABGIDPCIHHI = false)
	{
		if (ILIMOGCAIPB)
		{
			FAACJNEEKPB.AOJDMPMLNFK(charSaturationInGod);
		}
		else
		{
			FAACJNEEKPB.AOJDMPMLNFK(0f);
		}
	}

	private void PBHNFMLPAHJ()
	{
		for (int i = 0; i < CLNOFENEKLA.Count; i++)
		{
			CLNOFENEKLA.set_Item(i, (Vector4)MEIBAGNGOFN[i]);
		}
		for (int j = CLNOFENEKLA.Count; j < MEIBAGNGOFN.Length; j++)
		{
			CLNOFENEKLA.Add(MEIBAGNGOFN[j]);
		}
		FAACJNEEKPB.MCGDLEMAIKP(CLNOFENEKLA);
		for (int k = 0; k < CLNOFENEKLA.Count; k++)
		{
			CLNOFENEKLA.set_Item(k, (Vector4)NEAJCCGLPKB[k]);
		}
		FAACJNEEKPB.JGECKBPPKDM(CLNOFENEKLA);
	}

	private void AIMOOIHNNEH(Camera FIDKFDAAMKD)
	{
		Vector3 eulerAngles = gameObject.transform.eulerAngles;
		Vector3 b = eulerAngles;
		b.y = Mathf.LerpAngle(gameObject.transform.eulerAngles.y, FIDKFDAAMKD.transform.eulerAngles.y, 1f);
		gameObject.transform.eulerAngles = Vector3.Lerp(eulerAngles, b, directionSpeed);
	}

	private void FixedUpdate()
	{
		if (Application.isPlaying && GHGGFJLAGBH == this)
		{
			COPDHIACDBJ();
		}
	}

	public static void DCICCEDIGMH()
	{
		CDNKEMDCOFD.Clear();
		GHGGFJLAGBH = null;
	}
}

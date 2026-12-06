using System;
using UnityEngine;

namespace LuxURPEssentials;

[ExecuteInEditMode]
[RequireComponent(typeof(WindZone))]
public class LuxURP_Wind : MonoBehaviour
{
	[Space(-5f)]
	[Space(5f)]
	public bool UpdateInEditMode;

	[Header("Render Texture Settings")]
	public RTSize Resolution = RTSize._256;

	public RTFormat Format;

	public Texture WindBaseTex;

	public Shader WindCompositeShader;

	[Header("Wind Multipliers")]
	public float Grass = 1f;

	public float Foliage = 1f;

	[Header("Wind Speed and Size")]
	[Tooltip("Base Wind Speed in km/h at Main = 1 (WindZone)")]
	public float BaseWindSpeed = 15f;

	[Tooltip("Size of the Wind RenderTexture in World Space")]
	public float SizeInWorldSpace = 50f;

	[Space(5f)]
	public float speedLayer0 = 1f;

	public float speedLayer1 = 1.137f;

	public float speedLayer2 = 1.376f;

	[Header("Noise")]
	public int GrassGustTiling = 4;

	public float GrassGustSpeed = 0.278f;

	public GustMixLayer LayerToMixWith = GustMixLayer.Layer_1;

	[Header("Jitter")]
	public float JitterFrequency = 3.127f;

	public float JitterHighFrequency = 21f;

	private RenderTexture KNCEJMFBNFP;

	private Material MBGKFEGIIHK;

	private Vector2 KBNNPDPJIGB = new Vector2(0f, 0f);

	private Vector2 GLDAOEIGMAP = new Vector2(0f, 0f);

	private Vector2 BDHBMJPMDCD = new Vector2(0f, 0f);

	private Vector2 ENIKHGIGALO = new Vector2(0f, 0f);

	private int PELDKODBHLA;

	private Transform OFMMBJAKPIN;

	private WindZone HLMNAPGJAEB;

	private float MIBCFBIPECN;

	private float BAFOKNBJAKD;

	private int GLGDNKAJABP;

	private int NOFMLIOPHFH;

	private int GPFBMHPIMFK;

	private int HHLCDFFCMMP;

	private int JNJOLBMBDNI;

	private int MBMEABBMFAI;

	private int OEEMHAJEAHK;

	private int GFLKECCHDDP;

	private int BKPEKDBPNHK;

	private int EIEIBAEONGF;

	private int CLOJGFNACEF;

	private Vector4 LLNLIKOFAOF = Vector4.zero;

	private static Vector3[] PFCBFNJFAGM = new Vector3[3]
	{
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, 0f, 1f)
	};

	private void CMCCDBEFAKB()
	{
		PELDKODBHLA = Shader.PropertyToID("_LuxLWRPWindRT");
		GLGDNKAJABP = Shader.PropertyToID("_LuxLWRPWindDirSize");
		NOFMLIOPHFH = Shader.PropertyToID("_LuxLWRPWindStrengthMultipliers");
		GPFBMHPIMFK = Shader.PropertyToID("_LuxLWRPSinTime");
		HHLCDFFCMMP = Shader.PropertyToID("_LuxLWRPGust");
		MBMEABBMFAI = Shader.PropertyToID("_LuxLWRPWindUVs");
		OEEMHAJEAHK = Shader.PropertyToID("_LuxLWRPWindUVs1");
		GFLKECCHDDP = Shader.PropertyToID("_LuxLWRPWindUVs2");
		BKPEKDBPNHK = Shader.PropertyToID("_LuxLWRPWindUVs3");
		JNJOLBMBDNI = Shader.PropertyToID("_GustMixLayer");
	}

	private void Update()
	{
		try
		{
			float deltaTime = Time.deltaTime;
			MIBCFBIPECN = HLMNAPGJAEB.windMain;
			BAFOKNBJAKD = HLMNAPGJAEB.windTurbulence;
			LLNLIKOFAOF.x = OFMMBJAKPIN.forward.x;
			LLNLIKOFAOF.y = OFMMBJAKPIN.forward.y;
			LLNLIKOFAOF.z = OFMMBJAKPIN.forward.z;
			LLNLIKOFAOF.w = 1f / SizeInWorldSpace;
			Vector2 vector = new Vector2(LLNLIKOFAOF.x, LLNLIKOFAOF.z) * deltaTime * (BaseWindSpeed * 0.2777f * LLNLIKOFAOF.w);
			KBNNPDPJIGB -= vector * speedLayer0;
			KBNNPDPJIGB.x -= (float)(int)KBNNPDPJIGB.x;
			KBNNPDPJIGB.y -= (float)(int)KBNNPDPJIGB.y;
			GLDAOEIGMAP -= vector * speedLayer1;
			GLDAOEIGMAP.x -= (float)(int)GLDAOEIGMAP.x;
			GLDAOEIGMAP.y -= (float)(int)GLDAOEIGMAP.y;
			BDHBMJPMDCD -= vector * speedLayer2;
			BDHBMJPMDCD.x -= (float)(int)BDHBMJPMDCD.x;
			BDHBMJPMDCD.y -= (float)(int)BDHBMJPMDCD.y;
			ENIKHGIGALO -= vector * GrassGustSpeed * BAFOKNBJAKD;
			ENIKHGIGALO.x -= (float)(int)ENIKHGIGALO.x;
			ENIKHGIGALO.y -= (float)(int)ENIKHGIGALO.y;
			Shader.SetGlobalVector(GLGDNKAJABP, LLNLIKOFAOF);
			Vector2 vector2 = default;
			vector2.x = Grass * MIBCFBIPECN;
			vector2.y = Foliage * MIBCFBIPECN;
			Shader.SetGlobalVector(NOFMLIOPHFH, vector2);
			Shader.SetGlobalVector(HHLCDFFCMMP, new Vector2(GrassGustTiling, Mathf.Clamp(BAFOKNBJAKD + 0.5f, 0f, 1.5f)));
			Shader.SetGlobalVector(GPFBMHPIMFK, new Vector4((float)Math.Sin(Time.time * JitterFrequency), (float)Math.Sin(Time.time * JitterFrequency * 0.2317f + (float)Math.PI * 2f), (float)Math.Sin(Time.time * JitterHighFrequency), BAFOKNBJAKD * 0.1f));
			Shader.SetGlobalVector(MBMEABBMFAI, KBNNPDPJIGB);
			Shader.SetGlobalVector(OEEMHAJEAHK, GLDAOEIGMAP);
			Shader.SetGlobalVector(GFLKECCHDDP, BDHBMJPMDCD);
			Shader.SetGlobalVector(BKPEKDBPNHK, ENIKHGIGALO);
			Shader.SetGlobalVector(JNJOLBMBDNI, PFCBFNJFAGM[(int)LayerToMixWith]);
			Graphics.Blit(WindBaseTex, KNCEJMFBNFP, MBGKFEGIIHK);
			KNCEJMFBNFP.SetGlobalShaderProperty("_LuxLWRPWindRT");
		}
		catch
		{
		}
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (WindCompositeShader == null)
		{
			WindCompositeShader = Shader.Find("Hidden/WindComposite");
		}
		if (WindBaseTex == null)
		{
			WindBaseTex = Resources.Load("Lux URP default wind base texture") as Texture;
		}
		KCHHGJALIPF();
		CMCCDBEFAKB();
		OFMMBJAKPIN = transform;
		HLMNAPGJAEB = OFMMBJAKPIN.GetComponent<WindZone>();
		EIEIBAEONGF = (int)Resolution;
		CLOJGFNACEF = (int)Format;
	}

	private void KCHHGJALIPF()
	{
		if (KNCEJMFBNFP == null || MBGKFEGIIHK == null)
		{
			RenderTextureFormat format = ((Format != RTFormat.ARGB32) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32);
			KNCEJMFBNFP = new RenderTexture((int)Resolution, (int)Resolution, 0, format, RenderTextureReadWrite.Linear);
			KNCEJMFBNFP.useMipMap = true;
			KNCEJMFBNFP.wrapMode = TextureWrapMode.Repeat;
			MBGKFEGIIHK = new Material(WindCompositeShader);
		}
	}

	private void OnValidate()
	{
		if (WindCompositeShader == null)
		{
			WindCompositeShader = Shader.Find("Hidden/Lux LWRP WindComposite");
		}
		if (WindBaseTex == null)
		{
			WindBaseTex = Resources.Load("Default wind base texture") as Texture;
		}
		if (EIEIBAEONGF != (int)Resolution || CLOJGFNACEF != (int)Format)
		{
			RenderTextureFormat format = ((Format != RTFormat.ARGB32) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32);
			KNCEJMFBNFP = new RenderTexture((int)Resolution, (int)Resolution, 0, format, RenderTextureReadWrite.Linear);
			KNCEJMFBNFP.useMipMap = true;
			KNCEJMFBNFP.wrapMode = TextureWrapMode.Repeat;
		}
	}

	private void OnDisable()
	{
		if (KNCEJMFBNFP != null)
		{
			KNCEJMFBNFP.Release();
			UnityEngine.Object.DestroyImmediate(KNCEJMFBNFP);
		}
		if (MBGKFEGIIHK != null)
		{
			UnityEngine.Object.DestroyImmediate(MBGKFEGIIHK);
			MBGKFEGIIHK = null;
		}
	}
}

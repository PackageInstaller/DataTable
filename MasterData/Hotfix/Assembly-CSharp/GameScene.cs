using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class GameScene : MonoBehaviour
{
	private bool JIPPLCKPLHA;

	[Header("手动调节参数")]
	public bool enableAdjustParams;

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

	[Header("全局参数")]
	public Color charRimColor = Color.white;

	[ColorUsage(true, true)]
	public Color SceneObjectHighLightColor = Color.yellow;

	public Texture SceneObjectHighLightMask;

	[Range(0f, 2f)]
	public float charBodyFaceAlphaScale = 0.96f;

	[Range(0f, 10f)]
	public float globalSfxIntensityScale = 1f;

	[Range(0f, 10f)]
	public float globalSfxIntensityScaleGodMode = 1f;

	[Range(0f, 0.1f)]
	public float globalSceneOutlineWidth = 0.01f;

	[ColorUsage(true, true)]
	public Color globalSceneOutlineColor = Color.black;

	public bool harmonyOn;

	public Color harmonyColor = Color.black;

	[Header("lightmap参数")]
	[Range(0f, 1f)]
	public float lmShadow;

	[Range(0f, 1f)]
	public float lmAddNL;

	public bool ShadowMaskAddationalLight;

	[Range(0.01f, 1f)]
	private float HCDCLBLPJFO = 0.5f;

	private Color ACDEDMCBLDO = Color.white;

	[Tooltip("主光颜色对暗部增强的影响程度。0=不受主光颜色影响，1=完全跟随主光色调")]
	[Range(0f, 1f)]
	[Header("阴影区 SH 环境光增强")]
	public float shadowSHBoostColorInfluence;

	[Range(0f, 3f)]
	[Tooltip("阴影区域方向性间接光强度，补回法线凹凸细节")]
	public float shadowSHBoost;

	[Header("天气参数，鼠标悬停查看各参数说明")]
	public FAACJNEEKPB.NDFJGBOMCAM weatherType;

	public Texture2D weatherTex;

	public Texture2D roadTex;

	public Color weatherColor = Color.white;

	public Color weatherColor1 = Color.white;

	[Tooltip("天气贴图的平铺属性。xy：缩放；zw：平移")]
	public Vector4 weatherTilling = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("地面贴图的平铺属性。xy：缩放；zw：平移")]
	public Vector4 roadTilling = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("地面贴图的平铺属性。xy：缩放；zw：平移")]
	public Vector4 roadNormalTilling = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("雪和沙尘的总体强度")]
	[Range(0f, 1f)]
	public float intensity = 0.9f;

	[Range(0f, 1f)]
	[Tooltip("雪的凹凸程度，或者沙尘的高度系数")]
	public float slopeLimit = 0.5f;

	[Tooltip("雪的边缘软硬程度")]
	[Range(0f, 5f)]
	public float normalScale = 1f;

	[Range(0f, 1f)]
	[Tooltip("0：更多使用天气贴图；1：更多使用AO贴图。不知道该怎么调就0.5。")]
	public float baseNormalInfluence;

	[Range(0f, 1f)]
	[Tooltip("雪在斜面的衰减参数")]
	public float baseNormalIntensity;

	[Range(0f, 1f)]
	[Tooltip("雪的光滑度（1-粗糙度）")]
	public float heightBlendValue = 1f;

	[Range(0f, 0.99f)]
	public float heightBlendSharpness;

	[Range(0f, 1f)]
	[Tooltip("沙尘太少？试试看这个")]
	public float roadBlend;

	[Range(0f, 3f)]
	[Space(10f)]
	[Tooltip("路法线凹凸度")]
	public float roadNormalScale;

	[Tooltip("路法线凹凸度")]
	[Range(0f, 1f)]
	public float roadNormalUUseGlobal;

	[Range(-3f, 10f)]
	[Tooltip("路法线凹凸度")]
	public float roadNormalHieghtMask = 2.5f;

	[Range(0.001f, 2f)]
	[Tooltip("路法线凹凸度")]
	public float roadNormalHeightFade = 0.15f;

	[Header("是否是SLG室内场景")]
	public bool IsIndoorScene;

	private DepthOfField IGFDNMGLCFD;

	private GFMotionBlur CIEEOGOMLNC;

	private void AFLJOEFAKCJ()
	{
		FAACJNEEKPB.AFLJOEFAKCJ(lmAddNL, lmShadow, ACDEDMCBLDO, ShadowMaskAddationalLight, shadowSHBoost, shadowSHBoostColorInfluence);
	}

	private void OnEnable()
	{
		Singleton<GHGCBIIEHFO>.Instance.HBADCEFODGB(this);
	}

	private void OnDisable()
	{
		Singleton<GHGCBIIEHFO>.Instance.GNCHLMIOCBK(this);
		BDMMMHKKKOJ();
		EKPPLAFCKAO();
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

	public void GFDIGOBCPOL(float ENGIEDHBOBK, float MAABPPHODDC)
	{
		if (BEBPDNBNPGB())
		{
			IGFDNMGLCFD.active = true;
			IGFDNMGLCFD.gaussianStart.value = ENGIEDHBOBK;
			IGFDNMGLCFD.gaussianEnd.value = MAABPPHODDC;
		}
	}

	public void GFDIGOBCPOL(Vector3 ANNCFHIMIDE, Vector3 GDGNFKANLPD)
	{
		if (BEBPDNBNPGB())
		{
			IGFDNMGLCFD.active = true;
			IGFDNMGLCFD.gaussianStart.value = Vector3.Distance(ANNCFHIMIDE, GDGNFKANLPD) + 0.5f;
			IGFDNMGLCFD.gaussianEnd.value = IGFDNMGLCFD.gaussianStart.value + 20f;
		}
	}

	public void FGDNGPEOOEC(bool NMBFAHLNFFF)
	{
		if (DGNMEBBKGNI().TryGet<TemporalAntiAliasing>(out var component))
		{
			component.enableAlpha.overrideState = true;
			component.enableAlpha.value = NMBFAHLNFFF;
		}
	}

	private void MCEHPJEMBJB()
	{
		_ = RenderSettings.fog;
	}

	private bool BEBPDNBNPGB()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (universalRenderPipelineAsset != null && universalRenderPipelineAsset.supportsCameraDepthTexture)
		{
			if (IGFDNMGLCFD == null)
			{
				VolumeProfile volumeProfile = DGNMEBBKGNI();
				if (!volumeProfile.TryGet<DepthOfField>(out IGFDNMGLCFD))
				{
					IGFDNMGLCFD = volumeProfile.Add<DepthOfField>();
				}
				IGFDNMGLCFD.mode.overrideState = true;
				IGFDNMGLCFD.mode.value = DepthOfFieldMode.Gaussian;
				IGFDNMGLCFD.gaussianMaxRadius.overrideState = true;
				IGFDNMGLCFD.gaussianMaxRadius.value = 1.5f;
				IGFDNMGLCFD.gaussianStart.overrideState = true;
				IGFDNMGLCFD.gaussianEnd.overrideState = true;
			}
			if (IGFDNMGLCFD != null)
			{
				return true;
			}
		}
		return false;
	}

	private VolumeProfile DGNMEBBKGNI()
	{
		Volume volume = base.gameObject.GetComponent<Volume>();
		if (volume == null)
		{
			GameObject gameObject = GameObject.Find("Volume");
			if (gameObject == null)
			{
				gameObject = GameObject.Find("_PostEffect");
			}
			if (gameObject == null)
			{
				gameObject = new GameObject("Volume", typeof(Volume));
			}
			volume = gameObject.GetComponent<Volume>();
			if (volume == null)
			{
				volume = gameObject.AddComponent<Volume>();
			}
		}
		if (volume.profile == null)
		{
			VolumeProfile profile = new VolumeProfile();
			volume.profile = profile;
		}
		return volume.profile;
	}

	public void BDMMMHKKKOJ()
	{
		if (CIEEOGOMLNC != null)
		{
			CIEEOGOMLNC.active = false;
		}
	}

	public void NOOEMBFDJFF(Transform IEELGIJIDAL, float KKLLNAOJDIL)
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (!(universalRenderPipelineAsset != null) || !universalRenderPipelineAsset.supportsCameraDepthTexture)
		{
			return;
		}
		if (CIEEOGOMLNC == null)
		{
			VolumeProfile volumeProfile = DGNMEBBKGNI();
			if (!volumeProfile.TryGet<GFMotionBlur>(out CIEEOGOMLNC))
			{
				CIEEOGOMLNC = volumeProfile.Add<GFMotionBlur>();
			}
			CIEEOGOMLNC.intensity.overrideState = true;
			CIEEOGOMLNC.intensity.value = 0.25f;
			CIEEOGOMLNC.focusTarget.overrideState = true;
			CIEEOGOMLNC.focusRadius.overrideState = true;
		}
		if (CIEEOGOMLNC != null)
		{
			CIEEOGOMLNC.active = true;
			CIEEOGOMLNC.focusTarget.value = IEELGIJIDAL;
			CIEEOGOMLNC.focusRadius.value = KKLLNAOJDIL;
		}
	}

	public void INNCBBHGFLF()
	{
		Camera component = GetComponent<Camera>();
		if (component != null)
		{
			component.depthTextureMode = DepthTextureMode.None;
		}
		StaticShadowCam.BHGIGBAPAPL(NMBFAHLNFFF: false);
		AFLJOEFAKCJ();
		DKIJDAEMNPA();
		FAACJNEEKPB.COCDBFFGLNN(charRimColor, charBodyFaceAlphaScale, SceneObjectHighLightColor, SceneObjectHighLightMask);
		KMNDMMPJMPK();
		FAACJNEEKPB.HCFDIAKLBLC(harmonyOn, harmonyColor);
		FAACJNEEKPB.HBOABKMPABD(globalSceneOutlineWidth, globalSceneOutlineColor);
		PBHNFMLPAHJ();
		JIPPLCKPLHA = enableAdjustParams;
		StaticShadowCam.ForceClose = false;
		if (IsIndoorScene)
		{
			StaticShadowCam.ForceClose = true;
		}
	}

	public void EKPPLAFCKAO()
	{
		if (IGFDNMGLCFD != null)
		{
			IGFDNMGLCFD.active = false;
		}
	}

	private void DKIJDAEMNPA()
	{
		FAACJNEEKPB.CHGLJGNLPCO(weatherType);
		Vector4 hAKEGAOFKAM = new Vector4(roadNormalScale, roadNormalUUseGlobal, roadNormalHieghtMask, roadNormalHeightFade);
		switch (weatherType)
		{
		case FAACJNEEKPB.NDFJGBOMCAM.eLightSnow:
		case FAACJNEEKPB.NDFJGBOMCAM.eBlizzard:
			if (roadTex == null)
			{
				roadTex = Texture2D.whiteTexture;
			}
			FAACJNEEKPB.OJMFJFECIPJ(weatherColor, weatherColor1, weatherTilling, roadTilling, roadNormalTilling, intensity, slopeLimit, normalScale, hAKEGAOFKAM, baseNormalInfluence, baseNormalIntensity, heightBlendValue, heightBlendSharpness, roadBlend, weatherTex, roadTex);
			break;
		case FAACJNEEKPB.NDFJGBOMCAM.eSand:
			FAACJNEEKPB.ICADJNCPHCP(weatherColor, weatherTilling, intensity, baseNormalInfluence, baseNormalIntensity, roadBlend, slopeLimit, weatherTex);
			break;
		}
	}

	public void KMNDMMPJMPK()
	{
		FAACJNEEKPB.HJCMLLNLPCJ((DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Strategy) ? globalSfxIntensityScaleGodMode : globalSfxIntensityScale);
	}
}

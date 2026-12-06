using UnityEngine;

namespace AlanTools.Weather;

[ExecuteInEditMode]
public class WeatherManager : MonoBehaviour
{
	[Header("天气类型")]
	[Tooltip("选择当前天气类型。eNormal=晴天，eLightRain=小雨，eSnow=雪天，eSand=沙丘")]
	public APGFDOLCLKN weatherType;

	[Tooltip("室内遮蔽总开关。关闭后室内区域按露天处理，不受GLC天空遮挡纹理影响")]
	[Header("室内遮蔽")]
	public bool enableIndoorOcclusion = true;

	[Tooltip("拖入 GLC 烘焙时自动产出的 SkyOcclusionData SO。null 时等效关闭遮蔽")]
	public SkyOcclusionData skyOcclusionData;

	[Header("雨天参数")]
	[Tooltip("积水噪声随机种子。不同种子产生不同的积水分布图案。seed=0使用固定分布")]
	public int noiseSeed;

	[Range(0f, 1f)]
	[Tooltip("潮湿强度，仅控制潮湿地带（damp-only，不含水洼）的暗化/光滑渲染表现。0=干燥，1=完全浸湿。不控制水洼：水洼由积水覆盖率决定空间分布，一旦出现即全效（积水不受潮湿度调节）")]
	public float wetness = 0.7f;

	[Range(0.02f, 1f)]
	[Tooltip("潮湿到积水的过渡梯度。值越小过渡越快，值越大潮湿大面积扩散后才出现水洼")]
	public float dampGap = 0.4f;

	[Range(0f, 1f)]
	[Tooltip("积水空间覆盖率。0=全干，0.3=零星湿润，0.5=独立水洼，0.8=大部分淹没，1=全水")]
	public float puddleAmount = 0.5f;

	[Header("雨滴涟漪")]
	[Range(0f, 1f)]
	[Tooltip("雨滴涟漪密度。值越大格子越小、单位面积滴数越多；0≈2m 网格（稀疏），1≈0.3m 网格（密集）")]
	public float dropDensity = 0.5f;

	[Tooltip("涟漪最大扩散半径（世界单位，米）。调大→涟漪扩散更远、单滴更显眼")]
	[Range(0.01f, 0.1f)]
	public float dropSize = 0.025f;

	[Range(0.1f, 20f)]
	[Tooltip("涟漪扩散与循环速度。调大→涟漪快速扩展、节奏急促")]
	public float dropSpeed = 2f;

	[Range(0f, 1f)]
	[Tooltip("潮湿区（不含水洼）的涟漪强度，相对水洼全效的比例。0=潮湿区无涟漪（仅水洼），1=潮湿区与水洼同强。默认 0.4")]
	public float dampRippleStrength = 0.4f;

	[Header("积水坡度")]
	[Range(0f, 1f)]
	[Tooltip("积水坡度阈值（按WorldNormal.y判定）。仅限制积水，不影响湿润暗化；normal.y低于此值不形成水洼；0=任意斜面可积水，1=仅水平面")]
	public float slopeThreshold = 0.5f;

	[Tooltip("反射探针采样 Mip Level。0=清晰反射（接近镜面），6=极模糊（漫反射增强）。调大→反射模糊，反射'发光'更柔和但失去方向性")]
	[Range(0f, 6f)]
	[Header("Emission IBL 环境反射")]
	public float waterReflectMip;

	[Tooltip("环境反射叠加强度，作用于全部潮湿/积水区域。0=无反射增强，0.2=默认微弱环境色，1=等亮叠加，2=过曝上限")]
	[Range(0f, 2f)]
	public float waterReflectIntensity = 0.2f;

	[Range(0f, 0.2f)]
	[Tooltip("水面毛细波微扰动强度。打碎镜面高光白点，模拟微风水面。0=无扰动（完全镜面），0.05=默认自然散焦，0.2=最大扰动")]
	[Header("微扰动")]
	public float waterMicroRipple = 0.05f;

	[Tooltip("水面微扰动法线贴图（导入为 Normal map 类型）。null 时无微扰动（镜面平滑）。雨天独占 _WeatherTexBase 槽，与雪/沙 overlay 互斥复用")]
	public Texture2D waterNormalTex;

	[Tooltip("两层法线采样各自的滚动速度（UV/秒）。xy=细层(全 tiling)，zw=粗层(0.5× tiling)。两层方向/速度独立，模拟两股波叠加")]
	public Vector4 waterMicroRippleSpeeds = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);

	[Range(0.01f, 3f)]
	[Tooltip("水面微扰动频率缩放（tiling 倍乘）。0.3=低频大块，1.0=默认细碎，3.0=高频极细")]
	public float waterMicroRippleScale = 1f;

	[Tooltip("薄雪/斑驳雪颜色（分布图A通道暗部→此色）")]
	[Header("雪天参数")]
	public Color snowColorThin = new Color(0.85f, 0.88f, 0.92f, 1f);

	[Tooltip("厚雪/完全覆盖颜色（分布图A通道亮部→此色）")]
	public Color snowColorThick = new Color(0.98f, 0.98f, 1f, 1f);

	[Range(0f, 1f)]
	[Tooltip("雪面粗糙度。控制smoothness下降幅度。0.7=默认柔和散射，1.0=完全粗糙")]
	public float snowRoughness = 0.7f;

	[Tooltip("贴图驱动法线叠加配置（通用）。RG=法线, A=分布遮罩。法线和遮罩 UV 独立控制。null 时雪不渲染")]
	public WeatherNormalOverlay snowNormalOverlay = new WeatherNormalOverlay();

	[Tooltip("雪粒细层高频颗粒强度。与贴图法线共存叠加，打散specular高光")]
	[Header("雪粒细层")]
	[Range(0f, 0.5f)]
	public float snowMicroNormal = 0.08f;

	[Range(0.3f, 3f)]
	[Tooltip("雪粒细层频率缩放。缩放4方向高频正弦波频率。0.3=大纹理，1.0=默认，3.0=极细")]
	public float snowMicroNormalScale = 1f;

	[Tooltip("阴影侧SSS tint色。模拟天空散射光穿透雪层的蓝/青色偏移")]
	public Color snowSubsurfaceColor = new Color(0.6f, 0.65f, 0.7f, 1f);

	[Header("沙丘参数")]
	[Tooltip("薄沙/斑驳沙颜色（分布图A通道暗部→此色）")]
	public Color sandColorThin = new Color(0.82f, 0.68f, 0.42f, 1f);

	[Tooltip("厚沙/完全覆盖颜色（分布图A通道亮部→此色）")]
	public Color sandColorThick = new Color(0.65f, 0.5f, 0.3f, 1f);

	[Range(0f, 1f)]
	[Tooltip("沙面粗糙度。控制smoothness下降幅度。0.8=默认柔和散射，1.0=完全粗糙")]
	public float sandRoughness = 0.8f;

	[Tooltip("贴图驱动法线叠加配置（通用）。RG=法线, A=分布遮罩。法线和遮罩 UV 独立控制。null 时沙不渲染")]
	public WeatherNormalOverlay sandNormalOverlay = new WeatherNormalOverlay();

	[Tooltip("沙粒细层高频颗粒强度。与贴图法线共存叠加，打散specular高光")]
	[Range(0f, 0.5f)]
	[Header("沙粒细层")]
	public float sandMicroNormal = 0.06f;

	[Tooltip("沙粒细层频率缩放。缩放4方向高频正弦波频率。0.3=大纹理，1.0=默认，3.0=极细")]
	[Range(0.3f, 3f)]
	public float sandMicroNormalScale = 1f;

	private SkyOcclusionData OIODKCCBAMM;

	private const float EOOGBDAIOOK = 0.65f;

	private const float PKLOGBPPCHO = 0.35f;

	public void OMGGODOGKPI(SkyOcclusionData DMLAAAJAFLL)
	{
		skyOcclusionData = DMLAAAJAFLL;
		if (isActiveAndEnabled)
		{
			FCADFFNBMBA();
			CBIKABAIPKO();
		}
	}

	private void CBIKABAIPKO()
	{
		CBIKABAIPKO(weatherType, wetness, puddleAmount);
	}

	private void CBIKABAIPKO(APGFDOLCLKN KKDLIFIICHO, float COHLAJMOCMA, float FPHBICJCNBB)
	{
		bool flag = KKDLIFIICHO == APGFDOLCLKN.eLightRain;
		bool flag2 = KKDLIFIICHO == APGFDOLCLKN.eSnow;
		bool flag3 = KKDLIFIICHO == APGFDOLCLKN.eSand;
		GEGBAJKNHMG.PBMBPODGJGJ(KKDLIFIICHO);
		if (!(flag | flag2 | flag3))
		{
			return;
		}
		if (flag)
		{
			snowNormalOverlay?.EPHKKNJJCAB("_Weather");
			sandNormalOverlay?.EPHKKNJJCAB("_Weather");
			Vector2 jKPLLICJLPN = Vector2.zero;
			if (noiseSeed != 0)
			{
				float x = Mathf.Repeat(Mathf.Sin((float)noiseSeed * 127.1f) * 43758.547f, 2000f) - 1000f;
				float y = Mathf.Repeat(Mathf.Sin((float)noiseSeed * 311.7f) * 43758.547f, 2000f) - 1000f;
				jKPLLICJLPN = new Vector2(x, y);
			}
			GEGBAJKNHMG.NALANBAKCDM(COHLAJMOCMA, FPHBICJCNBB, dampGap, dropDensity, dropSize, dropSpeed, jKPLLICJLPN, slopeThreshold, waterReflectMip, waterReflectIntensity, waterMicroRipple, waterMicroRippleSpeeds, waterMicroRippleScale, dampRippleStrength, waterNormalTex);
		}
		else
		{
			WeatherNormalOverlay weatherNormalOverlay = (flag2 ? snowNormalOverlay : sandNormalOverlay);
			Color bMJOMFLEDKJ = (flag2 ? snowColorThin : sandColorThin);
			Color bNNIOPCGHJP = (flag2 ? snowColorThick : sandColorThick);
			float aCAMNEKLPIN = (flag2 ? snowRoughness : sandRoughness);
			float mMFLHMKKEMA = (flag2 ? snowMicroNormal : sandMicroNormal);
			float lIKNLCPDMFG = (flag2 ? snowMicroNormalScale : sandMicroNormalScale);
			Color oHBNPDOHJNJ = (flag2 ? snowSubsurfaceColor : Color.white);
			float nCLAJPGMNBE = (flag2 ? 1f : 0f);
			if (weatherNormalOverlay == null || weatherNormalOverlay.normalTex == null)
			{
				weatherNormalOverlay?.EPHKKNJJCAB("_Weather");
				return;
			}
			weatherNormalOverlay.KJPAEIEDGPN("_Weather");
			GEGBAJKNHMG.DKIJDAEMNPA(bMJOMFLEDKJ, bNNIOPCGHJP, aCAMNEKLPIN, mMFLHMKKEMA, lIKNLCPDMFG, oHBNPDOHJNJ, nCLAJPGMNBE);
		}
		if (enableIndoorOcclusion && skyOcclusionData != null)
		{
			skyOcclusionData.KJPAEIEDGPN();
		}
		else
		{
			skyOcclusionData?.EPHKKNJJCAB();
		}
	}

	private void FCADFFNBMBA()
	{
		if (!(OIODKCCBAMM == skyOcclusionData))
		{
			if (OIODKCCBAMM != null)
			{
				OIODKCCBAMM.NGHMHHLCKCF -= CBIKABAIPKO;
			}
			OIODKCCBAMM = skyOcclusionData;
			if (OIODKCCBAMM != null)
			{
				OIODKCCBAMM.NGHMHHLCKCF += CBIKABAIPKO;
			}
		}
	}

	public void GNIEIPKIDEF(APGFDOLCLKN FEJNILNCPEL, APGFDOLCLKN BHPNAHLMIHE, float JOBJBBLOBDP)
	{
		JOBJBBLOBDP = Mathf.Clamp01(JOBJBBLOBDP);
		if (!IOFOGDNMLIE(FEJNILNCPEL, BHPNAHLMIHE))
		{
			IFININAEECF((JOBJBBLOBDP < 0.5f) ? FEJNILNCPEL : BHPNAHLMIHE);
			return;
		}
		if (JOBJBBLOBDP <= 0f)
		{
			IFININAEECF(FEJNILNCPEL);
			return;
		}
		if (JOBJBBLOBDP >= 1f)
		{
			IFININAEECF(BHPNAHLMIHE);
			return;
		}
		float dEFOAMHMDLH = ((BHPNAHLMIHE == APGFDOLCLKN.eLightRain) ? JOBJBBLOBDP : (1f - JOBJBBLOBDP));
		float num = FOLJNAOCOCE(dEFOAMHMDLH, 0f, 0.65f);
		float num2 = FOLJNAOCOCE(dEFOAMHMDLH, 0.35f, 1f);
		CBIKABAIPKO(APGFDOLCLKN.eLightRain, wetness * num, puddleAmount * num2);
	}

	private static float FOLJNAOCOCE(float DEFOAMHMDLH, float CONEILLICCH, float JCECOLIPJCB)
	{
		float t = Mathf.InverseLerp(CONEILLICCH, JCECOLIPJCB, DEFOAMHMDLH);
		return Mathf.SmoothStep(0f, 1f, t);
	}

	private void OnDisable()
	{
		if (OIODKCCBAMM != null)
		{
			OIODKCCBAMM.NGHMHHLCKCF -= CBIKABAIPKO;
		}
		OIODKCCBAMM = null;
		GEGBAJKNHMG.PBMBPODGJGJ(APGFDOLCLKN.eNormal);
		skyOcclusionData?.EPHKKNJJCAB();
	}

	private void OnEnable()
	{
		FCADFFNBMBA();
		CBIKABAIPKO();
	}

	public void IFININAEECF(APGFDOLCLKN PAPJDGEPNMB)
	{
		if (weatherType != PAPJDGEPNMB)
		{
			weatherType = PAPJDGEPNMB;
			CBIKABAIPKO();
		}
	}

	private static bool IOFOGDNMLIE(APGFDOLCLKN FEJNILNCPEL, APGFDOLCLKN BHPNAHLMIHE)
	{
		if (FEJNILNCPEL != APGFDOLCLKN.eNormal || BHPNAHLMIHE != APGFDOLCLKN.eLightRain)
		{
			if (FEJNILNCPEL == APGFDOLCLKN.eLightRain)
			{
				return BHPNAHLMIHE == APGFDOLCLKN.eNormal;
			}
			return false;
		}
		return true;
	}
}

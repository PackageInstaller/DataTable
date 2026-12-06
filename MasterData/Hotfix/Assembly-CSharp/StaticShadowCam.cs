using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class StaticShadowCam : MonoBehaviour
{
	private static int AMLJNPJIFMP = Shader.PropertyToID("_StaticSceneWorld2Shadow");

	private static int OPJALPLDIDM = Shader.PropertyToID("_StaticSceneShadowMap");

	private static int FKONOJOBAFB = Shader.PropertyToID("_StaticSceneShadowMapEnable");

	private static int PKAECCIFGBN = Shader.PropertyToID("_StaticSceneShadowParams");

	private static int HFHLGMFJHHP = Shader.PropertyToID("_StaticSceneShadowOffset0");

	private static int JDHFADJMPPP = Shader.PropertyToID("_StaticSceneShadowOffset1");

	private static int BHCCFJIJAEM = Shader.PropertyToID("_StaticSceneShadowOffset2");

	private static int CDAGIGAPDHJ = Shader.PropertyToID("_StaticSceneShadowOffset3");

	private static int HCJAKOBPCLO = Shader.PropertyToID("_StaticSceneShadowmapSize");

	public Light dirLight;

	public RenderTexture rt;

	public float distanceToCenter = 20f;

	private Vector3 OOCCFJODMPL;

	private bool IPMOEKJNBNN;

	public int rtSize = 4096;

	private Camera OKFPOCEIBBH;

	private int JBJIOPDEJIO;

	public static bool ForceClose = false;

	private static StaticShadowCam PNJFMPPPOON = null;

	private void Update()
	{
		if (IPMOEKJNBNN)
		{
			HOIGAAEMCHO();
			IPMOEKJNBNN = false;
		}
	}

	public void HOIGAAEMCHO(Vector3 CBOPGMNBCLM)
	{
		if (!(dirLight != null))
		{
			return;
		}
		if (KJOGCACAJOK())
		{
			OKFPOCEIBBH.targetTexture = rt;
			Shader.SetGlobalTexture(OPJALPLDIDM, OKFPOCEIBBH.targetTexture);
		}
		Vector3 normalized = dirLight.transform.forward.normalized;
		OKFPOCEIBBH.gameObject.transform.position = CBOPGMNBCLM - normalized * distanceToCenter;
		OKFPOCEIBBH.gameObject.transform.forward = normalized;
		float num = 2f / OKFPOCEIBBH.projectionMatrix.m00 / (float)rtSize;
		float num2 = (0f - dirLight.shadowBias) * num;
		float num3 = (0f - dirLight.shadowNormalBias) * num;
		bool flag = false;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		UniversalAdditionalLightData component = null;
		dirLight.gameObject.TryGetComponent<UniversalAdditionalLightData>(out component);
		if (!component || component.usePipelineSettings)
		{
			num2 = (0f - universalRenderPipelineAsset.shadowDepthBias) * num;
			num3 = (0f - universalRenderPipelineAsset.shadowNormalBias) * num;
		}
		if (dirLight.shadows == LightShadows.Soft && universalRenderPipelineAsset.supportsSoftShadows)
		{
			num2 *= 2.5f;
			num3 *= 2.5f;
			flag = true;
		}
		Vector4 value = new Vector4(num2, num3, 0f, 0f);
		Shader.SetGlobalVector("_StaticShadowBias", value);
		Shader.SetGlobalVector("_StaticLightDirection", new Vector4(0f - normalized.x, 0f - normalized.y, 0f - normalized.z, 0f));
		OKFPOCEIBBH.Render();
		Matrix4x4 projectionMatrix = OKFPOCEIBBH.projectionMatrix;
		Matrix4x4 worldToCameraMatrix = OKFPOCEIBBH.worldToCameraMatrix;
		if (SystemInfo.usesReversedZBuffer)
		{
			projectionMatrix.m20 = 0f - projectionMatrix.m20;
			projectionMatrix.m21 = 0f - projectionMatrix.m21;
			projectionMatrix.m22 = 0f - projectionMatrix.m22;
			projectionMatrix.m23 = 0f - projectionMatrix.m23;
		}
		Matrix4x4 matrix4x = projectionMatrix * worldToCameraMatrix;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = 0.5f;
		identity.m11 = 0.5f;
		identity.m22 = 0.5f;
		identity.m03 = 0.5f;
		identity.m23 = 0.5f;
		identity.m13 = 0.5f;
		BHGIGBAPAPL(NMBFAHLNFFF: true);
		Shader.SetGlobalMatrix(AMLJNPJIFMP, identity * matrix4x);
		Shader.SetGlobalTexture(OPJALPLDIDM, OKFPOCEIBBH.targetTexture);
		float num4 = 1f / (float)rtSize;
		float num5 = 1f / (float)rtSize;
		float num6 = 0.5f * num4;
		float num7 = 0.5f * num5;
		float y = (flag ? 1f : 0f);
		Shader.SetGlobalVector(PKAECCIFGBN, new Vector4(dirLight.shadowStrength, y, 0f, 0f));
		if (flag)
		{
			if (Application.isMobilePlatform || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Switch)
			{
				Shader.SetGlobalVector(HFHLGMFJHHP, new Vector4(0f - num6, 0f - num7, 0f, 0f));
				Shader.SetGlobalVector(JDHFADJMPPP, new Vector4(num6, 0f - num7, 0f, 0f));
				Shader.SetGlobalVector(BHCCFJIJAEM, new Vector4(0f - num6, num7, 0f, 0f));
				Shader.SetGlobalVector(CDAGIGAPDHJ, new Vector4(num6, num7, 0f, 0f));
			}
			Shader.SetGlobalVector(HCJAKOBPCLO, new Vector4(num4, num5, rtSize, rtSize));
		}
	}

	public static void BNCLLPNEBGC(PJMCJFAEDFP MCFCFONAKIL)
	{
		if (!ForceClose)
		{
			if (PNJFMPPPOON == null)
			{
				PNJFMPPPOON = JGHFKECAMJO();
			}
			float x = (MCFCFONAKIL.LNAAEFDMLEO.y + MCFCFONAKIL.LNAAEFDMLEO.x) * 0.5f;
			float z = (MCFCFONAKIL.LNAAEFDMLEO.w + MCFCFONAKIL.LNAAEFDMLEO.z) * 0.5f;
			float y = 0f;
			BNCLLPNEBGC(new Vector3(x, y, z));
		}
	}

	private void HOIGAAEMCHO()
	{
		HOIGAAEMCHO(OOCCFJODMPL);
	}

	private void EFNKABBDJLN()
	{
		IPMOEKJNBNN = true;
	}

	public static void BNCLLPNEBGC()
	{
		if (PNJFMPPPOON != null)
		{
			PNJFMPPPOON.EFNKABBDJLN();
		}
	}

	private bool KJOGCACAJOK()
	{
		if (JBJIOPDEJIO == rtSize)
		{
			return false;
		}
		int num = rtSize;
		JBJIOPDEJIO = rtSize;
		if (rt != null)
		{
			RenderTexture.ReleaseTemporary(rt);
		}
		rt = RenderTexture.GetTemporary(num, num, 16, RenderTextureFormat.Shadowmap);
		rt.wrapMode = TextureWrapMode.Clamp;
		rt.name = $"ShadowMap_{num}x{num}";
		return true;
	}

	public static void BNCLLPNEBGC(Vector3 OEKBDIEELED)
	{
		if (PNJFMPPPOON == null)
		{
			PNJFMPPPOON = JGHFKECAMJO();
		}
		if (PNJFMPPPOON != null)
		{
			PNJFMPPPOON.OOCCFJODMPL = OEKBDIEELED;
		}
		BNCLLPNEBGC();
	}

	private static StaticShadowCam JGHFKECAMJO()
	{
		if (QualitySettings.shadowmaskMode == ShadowmaskMode.DistanceShadowmask)
		{
			return null;
		}
		GameObject gameObject = new GameObject("_StaticShadowCam");
		Camera camera = gameObject.AddComponent<Camera>();
		camera.enabled = false;
		camera.orthographic = true;
		camera.orthographicSize = 20f;
		camera.farClipPlane = 200f;
		UniversalAdditionalCameraData universalAdditionalCameraData = gameObject.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData == null)
		{
			universalAdditionalCameraData = gameObject.AddComponent<UniversalAdditionalCameraData>();
		}
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.SetRenderer("StaticSceneShadowRendererData");
		StaticShadowCam staticShadowCam = gameObject.AddComponent<StaticShadowCam>();
		GameObject gameObject2 = GameObject.Find("main_light");
		if (gameObject2 != null)
		{
			staticShadowCam.dirLight = gameObject2.GetComponent<Light>();
		}
		return staticShadowCam;
	}

	private void Awake()
	{
		OKFPOCEIBBH = GetComponent<Camera>();
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		rtSize = universalRenderPipelineAsset.mainLightShadowmapResolution;
		KJOGCACAJOK();
		OKFPOCEIBBH.targetTexture = rt;
		BHGIGBAPAPL(NMBFAHLNFFF: false);
	}

	public static void BHGIGBAPAPL(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			Shader.SetGlobalInt(FKONOJOBAFB, 1);
			return;
		}
		Shader.SetGlobalTexture(OPJALPLDIDM, Texture2D.whiteTexture);
		Shader.SetGlobalInt(FKONOJOBAFB, 0);
	}

	private void OnDestroy()
	{
		BHGIGBAPAPL(NMBFAHLNFFF: false);
		PNJFMPPPOON = null;
		IPMOEKJNBNN = false;
		dirLight = null;
		ForceClose = false;
		if (rt != null)
		{
			RenderTexture.ReleaseTemporary(rt);
		}
	}
}

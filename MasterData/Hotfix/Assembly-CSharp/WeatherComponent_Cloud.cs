using UnityEngine;
using UnityEngine.Rendering;

public class WeatherComponent_Cloud : MonoBehaviour
{
	private WeatherMgr m_WeatherMgr;

	private bool m_Inited;

	private bool m_InitSetting;

	public Material volumetricCloudMaterialRef;

	public Material cloudComputeMaterialRef;

	public Material cloudShadowMaterialRef;

	private Material m_RuntimeVolumetricCloudMaterial;

	private Material m_RuntimeCloudComputeMaterial;

	private Material m_RuntimeCloudShadowMaterial;

	private Transform m_CloudShadows;

	private MeshRenderer m_CloudRenderer;

	private MeshFilter m_CloudFilter;

	private MeshRenderer m_ShadowRenderer;

	private MeshFilter m_ShadowFilter;

	private Light m_Sun;

	private Transform m_Moon;

	private WeatherCloudShadowType m_CloudShadowType;

	private WeatherCloudType m_CloudType;

	private WeatherCloudQuality m_CloudQuality = WeatherCloudQuality.Medium;

	private int[] presetResolutions = new int[4] { 1024, 2048, 2048, 2048 };

	private string[] keywordsA = new string[4] { "LOW", "MEDIUM", "HIGH", "ULTRA" };

	private string[] keywordsB = new string[2] { "TWOD", "VOLUMETRIC" };

	public int cloudShadowResolutionValue = 256;

	[Range(0f, 1f)]
	public float cloudTransparency = 0.85f;

	[Range(0f, 6f)]
	public int shadowBlurIterations;

	private CommandBuffer m_CloudCmd;

	private int m_FrameCount;

	private int m_FrameIndex;

	private int m_HaltonSequenceIndex;

	private int m_FullBufferIndex;

	private RenderTexture[] m_FullCloudsBuffer;

	private RenderTexture m_LowResCloudsBuffer;

	private RenderTexture[] m_CloudShadowsBuffer;

	private RenderTexture m_CloudShadowTexture;

	private float m_BaseCloudOffset;

	private float m_DetailCloudOffset;

	private Camera m_ActiveCamera;

	public Material m_RenderingVolumetricCloudMat;

	private static int[] haltonSequence = new int[8] { 8, 4, 12, 2, 10, 6, 14, 1 };

	private static int[,] offset = new int[16, 2]
	{
		{ 2, 1 },
		{ 1, 2 },
		{ 2, 0 },
		{ 0, 1 },
		{ 2, 3 },
		{ 3, 2 },
		{ 3, 1 },
		{ 0, 3 },
		{ 1, 0 },
		{ 1, 1 },
		{ 3, 3 },
		{ 0, 0 },
		{ 2, 2 },
		{ 1, 3 },
		{ 3, 0 },
		{ 0, 2 }
	};

	private static int[,] bayerOffsets = new int[4, 4]
	{
		{ 0, 8, 2, 10 },
		{ 12, 4, 14, 6 },
		{ 3, 11, 1, 9 },
		{ 15, 7, 13, 5 }
	};

	private void Awake()
	{
		initMaterial();
	}

	private Camera getActiveCamera()
	{
		if (m_ActiveCamera == null)
		{
			if (m_WeatherMgr != null)
			{
				m_ActiveCamera = m_WeatherMgr.GetMainCamera();
			}
			else
			{
				m_ActiveCamera = Camera.main;
			}
		}
		return m_ActiveCamera;
	}

	public Material GetCloudMaterial(WeatherMaterialType materialType)
	{
		return materialType switch
		{
			WeatherMaterialType.CloudCompute => m_RuntimeCloudComputeMaterial, 
			WeatherMaterialType.VolumetricCloud => m_RuntimeVolumetricCloudMaterial, 
			WeatherMaterialType.CloudShadow => m_RuntimeCloudShadowMaterial, 
			_ => null, 
		};
	}

	private void initMaterial()
	{
		if (m_RuntimeVolumetricCloudMaterial == null)
		{
			m_RuntimeVolumetricCloudMaterial = Object.Instantiate(volumetricCloudMaterialRef);
			m_RenderingVolumetricCloudMat = m_RuntimeVolumetricCloudMaterial;
		}
		if (m_RuntimeCloudComputeMaterial == null)
		{
			m_RuntimeCloudComputeMaterial = Object.Instantiate(cloudComputeMaterialRef);
		}
		if (m_RuntimeCloudShadowMaterial == null)
		{
			m_RuntimeCloudShadowMaterial = Object.Instantiate(cloudShadowMaterialRef);
		}
	}

	public void Init(WeatherMgr weatherMgr)
	{
		initMaterial();
		m_WeatherMgr = weatherMgr;
		m_Sun = m_WeatherMgr.GetSunLight();
		if (m_WeatherMgr.GetMoonLight() != null)
		{
			m_Moon = m_WeatherMgr.GetMoonLight().transform;
		}
		m_CloudRenderer = GetComponent<MeshRenderer>();
		m_CloudRenderer.sharedMaterial = m_RuntimeCloudComputeMaterial;
		m_CloudFilter = GetComponent<MeshFilter>();
		Transform transform = base.transform.Find("CloudShadow");
		if (transform != null)
		{
			m_ShadowRenderer = transform.GetComponent<MeshRenderer>();
			m_ShadowFilter = transform.GetComponent<MeshFilter>();
		}
		m_Inited = true;
	}

	public void SetCloudSetting(WeatherCloudType cloudType, WeatherCloudQuality cloudQuality, WeatherCloudShadowType shadowType)
	{
		SetCloudDetails(cloudQuality, cloudType, shadowType);
		if (!m_InitSetting)
		{
			generateInitialNoise();
			m_InitSetting = true;
		}
	}

	private void generateInitialNoise()
	{
		m_CloudRenderer.enabled = true;
		GenerateNoise.GenerateBaseCloudNoise();
		GenerateNoise.GenerateCloudDetailNoise();
		GenerateNoise.GenerateCloudCurlNoise();
		m_CloudFilter.sharedMesh = ProceduralHemispherePolarUVs.hemisphere;
		if (m_ShadowFilter != null)
		{
			m_ShadowFilter.sharedMesh = ProceduralHemispherePolarUVs.hemisphereInv;
		}
		m_RuntimeVolumetricCloudMaterial.SetFloat(WeatherShaderConfig.Cloud_LightningTimerPropertyId, 0f);
		if (cloudShadowResolutionValue == 0)
		{
			cloudShadowResolutionValue = 256;
		}
		m_CloudCmd = new CommandBuffer();
		m_CloudCmd.name = "Render Clouds";
		if (getActiveCamera() != null)
		{
			getActiveCamera().AddCommandBuffer(CameraEvent.AfterSkybox, m_CloudCmd);
		}
	}

	public void EnsureArray<T>(ref T[] array, int size, T initialValue = default(T))
	{
		if (array == null || array.Length != size)
		{
			array = new T[size];
			for (int i = 0; i != size; i++)
			{
				array[i] = initialValue;
			}
		}
	}

	public bool EnsureRenderTarget(ref RenderTexture rt, int width, int height, RenderTextureFormat format, FilterMode filterMode, string name, int depthBits = 0, int antiAliasing = 1)
	{
		if (rt != null && (rt.width != width || rt.height != height || rt.format != format || rt.filterMode != filterMode || rt.antiAliasing != antiAliasing))
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
		if (rt == null)
		{
			rt = RenderTexture.GetTemporary(width, height, depthBits, format, RenderTextureReadWrite.Default, antiAliasing);
			rt.name = name;
			rt.filterMode = filterMode;
			rt.wrapMode = TextureWrapMode.Repeat;
			return true;
		}
		rt.DiscardContents();
		return false;
	}

	public void SetCloudDetails(WeatherCloudQuality quality, WeatherCloudType cloudType, WeatherCloudShadowType cloudShadowType, bool forceRecreateTextures = false)
	{
		if ((m_CloudQuality != quality || m_CloudShadowType != cloudShadowType || m_CloudType != cloudType) | forceRecreateTextures)
		{
			if (m_CloudShadowsBuffer != null && m_FullCloudsBuffer.Length != 0)
			{
				m_CloudShadowsBuffer[0].Release();
				m_CloudShadowsBuffer[1].Release();
			}
			if (m_LowResCloudsBuffer != null)
			{
				m_LowResCloudsBuffer.Release();
			}
			if (m_FullCloudsBuffer != null && m_FullCloudsBuffer.Length != 0)
			{
				m_FullCloudsBuffer[0].Release();
				m_FullCloudsBuffer[1].Release();
			}
			m_FrameCount = 0;
		}
		m_CloudQuality = quality;
		m_CloudType = cloudType;
		m_CloudShadowType = cloudShadowType;
		string[] shaderKeywords = m_RuntimeVolumetricCloudMaterial.shaderKeywords;
		foreach (string keyword in shaderKeywords)
		{
			m_RuntimeVolumetricCloudMaterial.DisableKeyword(keyword);
		}
		m_RuntimeVolumetricCloudMaterial.EnableKeyword(keywordsA[(int)quality]);
		m_RuntimeVolumetricCloudMaterial.EnableKeyword(keywordsB[(int)cloudType]);
	}

	private void Update()
	{
		if (m_Inited && m_InitSetting)
		{
			cloudsUpdate();
		}
	}

	private void cloudsUpdate()
	{
		m_FrameIndex = (m_FrameIndex + 1) % 16;
		if (m_FrameIndex == 0)
		{
			m_HaltonSequenceIndex = (m_HaltonSequenceIndex + 1) % haltonSequence.Length;
		}
		m_FullBufferIndex ^= 1;
		float x = offset[m_FrameIndex, 0];
		float y = offset[m_FrameIndex, 1];
		m_FrameCount++;
		if (m_FrameCount < 32)
		{
			m_RuntimeVolumetricCloudMaterial.EnableKeyword("PREWARM");
		}
		else if (m_FrameCount == 32)
		{
			m_RuntimeVolumetricCloudMaterial.DisableKeyword("PREWARM");
		}
		int num = presetResolutions[(int)m_CloudQuality];
		EnsureArray(ref m_FullCloudsBuffer, 2);
		EnsureArray(ref m_CloudShadowsBuffer, 2);
		EnsureRenderTarget(ref m_FullCloudsBuffer[0], num, num, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear, "fullCloudBuff0");
		EnsureRenderTarget(ref m_FullCloudsBuffer[1], num, num, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear, "fullCloudBuff1");
		EnsureRenderTarget(ref m_CloudShadowsBuffer[0], cloudShadowResolutionValue, cloudShadowResolutionValue, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear, "cloudShadowBuff0");
		EnsureRenderTarget(ref m_CloudShadowsBuffer[1], num, num, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear, "cloudShadowBuff1");
		EnsureRenderTarget(ref m_LowResCloudsBuffer, num / 4, num / 4, RenderTextureFormat.ARGBFloat, FilterMode.Point, "quarterCloudBuff");
		m_RuntimeVolumetricCloudMaterial.SetTexture(WeatherShaderConfig.Cloud_BaseNoisePropertyId, GenerateNoise.baseNoiseTexture);
		m_RuntimeVolumetricCloudMaterial.SetTexture(WeatherShaderConfig.Cloud_DetailNoisePropertyId, GenerateNoise.detailNoiseTexture);
		m_RuntimeVolumetricCloudMaterial.SetTexture(WeatherShaderConfig.Cloud_CurlNoisePropertyId, GenerateNoise.curlNoiseTexture);
		m_BaseCloudOffset += m_RuntimeVolumetricCloudMaterial.GetFloat(WeatherShaderConfig.Cloud_SpeedPropertyId) * Time.deltaTime;
		m_DetailCloudOffset += m_RuntimeVolumetricCloudMaterial.GetFloat(WeatherShaderConfig.Cloud_TurbulencePropertyId) * Time.deltaTime;
		m_RuntimeVolumetricCloudMaterial.SetFloat(WeatherShaderConfig.Cloud_BaseCloudOffsetPropertyId, m_BaseCloudOffset);
		m_RuntimeVolumetricCloudMaterial.SetFloat(WeatherShaderConfig.Cloud_DetailCloudOffsetPropertyId, m_DetailCloudOffset);
		m_RuntimeVolumetricCloudMaterial.SetFloat(WeatherShaderConfig.Cloud_SizePropertyId, num);
		m_RuntimeVolumetricCloudMaterial.SetInt(WeatherShaderConfig.Cloud_CountPropertyId, m_FrameCount);
		m_RuntimeVolumetricCloudMaterial.SetVector(WeatherShaderConfig.Cloud_JitterPropertyId, new Vector2(x, y));
		m_RuntimeVolumetricCloudMaterial.SetFloat(WeatherShaderConfig.Cloud_RaymarchOffsetPropertyId, (float)haltonSequence[m_HaltonSequenceIndex] / 16f + (float)bayerOffsets[offset[m_FrameIndex, 0], offset[m_FrameIndex, 1]] / 16f);
		if (m_Sun != null)
		{
			m_RuntimeVolumetricCloudMaterial.SetVector(WeatherShaderConfig.Cloud_SunDirPropertyId, m_Sun.transform.forward);
		}
		if (m_Moon != null)
		{
			m_RuntimeVolumetricCloudMaterial.SetVector(WeatherShaderConfig.Cloud_MoonDirPropertyId, Vector3.Normalize(m_Moon.forward));
		}
		if (getActiveCamera() != null)
		{
			m_RuntimeVolumetricCloudMaterial.SetVector(WeatherShaderConfig.Cloud_WorldSpaceCameraPosPropertyId, getActiveCamera().transform.position);
		}
		m_CloudCmd.Clear();
		m_CloudCmd.Blit(null, m_LowResCloudsBuffer, m_RuntimeVolumetricCloudMaterial, 0);
		m_CloudCmd.SetGlobalTexture(WeatherShaderConfig.Cloud_LowresTexPropertyId, m_LowResCloudsBuffer);
		m_CloudCmd.SetGlobalTexture(WeatherShaderConfig.Cloud_PreviousTexPropertyId, m_FullCloudsBuffer[m_FullBufferIndex]);
		m_CloudCmd.Blit(m_FullCloudsBuffer[m_FullBufferIndex], m_FullCloudsBuffer[m_FullBufferIndex ^ 1], m_RuntimeVolumetricCloudMaterial, 1);
		_ = m_CloudShadowType;
		m_RuntimeCloudComputeMaterial.SetTexture(WeatherShaderConfig.Cloud_MainTexPropertyId, m_FullCloudsBuffer[m_FullBufferIndex ^ 1]);
	}
}

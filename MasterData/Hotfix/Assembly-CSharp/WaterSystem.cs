using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
[ExecuteInEditMode]
public class WaterSystem : MonoBehaviour
{
	public enum HOHOFADALAM
	{
		High,
		Medium,
		Low
	}

	public enum AAGLBOIDABD
	{
		CubemapReflection,
		PlanarReflection,
		ScreenSpaceReflection
	}

	public enum ELKHNPIPMFM
	{
		Infinite,
		Finite
	}

	public enum AIBOCECNPLN
	{
		None = 1,
		x2 = 2,
		x4 = 4,
		x8 = 8
	}

	public enum LBPMPMFHKGJ
	{
		None = 0,
		x2 = 2,
		x4 = 4,
		x8 = 8,
		x16 = 0x10
	}

	public enum JJAJCIIMJIF
	{
		NonInitialized,
		StartedInitialize,
		Initialized,
		Failed,
		BakingStarted
	}

	[CompilerGenerated]
	private sealed class MNNCGPCGILM
	{
		public WaterSystem _003C_003E4__this;

		public Action callback;

		public MNNCGPCGILM()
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

		internal void IHAOBCNFBGE(Material o)
		{
			_003C_003E4__this.waterMaterial = o;
			if (!_003C_003E4__this.waterSharedMaterials.Contains(_003C_003E4__this.waterMaterial))
			{
				_003C_003E4__this.waterSharedMaterials.Add(_003C_003E4__this.waterMaterial);
			}
			if (_003C_003E4__this.waterMeshRenderer != null)
			{
				_003C_003E4__this.waterMeshRenderer.sharedMaterial = _003C_003E4__this.waterMaterial;
			}
			DFBFPIPEODI.GHNJDMHHKJG(_003C_003E4__this.waterMeshRenderer, _003C_003E4__this.waterMaterial);
			callback?.Invoke();
		}
	}

	public Vector4 Test4 = Vector4.zero;

	public GameObject TestObj;

	public bool ShowColorSettings = true;

	public float Transparent = 10f;

	public Color WaterColor = new Color(175f / 255f, 225f / 255f, 240f / 255f);

	public Color TurbidityColor = new Color(10f / 255f, 110f / 255f, 100f / 255f);

	public float Turbidity = 0.08f;

	public bool ShowWaves;

	public FFT_GPU.IBMNJBHDPJD FFT_SimulationSize = FFT_GPU.IBMNJBHDPJD.Size_256;

	public bool UseMultipleSimulations;

	public float WindSpeed = 1.5f;

	public float WindRotation;

	public float WindTurbulence = 0.75f;

	public float TimeScale = 1f;

	public bool ShowReflectionSettings;

	public bool ReflectSun = true;

	public AAGLBOIDABD ReflectionMode = AAGLBOIDABD.ScreenSpaceReflection;

	public float CubemapUpdateInterval = 6f;

	public int CubemapCullingMask;

	public int CubemapTextureSize = 128;

	public bool FixUnderwaterSkyReflection;

	public float ReflectionTextureScale = 0.75f;

	public float PlanarReflectionClipPlaneOffset = 0.002f;

	public int SSR_DepthHolesFillDistance = 5;

	public float ScreenSpaceClipPlaneOffset = 0.002f;

	public bool UseVolumetricLight;

	public bool ShowVolumetricLightSettings;

	public float VolumetricLightResolutionScale = 0.5f;

	public int VolumetricLightIteration = 4;

	public float VolumetricLightBlurRadius = 1f;

	public bool UseFlowMap;

	public bool ShowFlowMap;

	public bool FlowMapInEditMode;

	public Vector3 FlowMapAreaPosition = new Vector3(0f, 0f, 0f);

	public int FlowMapAreaSize = 200;

	public int FlowMapTextureResolution = 2048;

	public float FlowMapBrushStrength = 0.75f;

	public float FlowMapSpeed = 1f;

	public bool UseFluidsSimulation;

	public int FluidsAreaSize = 40;

	public int FluidsSimulationIterrations = 2;

	public int FluidsTextureSize = 1024;

	public int FluidsSimulationFPS = 60;

	public float FluidsSpeed = 1f;

	public float FluidsFoamStrength = 0.5f;

	public bool UseDynamicWaves;

	public bool ShowDynamicWaves;

	public int DynamicWavesAreaSize = 25;

	public int DynamicWavesSimulationFPS = 60;

	public int DynamicWavesResolutionPerMeter = 40;

	public float DynamicWavesPropagationSpeed = 0.5f;

	public bool UseDynamicWavesRainEffect;

	public float DynamicWavesRainStrength = 0.2f;

	public bool UseShorelineRendering;

	public bool ShowShorelineMap;

	public HOHOFADALAM FoamLodQuality = HOHOFADALAM.Medium;

	public bool UseFoamShadows = true;

	public bool ShorelineInEditMode;

	public Vector3 ShorelineAreaPosition;

	public int ShorelineAreaSize = 512;

	public HOHOFADALAM ShorelineCurvedSurfacesQuality = HOHOFADALAM.Medium;

	public int OrthoDepthAreaSize = 512;

	public int OrthoDepthTextureResolution = 2048;

	public bool UseCausticEffect;

	public bool ShowCausticEffectSettings;

	public bool UseCausticBicubicInterpolation = true;

	public bool UseCausticDispersion = true;

	public int CausticTextureSize = 768;

	public int CausticMeshResolution = 320;

	public int CausticActiveLods = 4;

	public float CausticStrength = 1f;

	public bool UseDepthCausticScale;

	public bool CausticDepthScaleInEditMode;

	public float CausticDepthScale = 1f;

	public Vector3 CausticOrthoDepthPosition = Vector3.positiveInfinity;

	public int CausticOrthoDepthAreaSize = 512;

	public int CausticOrthoDepthTextureResolution = 2048;

	public bool UseUnderwaterEffect = true;

	public bool ShowUnderwaterEffectSettings;

	public bool UseHighQualityUnderwater;

	public bool UseUnderwaterBlur = true;

	public float UnderwaterResolutionScale = 0.5f;

	public float UnderwaterBlurRadius = 1.75f;

	public bool ShowRendering;

	public ELKHNPIPMFM WaterMeshType;

	public bool UseFiltering = true;

	public LBPMPMFHKGJ AnisotropicFiltering;

	public bool OffscreenRendering;

	public AIBOCECNPLN OffscreenRenderingAA = AIBOCECNPLN.x4;

	public float OffscreenRenderingResolution = 1f;

	public bool DrawToPosteffectsDepth;

	public int MeshQuality = 10;

	public Vector3 MeshSize = new Vector3(10f, 10f, 10f);

	public bool UseTesselation = true;

	public float TesselationFactor = 0.6f;

	public float TesselationMaxDistance = 1000f;

	public string _waterGUID;

	public Camera currentCamera;

	private Camera sceneCamera;

	private float prevWindSpeed = -1f;

	private int causticTexSizeScaledByWind = -1;

	private int causticTrisCountScaledByWind = -1;

	private GameObject causticDecalGO;

	private GameObject causticMeshGO;

	private GameObject causticCameraGO;

	private const string WaterShaderName = "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water.shader";

	private const string WaterTesselatedShaderName = "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water(Tesselated).shader";

	private const string PlaneDepth_ShaderName = "Assets/ShaderLab/GF2URP/WaterSystem/KW_DepthOtrhoPlane.shader";

	private const string DistanceField_ShaderName = "Assets/ShaderLab/GF2URP/WaterSystem/KW_ComputeDistanceField.shader";

	private const string Shoreline_ShaderName = "Hidden/KriptoFX/Water/ComputeShoreline";

	private const string interactiveWavesShaderName = "Hidden/KriptoFX/Water/KW_InteractiveWaves";

	private Material planeDepthMaterial;

	private Material interactiveWavesMaterial;

	private bool isGameView;

	private bool prevGameView;

	private const float UpdatePositionEveryMeters = 2.5f;

	private bool IsPositionMatrixChanged;

	private const float UpdateDepthPositionEveryMeters = 200f;

	[HideInInspector]
	public GameObject tempGameObject;

	public int BakedFluidsSimPercentPassed;

	public Mesh currentWaterMesh;

	public GameObject waterMeshGO;

	private MeshRenderer waterMeshRenderer;

	private MeshFilter waterMeshFilter;

	public List<Material> waterSharedMaterials;

	private Dictionary<ComputeShader, List<int>> waterSharedComputeShaders;

	public Material waterMaterial;

	private bool isWaterInitialized;

	private bool isWaterAsyncInitialing;

	private bool isBuoyancyDataReadCompleted;

	private bool isUnderwaterMaskRenderingEnabled;

	private FFT_GPU _fft_lod0;

	private FFT_GPU _fft_lod1;

	private FFT_GPU _fft_lod2;

	private KW_FFT_HeightData _fft_HeightData;

	private KW_FlowMap _flowMap;

	private KW_FluidsSimulation2D _fluidsSimulation;

	private KW_DynamicWaves _dynamicWaves;

	private KW_CausticRendering _causticRendering;

	private KW_CameraReflection_URP _cameraReflection;

	private KW_ShorelineWaves _shorelineMap;

	private int prevMeshQuality = -1;

	private JJAJCIIMJIF shoreLineInitializingStatus;

	private JJAJCIIMJIF flowmapInitializingStatus;

	private JJAJCIIMJIF causticInitializingStatus;

	private JJAJCIIMJIF orthoDepthInitializingStatus;

	private JJAJCIIMJIF fluidsSimInitializingStatus;

	private const int waterLayer = 4;

	private const int waterCullingMask = 16;

	private const float DomainSize = 10f;

	private const float DomainSize_LOD1 = 40f;

	private const float DomainSize_LOD2 = 160f;

	private const float VolumeLightDistanceLimitMin = 3f;

	private const float VolumeLightDistanceLimitMax = 40f;

	private const float VolumeLightBlurLimitMin = 1f;

	private const float VolumeLightBlurLimitMax = 4.5f;

	private const float MaxTesselationFactor = 10f;

	private const int BakeFluidsLimitFrames = 200;

	private int currentBakeFluidsFrames;

	private const int DepthMaskTextureHeightLimit = 540;

	private HBJKNMOPDOL fixedUpdateFluids;

	private HBJKNMOPDOL fixedUpdateBakingFluids;

	private HBJKNMOPDOL fixedUpdateDynamicWaves;

	private int ID_transparent = Shader.PropertyToID("KW_Transparent");

	private int ID_turbidity = Shader.PropertyToID("KW_Turbidity");

	private int ID_turbidityColor = Shader.PropertyToID("KW_TurbidityColor");

	private int ID_waterColor = Shader.PropertyToID("KW_WaterColor");

	private int ID_TesselationMaxDisplace = Shader.PropertyToID("_TesselationMaxDisplace");

	private int ID_tesselationFactor = Shader.PropertyToID("_TesselationFactor");

	private int ID_tesselationMaxDistance = Shader.PropertyToID("_TesselationMaxDistance");

	private int ID_KW_ShadowDistance = Shader.PropertyToID("KW_ShadowDistance");

	private int ID_KW_NormalScattering_Lod = Shader.PropertyToID("KW_NormalScattering_Lod");

	private int ID_KW_WaterPosition = Shader.PropertyToID("KW_WaterPosition");

	private int ID_KW_ViewToWorld = Shader.PropertyToID("KW_ViewToWorld");

	private int ID_KW_ProjToView = Shader.PropertyToID("KW_ProjToView");

	private int ID_KW_CameraMatrix = Shader.PropertyToID("KW_CameraMatrix");

	private int ID_KW_WaterFarDistance = Shader.PropertyToID("KW_WaterFarDistance");

	private int ID_FFT_Size_Normalized = Shader.PropertyToID("KW_FFT_Size_Normalized");

	private int ID_KW_FlowMapSize = Shader.PropertyToID("KW_FlowMapSize");

	private int ID_KW_FlowMapOffset = Shader.PropertyToID("KW_FlowMapOffset");

	private int ID_KW_FlowMapSpeed = Shader.PropertyToID("KW_FlowMapSpeed");

	private int ID_KW_FlowMapFluidsStrength = Shader.PropertyToID("KW_FlowMapFluidsStrength");

	private int ID_WindSpeed = Shader.PropertyToID("KW_WindSpeed");

	private int ID_PlanarReflectionClipOffset = Shader.PropertyToID("KW_PlanarReflectionClipOffset");

	private int ID_KW_SSR_ClipOffset = Shader.PropertyToID("KW_SSR_ClipOffset");

	private string Keyword_MultipleSimulation = "USE_MULTIPLE_SIMULATIONS";

	private string Keyword_FlowMapEditMode = "KW_FLOW_MAP_EDIT_MODE";

	private string Keyword_FlowMap = "KW_FLOW_MAP";

	private string Keyword_FlowMapFluids = "KW_FLOW_MAP_FLUIDS";

	private string Keyword_DynamicWaves = "KW_DYNAMIC_WAVES";

	private string Keyword_Caustic = "USE_CAUSTIC";

	private string Keyword_ReflectSun = "REFLECT_SUN";

	private string Keyword_UseVolumetricLight = "USE_VOLUMETRIC_LIGHT";

	private string Keyword_FixUnderwaterSkyReflection = "FIX_UNDERWATER_SKY_REFLECTION";

	private string Keyword_Filtering = "USE_FILTERING";

	private RenderingPath lastRenderingPath;

	private int lastScreenWidth;

	private int lastScreenHeight;

	private bool lastVolumeLightUsing;

	private float lastVolumeLightResolutuion;

	private int lastVolumeLightIterations;

	private float lastVolumeLightDistance;

	private float lastVolumeLightBlurRadius;

	private bool lastCausticEffectUsing;

	private int lastLightsCount;

	private Camera lastRenderedCamera;

	private int lastMeshQuality;

	private float lastYPos;

	private bool lastTesselationUsing;

	private float lastTesselationFactor;

	private float lastTesselationMaxDistance;

	private AAGLBOIDABD lastReflectionMethod;

	private float lastReflectionTexResolution;

	private int last_SSR_DepthHolesFillDistance;

	private int lastCubemapTextureSize;

	private bool lastFixUnderwaterSkyReflection;

	private bool lastUnderwaterEffectUsing;

	private bool lastUseHighQualityUnderwater;

	private bool lastUnderwaterEffectBlurUsing;

	private float lastUnderwaterResolutionScale;

	private float lastUnderwaterEffectBlurRadius;

	private int lastAnisotropicFiltering;

	private bool lastOffscreenRendering;

	private float lastScreenSpaceWaterResolution;

	private int lastOffscreenRenderingAA;

	private bool lastDrawToPosteffectsDepth;

	private ELKHNPIPMFM lastWaterMeshType;

	private Dictionary<int, Vector2> DetailRelativeSize = new Dictionary<int, Vector2>
	{
		{
			512,
			new Vector2(256f, 2f)
		},
		{
			256,
			new Vector2(128f, 3f)
		},
		{
			128,
			new Vector2(64f, 4f)
		},
		{
			64,
			new Vector2(64f, 4f)
		},
		{
			32,
			new Vector2(64f, 5f)
		}
	};

	private const float TrisCountLodStep = 25f;

	private const float TrisTexSizeLodStep = 16f;

	private Vector4[] CausticTexTrisScale = new Vector4[5]
	{
		new Vector4(400f, 1024f, 140f, 250f),
		new Vector4(350f, 768f, 120f, 200f),
		new Vector4(300f, 512f, 100f, 160f),
		new Vector4(200f, 300f, 80f, 130f),
		new Vector4(100f, 200f, 60f, 110f)
	};

	private string waterGUID
	{
		get
		{
			if (string.IsNullOrEmpty(_waterGUID))
			{
				Debug.LogError("Water GUID is empty ");
			}
			Debug.Log("Water GUID is empty " + _waterGUID);
			return _waterGUID;
		}
	}

	private FFT_GPU fft_lod0
	{
		get
		{
			if (_fft_lod0 == null)
			{
				_fft_lod0 = tempGameObject.AddComponent<FFT_GPU>();
			}
			else if (!_fft_lod0.enabled)
			{
				_fft_lod0.enabled = true;
			}
			return _fft_lod0;
		}
	}

	private FFT_GPU fft_lod1
	{
		get
		{
			if (_fft_lod1 == null)
			{
				_fft_lod1 = tempGameObject.AddComponent<FFT_GPU>();
			}
			else if (!_fft_lod1.enabled)
			{
				_fft_lod1.enabled = true;
			}
			return _fft_lod1;
		}
	}

	private FFT_GPU fft_lod2
	{
		get
		{
			if (_fft_lod2 == null)
			{
				_fft_lod2 = tempGameObject.AddComponent<FFT_GPU>();
			}
			else if (!_fft_lod2.enabled)
			{
				_fft_lod2.enabled = true;
			}
			return _fft_lod2;
		}
	}

	private KW_FFT_HeightData fft_HeightData
	{
		get
		{
			if (_fft_HeightData == null)
			{
				_fft_HeightData = tempGameObject.AddComponent<KW_FFT_HeightData>();
			}
			else if (!_fft_HeightData.enabled)
			{
				_fft_HeightData.enabled = true;
			}
			return _fft_HeightData;
		}
	}

	private KW_FlowMap flowMap
	{
		get
		{
			if (_flowMap == null)
			{
				_flowMap = tempGameObject.AddComponent<KW_FlowMap>();
			}
			else if (!_flowMap.enabled)
			{
				_flowMap.enabled = true;
			}
			return _flowMap;
		}
	}

	private KW_FluidsSimulation2D fluidsSimulation
	{
		get
		{
			if (_fluidsSimulation == null)
			{
				_fluidsSimulation = tempGameObject.AddComponent<KW_FluidsSimulation2D>();
			}
			else if (!_fluidsSimulation.enabled)
			{
				_fluidsSimulation.enabled = true;
			}
			return _fluidsSimulation;
		}
	}

	private KW_DynamicWaves dynamicWaves
	{
		get
		{
			if (_dynamicWaves == null)
			{
				_dynamicWaves = tempGameObject.AddComponent<KW_DynamicWaves>();
			}
			else if (!_dynamicWaves.enabled)
			{
				_dynamicWaves.enabled = true;
			}
			return _dynamicWaves;
		}
	}

	public KW_CausticRendering causticRendering
	{
		get
		{
			if (_causticRendering == null)
			{
				_causticRendering = tempGameObject.AddComponent<KW_CausticRendering>();
			}
			else if (!_causticRendering.enabled)
			{
				_causticRendering.enabled = true;
			}
			return _causticRendering;
		}
	}

	private KW_CameraReflection_URP cameraReflection
	{
		get
		{
			if (_cameraReflection == null)
			{
				_cameraReflection = tempGameObject.AddComponent<KW_CameraReflection_URP>();
			}
			else if (!_cameraReflection.enabled)
			{
				_cameraReflection.enabled = true;
			}
			return _cameraReflection;
		}
	}

	private KW_ShorelineWaves shorelineMap
	{
		get
		{
			if (_shorelineMap == null)
			{
				_shorelineMap = tempGameObject.AddComponent<KW_ShorelineWaves>();
			}
			else if (!_shorelineMap.enabled)
			{
				_shorelineMap.enabled = true;
			}
			return _shorelineMap;
		}
	}

	public Vector3 waterWorldPos { get; private set; }

	public void HJEOFAKLCPM()
	{
		shorelineMap.EAGFCLAANGC(waterGUID);
	}

	public void LIEMAGAOMHN()
	{
		float nMCONIBHJBE = 1000f;
		Camera main = Camera.main;
		if (main != null)
		{
			nMCONIBHJBE = main.farClipPlane;
		}
		int gKMFFKPJDFD = (MeshQuality + 1) * 4;
		if (currentWaterMesh != null)
		{
			FBLGOECNBDG.OHPHKOCAHFB(currentWaterMesh);
		}
		if (WaterMeshType == ELKHNPIPMFM.Infinite)
		{
			currentWaterMesh = KW_MeshGenerator.BILGIPOJLEN(20f, gKMFFKPJDFD, nMCONIBHJBE);
		}
		if (WaterMeshType == ELKHNPIPMFM.Finite)
		{
			currentWaterMesh = KW_MeshGenerator.PKJOFDJENHG(gKMFFKPJDFD, MeshSize);
		}
		FBLGOECNBDG.OHPHKOCAHFB(waterMeshFilter.sharedMesh);
		waterMeshFilter.sharedMesh = currentWaterMesh;
		waterMeshRenderer.sharedMaterial = waterMaterial;
		DFBFPIPEODI.GHNJDMHHKJG(waterMeshRenderer, waterMaterial);
	}

	private void DICDMCOLJCM()
	{
		dynamicWaves.JPFBBMNFGIP(currentCamera, DynamicWavesSimulationFPS, DynamicWavesAreaSize, DynamicWavesResolutionPerMeter, DynamicWavesPropagationSpeed, UseDynamicWavesRainEffect ? DynamicWavesRainStrength : 0f);
	}

	public void KNPOGJKMEMF()
	{
		HMAFDHHABEH();
		flowMap.KNPOGJKMEMF(FlowMapAreaSize, waterGUID);
	}

	[CompilerGenerated]
	private unsafe void CLDEPJFLFJH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF5*/;
	}

	public void BMAKDJHIMGL()
	{
		if (waterMeshGO != null)
		{
			waterMeshGO.transform.localPosition = Vector3.zero;
		}
	}

	private void OMKANCEFAEL()
	{
		if (_fft_lod1 != null && _fft_lod1.enabled && !UseMultipleSimulations)
		{
			_fft_lod1.GCOIBHGFMOC();
			_fft_lod1.enabled = false;
		}
		if (_fft_lod2 != null && _fft_lod2.enabled && !UseMultipleSimulations)
		{
			_fft_lod2.GCOIBHGFMOC();
			_fft_lod2.enabled = false;
		}
		if (_shorelineMap != null && _shorelineMap.enabled && !UseShorelineRendering)
		{
			_shorelineMap.GCOIBHGFMOC();
			_shorelineMap.enabled = false;
			shoreLineInitializingStatus = JJAJCIIMJIF.NonInitialized;
		}
		if (_causticRendering != null && _causticRendering.enabled && !UseCausticEffect)
		{
			_causticRendering.GCOIBHGFMOC();
			_causticRendering.enabled = false;
			causticInitializingStatus = JJAJCIIMJIF.NonInitialized;
		}
		if (_flowMap != null && _flowMap.enabled && !UseFlowMap)
		{
			_flowMap.GCOIBHGFMOC();
			_flowMap.enabled = false;
			flowmapInitializingStatus = JJAJCIIMJIF.NonInitialized;
		}
		if (_fluidsSimulation != null && ((_fluidsSimulation.enabled && !UseFluidsSimulation) || !UseFlowMap))
		{
			_fluidsSimulation.GCOIBHGFMOC();
			_fluidsSimulation.enabled = false;
			fluidsSimInitializingStatus = JJAJCIIMJIF.NonInitialized;
		}
		if (_dynamicWaves != null && _dynamicWaves.enabled && !UseDynamicWaves)
		{
			_dynamicWaves.GCOIBHGFMOC();
			_dynamicWaves.enabled = false;
		}
	}

	private void OnDisable()
	{
		DFBFPIPEODI.JJBAKDIHLCM(waterMeshRenderer, waterMaterial);
		RenderPipelineManager.beginCameraRendering -= FGIHBDNJNCA;
		if (waterMeshGO != null)
		{
			waterMeshGO.SetActive(value: false);
		}
	}

	private async void BEBEIAODLPF(ScriptableRenderContext LBAGFFMFJLC, bool IDNEKIDAJPJ = true)
	{
		if (currentCamera == null)
		{
			return;
		}
		if (!isWaterInitialized)
		{
			if (IDNEKIDAJPJ)
			{
				CEBHAECLJHJ();
			}
			else
			{
				NCGPPCLLEMO();
			}
		}
		if (!isWaterInitialized)
		{
			return;
		}
		LGAKJCFHAAN.CKCADCJIOJL(LBAGFFMFJLC);
		FBLGOECNBDG.OOIGPKDOHFL();
		float currentDeltaTime = FBLGOECNBDG.NOINMHMPKMJ();
		if (currentDeltaTime < 0.0001f)
		{
			return;
		}
		JJHDHCHFGFM();
		if (IDNEKIDAJPJ)
		{
			LDEBDCOGGAJ(UseMultipleSimulations);
		}
		else
		{
			FHBOMBEHIDL(UseMultipleSimulations);
		}
		if (LGAKJCFHAAN.LCFIJBODNFP())
		{
			MPEOAOICIKG();
		}
		else
		{
			isBuoyancyDataReadCompleted = false;
		}
		if (UseShorelineRendering)
		{
			if (shoreLineInitializingStatus == JJAJCIIMJIF.NonInitialized)
			{
				shoreLineInitializingStatus = JJAJCIIMJIF.StartedInitialize;
				if (IDNEKIDAJPJ)
				{
					MHJHDIAPBPP();
				}
				else
				{
					OEBBPINPNOI();
				}
			}
			shorelineMap.JHBIDLBIFBN(currentCamera.transform.position, (int)FoamLodQuality, UseFoamShadows);
		}
		if (UseFlowMap && flowmapInitializingStatus == JJAJCIIMJIF.NonInitialized)
		{
			flowmapInitializingStatus = JJAJCIIMJIF.StartedInitialize;
			await HCCDGJOJHAO();
		}
		if (UseFlowMap && UseFluidsSimulation && fluidsSimInitializingStatus == JJAJCIIMJIF.NonInitialized)
		{
			fluidsSimInitializingStatus = JJAJCIIMJIF.StartedInitialize;
			await DLECBLINAPC();
		}
		if (UseFlowMap && UseFluidsSimulation)
		{
			if (fixedUpdateFluids == null)
			{
				fixedUpdateFluids = new HBJKNMOPDOL(IEHJHHDPEHC, 1);
			}
			fixedUpdateFluids.Update(currentDeltaTime, 1f / (float)FluidsSimulationFPS);
		}
		if (fluidsSimInitializingStatus == JJAJCIIMJIF.BakingStarted)
		{
			if (fixedUpdateBakingFluids == null)
			{
				fixedUpdateBakingFluids = new HBJKNMOPDOL(HOMCFJEPCIA, 2);
			}
			fixedUpdateBakingFluids.Update(currentDeltaTime, 1f / 60f);
		}
		if (UseDynamicWaves)
		{
			if (fixedUpdateDynamicWaves == null)
			{
				fixedUpdateDynamicWaves = new HBJKNMOPDOL(DICDMCOLJCM, 2);
			}
			fixedUpdateDynamicWaves.Update(currentDeltaTime, 1f / (float)DynamicWavesSimulationFPS);
		}
		if (UseCausticEffect)
		{
			LILJFGBIBNO(LBAGFFMFJLC);
		}
		if (ReflectionMode == AAGLBOIDABD.PlanarReflection)
		{
			EOGPAJENGBP(LBAGFFMFJLC);
		}
		if (ReflectionMode == AAGLBOIDABD.CubemapReflection || ReflectionMode == AAGLBOIDABD.ScreenSpaceReflection)
		{
			FKEFLPCFFFC(LBAGFFMFJLC);
		}
		if (OffscreenRendering)
		{
			waterMeshRenderer.enabled = false;
		}
		else
		{
			waterMeshRenderer.enabled = true;
		}
		NFHHBBODFCH();
	}

	private void OnEnable()
	{
		RenderPipelineManager.beginCameraRendering += FGIHBDNJNCA;
		LGAKJCFHAAN.PAJACMEPDOE(this);
		if (waterMeshGO != null && !waterMeshGO.activeSelf)
		{
			waterMeshGO.SetActive(value: true);
		}
		DFBFPIPEODI.GHNJDMHHKJG(waterMeshRenderer, waterMaterial);
	}

	public async Task HCCDGJOJHAO()
	{
		bool flag = await flowMap.HCCDGJOJHAO(waterSharedMaterials, waterGUID);
		KW_FlowMap.FlowMapData flowMapData = flowMap.APEOIODLDOD();
		flowmapInitializingStatus = ((flag && flowMapData != null) ? JJAJCIIMJIF.Initialized : JJAJCIIMJIF.Failed);
		if (flowMapData != null)
		{
			FlowMapTextureResolution = flowMapData.TextureSize;
			FlowMapAreaSize = flowMapData.AreaSize;
		}
	}

	private void EOGPAJENGBP(ScriptableRenderContext LBAGFFMFJLC)
	{
		cameraReflection.PBOIOADMIBM(LBAGFFMFJLC, currentCamera, transform.position, ReflectionTextureScale * 0.75f, waterSharedMaterials);
	}

	private void HMAFDHHABEH()
	{
		flowMap.HMAFDHHABEH(FlowMapTextureResolution, FlowMapAreaSize);
		shoreLineInitializingStatus = JJAJCIIMJIF.Initialized;
	}

	private void FGIHBDNJNCA(ScriptableRenderContext LBAGFFMFJLC, Camera FIDKFDAAMKD)
	{
		if (IINLOFBPHIL())
		{
			Camera main = Camera.main;
			if (main != null && FIDKFDAAMKD == main)
			{
				currentCamera = main;
				BEBEIAODLPF(LBAGFFMFJLC);
			}
		}
		else if (FIDKFDAAMKD.cameraType == CameraType.SceneView && !(FIDKFDAAMKD == null))
		{
			currentCamera = FIDKFDAAMKD;
			BEBEIAODLPF(LBAGFFMFJLC, IDNEKIDAJPJ: false);
		}
	}

	private bool IINLOFBPHIL()
	{
		return true;
	}

	private void IEHJHHDPEHC()
	{
		if (fluidsSimInitializingStatus == JJAJCIIMJIF.Initialized)
		{
			fluidsSimulation.KHEKPPKCDAI(waterSharedMaterials);
			for (int i = 0; i < FluidsSimulationIterrations; i++)
			{
				fluidsSimulation.MPCPIDJJGDP(currentCamera, transform.position, FluidsAreaSize, FluidsTextureSize, FluidsSpeed, FluidsFoamStrength, waterGUID);
			}
		}
	}

	public bool KOCCKMIPDLJ()
	{
		if (tempGameObject == null)
		{
			return false;
		}
		return true;
	}

	public void EOFLJBMMBNF()
	{
	}

	public unsafe void HMPBEBHLKBG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF5*/;
	}

	private void FHBOMBEHIDL(bool JLKHALCOEAH)
	{
		float num = FBLGOECNBDG.FJGEBJEBPJG();
		num *= TimeScale;
		float gFKKFFGNINE = Mathf.Lerp(0.05f, 0.5f, WindTurbulence);
		int fFT_SimulationSize = (int)FFT_SimulationSize;
		float t = (float)(Mathf.RoundToInt(Mathf.Log(fFT_SimulationSize, 2f)) - 5) / 4f;
		float num2 = Mathf.Lerp(num, num, WindTurbulence);
		num2 = Mathf.Lerp(num2, num2 * 0.65f, t);
		fft_lod0.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD0, fFT_SimulationSize, (int)AnisotropicFiltering, 10f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 2f), WindRotation * ((float)Math.PI / 180f), num2, waterSharedMaterials, waterSharedComputeShaders);
		if (JLKHALCOEAH)
		{
			int mICLJJNHJEA = ((FFT_SimulationSize == FFT_GPU.IBMNJBHDPJD.Size_512) ? 128 : 64);
			fft_lod1.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD1, mICLJJNHJEA, 0, 40f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 6f), WindRotation * ((float)Math.PI / 180f), num * 0.9f, waterSharedMaterials, waterSharedComputeShaders);
			fft_lod2.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD2, mICLJJNHJEA, 0, 160f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 40f), WindRotation * ((float)Math.PI / 180f), num * 0.4f, waterSharedMaterials, waterSharedComputeShaders);
		}
	}

	public void JKKHNNMCCND()
	{
		shorelineMap.PPPGMAFGAOP(waterGUID);
	}

	public void HBDIOPEPOGK()
	{
		causticRendering.EAGFCLAANGC(waterGUID, CausticOrthoDepthPosition, CausticOrthoDepthAreaSize, CausticOrthoDepthTextureResolution);
		causticInitializingStatus = JJAJCIIMJIF.NonInitialized;
	}

	public async void OEBBPINPNOI()
	{
		shorelineMap.KHEKPPKCDAI(waterSharedMaterials);
		shoreLineInitializingStatus = ((await shorelineMap.OEBBPINPNOI(ShorelineAreaSize, ShorelineAreaPosition, waterGUID)) ? JJAJCIIMJIF.Initialized : JJAJCIIMJIF.Failed);
	}

	public async Task DLECBLINAPC()
	{
		await fluidsSimulation.PIHKBPLJFCG(waterGUID);
		fluidsSimInitializingStatus = JJAJCIIMJIF.Initialized;
	}

	private void Update()
	{
	}

	[CompilerGenerated]
	private void NLCMEFKEGIK(bool GMGOIDMFEID)
	{
		shoreLineInitializingStatus = (GMGOIDMFEID ? JJAJCIIMJIF.Initialized : JJAJCIIMJIF.Failed);
	}

	public unsafe void JIANNMGKDGG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF5*/;
	}

	[CompilerGenerated]
	private unsafe void HLGOCPPIEPB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF5*/;
	}

	public void JNABCNCFICE(int JMFAOAOBCOC, int PAJEODCAJKG)
	{
		HMAFDHHABEH();
		flowMap.JNABCNCFICE(JMFAOAOBCOC, PAJEODCAJKG);
	}

	public async void NFHHBBODFCH()
	{
		Shader.SetGlobalVector("Test4", Test4);
		Shader.SetGlobalFloat("KW_CameraRotation", currentCamera.transform.eulerAngles.y / 360f);
		Shader.SetGlobalFloat(ID_KW_ShadowDistance, QualitySettings.shadowDistance);
		float value = (UseTesselation ? Mathf.Lerp(2f, 10f, TesselationFactor) : 0f);
		float value2 = Mathf.Max(WindSpeed, 2f);
		int num = Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 4;
		float value3 = Mathf.Lerp((float)num / 2f + 0.5f, (float)num / 2f + 1.5f, Mathf.Clamp01(WindSpeed / 3f));
		Matrix4x4 inverse = GL.GetGPUProjectionMatrix(currentCamera.projectionMatrix, renderIntoTexture: true).inverse;
		inverse.get_Item(1, 1) *= -1f;
		Matrix4x4 value4 = currentCamera.nonJitteredProjectionMatrix * currentCamera.transform.worldToLocalMatrix;
		Matrix4x4 cameraToWorldMatrix = currentCamera.cameraToWorldMatrix;
		float value5 = 500f;
		Camera main = Camera.main;
		if (main != null)
		{
			value5 = main.farClipPlane * 0.5f;
		}
		Vector3 position = transform.position;
		float value6 = (float)(Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 5) / 4f;
		Shader.SetGlobalMatrix(ID_KW_ViewToWorld, cameraToWorldMatrix);
		Shader.SetGlobalMatrix(ID_KW_ProjToView, inverse);
		Shader.SetGlobalMatrix(ID_KW_CameraMatrix, value4);
		Color value7 = GMIGDKOBIIA();
		Shader.SetGlobalColor("KW_AmbientColor", value7);
		float value8 = FlowMapSpeed;
		if (UseFluidsSimulation && !FlowMapInEditMode)
		{
			value8 = FluidsSpeed * Mathf.Lerp(0.125f, 1f, (float)FluidsSimulationIterrations / 4f);
		}
		foreach (Material waterSharedMaterial in waterSharedMaterials)
		{
			if (!(waterSharedMaterial == null))
			{
				waterSharedMaterial.SetMatrix(ID_KW_ViewToWorld, cameraToWorldMatrix);
				waterSharedMaterial.SetMatrix(ID_KW_ProjToView, inverse);
				waterSharedMaterial.SetMatrix(ID_KW_CameraMatrix, value4);
				waterSharedMaterial.SetVector(ID_KW_WaterPosition, position);
				waterSharedMaterial.SetColor(ID_turbidityColor, TurbidityColor);
				waterSharedMaterial.SetColor(ID_waterColor, WaterColor);
				waterSharedMaterial.SetFloat(ID_FFT_Size_Normalized, value6);
				waterSharedMaterial.SetFloat(ID_WindSpeed, WindSpeed);
				waterSharedMaterial.SetFloat(ID_KW_NormalScattering_Lod, value3);
				waterSharedMaterial.SetFloat(ID_KW_WaterFarDistance, value5);
				waterSharedMaterial.SetFloat(ID_transparent, Transparent);
				waterSharedMaterial.SetFloat(ID_turbidity, Turbidity);
				waterSharedMaterial.SetFloat(ID_tesselationFactor, value);
				waterSharedMaterial.SetFloat(ID_tesselationMaxDistance, TesselationMaxDistance);
				waterSharedMaterial.SetFloat(ID_TesselationMaxDisplace, value2);
				if (ReflectSun)
				{
					waterSharedMaterial.EnableKeyword(Keyword_ReflectSun);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_ReflectSun);
				}
				if (UseVolumetricLight)
				{
					waterSharedMaterial.EnableKeyword(Keyword_UseVolumetricLight);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_UseVolumetricLight);
				}
				if (FixUnderwaterSkyReflection)
				{
					waterSharedMaterial.EnableKeyword(Keyword_FixUnderwaterSkyReflection);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_FixUnderwaterSkyReflection);
				}
				if (UseFlowMap)
				{
					waterSharedMaterial.SetFloat(ID_KW_FlowMapSize, FlowMapAreaSize);
					waterSharedMaterial.SetVector(ID_KW_FlowMapOffset, FlowMapAreaPosition);
					waterSharedMaterial.SetFloat(ID_KW_FlowMapSpeed, value8);
				}
				if (UseCausticEffect && causticInitializingStatus == JJAJCIIMJIF.Initialized)
				{
					waterSharedMaterial.EnableKeyword(Keyword_Caustic);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_Caustic);
				}
				if (UseMultipleSimulations)
				{
					waterSharedMaterial.EnableKeyword(Keyword_MultipleSimulation);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_MultipleSimulation);
				}
				if (FlowMapInEditMode)
				{
					waterSharedMaterial.EnableKeyword(Keyword_FlowMapEditMode);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_FlowMapEditMode);
				}
				if (UseFlowMap && !UseFluidsSimulation && (flowmapInitializingStatus == JJAJCIIMJIF.Initialized || flowmapInitializingStatus == JJAJCIIMJIF.BakingStarted))
				{
					waterSharedMaterial.EnableKeyword(Keyword_FlowMap);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_FlowMap);
				}
				if (UseFlowMap && UseFluidsSimulation && (fluidsSimInitializingStatus == JJAJCIIMJIF.Initialized || fluidsSimInitializingStatus == JJAJCIIMJIF.BakingStarted))
				{
					waterSharedMaterial.EnableKeyword(Keyword_FlowMapFluids);
					waterSharedMaterial.SetFloat(ID_KW_FlowMapFluidsStrength, FluidsFoamStrength);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_FlowMapFluids);
				}
				if (UseDynamicWaves)
				{
					waterSharedMaterial.EnableKeyword(Keyword_DynamicWaves);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_DynamicWaves);
				}
				if (UseShorelineRendering && shoreLineInitializingStatus == JJAJCIIMJIF.Initialized)
				{
					waterSharedMaterial.EnableKeyword("USE_SHORELINE");
				}
				else
				{
					waterSharedMaterial.DisableKeyword("USE_SHORELINE");
				}
				if (ReflectionMode == AAGLBOIDABD.PlanarReflection)
				{
					waterSharedMaterial.SetFloat(ID_PlanarReflectionClipOffset, PlanarReflectionClipPlaneOffset);
					waterSharedMaterial.EnableKeyword("PLANAR_REFLECTION");
					waterSharedMaterial.DisableKeyword("SSPR_REFLECTION");
				}
				else if (ReflectionMode == AAGLBOIDABD.ScreenSpaceReflection)
				{
					waterSharedMaterial.DisableKeyword("PLANAR_REFLECTION");
					waterSharedMaterial.EnableKeyword("SSPR_REFLECTION");
					waterSharedMaterial.SetFloat(ID_KW_SSR_ClipOffset, ScreenSpaceClipPlaneOffset);
				}
				else
				{
					waterSharedMaterial.DisableKeyword("PLANAR_REFLECTION");
					waterSharedMaterial.DisableKeyword("SSPR_REFLECTION");
				}
				if (UseFiltering)
				{
					waterSharedMaterial.EnableKeyword(Keyword_Filtering);
				}
				else
				{
					waterSharedMaterial.DisableKeyword(Keyword_Filtering);
				}
			}
		}
	}

	[CompilerGenerated]
	private unsafe void BAOBKIJHMKM()
	{
		if (waterMeshRenderer == null)
		{
			return;
		}
		fft_HeightData.AFGKCAEPCIJ += () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF5*/;
		};
		isWaterAsyncInitialing = false;
		isWaterInitialized = true;
	}

	private void HOMCFJEPCIA()
	{
		if (currentBakeFluidsFrames < 200)
		{
			currentBakeFluidsFrames++;
			BakedFluidsSimPercentPassed = (int)(0.5f * (float)currentBakeFluidsFrames);
			for (int i = 0; i < 10; i++)
			{
				fluidsSimulation.DAFCKKFKBDF(transform.position, FlowMapAreaSize, FluidsTextureSize * 2, FluidsSpeed, 0.1f, waterGUID);
			}
		}
		else
		{
			fluidsSimulation.GKHGKMDMKIN(waterGUID);
			BakedFluidsSimPercentPassed = 0;
			DLECBLINAPC();
			fluidsSimInitializingStatus = JJAJCIIMJIF.Initialized;
			Debug.Log("Fluids obstacles saved!");
		}
	}

	public void BNJELEBLDPG()
	{
		fluidsSimulation.EAGFCLAANGC(waterGUID, transform.position, FlowMapAreaSize, FlowMapTextureResolution);
	}

	private void MPEOAOICIKG()
	{
		fft_HeightData.KHEKPPKCDAI(waterSharedMaterials);
		int mICLJJNHJEA = (UseMultipleSimulations ? 256 : 64);
		fft_HeightData.CEEEIGNKHIM(mICLJJNHJEA, UseMultipleSimulations ? 160f : 10f, transform.position.y);
	}

	public void FIKNJFIPNGC(bool APKIONPAIEO)
	{
		DFBFPIPEODI.JJBAKDIHLCM(waterMeshRenderer, waterMaterial);
		FBLGOECNBDG.NCEJJOPECAA(waterMaterial);
		string dKHGBAMAFGN = ((APKIONPAIEO && SystemInfo.graphicsShaderLevel >= 46) ? "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water(Tesselated).shader" : "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water.shader");
		waterMaterial = FBLGOECNBDG.GKGLLNJPEDM(dKHGBAMAFGN);
		if (!waterSharedMaterials.Contains(waterMaterial))
		{
			waterSharedMaterials.Add(waterMaterial);
		}
		if (waterMeshRenderer != null)
		{
			waterMeshRenderer.sharedMaterial = waterMaterial;
		}
		DFBFPIPEODI.GHNJDMHHKJG(waterMeshRenderer, waterMaterial);
	}

	private void DCCBOCLHEBM()
	{
		waterMeshGO = new GameObject("WaterMesh");
		waterMeshGO.hideFlags = HideFlags.DontSave;
		waterMeshGO.layer = 4;
		waterMeshGO.transform.parent = tempGameObject.transform;
		waterMeshGO.transform.localPosition = Vector3.zero;
		waterMeshRenderer = waterMeshGO.AddComponent<MeshRenderer>();
		waterMeshFilter = waterMeshGO.AddComponent<MeshFilter>();
	}

	public async Task GGKDADJABJN()
	{
		await shorelineMap.GBHMFEADKED(waterGUID);
	}

	public void MHJHDIAPBPP()
	{
		shorelineMap.KHEKPPKCDAI(waterSharedMaterials);
		shorelineMap.MHJHDIAPBPP(ShorelineAreaSize, ShorelineAreaPosition, waterGUID, (bool GMGOIDMFEID) =>
		{
			shoreLineInitializingStatus = (GMGOIDMFEID ? JJAJCIIMJIF.Initialized : JJAJCIIMJIF.Failed);
		});
	}

	private void LILJFGBIBNO(ScriptableRenderContext LBAGFFMFJLC)
	{
		causticRendering.KHEKPPKCDAI(waterSharedMaterials);
		float cEHNJAEBHAJ = 1f - (float)(Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 5) / 4f;
		causticRendering.MNCDGGGKNPH(LBAGFFMFJLC, currentCamera, CausticStrength, CausticDepthScale, CausticTextureSize, CausticActiveLods, CausticMeshResolution, UseCausticBicubicInterpolation, UseCausticDispersion, UseDepthCausticScale, cEHNJAEBHAJ, waterSharedMaterials, null, waterGUID);
		causticInitializingStatus = JJAJCIIMJIF.Initialized;
	}

	public unsafe void NCGPPCLLEMO()
	{
		tempGameObject = new GameObject("TempWaterResources")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		tempGameObject.transform.parent = transform;
		tempGameObject.transform.localPosition = Vector3.zero;
		waterSharedMaterials = new List<Material>();
		waterSharedComputeShaders = new Dictionary<ComputeShader, List<int>>();
		DCCBOCLHEBM();
		LIEMAGAOMHN();
		FIKNJFIPNGC(UseTesselation);
		fft_HeightData.AFGKCAEPCIJ += () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF5*/;
		};
		isWaterInitialized = true;
	}

	public Vector3? JJMOIFLMCJE(Vector3 NMKNAJPAIIM)
	{
		if (!isWaterInitialized || !isBuoyancyDataReadCompleted)
		{
			return NMKNAJPAIIM;
		}
		return fft_HeightData.JJMOIFLMCJE(NMKNAJPAIIM);
	}

	public async Task<List<KW_ShorelineWaves.ShorelineWaveInfo>> JONPOGEKGJF()
	{
		return await shorelineMap.JONPOGEKGJF(waterGUID);
	}

	public void OEAJKDKELHK()
	{
		fluidsSimInitializingStatus = JJAJCIIMJIF.BakingStarted;
		currentBakeFluidsFrames = 0;
	}

	private void LDEBDCOGGAJ(bool JLKHALCOEAH)
	{
		float num = FBLGOECNBDG.FJGEBJEBPJG();
		num *= TimeScale;
		float gFKKFFGNINE = Mathf.Lerp(0.05f, 0.5f, WindTurbulence);
		int fFT_SimulationSize = (int)FFT_SimulationSize;
		float t = (float)(Mathf.RoundToInt(Mathf.Log(fFT_SimulationSize, 2f)) - 5) / 4f;
		float num2 = Mathf.Lerp(num, num, WindTurbulence);
		num2 = Mathf.Lerp(num2, num2 * 0.65f, t);
		if (fft_lod0.AHDLNAENAAB(fFT_SimulationSize, (int)AnisotropicFiltering))
		{
			fft_lod0.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD0, fFT_SimulationSize, (int)AnisotropicFiltering, 10f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 2f), WindRotation * ((float)Math.PI / 180f), num2, waterSharedMaterials, waterSharedComputeShaders);
		}
		else
		{
			fft_lod0.LCJFLABBBOJ(fFT_SimulationSize, (int)AnisotropicFiltering);
		}
		if (JLKHALCOEAH)
		{
			int mICLJJNHJEA = ((FFT_SimulationSize == FFT_GPU.IBMNJBHDPJD.Size_512) ? 128 : 64);
			if (fft_lod1.AHDLNAENAAB(mICLJJNHJEA, 0))
			{
				fft_lod1.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD1, mICLJJNHJEA, 0, 40f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 6f), WindRotation * ((float)Math.PI / 180f), num * 0.9f, waterSharedMaterials, waterSharedComputeShaders);
			}
			else
			{
				fft_lod1.LCJFLABBBOJ(mICLJJNHJEA, 0);
			}
			if (fft_lod2.AHDLNAENAAB(mICLJJNHJEA, 0))
			{
				fft_lod2.FNPOIIJBIIL(FFT_GPU.EIMFJMODNPO.LOD2, mICLJJNHJEA, 0, 160f, gFKKFFGNINE, Mathf.Clamp(WindSpeed, 0f, 40f), WindRotation * ((float)Math.PI / 180f), num * 0.4f, waterSharedMaterials, waterSharedComputeShaders);
			}
			else
			{
				fft_lod2.LCJFLABBBOJ(mICLJJNHJEA, 0);
			}
			if (fft_lod1.IIIIEDEGGIB && fft_lod2.IIIIEDEGGIB && !waterMeshRenderer.enabled)
			{
				waterMeshRenderer.enabled = true;
			}
		}
	}

	public void CNIJEBLDOPD()
	{
		flowMap.CNIJEBLDOPD(waterGUID);
	}

	public Color GMIGDKOBIIA()
	{
		SphericalHarmonicsL2 probe = default;
		LightProbes.GetInterpolatedProbe(gameObject.transform.position, null, out probe);
		Color black = Color.black;
		black.r = probe.get_Item(0, 0);
		black.g = probe.get_Item(1, 0);
		black.b = probe.get_Item(2, 0);
		return black;
	}

	public void GHHMKINGNJL()
	{
		shorelineMap.PCNCKBMPOGB(waterGUID);
	}

	public void HPNNOEJCLMH()
	{
		shorelineMap.HPNNOEJCLMH(waterGUID);
	}

	public void MDFHAPDFKBD()
	{
		shorelineMap.MIGMJCMKOKC();
	}

	public void LNOCHFPPEPN(bool APKIONPAIEO, Action JJKNCOLEFOO)
	{
		MNNCGPCGILM CS_0024_003C_003E8__locals13 = new MNNCGPCGILM();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.callback = JJKNCOLEFOO;
		DFBFPIPEODI.JJBAKDIHLCM(waterMeshRenderer, waterMaterial);
		FBLGOECNBDG.NCEJJOPECAA(waterMaterial);
		FBLGOECNBDG.KGKDPDMBPNM((APKIONPAIEO && SystemInfo.graphicsShaderLevel >= 46) ? "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water(Tesselated).shader" : "Assets/ShaderLab/GF2URP/WaterSystem/KW_Water.shader", (Material o) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.waterMaterial = o;
			if (!CS_0024_003C_003E8__locals13._003C_003E4__this.waterSharedMaterials.Contains(CS_0024_003C_003E8__locals13._003C_003E4__this.waterMaterial))
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.waterSharedMaterials.Add(CS_0024_003C_003E8__locals13._003C_003E4__this.waterMaterial);
			}
			if (CS_0024_003C_003E8__locals13._003C_003E4__this.waterMeshRenderer != null)
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.waterMeshRenderer.sharedMaterial = CS_0024_003C_003E8__locals13._003C_003E4__this.waterMaterial;
			}
			DFBFPIPEODI.GHNJDMHHKJG(CS_0024_003C_003E8__locals13._003C_003E4__this.waterMeshRenderer, CS_0024_003C_003E8__locals13._003C_003E4__this.waterMaterial);
			CS_0024_003C_003E8__locals13.callback?.Invoke();
		});
	}

	public async Task IAPFMHEMKGP()
	{
		float eOKKJGOANFA;
		if (ShorelineCurvedSurfacesQuality != HOHOFADALAM.High)
		{
			eOKKJGOANFA = ((ShorelineCurvedSurfacesQuality == HOHOFADALAM.Medium) ? 2f : 0.25f);
		}
		else
		{
			eOKKJGOANFA = 20f;
		}
		await shorelineMap.IAPFMHEMKGP(ShorelineAreaSize, ShorelineAreaPosition, eOKKJGOANFA, transform.position, waterGUID);
	}

	private void FKEFLPCFFFC(ScriptableRenderContext LBAGFFMFJLC)
	{
		cameraReflection.HGNPBOPBDAG(LBAGFFMFJLC, currentCamera, transform.position, CubemapUpdateInterval, CubemapCullingMask, CubemapTextureSize, FixUnderwaterSkyReflection, waterSharedMaterials);
	}

	private void JJHDHCHFGFM()
	{
		Shader.SetGlobalFloat("KW_Time", FBLGOECNBDG.FJGEBJEBPJG());
		if (WaterMeshType == ELKHNPIPMFM.Infinite && currentCamera != null)
		{
			Vector3 position = waterMeshGO.transform.position;
			Vector3 position2 = currentCamera.transform.position;
			Vector3 vector = (waterWorldPos = new Vector3(position2.x, position.y, position2.z));
			if (Vector3.Distance(position, vector) >= 2.5f)
			{
				IsPositionMatrixChanged = true;
				waterMeshGO.transform.position = vector;
			}
		}
	}

	public unsafe void CEBHAECLJHJ()
	{
		if (isWaterAsyncInitialing)
		{
			return;
		}
		isWaterAsyncInitialing = true;
		tempGameObject = new GameObject("TempWaterResources")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		tempGameObject.transform.parent = transform;
		tempGameObject.transform.localPosition = Vector3.zero;
		waterSharedMaterials = new List<Material>();
		waterSharedComputeShaders = new Dictionary<ComputeShader, List<int>>();
		DCCBOCLHEBM();
		LIEMAGAOMHN();
		waterMeshRenderer.enabled = false;
		LNOCHFPPEPN(UseTesselation, () =>
		{
			if (!(waterMeshRenderer == null))
			{
				fft_HeightData.AFGKCAEPCIJ += () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF5*/;
				};
				isWaterAsyncInitialing = false;
				isWaterInitialized = true;
			}
		});
	}

	private void OnDestroy()
	{
		if (isWaterInitialized)
		{
			if (_fft_lod0 != null)
			{
				_fft_lod0.GCOIBHGFMOC();
			}
			if (_fft_lod1 != null)
			{
				_fft_lod1.GCOIBHGFMOC();
			}
			if (_fft_lod2 != null)
			{
				_fft_lod2.GCOIBHGFMOC();
			}
			if (_fft_HeightData != null)
			{
				_fft_HeightData.GCOIBHGFMOC();
			}
			if (_cameraReflection != null)
			{
				_cameraReflection.GCOIBHGFMOC();
			}
			if (_shorelineMap != null)
			{
				_shorelineMap.GCOIBHGFMOC();
			}
			if (_flowMap != null)
			{
				_flowMap.GCOIBHGFMOC();
			}
			if (_fluidsSimulation != null)
			{
				_fluidsSimulation.GCOIBHGFMOC();
			}
			if (_dynamicWaves != null)
			{
				_dynamicWaves.GCOIBHGFMOC();
			}
			if (_causticRendering != null)
			{
				_causticRendering.GCOIBHGFMOC();
			}
			DFBFPIPEODI.JJBAKDIHLCM(waterMeshRenderer, waterMaterial);
			FBLGOECNBDG.NCEJJOPECAA(waterMaterial);
			FBLGOECNBDG.OHPHKOCAHFB(currentWaterMesh);
			FBLGOECNBDG.OHPHKOCAHFB(waterMeshGO);
			waterMeshGO = null;
			FBLGOECNBDG.OHPHKOCAHFB(tempGameObject);
			waterSharedMaterials.Clear();
			waterSharedComputeShaders.Clear();
			prevMeshQuality = -1;
			shoreLineInitializingStatus = JJAJCIIMJIF.NonInitialized;
			flowmapInitializingStatus = JJAJCIIMJIF.NonInitialized;
			causticInitializingStatus = JJAJCIIMJIF.NonInitialized;
			orthoDepthInitializingStatus = JJAJCIIMJIF.NonInitialized;
			fluidsSimInitializingStatus = JJAJCIIMJIF.NonInitialized;
			if (LGAKJCFHAAN.DBDKDPLJKEF() == this)
			{
				LGAKJCFHAAN.PAJACMEPDOE(null);
			}
		}
	}

	public void HNMLONOMFDP(Vector3 BKLCFCCEMHC, Vector3 OGJLPNEDACM, float GMFEAPEFCJP, float AIFNLOIOJGG, bool DGCGOBKAANG = false)
	{
		HMAFDHHABEH();
		flowMap.HNMLONOMFDP(BKLCFCCEMHC, OGJLPNEDACM, GMFEAPEFCJP, AIFNLOIOJGG, DGCGOBKAANG);
		flowmapInitializingStatus = JJAJCIIMJIF.BakingStarted;
	}
}

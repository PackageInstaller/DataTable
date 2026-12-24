namespace AtmosphericScattering
{
	[ExecuteAlways]
	[RequireComponent(typeof(Light))]
	public class AtmosphericScatteringSetting : MonoBehaviour
	{
		public float distanceScale = 479382049;

		public Vector3 rCoef = new Vector3(1497573152, 96842602, -1200890356);

		public float rScatterStrength = -1330891684;

		public float rExtinctionStrength = 1908845755;

		public Vector3 mCoef = new Vector3(-1492999995, -1492999995, -1492999995);

		public float mScatterStrength = 1908845755;

		public float mExtinctionStrength = 1908845755;

		public float mieG = -1994180511;

		[Header("Environments")]
		public bool useSkybox;

		public Light mainLight;

		[ColorUsage(false, true)]
		public Color lightFromOuterSpace = new Color(1831191875, 1831191875, 1831191875, 1908845755);

		public float planetRadius = 4107033;

		public float atmosphereHeight = 281552226;

		public float surfaceHeight = 184897054;

		[Header("Particles")]
		public float rDensityScale = 1350252224;

		public float mDensityScale = -1465728403;

		[Header("Sun Disk")]
		[Range(0f, 1f)]
		public float sunIntensity = -300083321;

		[Range(-1f, 1f)]
		public float sunMieG = 454231944;

		[NonSerialized]
		[Header("Skybox")]
		public Shader runtimeSkybox;

		[NonSerialized]
		public Material runtimeSkyboxMaterial;

		public Shader bakedHDRSkybox;

		[NonSerialized]
		public Material bakedSkyboxMaterial;

		public Texture bakedSkyboxCubemap;

		[Header("Precomputation")]
		public ComputeShader computerShader;

		[HideInInspector]
		public Vector2Int integrateCPDensityLUTSize = new Vector2Int(512, 512);

		[HideInInspector]
		public Vector2Int sunOnSurfaceLUTSize = new Vector2Int(512, 512);

		[HideInInspector]
		public int ambientLUTSize = 512;

		[HideInInspector]
		public Vector2Int inScatteringLUTSize = new Vector2Int(1024, 1024);

		[NonSerialized]
		[Header("Debug/Output")]
		private bool m_ShowFrustumCorners;

		[NonSerialized]
		[ColorUsage(false, true)]
		private Color m_MainLightColor;

		[NonSerialized]
		[ColorUsage(false, true)]
		private Color m_AmbientColor;

		[NonSerialized]
		private RenderTexture m_IntegrateCPDensityLUT;

		[NonSerialized]
		private RenderTexture m_SunOnSurfaceLUT;

		[NonSerialized]
		private RenderTexture m_AmbientLUT;

		[NonSerialized]
		private RenderTexture m_InScatteringLUT;

		private Texture2D m_SunOnSurfaceLUTReadToCPU;

		private Texture2D m_HemiSphereRandomNormlizedVecLUT;

		private Texture2D m_AmbientLUTReadToCPU;

		private UniversalRenderPipelineAsset urpAsset;

		private Material curMat;

		private void SetCommonParams()
		{
			Shader.SetGlobalTexture((Keys.kIntergalCPDensityLUT), (Texture)(m_IntegrateCPDensityLUT));
			Shader.SetGlobalVector((Keys.kDensityScaleHeight), (new Vector4(rDensityScale, mDensityScale)));
			Shader.SetGlobalFloat((Keys.kPlanetRadius), (planetRadius));
			Shader.SetGlobalFloat((Keys.kAtmosphereHeight), (atmosphereHeight));
			Shader.SetGlobalFloat((Keys.kSurfaceHeight), (surfaceHeight));
			Shader.SetGlobalVector((Keys.kIncomingLight), ((Vector4)(lightFromOuterSpace)));
			Shader.SetGlobalFloat((Keys.kSunIntensity), (sunIntensity));
			Shader.SetGlobalFloat((Keys.kSunMieG), (sunMieG));
		}

		private void PreComputeAll()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(computerShader) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 0:
					UnityEngine.Debug.LogWarningFormat((string)("Computer shader for precompute scattering lut is empty"), (Array.Empty<object>()));
					return;
				case 1:
					((AtmosphericScatteringSetting)(this)).SetCommonParams();
					((AtmosphericScatteringSetting)(this)).ComputeIntegrateCPdensity();
					((AtmosphericScatteringSetting)(this)).ComputeSunOnSurface();
					((AtmosphericScatteringSetting)(this)).ComputeInScattering();
					((AtmosphericScatteringSetting)(this)).ComputeHemiSphereRandomVectorLUT();
					((AtmosphericScatteringSetting)(this)).ComputeAmbient();
					return;
				}
			}
		}

		private unsafe void ComputeIntegrateCPdensity()
		{
			Utils.CheckOrCreateLUT(ref m_IntegrateCPDensityLUT, (integrateCPDensityLUTSize), (RenderTextureFormat)(12));
			int num = ((ComputeShader)(computerShader)).FindKernel((string)("CSIntergalCPDensity"));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kRWintergalCPDensityLUT), (Texture)(m_IntegrateCPDensityLUT));
			Utils.Dispatch((ComputeShader)(computerShader), (num), (integrateCPDensityLUTSize));
		}

		private unsafe void ComputeSunOnSurface()
		{
			Utils.CheckOrCreateLUT(ref m_SunOnSurfaceLUT, (sunOnSurfaceLUTSize), (RenderTextureFormat)(9));
			int num = ((ComputeShader)(computerShader)).FindKernel((string)("CSsunOnSurface"));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kRWsunOnSurfaceLUT), (Texture)(m_SunOnSurfaceLUT));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kIntergalCPDensityLUT), (Texture)(m_IntegrateCPDensityLUT));
			Utils.Dispatch((ComputeShader)(computerShader), (num), (sunOnSurfaceLUTSize));
		}

		private unsafe void UpdateMainLight()
		{
			Color color2 = default;
			float num4 = default;
						goto __obf_state_73_default;
			__obf_state_73_default:
				if (!(UnityEngine.Object)(mainLight) == (UnityEngine.Object)(null))
				{
					goto __obf_state_73_3;
				}
				return;
			__obf_state_73_0:
				m_SunOnSurfaceLUTReadToCPU = new Texture2D(((Texture)(m_SunOnSurfaceLUT)).width, ((Texture)(m_SunOnSurfaceLUT)).height, (TextureFormat)17, (byte)(0) != 0, (byte)(1) != 0);
				goto IL_0090;
			__obf_state_73_3:
				if ((UnityEngine.Object)(m_SunOnSurfaceLUTReadToCPU) == (UnityEngine.Object)(null))
				{
					goto __obf_state_73_0;
				}
				goto IL_0090;
			__obf_state_73_1:
				{
					Utils.ReadRTpixelsBackToCPU((RenderTexture)(m_SunOnSurfaceLUT), (Texture2D)(m_SunOnSurfaceLUTReadToCPU));
					Vector3 vector = -(((Transform)(((UnityEngine.Component)(mainLight)).transform)).forward);
					double num2 = (double)Vector3.Dot((Vector3.up), (vector)) * 297507600;
					float num3 = surfaceHeight / atmosphereHeight;
					Color color = ((Texture2D)(m_SunOnSurfaceLUTReadToCPU)).GetPixel(((int)ExprUtility.Multiply((num2), (((Texture)(m_SunOnSurfaceLUTReadToCPU)).width))), ((int)(num3 * (float)((Texture)(m_SunOnSurfaceLUTReadToCPU)).height)));
					Utils.HDRToColorIntendity((color), out *(Color*)((UIntPtr)(&color2)), out *(float*)((UIntPtr)(&num4)));
					((Light)(mainLight)).color = (((Color*)((nint)(&color2)))->gamma);
					((Light)(mainLight)).intensity = (num4);
					m_MainLightColor = color;
					return;
				}
			IL_0090:
				goto __obf_state_73_1;


		}

		private unsafe void ComputeInScattering()
		{
			Utils.CheckOrCreateLUT(ref m_InScatteringLUT, (inScatteringLUTSize), (RenderTextureFormat)(9));
			int num = ((ComputeShader)(computerShader)).FindKernel((string)("CSInScattering"));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kRWinScatteringLUT), (Texture)(m_InScatteringLUT));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kIntergalCPDensityLUT), (Texture)(m_IntegrateCPDensityLUT));
			Utils.Dispatch((ComputeShader)(computerShader), (num), (inScatteringLUTSize));
		}

		private void ComputeHemiSphereRandomVectorLUT()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((Texture)(m_HemiSphereRandomNormlizedVecLUT)).width)
					{
						return;
					}
					num = 0;
					continue;
				default:
					if ((UnityEngine.Object)(m_HemiSphereRandomNormlizedVecLUT) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
				{
					Vector3 vector = UnityEngine.Random.onUnitSphere;
					((Texture2D)(m_HemiSphereRandomNormlizedVecLUT)).SetPixel((num2), (0), (new Color(vector.x, Mathf.Abs((vector.y)), vector.z)));
					num2 += 1;
					break;
				}
				case 1:
					m_HemiSphereRandomNormlizedVecLUT = new Texture2D(512, 1, (TextureFormat)3, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					((Texture)(m_HemiSphereRandomNormlizedVecLUT)).filterMode = (FilterMode)(ExprUtility.Multiply((-1691519837), (0)));
					((Texture2D)(m_HemiSphereRandomNormlizedVecLUT)).Apply();
					num2 = 0;
					break;
				}
				num = 3;
			}
		}

		private unsafe void ComputeAmbient()
		{
			Vector2Int vector2Int = new Vector2Int(ambientLUTSize, ExprUtility.Xor((-2097817526), (-2097817525)));
			Utils.CheckOrCreateLUT(ref m_AmbientLUT, (vector2Int), (RenderTextureFormat)(9));
			int num = ((ComputeShader)(computerShader)).FindKernel((string)("CSAmbient"));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kRWhemiSphereRandomNormlizedVecLUT), (Texture)(m_HemiSphereRandomNormlizedVecLUT));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kInScatteringLUT), (Texture)(m_InScatteringLUT));
			((ComputeShader)(computerShader)).SetTexture((num), (Keys.kRWambientLUT), (Texture)(m_AmbientLUT));
			Utils.Dispatch((ComputeShader)(computerShader), (num), (vector2Int));
		}

		private unsafe void UpdateAmbient()
		{
						goto __obf_state_74_default;
			__obf_state_74_0:
				m_AmbientLUTReadToCPU = new Texture2D(ambientLUTSize, 1, (TextureFormat)3, (byte)(0) != 0, (byte)(1) != 0);
				goto IL_0022;
			__obf_state_74_default:
				if ((UnityEngine.Object)(m_AmbientLUTReadToCPU) == (UnityEngine.Object)(null))
				{
					goto __obf_state_74_0;
				}
				goto IL_0022;
			__obf_state_74_2:
				{
					Utils.ReadRTpixelsBackToCPU((RenderTexture)(m_AmbientLUT), (Texture2D)(m_AmbientLUTReadToCPU));
					Vector3 vector = -(((Transform)(((UnityEngine.Component)(mainLight)).transform)).forward);
					double num2 = (double)Vector3.Dot((Vector3.up), (vector)) * 297507600;
					Color ambientColor = ((Texture2D)(m_AmbientLUTReadToCPU)).GetPixel(((int)ExprUtility.Multiply((num2), (((Texture)(m_AmbientLUTReadToCPU)).width))), (0));
					RenderSettings.ambientLight = (((Color*)((nint)(&ambientColor)))->gamma);
					m_AmbientColor = ambientColor;
					return;
				}
			IL_0022:
				goto __obf_state_74_2;


		}

		public void UpdateParams()
		{
			Shader.DisableKeyword((string)("_AP_DEBUG_EXTINCTION"));
			Shader.DisableKeyword((string)("_AP_DEBUG_INSCATTERING"));
			Shader.SetGlobalFloat((Keys.kDistanceScale), (distanceScale));
			Vector3 vector = (rCoef) * (-1114971619);
			Vector3 vector2 = (mCoef) * (270990087);
			Shader.SetGlobalVector((Keys.kScatteringR), ((Vector4)((vector) * (rScatterStrength))));
			Shader.SetGlobalVector((Keys.kScatteringM), ((Vector4)((vector2) * (mScatterStrength))));
			Shader.SetGlobalVector((Keys.kExtinctionR), ((Vector4)((vector) * (rExtinctionStrength))));
			Shader.SetGlobalVector((Keys.kExtinctionM), ((Vector4)((vector2) * (mExtinctionStrength))));
			Shader.SetGlobalFloat((Keys.kMieG), (mieG));
		}

		private void SetSkyboxMaterial()
		{
						goto __obf_state_75_default;
			__obf_state_75_2:
				if ((UnityEngine.Object)(curMat) != (UnityEngine.Object)(runtimeSkyboxMaterial))
				{
					goto __obf_state_75_7;
				}
				return;
			__obf_state_75_0:
				if ((UnityEngine.Object)(runtimeSkyboxMaterial))
				{
					goto __obf_state_75_2;
				}
				return;
			__obf_state_75_6:
				if (urpAsset.m_RendererPipelineQuality == (UniversalRenderPipelineAsset.RendererPipelineQuality)(1))
				{
					goto __obf_state_75_1;
				}
				goto IL_019c;
			__obf_state_75_8:
				if ((UnityEngine.Object)(bakedSkyboxMaterial))
				{
					goto __obf_state_75_9;
				}
				goto IL_019c;
			__obf_state_75_default:
				if (!useSkybox)
				{
					return;
				}
				goto __obf_state_75_10;
			__obf_state_75_4:
				if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
				{
					goto IL_0104;
				}
				return;
			__obf_state_75_7:
				RenderSettings.skybox = (Material)(runtimeSkyboxMaterial);
				curMat = runtimeSkyboxMaterial;
				UnityEngine.Debug.Log(("大气散射：已设置实时天空盒材质到Lighting设置"));
				return;
			__obf_state_75_9:
				if ((UnityEngine.Object)(curMat) != (UnityEngine.Object)(bakedSkyboxMaterial))
				{
					goto __obf_state_75_6;
				}
				goto IL_019c;
			__obf_state_75_10:
				if (Application.isPlaying)
				{
					goto __obf_state_75_8;
				}
				goto IL_019c;
			__obf_state_75_5:
				if (Application.isPlaying)
				{
					goto __obf_state_75_4;
				}
				goto IL_0104;
			__obf_state_75_1:
				{
					RenderSettings.skybox = (Material)(bakedSkyboxMaterial);
					curMat = bakedSkyboxMaterial;
					UnityEngine.Debug.Log(("大气散射：已设置烘焙天空盒材质到Lighting设置"));
					goto IL_019c;
				}
			IL_0104:
				goto __obf_state_75_0;
			IL_019c:
				goto __obf_state_75_5;


		}

		private void InitShaderAndLight()
		{
						goto __obf_state_76_default;
			__obf_state_76_2:
				if ((UnityEngine.Object)(runtimeSkybox))
				{
					goto __obf_state_76_0;
				}
				goto IL_004c;
			__obf_state_76_8:
				if ((UnityEngine.Object)(mainLight) == (UnityEngine.Object)(null))
				{
					goto __obf_state_76_6;
				}
				return;
			__obf_state_76_5:
				if ((UnityEngine.Object)(bakedHDRSkybox))
				{
					goto __obf_state_76_7;
				}
				goto IL_013f;
			__obf_state_76_7:
				bakedSkyboxMaterial = new Material(bakedHDRSkybox);
				if ((UnityEngine.Object)(bakedSkyboxCubemap))
				{
					goto __obf_state_76_1;
				}
				goto IL_013f;
			__obf_state_76_6:
				mainLight = ((UnityEngine.Component)(this)).GetComponent<Light>();
				return;
			__obf_state_76_3:
				if (!(UnityEngine.Object)(runtimeSkyboxMaterial))
				{
					goto __obf_state_76_2;
				}
				goto IL_004c;
			__obf_state_76_0:
				runtimeSkyboxMaterial = new Material(runtimeSkybox);
				goto IL_004c;
			__obf_state_76_1:
				((Material)(bakedSkyboxMaterial)).SetTexture((string)("_Tex"), (Texture)(bakedSkyboxCubemap));
				goto IL_013f;
			__obf_state_76_default:
				{
					if (!(UnityEngine.Object)(bakedSkyboxMaterial))
					{
						goto __obf_state_76_5;
					}
					goto IL_013f;
				}
			IL_013f:
				goto __obf_state_76_3;
			IL_004c:
				goto __obf_state_76_8;


		}

		private void SetKeyword(bool enable)
		{
			switch (enable ? 0 : 1)
			{
			default:
				Shader.EnableKeyword((string)("_ATMOSPHERIC_SCATTERING"));
				break;
			case 1:
				Shader.DisableKeyword((string)("_ATMOSPHERIC_SCATTERING"));
				break;
			}
		}

		private void OnEnable()
		{
			urpAsset = (urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset);
			((AtmosphericScatteringSetting)(this)).InitShaderAndLight();
			((AtmosphericScatteringSetting)(this)).SetKeyword((((byte)(1))) != 0);
		}

		private void Update()
		{
			((AtmosphericScatteringSetting)(this)).SetSkyboxMaterial();
			((AtmosphericScatteringSetting)(this)).UpdateParams();
			((AtmosphericScatteringSetting)(this)).SetKeyword((((byte)(1))) != 0);
		}

		private void OnDisable()
		{
			((AtmosphericScatteringSetting)(this)).SetKeyword((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnDestroy()
		{
			((AtmosphericScatteringSetting)(this)).SetKeyword((((byte)(0))) != 0);
		}
	}
}

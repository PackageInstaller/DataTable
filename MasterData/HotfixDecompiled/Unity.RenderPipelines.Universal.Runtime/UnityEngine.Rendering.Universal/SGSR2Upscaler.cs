namespace UnityEngine.Rendering.Universal
{
	[Preserve]
	public sealed class SGSR2Upscaler : ExternalUpscalerBase
	{
		public static readonly SGSR2Upscaler Instance = new SGSR2Upscaler();

		[Interpret]
		private static UniversalRenderPipelineAsset s_PipelineAsset;

		private static SGSR2RuntimeResources s_Resources;

		private static SGSR2RuntimeSettings s_Settings;

		private static SGSR2DirectPassController s_Controller;

		private static readonly Dictionary<int, int> s_CameraSettings = new Dictionary<int, int>();

		private SGSR2Mode m_CurrentMode = SGSR2Mode.ThreePassCS;

		private bool m_JitterEnabled = true;

		private int m_JitterSequenceLength = 8;

		private bool m_SettingsChanged;

		private static bool s_HasAppliedSettings;

		private static int s_LastSettingsCameraId;

		private static int s_LastSettingsSignature;

		public override string Name
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2862))
				{
					return WrappersManagerImpl.GetPatch(2862).__Gen_Wrap_671(this);
				}
				return "SGSR2";
			}
		}

		public override UpscalerInputSource InputSource
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2863))
				{
					return WrappersManagerImpl.GetPatch(2863).__Gen_Wrap_905(this);
				}
				return UpscalerInputSource.DrivenByUpscaler;
			}
		}

		public override bool NeedsRandomWriteOnMainColor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2864))
				{
					return WrappersManagerImpl.GetPatch(2864).__Gen_Wrap_0(this);
				}
				return false;
			}
		}

		private SGSR2Upscaler()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void AutoRegister()
		{
			if (WrappersManagerImpl.IsPatched(2858))
			{
				WrappersManagerImpl.GetPatch(2858).__Gen_Wrap_262();
				return;
			}
			Dispose();
			Application.quitting -= Dispose;
			Application.quitting += Dispose;
			UpscalerManager.Register(Instance, 20);
		}

		public override bool CanHandle(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2865))
			{
				return WrappersManagerImpl.GetPatch(2865).__Gen_Wrap_76(this, ref cameraData);
			}
			if (cameraData.camera == null || !SystemInfo.supportsRenderTextures || SystemInfo.graphicsShaderLevel < 45)
			{
				return false;
			}
			if (!cameraData.camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return false;
			}
			if (!component.allowSGSR2)
			{
				s_CameraSettings.Remove(cameraData.camera.GetInstanceID());
				return false;
			}
			return true;
		}

		public override bool IsReady(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2866))
			{
				return WrappersManagerImpl.GetPatch(2866).__Gen_Wrap_76(this, ref cameraData);
			}
			if (!CanHandle(ref cameraData))
			{
				return false;
			}
			if (!cameraData.usesPrimaryRendererData || cameraData.cameraTargetDescriptor.msaaSamples != 1 || cameraData.camera.allowDynamicResolution || !cameraData.postProcessEnabled)
			{
				return false;
			}
			if (!cameraData.camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) || component.renderType == CameraRenderType.Overlay)
			{
				return false;
			}
			if (component.sgsr2Mode == SGSR2Mode.ThreePassCS && !SystemInfo.supportsComputeShaders)
			{
				return false;
			}
			UpdateSettings(component, cameraData.camera);
			if (s_Controller != null)
			{
				return s_Controller.IsValid;
			}
			return false;
		}

		public override bool NeedsTemporalInputs(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2872))
			{
				return WrappersManagerImpl.GetPatch(2872).__Gen_Wrap_76(this, ref cameraData);
			}
			if (cameraData.usesPrimaryRendererData)
			{
				return cameraData.renderType == CameraRenderType.Base;
			}
			return false;
		}

		public override bool NeedsLowResRendering(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2873))
			{
				return WrappersManagerImpl.GetPatch(2873).__Gen_Wrap_76(this, ref cameraData);
			}
			return true;
		}

		public override void OnCameraDataInitialize(UniversalAdditionalCameraData additionalCameraData, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2874))
			{
				WrappersManagerImpl.GetPatch(2874).__Gen_Wrap_492(this, additionalCameraData, ref cameraData);
			}
			else if (!(additionalCameraData == null) && !(cameraData.camera == null))
			{
				UpdateSettings(additionalCameraData, cameraData.camera);
				m_CurrentMode = additionalCameraData.sgsr2Mode;
				m_JitterEnabled = ((m_CurrentMode == SGSR2Mode.TwoPassFS) ? additionalCameraData.sgsr2EnableJitter : additionalCameraData.sgsr2CSEnableJitter);
				ResolveQualityInputSize(additionalCameraData, cameraData.camera.pixelWidth, cameraData.camera.pixelHeight, out var width, out var height);
				Vector2Int input = new Vector2Int(width, height);
				Vector2Int output = new Vector2Int(Mathf.Max(1, cameraData.camera.pixelWidth), Mathf.Max(1, cameraData.camera.pixelHeight));
				m_JitterSequenceLength = CalculateJitterSequenceLength(input, output, m_JitterEnabled);
			}
		}

		public override void GetInputPixelSize(ref CameraData cameraData, out int width, out int height)
		{
			if (WrappersManagerImpl.IsPatched(2877))
			{
				WrappersManagerImpl.GetPatch(2877).__Gen_Wrap_907(this, ref cameraData, out width, out height);
				return;
			}
			Camera camera = cameraData.camera;
			if (camera == null)
			{
				width = Mathf.Max(1, cameraData.cameraTargetDescriptor.width);
				height = Mathf.Max(1, cameraData.cameraTargetDescriptor.height);
			}
			else
			{
				camera.TryGetComponent<UniversalAdditionalCameraData>(out var component);
				ResolveQualityInputSize(component, camera.pixelWidth, camera.pixelHeight, out width, out height);
			}
		}

		private static void ResolveQualityInputSize(UniversalAdditionalCameraData additional, int displayWidth, int displayHeight, out int width, out int height)
		{
			if (WrappersManagerImpl.IsPatched(2875))
			{
				WrappersManagerImpl.GetPatch(2875).__Gen_Wrap_910(additional, displayWidth, displayHeight, out width, out height);
				return;
			}
			displayWidth = Mathf.Max(1, displayWidth);
			displayHeight = Mathf.Max(1, displayHeight);
			float num = ((additional != null) ? additional.sgsr2QualityScale : 1.5f);
			if (num <= 1f)
			{
				width = displayWidth;
				height = displayHeight;
			}
			else
			{
				width = Mathf.Clamp(Mathf.RoundToInt((float)displayWidth / num), 1, displayWidth);
				height = Mathf.Clamp(Mathf.RoundToInt((float)displayHeight / num), 1, displayHeight);
			}
		}

		public override void ConfigureJitter(ref int taaFrameIndex, ref float jitterScale)
		{
			if (WrappersManagerImpl.IsPatched(2878))
			{
				WrappersManagerImpl.GetPatch(2878).__Gen_Wrap_906(this, ref taaFrameIndex, ref jitterScale);
			}
			else if (!m_JitterEnabled)
			{
				taaFrameIndex = 0;
				jitterScale = 0f;
			}
			else
			{
				taaFrameIndex %= Mathf.Max(1, m_JitterSequenceLength);
				jitterScale = 1f;
			}
		}

		public override bool Execute(CommandBuffer cmd, ref CameraData cameraData, RTHandle source, RTHandle depth, RTHandle motion, RTHandle destination)
		{
			if (WrappersManagerImpl.IsPatched(2879))
			{
				return WrappersManagerImpl.GetPatch(2879).__Gen_Wrap_912(this, cmd, ref cameraData, source, depth, motion, destination);
			}
			if (cameraData.camera == null || !cameraData.camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return false;
			}
			UpdateSettings(component, cameraData.camera);
			if (s_Controller == null || !s_Controller.IsValid)
			{
				return false;
			}
			Vector2Int vector2Int = new Vector2Int(cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height);
			if (vector2Int.x <= 0 || vector2Int.y <= 0)
			{
				vector2Int = new Vector2Int(Mathf.Max(1, cameraData.pixelWidth), Mathf.Max(1, cameraData.pixelHeight));
			}
			Vector2Int vector2Int2 = new Vector2Int(Mathf.Max(1, cameraData.camera.pixelWidth), Mathf.Max(1, cameraData.camera.pixelHeight));
			m_CurrentMode = component.sgsr2Mode;
			m_JitterEnabled = ((m_CurrentMode == SGSR2Mode.TwoPassFS) ? component.sgsr2EnableJitter : component.sgsr2CSEnableJitter);
			float jitterSequenceLength = CalculateJitterSequenceLength(vector2Int, vector2Int2, m_JitterEnabled);
			SGSR2DirectPassContext context = new SGSR2DirectPassContext
			{
				commandBuffer = cmd,
				camera = cameraData.camera,
				source = source,
				destination = destination,
				depth = depth,
				motionVectors = motion,
				inputResolution = vector2Int,
				outputResolution = vector2Int2,
				jitter = cameraData.taaJitter,
				jitterSequenceLength = jitterSequenceLength,
				previousViewProjection = Matrix4x4.zero,
				resetHistory = (cameraData.resetHistory || m_SettingsChanged)
			};
			m_SettingsChanged = false;
			if (s_Controller.Execute(cmd, context))
			{
				return true;
			}
			if (IsUsable(source) && IsUsable(destination))
			{
				Blitter.BlitCameraTexture(cmd, source, destination);
			}
			return true;
		}

		[Patch]
		public override void OnPipelineSetup()
		{
			if (WrappersManagerImpl.IsPatched(2881))
			{
				WrappersManagerImpl.GetPatch(2881).__Gen_Wrap_1(this);
				return;
			}
			if (s_Controller != null && s_PipelineAsset != UniversalRenderPipeline.asset)
			{
				Dispose();
			}
			EnsureController();
		}

		[Patch]
		private static void EnsureController()
		{
			if (WrappersManagerImpl.IsPatched(2868))
			{
				WrappersManagerImpl.GetPatch(2868).__Gen_Wrap_262();
			}
			else if (s_Controller == null)
			{
				UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
				s_Resources = CreateResources(asset);
				if (!(s_Resources == null))
				{
					s_Settings = ScriptableObject.CreateInstance<SGSR2RuntimeSettings>();
					s_Controller = new SGSR2DirectPassController(s_Resources, s_Settings);
					s_PipelineAsset = asset;
				}
			}
		}

		[Interpret]
		private static SGSR2RuntimeResources CreateResources(UniversalRenderPipelineAsset pipelineAsset)
		{
			if (WrappersManagerImpl.IsPatched(2869))
			{
				return WrappersManagerImpl.GetPatch(2869).__Gen_Wrap_909(pipelineAsset);
			}
			UniversalRendererData.ShaderResources shaderResources = FindShaderResources(pipelineAsset);
			if (shaderResources == null)
			{
				return null;
			}
			return SGSR2RuntimeResources.Create(shaderResources.sgsr2ConvertPS, shaderResources.sgsr2UpscalePS, shaderResources.sgsr2ConvertCS, shaderResources.sgsr2ActivateCS, shaderResources.sgsr2UpscaleCS, shaderResources.sgsr2SharpenCS);
		}

		[Interpret]
		private static UniversalRendererData.ShaderResources FindShaderResources(UniversalRenderPipelineAsset asset)
		{
			if (WrappersManagerImpl.IsPatched(2870))
			{
				return WrappersManagerImpl.GetPatch(2870).__Gen_Wrap_908(asset);
			}
			if (asset == null || asset.m_RendererDataList == null)
			{
				return null;
			}
			UniversalRendererData.ShaderResources shaderResources = null;
			for (int i = 0; i < asset.m_RendererDataList.Length; i++)
			{
				if (asset.m_RendererDataList[i] is UniversalRendererData { shaders: { } shaders })
				{
					if (shaders.sgsr2ConvertPS != null || shaders.sgsr2ConvertCS != null)
					{
						return shaders;
					}
					if (shaderResources == null)
					{
						shaderResources = shaders;
					}
				}
			}
			return shaderResources;
		}

		private static void UpdateSettings(UniversalAdditionalCameraData additional, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2867))
			{
				WrappersManagerImpl.GetPatch(2867).__Gen_Wrap_38(additional, camera);
				return;
			}
			EnsureController();
			if (!(s_Settings == null) && s_Controller != null)
			{
				int num = ComputeSettingsSignature(additional);
				int instanceID = camera.GetInstanceID();
				Instance.m_SettingsChanged = !s_CameraSettings.TryGetValue(instanceID, out var value) || value != num;
				if (Instance.m_SettingsChanged)
				{
					s_Controller.ResetHistory(camera);
					s_CameraSettings[instanceID] = num;
				}
				if (!s_HasAppliedSettings || s_LastSettingsCameraId != instanceID || s_LastSettingsSignature != num)
				{
					s_Settings.mode = additional.sgsr2Mode;
					s_Settings.minLerpContribution = additional.sgsr2MinLerpContribution;
					s_Settings.detectCameraCuts = additional.sgsr2DetectCameraCuts;
					s_Settings.enableJitter = additional.sgsr2EnableJitter;
					s_Settings.use5Tap = additional.sgsr2Use5Tap;
					s_Settings.computeThinFeature = additional.sgsr2ComputeThinFeature;
					s_Settings.enablePixelLock = additional.sgsr2EnablePixelLock;
					s_Settings.enableSharpening = additional.sgsr2EnableSharpening;
					s_Settings.sharpness = additional.sgsr2Sharpness;
					s_Settings.csUse5Tap = additional.sgsr2CSUse5Tap;
					s_Settings.csStoppedHistory = additional.sgsr2CSStoppedHistory;
					s_Settings.csEdgeHistory = additional.sgsr2CSEdgeHistory;
					s_Settings.csDetectCameraCuts = additional.sgsr2CSDetectCameraCuts;
					s_Settings.csEnableJitter = additional.sgsr2CSEnableJitter;
					s_LastSettingsCameraId = instanceID;
					s_LastSettingsSignature = num;
					s_HasAppliedSettings = true;
				}
			}
		}

		private static int ComputeSettingsSignature(UniversalAdditionalCameraData additional)
		{
			if (WrappersManagerImpl.IsPatched(2871))
			{
				return WrappersManagerImpl.GetPatch(2871).__Gen_Wrap_12(additional);
			}
			return ((int)((int)((((((((((((int)additional.sgsr2Mode * 31 + additional.sgsr2MinLerpContribution.GetHashCode()) * 31 + additional.sgsr2DetectCameraCuts.GetHashCode()) * 31 + additional.sgsr2EnableJitter.GetHashCode()) * 31 + additional.sgsr2Use5Tap.GetHashCode()) * 31 + additional.sgsr2ComputeThinFeature.GetHashCode()) * 31 + additional.sgsr2EnablePixelLock.GetHashCode()) * 31 + additional.sgsr2EnableSharpening.GetHashCode()) * 31 + additional.sgsr2Sharpness.GetHashCode()) * 31 + additional.sgsr2QualityScale.GetHashCode()) * 31 + additional.sgsr2CSUse5Tap.GetHashCode()) * 31 + additional.sgsr2CSStoppedHistory) * 31 + additional.sgsr2CSEdgeHistory) * 31 + additional.sgsr2CSDetectCameraCuts.GetHashCode()) * 31 + additional.sgsr2CSEnableJitter.GetHashCode();
		}

		private static bool IsUsable(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(2880))
			{
				return WrappersManagerImpl.GetPatch(2880).__Gen_Wrap_0(handle);
			}
			if (handle != null && handle.rt != null)
			{
				return handle.rt.IsCreated();
			}
			return false;
		}

		private static int CalculateJitterSequenceLength(Vector2Int input, Vector2Int output, bool enabled)
		{
			if (WrappersManagerImpl.IsPatched(2876))
			{
				return WrappersManagerImpl.GetPatch(2876).__Gen_Wrap_911(input, output, enabled);
			}
			if (!enabled || input.x <= 0 || input.y <= 0)
			{
				return 8;
			}
			float num = Mathf.Max(1f, (float)output.x / (float)input.x);
			return Mathf.Max(1, (int)(8f * num * num));
		}

		[Patch]
		private static void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2859))
			{
				WrappersManagerImpl.GetPatch(2859).__Gen_Wrap_262();
				return;
			}
			s_PipelineAsset = null;
			if (s_Controller != null)
			{
				s_Controller.Dispose();
				s_Controller = null;
			}
			if (s_Settings != null)
			{
				CoreUtils.Destroy(s_Settings);
				s_Settings = null;
			}
			if (s_Resources != null)
			{
				CoreUtils.Destroy(s_Resources);
				s_Resources = null;
			}
			s_CameraSettings.Clear();
			s_HasAppliedSettings = false;
			s_LastSettingsCameraId = 0;
			s_LastSettingsSignature = 0;
			m_ResetState();
		}

		private static void m_ResetState()
		{
			if (WrappersManagerImpl.IsPatched(2860))
			{
				WrappersManagerImpl.GetPatch(2860).__Gen_Wrap_262();
				return;
			}
			Instance.m_CurrentMode = SGSR2Mode.ThreePassCS;
			Instance.m_JitterEnabled = true;
			Instance.m_JitterSequenceLength = 8;
			Instance.m_SettingsChanged = false;
		}

		public UpscalerInputSource <>iFixBaseProxy_get_InputSource()
		{
			return base.InputSource;
		}

		public bool <>iFixBaseProxy_get_NeedsRandomWriteOnMainColor()
		{
			return base.NeedsRandomWriteOnMainColor;
		}

		public bool <>iFixBaseProxy_IsReady(ref CameraData P0)
		{
			return base.IsReady(ref P0);
		}

		public bool <>iFixBaseProxy_NeedsTemporalInputs(ref CameraData P0)
		{
			return base.NeedsTemporalInputs(ref P0);
		}

		public bool <>iFixBaseProxy_NeedsLowResRendering(ref CameraData P0)
		{
			return base.NeedsLowResRendering(ref P0);
		}

		public void <>iFixBaseProxy_OnCameraDataInitialize(UniversalAdditionalCameraData P0, ref CameraData P1)
		{
			base.OnCameraDataInitialize(P0, ref P1);
		}

		public void <>iFixBaseProxy_GetInputPixelSize(ref CameraData P0, out int P1, out int P2)
		{
			base.GetInputPixelSize(ref P0, out P1, out P2);
		}

		public void <>iFixBaseProxy_ConfigureJitter(ref int P0, ref float P1)
		{
			base.ConfigureJitter(ref P0, ref P1);
		}

		public void <>iFixBaseProxy_OnPipelineSetup()
		{
			base.OnPipelineSetup();
		}
	}
}

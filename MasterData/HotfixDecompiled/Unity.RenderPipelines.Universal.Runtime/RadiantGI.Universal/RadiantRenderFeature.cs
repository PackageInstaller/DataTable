namespace RadiantGI.Universal
{
	public class RadiantRenderFeature : ScriptableRendererFeature
	{
		public enum RenderingPath
		{
			Forward,
			Deferred,
			Both
		}

		private enum Pass
		{
			CopyExact,
			Raycast,
			BlurHorizontal,
			BlurVertical,
			Upscale,
			TemporalAccum,
			Albedo,
			Normals,
			Compose,
			Compare,
			FinalGIDebug,
			Specular,
			Copy,
			WideFilter,
			Depth,
			CopyDepth,
			RSM_Debug,
			RSM,
			NFO,
			NFOBlur,
			CopyMultiTaps
		}

		private static class ShaderParams
		{
			public static int MainTex = Shader.PropertyToID("_MainTex");

			public static int DownscaledColorAndDepthRT = Shader.PropertyToID("_DownscaledColorAndDepthRT");

			public static int ResolveRT = Shader.PropertyToID("_ResolveRT");

			public static int SourceSize = Shader.PropertyToID("_SourceSize");

			public static int NoiseTex = Shader.PropertyToID("_NoiseTex");

			public static int Downscaled1RT = Shader.PropertyToID("_Downscaled1RT");

			public static int Downscaled1RTA = Shader.PropertyToID("_Downscaled1RTA");

			public static int Downscaled2RT = Shader.PropertyToID("_Downscaled2RT");

			public static int Downscaled2RTA = Shader.PropertyToID("_Downscaled2RTA");

			public static int InputRT = Shader.PropertyToID("_InputRTGI");

			public static int CompareTex = Shader.PropertyToID("_CompareTexGI");

			public static int TempAcum = Shader.PropertyToID("_TempAcum");

			public static int PrevResolve = Shader.PropertyToID("_PrevResolve");

			public static int DownscaledDepthRT = Shader.PropertyToID("_DownscaledDepthRT");

			public static int Probe1Cube = Shader.PropertyToID("_Probe1Cube");

			public static int Probe2Cube = Shader.PropertyToID("_Probe2Cube");

			public static int NFO_RT = Shader.PropertyToID("_NFO_RT");

			public static int NFOBlurRT = Shader.PropertyToID("_NFOBlurRT");

			public static int CameraDepthTexture = Shader.PropertyToID("_CameraDepthTexture");

			public static int CameraNormalsTexture = Shader.PropertyToID("_CameraNormalsTexture");

			public static int MotionVectorTexture = Shader.PropertyToID("_MotionVectorTexture");

			public static int CameraGBuffer0 = Shader.PropertyToID("_GBuffer0");

			public static int CameraGBuffer1 = Shader.PropertyToID("_GBuffer1");

			public static int IndirectData = Shader.PropertyToID("_IndirectData");

			public static int RayData = Shader.PropertyToID("_RayData");

			public static int TemporalData = Shader.PropertyToID("_TemporalData");

			public static int WorldToViewDir = Shader.PropertyToID("_WorldToViewDir");

			public static int CompareParams = Shader.PropertyToID("_CompareParams");

			public static int ExtraData = Shader.PropertyToID("_ExtraData");

			public static int ExtraData2 = Shader.PropertyToID("_ExtraData2");

			public static int ExtraData3 = Shader.PropertyToID("_ExtraData3");

			public static int ExtraData4 = Shader.PropertyToID("_ExtraData4");

			public static int ExtraData5 = Shader.PropertyToID("_ExtraData5");

			public static int EmittersPositions = Shader.PropertyToID("_EmittersPositions");

			public static int EmittersBoxMin = Shader.PropertyToID("_EmittersBoxMin");

			public static int EmittersBoxMax = Shader.PropertyToID("_EmittersBoxMax");

			public static int EmittersColors = Shader.PropertyToID("_EmittersColors");

			public static int EmittersCount = Shader.PropertyToID("_EmittersCount");

			public static int RSMIntensity = Shader.PropertyToID("_RadiantShadowMapIntensity");

			public static int StencilValue = Shader.PropertyToID("_StencilValue");

			public static int StencilCompareFunction = Shader.PropertyToID("_StencilCompareFunction");

			public static int SubstractLightingMultiplier = Shader.PropertyToID("_ExtraData4");

			public static int ProbeData = Shader.PropertyToID("_ProbeData");

			public static int Probe1HDR = Shader.PropertyToID("_Probe1HDR");

			public static int Probe2HDR = Shader.PropertyToID("_Probe2HDR");

			public static int BoundsXZ = Shader.PropertyToID("_BoundsXZ");

			public static int DebugDepthMultiplier = Shader.PropertyToID("_DebugDepthMultiplier");

			public static int NFOTint = Shader.PropertyToID("_NFOTint");

			public static int OrganicLightData = Shader.PropertyToID("_OrganicLightData");

			public static int OrganicLightTint = Shader.PropertyToID("_OrganicLightTint");

			public static int OrganicLightOffset = Shader.PropertyToID("_OrganicLightOffset");

			public static int CharacterProperty = Shader.PropertyToID("_CharacterProperty");

			public const string SKW_FORWARD = "_FORWARD";

			public const string SKW_FORWARD_AND_DEFERRED = "_FORWARD_AND_DEFERRED";

			public const string SKW_COMPARE_MODE = "_COMPARE_MODE";

			public const string SKW_USES_BINARY_SEARCH = "_USES_BINARY_SEARCH";

			public const string SKW_USES_MULTIPLE_RAYS = "_USES_MULTIPLE_RAYS";

			public const string SKW_REUSE_RAYS = "_REUSE_RAYS";

			public const string SKW_FALLBACK_1_PROBE = "_FALLBACK_1_PROBE";

			public const string SKW_FALLBACK_2_PROBES = "_FALLBACK_2_PROBES";

			public const string SKW_VIRTUAL_EMITTERS = "_VIRTUAL_EMITTERS";

			public const string SKW_USES_NEAR_FIELD_OBSCURANCE = "_USES_NEAR_FIELD_OBSCURANCE";

			public const string SKW_ORTHO_SUPPORT = "_ORTHO_SUPPORT";

			public const string SKW_DISTANCE_BLENDING = "_DISTANCE_BLENDING";
		}

		private class RadiantPass : ScriptableRenderPass
		{
			private class PerCameraData
			{
				public Vector3 lastCameraPosition;

				public RenderTexture rtAcum;

				public int rtAcumCreationFrame;

				public RenderTexture rtBounce;

				public int rtBounceCreationFrame;

				public float emittersSortTime = float.MinValue;

				public Vector3 emittersLastCameraPosition;

				public readonly List<RadiantVirtualEmitter> emittersSorted = new List<RadiantVirtualEmitter>();
			}

			private class PassData
			{
				public CommandBuffer cmd;

				public Camera cam;

				public RTHandle source;
			}

			private const string RGI_CBUF_NAME = "RadiantGI";

			private const float GOLDEN_RATIO = 0.618034f;

			private const int MAX_EMITTERS = 32;

			private ScriptableRenderer renderer;

			private static RadiantRenderFeature settings;

			private static RenderTextureDescriptor sourceDesc;

			private static RenderTextureDescriptor cameraTargetDesc;

			private static readonly Dictionary<Camera, PerCameraData> prevs = new Dictionary<Camera, PerCameraData>();

			[NonSerialized]
			public static RadiantGlobalIllumination radiant;

			private static float goldenRatioAcum;

			private static bool usesReprojection;

			private static bool usesCompareMode;

			private static readonly Func<RadiantVirtualEmitter, RadiantVirtualEmitter, int> emittersSortFunction = EmittersDistanceComparer;

			private static Vector3 camPos;

			private static Volume[] volumes;

			private static Material mat;

			private static readonly Vector4 unlimitedBounds = new Vector4(-100000000f, -100000000f, 100000000f, 100000000f);

			private static Vector4[] emittersBoxMin;

			private static Vector4[] emittersBoxMax;

			private static Vector4[] emittersColors;

			private static Vector4[] emittersPositions;

			private static readonly Plane[] cameraPlanes = new Plane[6];

			public static int computedGIRT;

			private readonly PassData passData = new PassData();

			public bool Setup(RadiantGlobalIllumination radiant, ScriptableRenderer renderer, RadiantRenderFeature settings, bool isSceneView)
			{
				if (WrappersManagerImpl.IsPatched(3030))
				{
					return WrappersManagerImpl.GetPatch(3030).__Gen_Wrap_967(this, radiant, renderer, settings, isSceneView);
				}
				if (radiant == null || !radiant.IsActive())
				{
					return false;
				}
				RadiantPass.radiant = radiant;
				usesReprojection = radiant.temporalReprojection.value && (!isSceneView || Application.isPlaying);
				usesCompareMode = radiant.compareMode.value && !isSceneView;
				renderPassEvent = (RenderPassEvent)402;
				this.renderer = renderer;
				RadiantPass.settings = settings;
				if (mat == null)
				{
					mat = CoreUtils.CreateEngineMaterial(Shader.Find("Hidden/Kronnect/RadiantGI_URP"));
					mat.SetTexture(ShaderParams.NoiseTex, Resources.Load<Texture>("RadiantGI/blueNoiseGI128RGB"));
				}
				mat.SetInt(ShaderParams.StencilValue, radiant.stencilValue.value);
				mat.SetInt(ShaderParams.StencilCompareFunction, (int)(radiant.stencilCheck.value ? radiant.stencilCompareFunction.value : CompareFunction.Always));
				return true;
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				if (WrappersManagerImpl.IsPatched(3034))
				{
					WrappersManagerImpl.GetPatch(3034).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
				}
				else
				{
					ConfigureInput(GetRequiredInputs());
				}
			}

			private ScriptableRenderPassInput GetRequiredInputs()
			{
				if (WrappersManagerImpl.IsPatched(3035))
				{
					return WrappersManagerImpl.GetPatch(3035).__Gen_Wrap_308(this);
				}
				ScriptableRenderPassInput scriptableRenderPassInput = ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal;
				if (usesReprojection)
				{
					scriptableRenderPassInput |= ScriptableRenderPassInput.Motion;
				}
				return scriptableRenderPassInput;
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(3036))
				{
					WrappersManagerImpl.GetPatch(3036).__Gen_Wrap_33(this, context, ref renderingData);
					return;
				}
				sourceDesc = renderingData.cameraData.cameraTargetDescriptor;
				sourceDesc.colorFormat = RenderTextureFormat.ARGBHalf;
				sourceDesc.useMipMap = false;
				sourceDesc.msaaSamples = 1;
				sourceDesc.depthBufferBits = 0;
				cameraTargetDesc = sourceDesc;
				float value = radiant.downsampling.value;
				sourceDesc.width = (int)((float)sourceDesc.width / value);
				sourceDesc.height = (int)((float)sourceDesc.height / value);
				Camera camera = renderingData.cameraData.camera;
				camPos = camera.transform.position;
				CommandBuffer commandBuffer = CommandBufferPool.Get("RadiantGI");
				commandBuffer.Clear();
				passData.source = renderer.cameraColorTargetHandle;
				passData.cmd = commandBuffer;
				passData.cam = camera;
				RenderGI(passData);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}

			private static void RenderGI(PassData passData)
			{
				if (WrappersManagerImpl.IsPatched(3037))
				{
					WrappersManagerImpl.GetPatch(3037).__Gen_Wrap_1(passData);
					return;
				}
				RTHandle source = passData.source;
				CommandBuffer cmd = passData.cmd;
				Camera cam = passData.cam;
				int value = radiant.smoothing.value;
				RadiantGlobalIllumination.DebugView value2 = radiant.debugView.value;
				bool value3 = radiant.rayBounce.value;
				int num = (Application.isPlaying ? Time.frameCount : 0);
				bool flag = settings.renderingPath != RenderingPath.Deferred;
				float value4 = radiant.normalMapInfluence.value;
				float w = ((radiant.lumaInfluence.value > 0f) ? (radiant.lumaInfluence.value * 100f) : 20000f);
				float value5 = radiant.downsampling.value;
				int frameCount = Time.frameCount;
				bool flag2 = RadiantShadowMap.installed && radiant.fallbackReflectiveShadowMap.value && radiant.reflectiveShadowMapIntensity.value > 0f;
				bool flag3 = radiant.virtualEmitters.value;
				mat.SetVector(ShaderParams.IndirectData, new Vector4(radiant.indirectIntensity.value, radiant.indirectMaxSourceBrightness.value, radiant.indirectDistanceAttenuation.value, radiant.rayReuse.value));
				mat.SetVector(ShaderParams.RayData, new Vector4(radiant.rayCount.value, radiant.rayMaxLength.value, radiant.rayMaxSamples.value, radiant.thickness.value));
				cmd.SetGlobalVector(ShaderParams.ExtraData2, new Vector4(radiant.brightnessThreshold.value, radiant.brightnessMax.value, radiant.saturation.value, radiant.reflectiveShadowMapIntensity.value));
				mat.DisableKeyword("_FORWARD_AND_DEFERRED");
				mat.DisableKeyword("_FORWARD");
				if (flag)
				{
					if (settings.renderingPath == RenderingPath.Both)
					{
						mat.EnableKeyword("_FORWARD_AND_DEFERRED");
					}
					else
					{
						mat.EnableKeyword("_FORWARD");
					}
				}
				if (radiant.rayBinarySearch.value)
				{
					mat.EnableKeyword("_USES_BINARY_SEARCH");
				}
				else
				{
					mat.DisableKeyword("_USES_BINARY_SEARCH");
				}
				if (radiant.rayCount.value > 1)
				{
					mat.EnableKeyword("_USES_MULTIPLE_RAYS");
				}
				else
				{
					mat.DisableKeyword("_USES_MULTIPLE_RAYS");
				}
				float value6 = radiant.nearFieldObscurance.value;
				bool flag4 = value6 > 0f;
				if (flag4)
				{
					cmd.SetGlobalVector(ShaderParams.ExtraData4, new Vector4(radiant.nearFieldObscuranceMaxCameraDistance.value, (1f - radiant.nearFieldObscuranceOccluderDistance.value) * 10f, 0f, 0f));
					cmd.SetGlobalColor(ShaderParams.NFOTint, radiant.nearFieldObscuranceTintColor.value);
					mat.EnableKeyword("_USES_NEAR_FIELD_OBSCURANCE");
				}
				else
				{
					mat.DisableKeyword("_USES_NEAR_FIELD_OBSCURANCE");
				}
				if (cam.orthographic)
				{
					mat.EnableKeyword("_ORTHO_SUPPORT");
				}
				else
				{
					mat.DisableKeyword("_ORTHO_SUPPORT");
				}
				cmd.SetGlobalVector(ShaderParams.ExtraData3, new Vector4(radiant.aoInfluence.value, radiant.nearFieldObscuranceSpread.value * 0.5f, 1f / (radiant.nearCameraAttenuation.value + 0.0001f), value6));
				SetupVolumeBounds(cmd);
				if (usesReprojection)
				{
					goldenRatioAcum += 0.618034f * (float)radiant.rayCount.value;
					goldenRatioAcum %= 5000f;
				}
				cmd.SetGlobalVector(ShaderParams.SourceSize, new Vector4(cameraTargetDesc.width, cameraTargetDesc.height, goldenRatioAcum, num));
				cmd.SetGlobalVector(ShaderParams.ExtraData, new Vector4(radiant.rayJitter.value, 1f, value4, w));
				cmd.SetGlobalVector(ShaderParams.ExtraData5, new Vector4(radiant.specularContribution.value, value5, radiant.sourceBrightness.value, radiant.giWeight.value));
				mat.SetVector(ShaderParams.CharacterProperty, new Vector4(radiant.characterOcclusionIntensity.value, radiant.characterIndirectIntensity.value, 0f, 0f));
				cmd.SetGlobalMatrix(ShaderParams.WorldToViewDir, cam.worldToCameraMatrix);
				RenderTextureDescriptor desc = cameraTargetDesc;
				desc.width = Mathf.Min(sourceDesc.width, desc.width / 2);
				desc.height = Mathf.Min(sourceDesc.height, desc.height / 2);
				int width = desc.width;
				int height = desc.height;
				int num2 = 9 - radiant.raytracerAccuracy.value;
				RenderTextureDescriptor desc2 = sourceDesc;
				desc2.width = Mathf.CeilToInt((float)desc2.width / (float)num2);
				desc2.height = Mathf.CeilToInt((float)desc2.height / (float)num2);
				desc2.colorFormat = RenderTextureFormat.RHalf;
				desc2.sRGB = false;
				GetTemporaryRT(cmd, ShaderParams.DownscaledDepthRT, ref desc2, FilterMode.Point);
				FullScreenBlit(cmd, ShaderParams.DownscaledDepthRT, Pass.CopyDepth);
				switch (value2)
				{
				case RadiantGlobalIllumination.DebugView.Albedo:
					FullScreenBlit(cmd, source, Pass.Albedo);
					return;
				case RadiantGlobalIllumination.DebugView.Normals:
					FullScreenBlit(cmd, source, Pass.Normals);
					return;
				case RadiantGlobalIllumination.DebugView.Specular:
					FullScreenBlit(cmd, source, Pass.Specular);
					return;
				case RadiantGlobalIllumination.DebugView.Depth:
					mat.SetFloat(ShaderParams.DebugDepthMultiplier, radiant.debugDepthMultiplier.value);
					FullScreenBlit(cmd, source, Pass.Depth);
					return;
				}
				if (!prevs.TryGetValue(cam, out var value7))
				{
					value7 = (prevs[cam] = new PerCameraData());
				}
				RenderTexture renderTexture = value7.rtBounce;
				RenderTargetIdentifier source2 = source;
				if (value3)
				{
					if (renderTexture != null && (renderTexture.width != cameraTargetDesc.width || renderTexture.height != cameraTargetDesc.height))
					{
						renderTexture.Release();
						renderTexture = null;
					}
					if (renderTexture == null)
					{
						renderTexture = new RenderTexture(cameraTargetDesc);
						renderTexture.Create();
						value7.rtBounce = renderTexture;
						value7.rtBounceCreationFrame = frameCount;
					}
					else if (frameCount - value7.rtBounceCreationFrame > 2)
					{
						source2 = renderTexture;
					}
				}
				else if (renderTexture != null)
				{
					renderTexture.Release();
					UnityEngine.Object.DestroyImmediate(renderTexture);
				}
				if (flag3)
				{
					float time = Time.time;
					if (emittersForceRefresh)
					{
						emittersForceRefresh = false;
						foreach (PerCameraData value8 in prevs.Values)
						{
							value8.emittersSortTime = float.MinValue;
						}
					}
					if (time - value7.emittersSortTime > 5f || (value7.emittersLastCameraPosition - camPos).sqrMagnitude > 25f)
					{
						value7.emittersSortTime = time;
						value7.emittersLastCameraPosition = camPos;
						SortEmitters();
						value7.emittersSorted.Clear();
						value7.emittersSorted.AddRange(emitters);
					}
					flag3 = SetupEmitters(cam, value7.emittersSorted);
				}
				if (flag3)
				{
					mat.EnableKeyword("_VIRTUAL_EMITTERS");
				}
				else
				{
					mat.DisableKeyword("_VIRTUAL_EMITTERS");
				}
				mat.DisableKeyword("_REUSE_RAYS");
				mat.DisableKeyword("_FALLBACK_1_PROBE");
				mat.DisableKeyword("_FALLBACK_2_PROBES");
				bool flag5 = false;
				if (radiant.fallbackReflectionProbes.value && SetupProbes(cmd, out var numProbes))
				{
					mat.EnableKeyword((numProbes == 1) ? "_FALLBACK_1_PROBE" : "_FALLBACK_2_PROBES");
					flag5 = true;
				}
				if (!flag5 && radiant.fallbackReuseRays.value && frameCount - value7.rtAcumCreationFrame > 2 && radiant.rayReuse.value > 0f && value7.rtAcum != null)
				{
					cmd.SetGlobalTexture(value: new RenderTargetIdentifier(value7.rtAcum, 0, CubemapFace.Unknown, -1), nameID: ShaderParams.PrevResolve);
					mat.EnableKeyword("_REUSE_RAYS");
				}
				RenderTextureDescriptor desc3 = sourceDesc;
				GetTemporaryRT(cmd, ShaderParams.DownscaledColorAndDepthRT, ref desc3, FilterMode.Bilinear);
				GetTemporaryRT(cmd, ShaderParams.ResolveRT, ref sourceDesc, FilterMode.Bilinear);
				FullScreenBlit(cmd, source2, ShaderParams.ResolveRT, Pass.Raycast);
				GetTemporaryRT(cmd, ShaderParams.Downscaled1RT, ref desc, FilterMode.Bilinear);
				GetTemporaryRT(cmd, ShaderParams.Downscaled1RTA, ref desc, FilterMode.Bilinear);
				if (flag4)
				{
					RenderTextureDescriptor desc4 = desc;
					desc4.colorFormat = RenderTextureFormat.RHalf;
					GetTemporaryRT(cmd, ShaderParams.NFO_RT, ref desc4, FilterMode.Bilinear);
					GetTemporaryRT(cmd, ShaderParams.NFOBlurRT, ref desc4, FilterMode.Bilinear);
					FullScreenBlit(cmd, ShaderParams.NFOBlurRT, Pass.NFO);
					FullScreenBlit(cmd, ShaderParams.NFOBlurRT, ShaderParams.NFO_RT, Pass.NFOBlur);
				}
				desc.width /= 2;
				desc.height /= 2;
				GetTemporaryRT(cmd, ShaderParams.Downscaled2RT, ref desc, FilterMode.Bilinear);
				int num3 = ShaderParams.Downscaled2RT;
				switch (value)
				{
				case 0:
					if (value5 <= 1f)
					{
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled1RT, Pass.Copy);
						FullScreenBlit(cmd, ShaderParams.Downscaled1RT, ShaderParams.Downscaled2RT, Pass.WideFilter);
					}
					else
					{
						cmd.SetGlobalVector(ShaderParams.ExtraData, new Vector4(radiant.rayJitter.value, 1.5f, value4, w));
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled2RT, Pass.WideFilter);
					}
					if (flag2)
					{
						FullScreenBlit(cmd, ShaderParams.Downscaled2RT, Pass.RSM);
					}
					break;
				case 1:
					GetTemporaryRT(cmd, ShaderParams.Downscaled2RTA, ref desc, FilterMode.Bilinear);
					if (value5 <= 1f)
					{
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled1RT, Pass.Copy);
						FullScreenBlit(cmd, ShaderParams.Downscaled1RT, ShaderParams.Downscaled2RTA, Pass.Copy);
					}
					else
					{
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled2RTA, Pass.CopyMultiTaps);
					}
					if (flag2)
					{
						FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, Pass.RSM);
					}
					FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, ShaderParams.Downscaled2RT, Pass.WideFilter);
					break;
				case 2:
					GetTemporaryRT(cmd, ShaderParams.Downscaled2RTA, ref desc, FilterMode.Bilinear);
					if (value5 <= 1f)
					{
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled1RT, Pass.Copy);
						FullScreenBlit(cmd, ShaderParams.Downscaled1RT, ShaderParams.Downscaled2RT, Pass.BlurHorizontal);
						FullScreenBlit(cmd, ShaderParams.Downscaled2RT, ShaderParams.Downscaled2RTA, Pass.BlurVertical);
						if (flag2)
						{
							FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, Pass.RSM);
						}
						FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, ShaderParams.Downscaled2RT, Pass.WideFilter);
					}
					else
					{
						FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled2RT, Pass.BlurHorizontal);
						FullScreenBlit(cmd, ShaderParams.Downscaled2RT, ShaderParams.Downscaled2RTA, Pass.BlurVertical);
						if (flag2)
						{
							FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, Pass.RSM);
						}
						FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, ShaderParams.Downscaled2RT, Pass.WideFilter);
					}
					break;
				case 4:
					GetTemporaryRT(cmd, ShaderParams.Downscaled2RTA, ref desc, FilterMode.Bilinear);
					FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled1RTA, Pass.BlurHorizontal);
					FullScreenBlit(cmd, ShaderParams.Downscaled1RTA, ShaderParams.Downscaled1RT, Pass.BlurVertical);
					FullScreenBlit(cmd, ShaderParams.Downscaled1RT, ShaderParams.Downscaled2RT, Pass.BlurHorizontal);
					FullScreenBlit(cmd, ShaderParams.Downscaled2RT, ShaderParams.Downscaled2RTA, Pass.BlurVertical);
					if (flag2)
					{
						FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, Pass.RSM);
					}
					FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, ShaderParams.Downscaled2RT, Pass.WideFilter);
					cmd.SetGlobalVector(ShaderParams.ExtraData, new Vector4(radiant.rayJitter.value, 1.25f, value4, w));
					FullScreenBlit(cmd, ShaderParams.Downscaled2RT, ShaderParams.Downscaled2RTA, Pass.WideFilter);
					num3 = ShaderParams.Downscaled2RTA;
					break;
				default:
					GetTemporaryRT(cmd, ShaderParams.Downscaled2RTA, ref desc, FilterMode.Bilinear);
					FullScreenBlit(cmd, ShaderParams.ResolveRT, ShaderParams.Downscaled1RTA, Pass.BlurHorizontal);
					FullScreenBlit(cmd, ShaderParams.Downscaled1RTA, ShaderParams.Downscaled1RT, Pass.BlurVertical);
					FullScreenBlit(cmd, ShaderParams.Downscaled1RT, ShaderParams.Downscaled2RT, Pass.BlurHorizontal);
					FullScreenBlit(cmd, ShaderParams.Downscaled2RT, ShaderParams.Downscaled2RTA, Pass.BlurVertical);
					if (flag2)
					{
						FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, Pass.RSM);
					}
					if (value5 > 1f)
					{
						cmd.SetGlobalVector(ShaderParams.ExtraData, new Vector4(radiant.rayJitter.value, 1.25f, value4, w));
					}
					FullScreenBlit(cmd, ShaderParams.Downscaled2RTA, ShaderParams.Downscaled2RT, Pass.WideFilter);
					break;
				}
				FullScreenBlit(cmd, num3, ShaderParams.Downscaled1RTA, Pass.Upscale);
				computedGIRT = ShaderParams.Downscaled1RTA;
				RenderTexture renderTexture2 = value7?.rtAcum;
				if (usesReprojection)
				{
					if (renderTexture2 != null && (renderTexture2.width != width || renderTexture2.height != height))
					{
						renderTexture2.Release();
						renderTexture2 = null;
					}
					RenderTextureDescriptor desc5 = sourceDesc;
					desc5.width = width;
					desc5.height = height;
					float num4 = radiant.temporalResponseSpeed.value;
					Pass pass = Pass.TemporalAccum;
					if (renderTexture2 == null)
					{
						renderTexture2 = new RenderTexture(desc5);
						renderTexture2.Create();
						value7.rtAcum = renderTexture2;
						value7.lastCameraPosition = camPos;
						value7.rtAcumCreationFrame = frameCount;
						pass = Pass.Copy;
					}
					else
					{
						float num5 = Vector3.Distance(camPos, value7.lastCameraPosition);
						value7.lastCameraPosition = camPos;
						num4 += num5 * radiant.temporalCameraTranslationResponse.value;
					}
					mat.SetVector(ShaderParams.TemporalData, new Vector4(Mathf.Clamp01(num4 * Time.unscaledDeltaTime), radiant.temporalDepthRejection.value, radiant.temporalChromaThreshold.value, 0f));
					RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(renderTexture2, 0, CubemapFace.Unknown, -1);
					cmd.SetGlobalTexture(ShaderParams.PrevResolve, renderTargetIdentifier);
					GetTemporaryRT(cmd, ShaderParams.TempAcum, ref desc5, FilterMode.Bilinear);
					FullScreenBlit(cmd, computedGIRT, ShaderParams.TempAcum, pass);
					FullScreenBlit(cmd, ShaderParams.TempAcum, renderTargetIdentifier, Pass.CopyExact);
					computedGIRT = ShaderParams.TempAcum;
				}
				else if (renderTexture2 != null)
				{
					renderTexture2.Release();
					UnityEngine.Object.DestroyImmediate(renderTexture2);
				}
				GetTemporaryRT(cmd, ShaderParams.InputRT, ref cameraTargetDesc, FilterMode.Point);
				FullScreenBlit(cmd, source, ShaderParams.InputRT, Pass.CopyExact);
				if (usesCompareMode)
				{
					GetTemporaryRT(cmd, ShaderParams.CompareTex, ref cameraTargetDesc, FilterMode.Point);
					if (value3)
					{
						FullScreenBlit(cmd, computedGIRT, ShaderParams.CompareTex, Pass.Compose);
						FullScreenBlit(cmd, ShaderParams.CompareTex, renderTexture, Pass.CopyExact);
					}
				}
				else if (value3)
				{
					FullScreenBlit(cmd, computedGIRT, renderTexture, Pass.Compose);
					FullScreenBlit(cmd, renderTexture, passData.source, Pass.CopyExact);
				}
				else
				{
					FullScreenBlit(cmd, computedGIRT, passData.source, Pass.Compose);
				}
				switch (value2)
				{
				case RadiantGlobalIllumination.DebugView.DownscaledHalf:
					FullScreenBlit(cmd, ShaderParams.Downscaled1RT, source, Pass.CopyExact);
					break;
				case RadiantGlobalIllumination.DebugView.DownscaledQuarter:
					FullScreenBlit(cmd, num3, source, Pass.CopyExact);
					break;
				case RadiantGlobalIllumination.DebugView.UpscaleToHalf:
					FullScreenBlit(cmd, ShaderParams.Downscaled1RTA, source, Pass.CopyExact);
					break;
				case RadiantGlobalIllumination.DebugView.Raycast:
					FullScreenBlit(cmd, ShaderParams.ResolveRT, source, Pass.CopyExact);
					break;
				case RadiantGlobalIllumination.DebugView.ReflectiveShadowMap:
					if (flag2)
					{
						FullScreenBlit(cmd, source, Pass.RSM_Debug);
					}
					break;
				case RadiantGlobalIllumination.DebugView.TemporalAccumulationBuffer:
					if (usesReprojection)
					{
						FullScreenBlit(cmd, ShaderParams.TempAcum, source, Pass.CopyExact);
					}
					break;
				case RadiantGlobalIllumination.DebugView.FinalGI:
					FullScreenBlit(cmd, computedGIRT, source, Pass.FinalGIDebug);
					break;
				}
			}

			private static void GetTemporaryRT(CommandBuffer cmd, int nameID, ref RenderTextureDescriptor desc, FilterMode filterMode)
			{
				if (WrappersManagerImpl.IsPatched(3039))
				{
					WrappersManagerImpl.GetPatch(3039).__Gen_Wrap_969(cmd, nameID, ref desc, filterMode);
					return;
				}
				if (desc.width < 0)
				{
					desc.width = 1;
				}
				if (desc.height < 0)
				{
					desc.height = 1;
				}
				cmd.GetTemporaryRT(nameID, desc, filterMode);
				cmd.SetGlobalTexture(nameID, nameID);
			}

			[IDTag(0)]
			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier destination, Pass pass)
			{
				if (WrappersManagerImpl.IsPatched(3040))
				{
					WrappersManagerImpl.GetPatch(3040).__Gen_Wrap_970(cmd, destination, pass);
					return;
				}
				cmd.SetRenderTarget(destination, 0, CubemapFace.Unknown, -1);
				cmd.DrawMesh(fullscreenMesh, Matrix4x4.identity, mat, 0, (int)pass);
			}

			[IDTag(1)]
			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Pass pass)
			{
				if (WrappersManagerImpl.IsPatched(3054))
				{
					WrappersManagerImpl.GetPatch(3054).__Gen_Wrap_976(cmd, source, destination, pass);
					return;
				}
				cmd.SetRenderTarget(destination, 0, CubemapFace.Unknown, -1);
				cmd.SetGlobalTexture(ShaderParams.MainTex, source);
				cmd.DrawMesh(fullscreenMesh, Matrix4x4.identity, mat, 0, (int)pass);
			}

			private static float CalculateProbeWeight(Vector3 wpos, Vector3 probeBoxMin, Vector3 probeBoxMax, float blendDistance)
			{
				if (WrappersManagerImpl.IsPatched(3053))
				{
					return WrappersManagerImpl.GetPatch(3053).__Gen_Wrap_975(wpos, probeBoxMin, probeBoxMax, blendDistance);
				}
				Vector3 vector = Vector3.Min(wpos - probeBoxMin, probeBoxMax - wpos) / blendDistance;
				return Mathf.Clamp01(Mathf.Min(vector.x, Mathf.Min(vector.y, vector.z)));
			}

			private static bool SetupProbes(CommandBuffer cmd, out int numProbes)
			{
				if (WrappersManagerImpl.IsPatched(3050))
				{
					return WrappersManagerImpl.GetPatch(3050).__Gen_Wrap_675(cmd, out numProbes);
				}
				numProbes = PickNearProbes(out var probe, out var probe2);
				if (numProbes == 0)
				{
					return false;
				}
				if (!probe.bounds.Contains(camPos))
				{
					return false;
				}
				if (numProbes >= 2 && !probe2.bounds.Contains(camPos))
				{
					numProbes = 1;
				}
				float num = 0f;
				float num2 = 0f;
				if (numProbes >= 1)
				{
					Shader.SetGlobalTexture(ShaderParams.Probe1Cube, probe.texture);
					Shader.SetGlobalVector(ShaderParams.Probe1HDR, probe.textureHDRDecodeValues);
					Bounds bounds = probe.bounds;
					num = CalculateProbeWeight(camPos, bounds.min, bounds.max, probe.blendDistance);
				}
				if (numProbes >= 2)
				{
					Shader.SetGlobalTexture(ShaderParams.Probe2Cube, probe2.texture);
					Shader.SetGlobalVector(ShaderParams.Probe2HDR, probe.textureHDRDecodeValues);
					Bounds bounds2 = probe2.bounds;
					num2 = CalculateProbeWeight(camPos, bounds2.min, bounds2.max, probe2.blendDistance);
				}
				float value = radiant.probesIntensity.value;
				cmd.SetGlobalVector(ShaderParams.ProbeData, new Vector4(num * value, num2 * value, 0f, 0f));
				return true;
			}

			private static int PickNearProbes(out ReflectionProbe probe1, out ReflectionProbe probe2)
			{
				if (WrappersManagerImpl.IsPatched(3051))
				{
					return WrappersManagerImpl.GetPatch(3051).__Gen_Wrap_974(out probe1, out probe2);
				}
				int count = probes.Count;
				probe1 = (probe2 = null);
				switch (count)
				{
				case 0:
					return 0;
				case 1:
					probe1 = probes[0];
					return 1;
				default:
				{
					float num = float.MaxValue;
					float num2 = float.MaxValue;
					for (int i = 0; i < count; i++)
					{
						ReflectionProbe reflectionProbe = probes[i];
						float num3 = ComputeProbeValue(camPos, reflectionProbe);
						if (num3 < num2)
						{
							probe2 = reflectionProbe;
							num2 = num3;
							if (num2 < num)
							{
								num3 = num;
								reflectionProbe = probe1;
								probe1 = probe2;
								num = num2;
								probe2 = reflectionProbe;
								num2 = num3;
							}
						}
					}
					return 2;
				}
				}
			}

			private static float ComputeProbeValue(Vector3 camPos, ReflectionProbe probe)
			{
				if (WrappersManagerImpl.IsPatched(3052))
				{
					return WrappersManagerImpl.GetPatch(3052).__Gen_Wrap_973(camPos, probe);
				}
				float num = (probe.transform.position - camPos).sqrMagnitude * (float)(probe.importance + 1) * 1000f;
				if (!probe.bounds.Contains(camPos))
				{
					num += 100000f;
				}
				return num;
			}

			private static void SetupVolumeBounds(CommandBuffer cmd)
			{
				if (WrappersManagerImpl.IsPatched(3038))
				{
					WrappersManagerImpl.GetPatch(3038).__Gen_Wrap_1(cmd);
					return;
				}
				if (!radiant.limitToVolumeBounds.value)
				{
					cmd.SetGlobalVector(ShaderParams.BoundsXZ, unlimitedBounds);
					return;
				}
				if (volumes == null)
				{
					volumes = VolumeManager.instance.GetVolumes(-1);
				}
				int num = volumes.Length;
				for (int i = 0; i < num; i++)
				{
					Volume volume = volumes[i];
					if (volume == null)
					{
						continue;
					}
					List<Collider> colliders = volume.colliders;
					int count = colliders.Count;
					for (int j = 0; j < count; j++)
					{
						Collider collider = colliders[j];
						if (!(collider == null))
						{
							Bounds bounds = collider.bounds;
							if (collider.bounds.Contains(camPos) && volume.sharedProfile.Has<RadiantGlobalIllumination>())
							{
								cmd.SetGlobalVector(value: new Vector4(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z), nameID: ShaderParams.BoundsXZ);
								return;
							}
						}
					}
				}
			}

			private static bool SetupEmitters(Camera cam, List<RadiantVirtualEmitter> emitters)
			{
				if (WrappersManagerImpl.IsPatched(3045))
				{
					return WrappersManagerImpl.GetPatch(3045).__Gen_Wrap_129(cam, emitters);
				}
				if (emittersBoxMax == null || emittersBoxMax.Length != 32)
				{
					emittersBoxMax = new Vector4[32];
					emittersBoxMin = new Vector4[32];
					emittersColors = new Vector4[32];
					emittersPositions = new Vector4[32];
				}
				int num = 0;
				int num2 = Mathf.Min(150, emitters.Count);
				GeometryUtility.CalculateFrustumPlanes(cam, cameraPlanes);
				for (int i = 0; i < num2; i++)
				{
					RadiantVirtualEmitter radiantVirtualEmitter = emitters[i];
					if (radiantVirtualEmitter == null || !radiantVirtualEmitter.isActiveAndEnabled || radiantVirtualEmitter.intensity <= 0f || radiantVirtualEmitter.range <= 0f)
					{
						continue;
					}
					Bounds bounds = radiantVirtualEmitter.GetBounds();
					if (!GeometryUtility.TestPlanesAABB(cameraPlanes, bounds))
					{
						continue;
					}
					Vector4 gIColorAndRange = radiantVirtualEmitter.GetGIColorAndRange();
					if (radiantVirtualEmitter.fadeDistance > 0f)
					{
						float num3 = ComputeVolumeFade(bounds, radiantVirtualEmitter.fadeDistance);
						gIColorAndRange.x *= num3;
						gIColorAndRange.y *= num3;
						gIColorAndRange.z *= num3;
					}
					if (gIColorAndRange.x != 0f || gIColorAndRange.y != 0f || gIColorAndRange.z != 0f)
					{
						Vector3 position = radiantVirtualEmitter.transform.position;
						emittersPositions[num] = position;
						emittersColors[num] = gIColorAndRange;
						Vector3 min = bounds.min;
						Vector3 max = bounds.max;
						float b = gIColorAndRange.w * gIColorAndRange.w;
						float w = 1f / Mathf.Max(0.0001f, b);
						emittersBoxMin[num] = new Vector4(min.x, min.y, min.z, w);
						emittersBoxMax[num] = new Vector4(max.x, max.y, max.z, 0f);
						num++;
						if (num >= 32)
						{
							break;
						}
					}
				}
				if (num == 0)
				{
					return false;
				}
				Shader.SetGlobalVectorArray(ShaderParams.EmittersPositions, emittersPositions);
				Shader.SetGlobalVectorArray(ShaderParams.EmittersBoxMin, emittersBoxMin);
				Shader.SetGlobalVectorArray(ShaderParams.EmittersBoxMax, emittersBoxMax);
				Shader.SetGlobalVectorArray(ShaderParams.EmittersColors, emittersColors);
				Shader.SetGlobalInt(ShaderParams.EmittersCount, num);
				return true;
			}

			private static void SortEmitters()
			{
				if (WrappersManagerImpl.IsPatched(3041))
				{
					WrappersManagerImpl.GetPatch(3041).__Gen_Wrap_262();
					return;
				}
				emitters.Sort((RadiantVirtualEmitter p1, RadiantVirtualEmitter p2) => emittersSortFunction(p1, p2));
			}

			private static int EmittersDistanceComparer(RadiantVirtualEmitter p1, RadiantVirtualEmitter p2)
			{
				if (WrappersManagerImpl.IsPatched(3055))
				{
					return WrappersManagerImpl.GetPatch(3055).__Gen_Wrap_151(p1, p2);
				}
				Vector3 position = p1.transform.position;
				Vector3 position2 = p2.transform.position;
				float num = (position - camPos).sqrMagnitude;
				float num2 = (position2 - camPos).sqrMagnitude;
				Bounds bounds = p1.GetBounds();
				Bounds bounds2 = p2.GetBounds();
				if (!bounds.Contains(camPos))
				{
					num += 100000f;
				}
				if (!bounds2.Contains(camPos))
				{
					num2 += 100000f;
				}
				if (num < num2)
				{
					return -1;
				}
				if (num > num2)
				{
					return 1;
				}
				return 0;
			}

			private static float ComputeVolumeFade(Bounds emitterBounds, float fadeDistance)
			{
				if (WrappersManagerImpl.IsPatched(3049))
				{
					return WrappersManagerImpl.GetPatch(3049).__Gen_Wrap_972(emitterBounds, fadeDistance);
				}
				Vector3 vector = emitterBounds.center - camPos;
				vector.x = ((vector.x < 0f) ? (0f - vector.x) : vector.x);
				vector.y = ((vector.y < 0f) ? (0f - vector.y) : vector.y);
				vector.z = ((vector.z < 0f) ? (0f - vector.z) : vector.z);
				Vector3 extents = emitterBounds.extents;
				Vector3 vector2 = vector - extents;
				float num = ((vector2.x > vector2.y) ? vector2.x : vector2.y);
				num = ((num > vector2.z) ? num : vector2.z);
				fadeDistance += 0.0001f;
				return 1f - Mathf.Clamp01(num / fadeDistance);
			}

			public void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(3021))
				{
					WrappersManagerImpl.GetPatch(3021).__Gen_Wrap_1(this);
					return;
				}
				CoreUtils.Destroy(mat);
				if (prevs == null)
				{
					return;
				}
				foreach (PerCameraData value in prevs.Values)
				{
					if (value.rtAcum != null)
					{
						value.rtAcum.Release();
						UnityEngine.Object.DestroyImmediate(value.rtAcum);
					}
					if (value.rtBounce != null)
					{
						value.rtBounce.Release();
						UnityEngine.Object.DestroyImmediate(value.rtBounce);
					}
				}
				prevs.Clear();
			}

			public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
			{
				base.Configure(P0, P1);
			}
		}

		private class RadiantComparePass : ScriptableRenderPass
		{
			private class PassData
			{
				public CommandBuffer cmd;

				public RTHandle source;

				public RTHandle sourceDepth;
			}

			private const string RGI_CBUF_NAME = "RadiantGICompare";

			private static Material mat;

			private static RadiantGlobalIllumination radiant;

			private ScriptableRenderer renderer;

			private static RadiantRenderFeature settings;

			private readonly PassData passData = new PassData();

			public bool Setup(ScriptableRenderer renderer, RenderPassEvent passEvent, RadiantRenderFeature settings)
			{
				if (WrappersManagerImpl.IsPatched(3031))
				{
					return WrappersManagerImpl.GetPatch(3031).__Gen_Wrap_968(this, renderer, passEvent, settings);
				}
				radiant = VolumeManager.instance.stack.GetComponent<RadiantGlobalIllumination>();
				if (radiant == null || !radiant.IsActive() || radiant.debugView.value != RadiantGlobalIllumination.DebugView.None)
				{
					return false;
				}
				if (!radiant.compareMode.value)
				{
					return false;
				}
				renderPassEvent = passEvent;
				RadiantComparePass.settings = settings;
				this.renderer = renderer;
				if (mat == null)
				{
					mat = CoreUtils.CreateEngineMaterial(Shader.Find("Hidden/Kronnect/RadiantGI_URP"));
				}
				return true;
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(3056))
				{
					WrappersManagerImpl.GetPatch(3056).__Gen_Wrap_33(this, context, ref renderingData);
					return;
				}
				CommandBuffer commandBuffer = CommandBufferPool.Get("RadiantGICompare");
				commandBuffer.Clear();
				passData.source = renderer.cameraColorTargetHandle;
				passData.sourceDepth = renderer.cameraDepthTargetHandle;
				passData.cmd = commandBuffer;
				ExecutePass(passData);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}

			private static void ExecutePass(PassData passData)
			{
				if (WrappersManagerImpl.IsPatched(3057))
				{
					WrappersManagerImpl.GetPatch(3057).__Gen_Wrap_1(passData);
					return;
				}
				mat.DisableKeyword("_FORWARD_AND_DEFERRED");
				mat.DisableKeyword("_FORWARD");
				if (settings.renderingPath == RenderingPath.Both)
				{
					mat.EnableKeyword("_FORWARD_AND_DEFERRED");
				}
				else if (settings.renderingPath == RenderingPath.Forward)
				{
					mat.EnableKeyword("_FORWARD");
				}
				if (radiant.virtualEmitters.value)
				{
					mat.EnableKeyword("_VIRTUAL_EMITTERS");
				}
				else
				{
					mat.DisableKeyword("_VIRTUAL_EMITTERS");
				}
				if (radiant.nearFieldObscurance.value > 0f)
				{
					mat.EnableKeyword("_USES_NEAR_FIELD_OBSCURANCE");
				}
				else
				{
					mat.DisableKeyword("_USES_NEAR_FIELD_OBSCURANCE");
				}
				float f = (radiant.compareSameSide.value ? (MathF.PI / 2f) : radiant.compareLineAngle.value);
				mat.SetVector(ShaderParams.CompareParams, new Vector4(Mathf.Cos(f), Mathf.Sin(f), radiant.compareSameSide.value ? radiant.comparePanning.value : (-10f), radiant.compareLineWidth.value));
				mat.SetInt(ShaderParams.StencilValue, radiant.stencilValue.value);
				mat.SetInt(ShaderParams.StencilCompareFunction, (int)(radiant.stencilCheck.value ? radiant.stencilCompareFunction.value : CompareFunction.Always));
				CommandBuffer cmd = passData.cmd;
				FullScreenBlit(cmd, passData.source, ShaderParams.InputRT, Pass.CopyExact);
				FullScreenBlit(cmd, RadiantPass.computedGIRT, ShaderParams.CompareTex, Pass.Compose);
				FullScreenBlit(cmd, ShaderParams.InputRT, passData.source, Pass.Compare);
			}

			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Pass pass)
			{
				if (WrappersManagerImpl.IsPatched(3058))
				{
					WrappersManagerImpl.GetPatch(3058).__Gen_Wrap_976(cmd, source, destination, pass);
					return;
				}
				cmd.SetRenderTarget(destination, 0, CubemapFace.Unknown, -1);
				cmd.SetGlobalTexture(ShaderParams.MainTex, source);
				cmd.DrawMesh(fullscreenMesh, Matrix4x4.identity, mat, 0, (int)pass);
			}

			public void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(3022))
				{
					WrappersManagerImpl.GetPatch(3022).__Gen_Wrap_1(this);
				}
				else
				{
					CoreUtils.Destroy(mat);
				}
			}
		}

		private class RadiantOrganicLightPass : ScriptableRenderPass
		{
			private enum Pass
			{
				OrganicLight
			}

			private const string m_strProfilerTag = "Radiant GI Organic Light";

			private static Material mat;

			private DeferredLights m_DeferredLights;

			private Texture2D noiseTex;

			private Vector3 offset;

			public bool Setup(RadiantGlobalIllumination radiant, ScriptableRenderer renderer, bool isSceneView)
			{
				if (WrappersManagerImpl.IsPatched(3029))
				{
					return WrappersManagerImpl.GetPatch(3029).__Gen_Wrap_966(this, radiant, renderer, isSceneView);
				}
				if (radiant == null || radiant.organicLight.value <= 0f)
				{
					return false;
				}
				DeferredLights deferredLights = ((UniversalRenderer)renderer).deferredLights;
				if (deferredLights == null)
				{
					return false;
				}
				renderPassEvent = RenderPassEvent.AfterRenderingGbuffer;
				m_DeferredLights = deferredLights;
				if (mat == null)
				{
					mat = CoreUtils.CreateEngineMaterial(Shader.Find("Hidden/Kronnect/RadiantGIOrganicLight"));
				}
				if (noiseTex == null)
				{
					noiseTex = Resources.Load<Texture2D>("RadiantGI/NoiseTex");
				}
				mat.SetTexture(ShaderParams.NoiseTex, noiseTex);
				mat.SetVector(ShaderParams.OrganicLightData, new Vector4(1.001f - radiant.organicLightSpread.value, radiant.organicLight.value, radiant.organicLightThreshold.value, radiant.organicLightNormalsInfluence.value));
				mat.SetColor(ShaderParams.OrganicLightTint, radiant.organicLightTintColor.value);
				offset += radiant.organicLightAnimationSpeed.value * Time.deltaTime;
				offset.x %= 10000f;
				offset.y %= 10000f;
				offset.z %= 10000f;
				mat.SetVector(ShaderParams.OrganicLightOffset, offset);
				if (radiant.organicLightDistanceScaling.value)
				{
					mat.EnableKeyword("_DISTANCE_BLENDING");
				}
				else
				{
					mat.DisableKeyword("_DISTANCE_BLENDING");
				}
				return true;
			}

			private RTHandle GetAlbedoFromGbuffer()
			{
				if (WrappersManagerImpl.IsPatched(3059))
				{
					return WrappersManagerImpl.GetPatch(3059).__Gen_Wrap_31(this);
				}
				return m_DeferredLights.GbufferAttachments[m_DeferredLights.GBufferAlbedoIndex];
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				if (WrappersManagerImpl.IsPatched(3060))
				{
					WrappersManagerImpl.GetPatch(3060).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
					return;
				}
				RTHandle albedoFromGbuffer = GetAlbedoFromGbuffer();
				ConfigureTarget(albedoFromGbuffer, m_DeferredLights.DepthAttachmentHandle);
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(3061))
				{
					WrappersManagerImpl.GetPatch(3061).__Gen_Wrap_33(this, context, ref renderingData);
					return;
				}
				CommandBuffer commandBuffer = CommandBufferPool.Get("Radiant GI Organic Light");
				commandBuffer.DrawMesh(fullscreenMesh, Matrix4x4.identity, mat, 0, 0);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}

			public void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(3023))
				{
					WrappersManagerImpl.GetPatch(3023).__Gen_Wrap_1(this);
				}
				else
				{
					CoreUtils.Destroy(mat);
				}
			}

			public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
			{
				base.Configure(P0, P1);
			}
		}

		private class RadiantRestoreRenderSettingsPass : ScriptableRenderPass
		{
			private const string m_strProfilerTag = "Radiant GI Restore Settings";

			private static void RestoreSettings()
			{
				if (WrappersManagerImpl.IsPatched(3025))
				{
					WrappersManagerImpl.GetPatch(3025).__Gen_Wrap_262();
				}
				else if (ambientLightData.settingsStored)
				{
					ambientLightData.settingsStored = false;
					RenderSettings.ambientSkyColor = ambientLightData.ambientSkyColor;
					RenderSettings.ambientEquatorColor = ambientLightData.ambientEquatorColor;
					RenderSettings.ambientGroundColor = ambientLightData.ambientGroundColor;
					RenderSettings.ambientLight = ambientLightData.ambientLight;
					RenderSettings.ambientIntensity = ambientLightData.ambientIntensity;
				}
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(3062))
				{
					WrappersManagerImpl.GetPatch(3062).__Gen_Wrap_33(this, context, ref renderingData);
				}
				else
				{
					RestoreSettings();
				}
			}

			public void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(3024))
				{
					WrappersManagerImpl.GetPatch(3024).__Gen_Wrap_1(this);
				}
				else
				{
					RestoreSettings();
				}
			}
		}

		private struct AmbientLightData
		{
			public bool settingsStored;

			public Color ambientSkyColor;

			public Color ambientEquatorColor;

			public Color ambientGroundColor;

			public Color ambientLight;

			public float ambientIntensity;
		}

		private static readonly List<ReflectionProbe> probes = new List<ReflectionProbe>();

		private static readonly List<RadiantVirtualEmitter> emitters = new List<RadiantVirtualEmitter>();

		private static bool emittersForceRefresh;

		private static UnityEngine.Mesh _fullScreenMesh;

		[Tooltip("Select the rendering mode according to the URP asset")]
		public RenderingPath renderingPath = RenderingPath.Deferred;

		[Tooltip("Allows Radiant to be executed even if camera has Post Processing option disabled")]
		public bool ignorePostProcessingOption = true;

		[Tooltip("Enable this option to skip rendering GI on overlay cameras")]
		public bool ignoreOverlayCameras = true;

		[Tooltip("Which cameras can use Radiant Global Illumination")]
		public LayerMask camerasLayerMask = -1;

		private RadiantPass radiantPass;

		private RadiantComparePass comparePass;

		private RadiantOrganicLightPass organicLightPass;

		private RadiantRestoreRenderSettingsPass restoreRenderSettingsPass;

		private static AmbientLightData ambientLightData;

		public static bool needRTRefresh;

		public static bool isRenderingInDeferred;

		private static UnityEngine.Mesh fullscreenMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(3019))
				{
					return WrappersManagerImpl.GetPatch(3019).__Gen_Wrap_32();
				}
				if (_fullScreenMesh != null)
				{
					return _fullScreenMesh;
				}
				float y = 1f;
				float y2 = 0f;
				_fullScreenMesh = new UnityEngine.Mesh();
				_fullScreenMesh.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(1f, 1f, 0f)
				});
				_fullScreenMesh.SetUVs(0, new List<Vector2>
				{
					new Vector2(0f, y2),
					new Vector2(0f, y),
					new Vector2(1f, y2),
					new Vector2(1f, y)
				});
				_fullScreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
				_fullScreenMesh.UploadMeshData(markNoLongerReadable: true);
				return _fullScreenMesh;
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(3020))
			{
				WrappersManagerImpl.GetPatch(3020).__Gen_Wrap_1(this);
				return;
			}
			if (radiantPass != null)
			{
				radiantPass.Cleanup();
			}
			if (comparePass != null)
			{
				comparePass.Cleanup();
			}
			if (organicLightPass != null)
			{
				organicLightPass.Cleanup();
			}
			if (restoreRenderSettingsPass != null)
			{
				restoreRenderSettingsPass.Cleanup();
			}
		}

		public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(3026))
			{
				WrappersManagerImpl.GetPatch(3026).__Gen_Wrap_539(this, renderer, ref cameraData);
				return;
			}
			RadiantGlobalIllumination component = VolumeManager.instance.stack.GetComponent<RadiantGlobalIllumination>();
			if (component == null || component.indirectIntensity.value <= 0f)
			{
				return;
			}
			float value = component.unityAmbientIntensity.value;
			if (!(value >= 1f))
			{
				if (!ambientLightData.settingsStored)
				{
					ambientLightData.settingsStored = true;
					ambientLightData.ambientSkyColor = RenderSettings.ambientSkyColor;
					ambientLightData.ambientEquatorColor = RenderSettings.ambientEquatorColor;
					ambientLightData.ambientGroundColor = RenderSettings.ambientGroundColor;
					ambientLightData.ambientLight = RenderSettings.ambientLight;
					ambientLightData.ambientIntensity = RenderSettings.ambientIntensity;
				}
				RenderSettings.ambientSkyColor = ambientLightData.ambientSkyColor * value;
				RenderSettings.ambientEquatorColor = ambientLightData.ambientEquatorColor * value;
				RenderSettings.ambientGroundColor = ambientLightData.ambientGroundColor * value;
				RenderSettings.ambientLight = ambientLightData.ambientLight * value;
				RenderSettings.ambientIntensity = ambientLightData.ambientIntensity * value;
			}
		}

		public override void Create()
		{
			if (WrappersManagerImpl.IsPatched(3027))
			{
				WrappersManagerImpl.GetPatch(3027).__Gen_Wrap_1(this);
				return;
			}
			radiantPass = new RadiantPass();
			comparePass = new RadiantComparePass();
			organicLightPass = new RadiantOrganicLightPass();
			restoreRenderSettingsPass = new RadiantRestoreRenderSettingsPass();
			restoreRenderSettingsPass.renderPassEvent = RenderPassEvent.AfterRendering;
			emittersForceRefresh = true;
			ambientLightData.settingsStored = false;
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(3028))
			{
				WrappersManagerImpl.GetPatch(3028).__Gen_Wrap_29(this, renderer, ref renderingData);
				return;
			}
			renderer.EnqueuePass(restoreRenderSettingsPass);
			if (!renderingData.cameraData.postProcessEnabled && !ignorePostProcessingOption)
			{
				return;
			}
			Camera camera = renderingData.cameraData.camera;
			bool flag = camera.cameraType == CameraType.SceneView;
			if (camera.cameraType != CameraType.Game && !flag)
			{
				return;
			}
			CameraRenderType renderType = renderingData.cameraData.renderType;
			if ((ignoreOverlayCameras && renderType == CameraRenderType.Overlay) || ((int)camerasLayerMask & (1 << camera.gameObject.layer)) == 0)
			{
				return;
			}
			RadiantGlobalIllumination component = VolumeManager.instance.stack.GetComponent<RadiantGlobalIllumination>();
			if (organicLightPass.Setup(component, renderer, flag))
			{
				renderer.EnqueuePass(organicLightPass);
			}
			if (radiantPass.Setup(component, renderer, this, flag))
			{
				renderer.EnqueuePass(radiantPass);
				if (!flag && comparePass.Setup(renderer, radiantPass.renderPassEvent, this))
				{
					renderer.EnqueuePass(comparePass);
				}
			}
		}

		public static void RegisterReflectionProbe(ReflectionProbe probe)
		{
			if (WrappersManagerImpl.IsPatched(3016))
			{
				WrappersManagerImpl.GetPatch(3016).__Gen_Wrap_1(probe);
			}
			else if (!(probe == null) && !probes.Contains(probe))
			{
				probes.Add(probe);
			}
		}

		public static void UnregisterReflectionProbe(ReflectionProbe probe)
		{
			if (WrappersManagerImpl.IsPatched(3018))
			{
				WrappersManagerImpl.GetPatch(3018).__Gen_Wrap_1(probe);
			}
			else if (!(probe == null) && probes.Contains(probe))
			{
				probes.Remove(probe);
			}
		}

		public static void RegisterVirtualEmitter(RadiantVirtualEmitter emitter)
		{
			if (WrappersManagerImpl.IsPatched(3032))
			{
				WrappersManagerImpl.GetPatch(3032).__Gen_Wrap_1(emitter);
			}
			else if (!(emitter == null) && !emitters.Contains(emitter))
			{
				emitters.Add(emitter);
				emittersForceRefresh = true;
			}
		}

		public static void UnregisterVirtualEmitter(RadiantVirtualEmitter emitter)
		{
			if (WrappersManagerImpl.IsPatched(3033))
			{
				WrappersManagerImpl.GetPatch(3033).__Gen_Wrap_1(emitter);
			}
			else if (!(emitter == null) && emitters.Contains(emitter))
			{
				emitters.Remove(emitter);
				emittersForceRefresh = true;
			}
		}

		public void <>iFixBaseProxy_OnCameraPreCull(ScriptableRenderer P0, ref CameraData P1)
		{
			base.OnCameraPreCull(P0, in P1);
		}
	}
}

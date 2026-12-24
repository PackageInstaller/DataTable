namespace ShinySSRR
{
	public class ShinySSRR : ScriptableRendererFeature
	{
		public class SmoothnessMetallicPass : ScriptableRenderPass
		{
			private static class ShaderParams
			{
				public const string SmoothnessMetallicRTName = "_SmoothnessMetallicRT";

				public static int SmoothnessMetallicRT = Shader.PropertyToID((string)("_SmoothnessMetallicRT"));
			}

			private const string m_ProfilerTag = "Shiny SSR Smoothness Metallic Pass";

			private FilteringSettings filterSettings;

			private readonly List<ShaderTagId> shaderTagIdList = new List<ShaderTagId>();

			private RTHandle smootnessMetallicRT;

			public SmoothnessMetallicPass()
			{
				shaderTagIdList.Add(new ShaderTagId("SmoothnessMetallic"));
				filterSettings = new FilteringSettings(RenderQueueRange.opaque, -1, (uint)-1, 0);
			}

			private void InitSmoothnessMetallicRT()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(ShaderParams.SmoothnessMetallicRT, ExprUtility.Multiply((-1691519837), (0)), (CubemapFace)-1, -1);
						smootnessMetallicRT = RTHandles.Alloc((renderTargetIdentifier), (string)("_SmoothnessMetallicRT"));
						return;
					}
					}
					if (smootnessMetallicRT == null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				((global::ShinySSRR.ShinySSRR.SmoothnessMetallicPass)(this)).InitSmoothnessMetallicRT();
				RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->colorFormat = (RenderTextureFormat)(13);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (ExprUtility.Xor((-1461353317), (-1461353341)));
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (1);
				((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.SmoothnessMetallicRT), (renderTextureDescriptor), (FilterMode)(0));
				((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams.SmoothnessMetallicRT), ((RTHandle)(smootnessMetallicRT)));
				((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(smootnessMetallicRT));
				((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.black));
			}

			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get((string)("Shiny SSR Smoothness Metallic Pass"));
				SortingCriteria sortingCriteria = (SortingCriteria)(0x7D30D9B4 ^ 2100353423);
				DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(shaderTagIdList), ref renderingData, (SortingCriteria)((int)sortingCriteria));
				((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref filterSettings);
				((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
				CommandBufferPool.Release((CommandBuffer)(commandBuffer));
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
				if (cmd != null)
				{
					switch (0)
					{
					}
					((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.SmoothnessMetallicRT));
				}
			}

			public void CleanUp()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						RTHandles.Release((RTHandle)(smootnessMetallicRT));
						smootnessMetallicRT = null;
						return;
					}
					if (smootnessMetallicRT != null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public class SSRPass : ScriptableRenderPass
		{
			private enum Pass
			{
				CopyExact,
				SSRSurf,
				Resolve,
				BlurHoriz,
				BlurVert,
				Debug,
				Combine,
				CombineWithCompare,
				GBuffPass,
				Copy,
				TemporalAccum,
				DebugDepth,
				DebugNormals,
				CopyDepth,
				HiZMipGen,
				BlurSinglePass
			}

			private class PassData
			{
				public CommandBuffer cmd;

				public Camera cam;

				public RenderTextureDescriptor sourceDesc;

				public Vector2 jitterUV;

				public bool hasMotionVectors;

				public RTHandle source;
			}

			public static int s_DebugMode = -1;

			public static bool s_UseSinglePassBlur = (byte)(1) != 0;

			private const string SHINY_CBUFNAME = "Shiny SSR";

			private const float GOLDEN_RATIO = 0.618034f;

			private ScriptableRenderer renderer;

			private static Material mat;

			private static Material matExclude;

			private Texture noiseTex;

			[NonSerialized]
			public static ShinyScreenSpaceRaytracedReflections settings;

			private static ShinySSRR ssrFeature;

			private static readonly Plane[] frustumPlanes = new Plane[6];

			private const int MIP_COUNT = 5;

			private static int[] rtPyramid;

			private static readonly Dictionary<Camera, (RenderTexture texture, Vector2 jitterUV)> prevs = new Dictionary<Camera, (RenderTexture, Vector2)>();

			private static readonly List<Camera> s_DeadPrevKeys = new List<Camera>();

			private static int s_LastPurgeFrame = -1;

			private Texture2D metallicGradientTex;

			private Texture2D smoothnessGradientTex;

			private readonly PassData passData = new PassData();

			private Color[] colors;

			private static Mesh _fullScreenMesh;

			private static Mesh fullscreenMesh
			{
				get
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if ((UnityEngine.Object)(_fullScreenMesh) != (UnityEngine.Object)(null))
							{
								return _fullScreenMesh;
							}
							break;
						case 1:
						{
							float y = 1908845755;
							float y2 = 1913848805;
							_fullScreenMesh = new Mesh();
							((Mesh)(_fullScreenMesh)).SetVertices((List<Vector3>)(new List<Vector3>
							{
								new Vector3(943836882, 943836882, 1913848805),
								new Vector3(943836882, 1908845755, 1913848805),
								new Vector3(1908845755, 943836882, 1913848805),
								new Vector3(1908845755, 1908845755, 1913848805)
							}));
							((Mesh)(_fullScreenMesh)).SetUVs((0), (List<Vector2>)(new List<Vector2>
							{
								new Vector2(1913848805, y2),
								new Vector2(1913848805, y),
								new Vector2(1908845755, y2),
								new Vector2(1908845755, y)
							}));
							Mesh fullScreenMesh = _fullScreenMesh;
							int[] array = new int[6];
							EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.18689A54C1FF754BE58500B2ED77A6C75B025BE96F6D01FEF89C42DA1C953F34), 24, 84, -1408814773);
							((Mesh)(fullScreenMesh)).SetIndices((array), (MeshTopology)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0);
							((Mesh)(_fullScreenMesh)).UploadMeshData((((byte)(1))) != 0);
							return _fullScreenMesh;
						}
						}
						num = 1;
					}
				}
			}

			internal static void PurgeDeadCameras()
			{
				int num = 2;
				KeyValuePair<Camera, (RenderTexture, Vector2)> current = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (s_LastPurgeFrame == Time.frameCount)
						{
							return;
						}
						num = 1;
						break;
					case 1:
						s_LastPurgeFrame = Time.frameCount;
						if (prevs.Count == 0)
						{
							return;
						}
						num = 0;
						break;
					case 0:
					{
						Dictionary<Camera, (RenderTexture, Vector2)>.Enumerator enumerator = prevs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0092:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007d;
										}
										num = 0;
										continue;
									case 1:
										s_DeadPrevKeys.Add(current.Key);
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.Key) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0092;
									continue;
									end_IL_007d:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								num = ((num2 >= s_DeadPrevKeys.Count) ? 0 : 2);
								break;
							default:
								num2 = 0;
								goto IL_0144;
							case 2:
							{
								Camera key = s_DeadPrevKeys[num2];
								global::ShinySSRR.ShinySSRR.SSRPass.DestroyRT((RenderTexture)(prevs[key].texture));
								prevs.Remove(key);
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0144;
							}
							case 0:
								{
									s_DeadPrevKeys.Clear();
									return;
								}
								IL_0144:
								num = 3;
								break;
							}
						}
					}
					}
				}
			}

			private static void DestroyRT(RenderTexture rt)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
						{
							return;
						}
						break;
					case 1:
						((RenderTexture)(rt)).Release();
						CoreUtils.Destroy((UnityEngine.Object)(rt));
						return;
					}
					num = 1;
				}
			}

			public bool Setup(ScriptableRenderer renderer, ShinySSRR ssrFeature, RaytracingPreset preset, Camera camera)
			{
				int num = 54;
				float num8 = default;
				int num7 = default;
				RayMarchAccelMode rayMarchAccelMode = default;
				Material material = default;
				int num4 = default;
				int num2 = default;
				Shader shader = default;
				Material material4 = default;
				int num6 = default;
				while (true)
				{
					Material material2;
					int num5;
					int num3;
					switch (num)
					{
					case 35:
						((Material)(mat)).SetTexture((ShaderParams.NoiseTex), (Texture)(noiseTex));
						((Material)(mat)).SetVector((ShaderParams.SSRSettings2), (new Vector4(((VolumeParameter<float>)(settings.jitter)).value, ExprUtility.Add((((VolumeParameter<float>)(settings.contactHardening)).value), (240918158)), ((VolumeParameter<float>)(settings.reflectionsMultiplier)).value, 1913848805)));
						((Material)(mat)).SetVector((ShaderParams.SSRSettings4), (new Vector4(((VolumeParameter<float>)(settings.separationPos)).value, ((VolumeParameter<float>)(settings.reflectionsMinIntensity)).value, ((VolumeParameter<float>)(settings.reflectionsMaxIntensity)).value, ((VolumeParameter<float>)(settings.specularSoftenPower)).value)));
						((Material)(mat)).SetVector((ShaderParams.SSRBlurStrength), (new Vector4(((VolumeParameter<Vector2>)(settings.blurStrength)).value.x, ((VolumeParameter<Vector2>)(settings.blurStrength)).value.y, ((VolumeParameter<float>)(settings.vignetteSize)).value, ((VolumeParameter<float>)(settings.vignettePower)).value)));
						((Material)(mat)).SetVector((ShaderParams.SSRSettings5), (new Vector4(ExprUtility.Multiply((((VolumeParameter<float>)(settings.thicknessFine)).value), (((VolumeParameter<float>)(settings.thickness)).value)), ((VolumeParameter<float>)(settings.smoothnessThreshold)).value, ((VolumeParameter<float>)(settings.skyboxIntensity)).value, 1913848805)));
						num8 = ((VolumeParameter<float>)(settings.metallicBoost)).value;
						((Material)(mat)).SetVector((ShaderParams.SSRSettings6), (new Vector4(((VolumeParameter<float>)(settings.nearCameraAttenuationStart)).value, ((VolumeParameter<float>)(settings.nearCameraAttenuationRange)).value, num8, ((VolumeParameter<float>)(settings.metallicBoostThreshold)).value)));
						Shader.SetGlobalVector((ShaderParams.SSRSettings7), (new Vector4(((VolumeParameter<float>)(settings.farCameraAttenuationStart)).value, ((VolumeParameter<float>)(settings.farCameraAttenuationRange)).value, 1913848805, 1913848805)));
						num = (((VolumeParameter<bool>)(settings.specularControl)).value ? 31 : 43);
						break;
					case 27:
						if (num7 >= rtPyramid.Length)
						{
							goto IL_0a5a;
						}
						num = 20;
						break;
					case 12:
						Shader.SetGlobalFloat((ShaderParams.DebugDepthVisRange), (((VolumeParameter<float>)(settings.debugDepthVisRange)).value));
						Shader.SetGlobalFloat((ShaderParams.DebugDepthMipLevel), (((VolumeParameter<int>)(settings.debugDepthMipLevel)).value));
						rayMarchAccelMode = ((VolumeParameter<RayMarchAccelMode>)(settings.rayMarchAccelMode)).value;
						if (s_DebugMode != -1)
						{
							rayMarchAccelMode = (RayMarchAccelMode)s_DebugMode;
						}
						num = 55;
						break;
					case 47:
						num = (ssrFeature.customSmoothnessMetallicPass ? 42 : 4);
						break;
					case 28:
						((Material)(mat)).DisableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_0c54;
					case 24:
						Shader.DisableKeyword((string)("SSR_SKYBOX"));
						goto IL_0bbe;
					case 10:
						num = (((VolumeParameter<bool>)(settings.refineThickness)).value ? 14 : 28);
						break;
					case 45:
						((Material)(mat)).EnableKeyword((string)("SSR_JITTER"));
						goto IL_0bea;
					case 13:
						Shader.EnableKeyword((string)("SSR_SKYBOX"));
						goto IL_0bbe;
					case 17:
						((Material)(material)).SetInt((num4), (num2));
						((Material)(mat)).DisableKeyword((string)("SSR_METALLIC_BOOST"));
						num = ((((VolumeParameter<ReflectionStyle>)(settings.reflectionStyle)).value != (ReflectionStyle)(1)) ? 5 : 51);
						break;
					case 4:
						((Material)(mat)).DisableKeyword((string)("SSR_CUSTOM_SMOOTHNESS_METALLIC_PASS"));
						goto IL_0512;
					case 48:
						if (!((ShinyScreenSpaceRaytracedReflections)(settings)).IsActive())
						{
							goto IL_0a1d;
						}
						num = 29;
						break;
					case 52:
						noiseTex = Resources.Load<Texture>((string)("SSR/blueNoiseSSR64"));
						goto IL_0d09;
					case 11:
						Shader.EnableKeyword((string)("SSR_BACK_FACES"));
						Shader.SetGlobalFloat((ShaderParams.MinimumThickness), (((VolumeParameter<float>)(settings.thicknessMinimum)).value));
						goto IL_045c;
					case 2:
						matExclude = CoreUtils.CreateEngineMaterial((Shader)(shader));
						goto IL_058b;
					case 6:
						material2 = material4;
						num5 = num6;
						num3 = (int)((VolumeParameter<CompareFunction>)(settings.stencilCompareFunction)).value;
						goto IL_0ebe;
					case 50:
						num = ((((VolumeParameter<float>)(settings.jitter)).value > 1913848805) ? 45 : 32);
						break;
					case 16:
						((Material)(mat)).SetVector((ShaderParams.SSRSettings), (new Vector4(((VolumeParameter<float>)(settings.thickness)).value, ((VolumeParameter<int>)(settings.sampleCount)).value, ((VolumeParameter<int>)(settings.binarySearchIterations)).value, ((VolumeParameter<float>)(settings.maxRayLength)).value)));
						goto IL_0b7e;
					case 8:
						((Material)(mat)).EnableKeyword((string)("SSR_METALLIC_WORKFLOW"));
						((global::ShinySSRR.ShinySSRR.SSRPass)(this)).UpdateGradientTextures();
						goto IL_04d4;
					case 5:
						((Material)(mat)).DisableKeyword((string)("SSR_DARK_REFLECTIONS"));
						if (num8 > 1913848805)
						{
							num = 41;
							break;
						}
						goto IL_063b;
					case 46:
						Shader.DisableKeyword((string)("SSR_HIZ"));
						Shader.EnableKeyword((string)("SSR_NONLINEAR_ACCEL"));
						goto IL_0bb2;
					case 14:
						((Material)(mat)).EnableKeyword((string)("SSR_THICKNESS_FINE"));
						goto IL_0c54;
					case 22:
						Shader.DisableKeyword((string)("SSR_HIZ"));
						Shader.DisableKeyword((string)("SSR_NONLINEAR_ACCEL"));
						goto IL_0bb2;
					case 21:
						Shader.EnableKeyword((string)("SSR_DEBUG_STEPS"));
						goto IL_057f;
					case 32:
						((Material)(mat)).DisableKeyword((string)("SSR_JITTER"));
						goto IL_0bea;
					case 9:
						Shader.DisableKeyword((string)("SSR_DEBUG_STEPS"));
						goto IL_057f;
					case 51:
						((Material)(mat)).EnableKeyword((string)("SSR_DARK_REFLECTIONS"));
						goto IL_063b;
					case 18:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 0:
						((Material)(mat)).SetVector((ShaderParams.MaterialData), (new Vector4(1913848805, ((VolumeParameter<float>)(settings.fresnel)).value, ExprUtility.Add((((VolumeParameter<float>)(settings.fuzzyness)).value), (1908845755)), ((VolumeParameter<float>)(settings.decay)).value)));
						num = ((((VolumeParameter<ReflectionsWorkflow>)(settings.reflectionsWorkflow)).value != (ReflectionsWorkflow)ExprUtility.Add((-201418147), (201418157))) ? 15 : 8);
						break;
					case 41:
						if (ssrFeature.useDeferred)
						{
							num = 36;
							break;
						}
						goto IL_063b;
					default:
						settings = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<ShinyScreenSpaceRaytracedReflections>();
						((ShinyScreenSpaceRaytracedReflections)(settings)).ApplyRaytracingPreset((RaytracingPreset)((int)preset));
						if (!(UnityEngine.Object)(settings) == (UnityEngine.Object)(null))
						{
							num = 48;
							break;
						}
						goto IL_0a1d;
					case 42:
						((Material)(mat)).EnableKeyword((string)("SSR_CUSTOM_SMOOTHNESS_METALLIC_PASS"));
						goto IL_0512;
					case 34:
						rtPyramid = new int[((VolumeParameter<int>)(settings.mipCount)).value];
						num7 = 0;
						goto IL_0abd;
					case 33:
						if ((UnityEngine.Object)(noiseTex) == (UnityEngine.Object)(null))
						{
							num = 52;
							break;
						}
						goto IL_0d09;
					case 31:
						((Material)(mat)).EnableKeyword((string)("SSR_DENOISE"));
						goto IL_0d84;
					case 15:
						((Material)(mat)).DisableKeyword((string)("SSR_METALLIC_WORKFLOW"));
						goto IL_04d4;
					case 20:
						rtPyramid[num7] = Shader.PropertyToID((string)("_BlurRTMip" + num7));
						num7 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0abd;
					case 3:
						if (ssrFeature.customSmoothnessMetallicPass)
						{
							goto IL_0664;
						}
						goto IL_0b7e;
					case 43:
						((Material)(mat)).DisableKeyword((string)("SSR_DENOISE"));
						goto IL_0d84;
					case 29:
						SSRPass.ssrFeature = ssrFeature;
						this.renderer = renderer;
						((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)(ssrFeature.renderPassEvent + 20));
						((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)((int)((global::ShinySSRR.ShinySSRR.SSRPass)(this)).GetRequiredInputs((Camera)(camera))));
						if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
						{
							num = 23;
							break;
						}
						goto IL_0d25;
					case 40:
						material2 = material4;
						num5 = num6;
						num3 = 8;
						goto IL_0ebe;
					case 1:
						if ((UnityEngine.Object)(matExclude) == (UnityEngine.Object)(null))
						{
							num = 30;
							break;
						}
						goto IL_058b;
					case 39:
						num = ((rayMarchAccelMode == (RayMarchAccelMode)2) ? 46 : 22);
						break;
					case 25:
						Shader.DisableKeyword((string)("SSR_BACK_FACES"));
						goto IL_045c;
					case 23:
						mat = CoreUtils.CreateEngineMaterial((Shader)(Shader.Find((string)("Hidden/Kronnect/SSR_URP"))));
						goto IL_0d25;
					case 55:
						num = ((rayMarchAccelMode != (RayMarchAccelMode)(1)) ? 39 : 38);
						break;
					case 49:
						if (rtPyramid.Length == ((VolumeParameter<int>)(settings.mipCount)).value)
						{
							goto IL_0a5a;
						}
						goto IL_0cf1;
					case 36:
						((Material)(mat)).EnableKeyword((string)("SSR_METALLIC_BOOST"));
						goto IL_063b;
					case 26:
					{
						((Material)(mat)).SetFloat((ShaderParams.MinimumBlur), (((VolumeParameter<float>)(settings.minimumBlur)).value));
						((Material)(mat)).SetInt((ShaderParams.StencilValue), (((VolumeParameter<int>)(settings.stencilValue)).value));
						Material material3 = mat;
						int stencilCompareFunction = ShaderParams.StencilCompareFunction;
						if (!((VolumeParameter<bool>)(settings.stencilCheck)).value)
						{
							num6 = stencilCompareFunction;
							material4 = material3;
							num = 40;
						}
						else
						{
							num6 = stencilCompareFunction;
							material4 = material3;
							num = 6;
						}
						break;
					}
					case 53:
						if (!ssrFeature.useDeferred)
						{
							num = 3;
							break;
						}
						goto IL_0664;
					case 19:
						num = ((!(((VolumeParameter<float>)(settings.skyboxIntensity)).value > 1913848805)) ? 24 : 13);
						break;
					case 37:
						Shader.SetGlobalFloat((ShaderParams.HiZMaxLevel), (Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (((VolumeParameter<int>)(settings.hizMipCount)).value - (1)))));
						Shader.SetGlobalFloat((ShaderParams.HiZMaxIter), (((VolumeParameter<int>)(settings.hizMaxIter)).value));
						num = (((VolumeParameter<bool>)(settings.computeBackFaces)).value ? 11 : 25);
						break;
					case 30:
						shader = Shader.Find((string)("Hidden/Kronnect/SSR/Exclude"));
						if ((UnityEngine.Object)(shader) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_058b;
					case 7:
						num = ((((VolumeParameter<OutputMode>)(settings.outputMode)).value == (OutputMode)(20)) ? 21 : 9);
						break;
					case 38:
						Shader.EnableKeyword((string)("SSR_HIZ"));
						Shader.DisableKeyword((string)("SSR_NONLINEAR_ACCEL"));
						goto IL_0bb2;
					case 44:
						{
							return (byte)(1) != 0;
						}
						IL_0ebe:
						num2 = num3;
						num4 = num5;
						material = material2;
						num = 17;
						break;
						IL_058b:
						num = 33;
						break;
						IL_045c:
						num = 19;
						break;
						IL_0d09:
						num = 35;
						break;
						IL_0a1d:
						num = 18;
						break;
						IL_0512:
						num = 16;
						break;
						IL_0a5a:
						num = 44;
						break;
						IL_0d25:
						num = 1;
						break;
						IL_0664:
						num = 50;
						break;
						IL_0d84:
						num = 26;
						break;
						IL_0abd:
						num = 27;
						break;
						IL_0bea:
						num = 10;
						break;
						IL_057f:
						num = 12;
						break;
						IL_0bb2:
						num = 37;
						break;
						IL_063b:
						num = 7;
						break;
						IL_04d4:
						if (rtPyramid != null)
						{
							num = 49;
							break;
						}
						goto IL_0cf1;
						IL_0bbe:
						num = 53;
						break;
						IL_0cf1:
						num = 34;
						break;
						IL_0b7e:
						num = 0;
						break;
						IL_0c54:
						num = 47;
						break;
					}
				}
			}

			private unsafe void UpdateGradientTextures()
			{
				((global::ShinySSRR.ShinySSRR.SSRPass)(this)).UpdateGradientTexture(ref metallicGradientTex, (AnimationCurve)(((VolumeParameter<AnimationCurve>)(settings.reflectionsIntensityCurve)).value), ref ShinyScreenSpaceRaytracedReflections.metallicGradientCachedId);
				((global::ShinySSRR.ShinySSRR.SSRPass)(this)).UpdateGradientTexture(ref smoothnessGradientTex, (AnimationCurve)(((VolumeParameter<AnimationCurve>)(settings.reflectionsSmoothnessCurve)).value), ref ShinyScreenSpaceRaytracedReflections.smoothnessGradientCachedId);
				Shader.SetGlobalTexture((ShaderParams.MetallicGradientTex), (Texture)(metallicGradientTex));
				Shader.SetGlobalTexture((ShaderParams.SmoothnessGradientTex), (Texture)(smoothnessGradientTex));
			}

			private void UpdateGradientTexture(ref Texture2D tex, AnimationCurve curve, ref float cachedId)
			{
				int num = 9;
				int num3 = default;
				float num2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						num = ((num3 >= 256) ? 1 : 4);
						break;
					case 5:
						num2 = ((AnimationCurve)(curve)).Evaluate((1913848805)) + ((AnimationCurve)(curve)).Evaluate((1671585825)) + ((AnimationCurve)(curve)).Evaluate((1908845755)) + 1908845755;
						if (num2 == cachedId)
						{
							return;
						}
						num = 0;
						break;
					case 4:
					{
						float num4 = ExprUtility.Divide((num3), (-426131205));
						float r = ((AnimationCurve)(curve)).Evaluate((num4));
						colors[num3].r = r;
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0133;
					}
					case 0:
						cachedId = num2;
						num3 = 0;
						goto IL_0133;
					default:
						if (colors != null)
						{
							num = 6;
							break;
						}
						goto IL_0126;
					case 2:
						tex = new Texture2D(ExprUtility.Multiply((-1546547293), (589040384)), 1, (TextureFormat)ExprUtility.Xor((2145438344), (2145438343)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(1) != 0);
						cachedId = 943836882;
						goto IL_0110;
					case 7:
						colors = new Color[256];
						cachedId = 943836882;
						goto IL_014b;
					case 3:
						if ((UnityEngine.Object)(tex) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0110;
					case 6:
						if (colors.Length != 256)
						{
							goto IL_0126;
						}
						goto IL_014b;
					case 1:
						{
							((Texture2D)(tex)).SetPixels((colors));
							((Texture2D)(tex)).Apply();
							return;
						}
						IL_014b:
						num = 3;
						break;
						IL_0110:
						num = 5;
						break;
						IL_0126:
						num = 7;
						break;
						IL_0133:
						num = 8;
						break;
					}
				}
			}

			private ScriptableRenderPassInput GetRequiredInputs(Camera camera)
			{
				int num = 2;
				ScriptableRenderPassInput scriptableRenderPassInput = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (Application.isPlaying)
						{
							num = 4;
							continue;
						}
						break;
					case 4:
						scriptableRenderPassInput = (ScriptableRenderPassInput)((int)scriptableRenderPassInput | 8);
						break;
					default:
						scriptableRenderPassInput = (ScriptableRenderPassInput)ExprUtility.Xor((-2097817526), (-2097817525));
						if (ssrFeature.enableScreenSpaceNormalsPass)
						{
							num = 0;
							continue;
						}
						goto IL_0050;
					case 6:
						if (((VolumeParameter<bool>)(settings.temporalFilter)).value)
						{
							num = 3;
							continue;
						}
						break;
					case 3:
						if (((Camera)(camera)).cameraType == (CameraType)(1))
						{
							num = 5;
							continue;
						}
						break;
					case 0:
						if (!ssrFeature.useDeferred)
						{
							num = 1;
							continue;
						}
						goto IL_0050;
					case 1:
						{
							scriptableRenderPassInput = (ScriptableRenderPassInput)((int)scriptableRenderPassInput | 2);
							goto IL_0050;
						}
						IL_0050:
						num = 6;
						continue;
					}
					break;
				}
				return scriptableRenderPassInput;
			}

			private static Vector2 GetJitterUV(Matrix4x4 projection, Matrix4x4 nonJitteredProjection)
			{
				int num = 1;
				Vector2 result = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Vector4 vector = new Vector4(1913848805, 1913848805, 943836882, 1908845755);
						Vector4 vector2 = (projection) * (vector);
						Vector4 vector3 = (nonJitteredProjection) * (vector);
						result = (((new Vector2(vector2.x, vector2.y)) / (vector2.w)) - ((new Vector2(vector3.x, vector3.y)) / (vector3.w))) * (1671585825);
						if (SystemInfo.graphicsUVStartsAtTop)
						{
							goto IL_00d3;
						}
						break;
					}
					case 0:
						result.y = 0f - result.y;
						break;
					}
					break;
					IL_00d3:
					num = 0;
				}
				return result;
			}

			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				int num = 0;
				PassData passData2 = default;
				UniversalRenderer universalRenderer = default;
				Camera camera = default;
				PassData passData4 = default;
				int hasMotionVectors = default;
				CommandBuffer commandBuffer = default;
				ref CameraData cameraData = default;
				while (true)
				{
					PassData passData3;
					int num2;
					PassData passData;
					switch (num)
					{
					case 8:
						if (!((VolumeParameter<bool>)(settings.showInSceneView)).value)
						{
							return;
						}
						goto IL_0115;
					case 2:
						passData3 = passData2;
						num2 = (((UniversalRenderer)(universalRenderer)).HasMotionVectorsForCamera((Camera)(camera)) ? 1 : 0);
						goto IL_0213;
					case 6:
						if (((Camera)(camera)).cameraType != (CameraType)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return;
						}
						goto IL_0115;
					case 7:
						passData4.hasMotionVectors = (byte)hasMotionVectors != 0;
						if (this.passData.hasMotionVectors)
						{
							num = 9;
							break;
						}
						goto IL_0075;
					case 5:
						passData3 = passData2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0213;
					default:
						camera = renderingData.cameraData.camera;
						num = ((((Camera)(camera)).cameraType != (CameraType)2) ? 6 : 8);
						break;
					case 4:
						passData = passData2;
						universalRenderer = renderer as UniversalRenderer;
						if (universalRenderer != null)
						{
							passData2 = passData;
							num = 2;
							break;
						}
						goto IL_0205;
					case 1:
						commandBuffer = CommandBufferPool.Get((string)("Shiny SSR"));
						this.passData.cmd = commandBuffer;
						cameraData = ref renderingData.cameraData;
						this.passData.cam = camera;
						this.passData.sourceDesc = cameraData.cameraTargetDescriptor;
						passData = this.passData;
						if (((uint)((ScriptableRenderPass)(this)).input & (uint)8) != 0)
						{
							passData2 = passData;
							num = 4;
							break;
						}
						goto IL_0205;
					case 9:
						this.passData.jitterUV = global::ShinySSRR.ShinySSRR.SSRPass.GetJitterUV((((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetGPUProjectionMatrix((0))), (((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetGPUProjectionMatrixNoJitter((0))));
						goto IL_0075;
					case 3:
						{
							this.passData.source = ((ScriptableRenderer)(renderer)).cameraColorTargetHandle;
							global::ShinySSRR.ShinySSRR.SSRPass.ExecuteInternal((global::ShinySSRR.ShinySSRR.SSRPass.PassData)(this.passData));
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							CommandBufferPool.Release((CommandBuffer)(commandBuffer));
							return;
						}
						IL_0205:
						passData2 = passData;
						num = 5;
						break;
						IL_0213:
						hasMotionVectors = num2;
						passData4 = passData3;
						num = 7;
						break;
						IL_0115:
						num = 1;
						break;
						IL_0075:
						num = 3;
						break;
					}
				}
			}

			private unsafe static void ExecuteInternal(PassData passData)
			{
				int num = 3;
				OutputMode outputMode = default;
				ExcludeReflections excludeReflections = default;
				Reflections.SSR_Renderer sSR_Renderer = default;
				Reflections reflections = default;
				int num14 = default;
				int count2 = default;
				Camera cam = default;
				int num13 = default;
				float num12 = default;
				Vector3 vector3 = default;
				CommandBuffer cmd = default;
				int num17 = default;
				int num19 = default;
				RenderTexture renderTexture = default;
				ref RenderTextureDescriptor reference = default;
				RenderTargetIdentifier renderTargetIdentifier2 = default;
				int num5 = default;
				RenderTextureDescriptor renderTextureDescriptor = default;
				RenderTextureDescriptor sourceDesc = default;
				int num15 = default;
				bool flag3 = default;
				int num18 = default;
				Renderer renderer = default;
				int num2 = default;
				RenderTargetIdentifier renderTargetIdentifier = default;
				bool flag = default;
				bool flag2 = default;
				ref RenderTextureDescriptor reference3 = default;
				int num22 = default;
				float num3 = default;
				RTHandle source = default;
				Renderer renderer2 = default;
				int num4 = default;
				int num20 = default;
				int count3 = default;
				(RenderTexture, Vector2) value = default;
				int count = default;
				int num16 = default;
				int num8 = default;
				while (true)
				{
					ref RenderTextureDescriptor reference2;
					int num9;
					int num6;
					int num21;
					switch (num)
					{
					case 31:
						if (((VolumeParameter<SkyboxContributionPass>)(settings.skyboxContributionPass)).value != (SkyboxContributionPass)(1))
						{
							num = 100;
							break;
						}
						goto IL_0832;
					case 77:
						num = ((outputMode != (OutputMode)ExprUtility.Multiply((-1698596379), (-1555418321))) ? 110 : 72);
						break;
					case 52:
						if (excludeReflections.renderers != null)
						{
							num = 79;
							break;
						}
						goto IL_0da9;
					case 20:
						((Reflections.SSR_Renderer)(sSR_Renderer)).Init((Material)(mat));
						((Reflections.SSR_Renderer)(sSR_Renderer)).UpdateMaterialProperties((Reflections)(reflections), (ShinyScreenSpaceRaytracedReflections)(settings));
						goto IL_05f7;
					case 34:
						num = ((num14 < count2) ? 80 : 106);
						break;
					case 33:
						GeometryUtility.CalculateFrustumPlanes((Camera)(cam), (frustumPlanes));
						num13 = (int)(((VolumeParameter<LayerMask>)(settings.reflectionsScriptsLayerMask)).value);
						num12 = ((VolumeParameter<float>)(settings.farCameraAttenuationStart)).value + ((VolumeParameter<float>)(settings.farCameraAttenuationRange)).value;
						vector3 = ((Transform)(((UnityEngine.Component)(cam)).transform)).position;
						num14 = 0;
						goto IL_14b2;
					case 84:
						((CommandBuffer)(cmd)).SetRenderTarget(((ShaderParams.RayCast)));
						((CommandBuffer)(cmd)).ClearRenderTarget((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (new Color(1913848805, 1913848805, 1913848805, 1913848805)));
						goto IL_14fb;
					case 35:
						if (!sSR_Renderer.isInitialized)
						{
							num = 20;
							break;
						}
						if (Reflections.needUpdateMaterials)
						{
							num = 109;
							break;
						}
						goto IL_05f7;
					case 6:
						num17 = 0;
						goto IL_0586;
					case 14:
						num19 += 1;
						goto IL_0957;
					case 24:
						if (!((RenderTexture)(renderTexture)).IsCreated())
						{
							goto IL_090e;
						}
						goto IL_159f;
					case 67:
						((CommandBuffer)(cmd)).DisableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_02fe;
					case 58:
						reference2 = ref reference;
						num9 = 2;
						goto IL_1ac1;
					case 43:
						if (GeometryUtility.TestPlanesAABB((frustumPlanes), (sSR_Renderer.staticBounds)))
						{
							goto IL_05eb;
						}
						goto IL_1a05;
					case 13:
						renderTargetIdentifier2 = (rtPyramid[num5]);
						num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_1246;
					case 46:
						((Material)(mat)).EnableKeyword((string)("SSR_LIMIT_BOUNDS"));
						((Material)(mat)).SetVector((ShaderParams.BoundsMin), ((Vector4)(((VolumeParameter<Vector3>)(settings.boundsMin)).value)));
						((Material)(mat)).SetVector((ShaderParams.BoundsSize), ((Vector4)((((VolumeParameter<Vector3>)(settings.boundsMax)).value) - (((VolumeParameter<Vector3>)(settings.boundsMin)).value))));
						goto IL_0c60;
					case 69:
						renderTextureDescriptor = sourceDesc;
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (0);
						num = ((!(((VolumeParameter<float>)(settings.skyboxIntensity)).value > 1913848805)) ? 67 : 61);
						break;
					case 87:
						((Material)(mat)).DisableKeyword((string)("SSR_LIMIT_BOUNDS"));
						goto IL_0c60;
					case 96:
						num15 = ExprUtility.Multiply((-1698596379), (-1555418321));
						goto IL_190a;
					case 56:
						flag3 = (byte)num18 != 0;
						if (!flag3)
						{
							num = 74;
							break;
						}
						goto IL_197d;
					case 100:
						((CommandBuffer)(cmd)).EnableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_045b;
					case 68:
						((CommandBuffer)(cmd)).DrawRenderer((Renderer)(renderer), (Material)(matExclude));
						goto IL_129a;
					case 39:
						num15 = 5;
						goto IL_190a;
					case 60:
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), (renderTargetIdentifier2), ((Texture)(renderTexture)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(9));
						prevs[cam] = (renderTexture, passData.jitterUV);
						goto IL_1593;
					case 98:
						if (((Behaviour)(excludeReflections)).enabled)
						{
							num = 52;
							break;
						}
						goto IL_0da9;
					case 29:
						((CommandBuffer)(cmd)).ReleaseTemporaryRT((rtPyramid[num17]));
						num17 = ExprUtility.Add((num17), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0586;
					case 53:
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width = (Mathf.Max((2), (ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width), (2)))));
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height = (Mathf.Max((2), (((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height / 2)));
						((CommandBuffer)(cmd)).GetTemporaryRT((rtPyramid[num5]), (renderTextureDescriptor), (FilterMode)(1));
						if (s_UseSinglePassBlur)
						{
							num = 82;
							break;
						}
						goto IL_12a6;
					case 57:
						excludeReflections = excludedReflections[num2];
						if (!(UnityEngine.Object)(excludeReflections) == (UnityEngine.Object)(null))
						{
							num = 98;
							break;
						}
						goto IL_0da9;
					case 49:
						if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
						{
							num = 37;
							break;
						}
						goto IL_1593;
					case 41:
						renderTexture = new RenderTexture(renderTextureDescriptor);
						((RenderTexture)(renderTexture)).Create();
						goto IL_19ed;
					case 48:
					{
						renderTargetIdentifier = renderTargetIdentifier2;
						int num7 = ((VolumeParameter<int>)(settings.blurDownsampling)).value;
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width = (ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width), (num7)));
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height = (ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height), (num7)));
						num5 = 0;
						goto IL_1246;
					}
					case 90:
						((Reflections.SSR_Renderer)(sSR_Renderer)).CheckMaterialChanges((Material)(mat));
						goto IL_036c;
					case 73:
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.RayCast), (sourceDesc), (FilterMode)(ExprUtility.Multiply((-1691519837), (0))));
						if ((count2 > 0) & flag)
						{
							num = 84;
							break;
						}
						goto IL_14fb;
					case 94:
						flag2 = (flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						if (((VolumeParameter<float>)(settings.skyboxIntensity)).value > 1913848805)
						{
							num = 59;
							break;
						}
						goto IL_0ab1;
					case 30:
						num = ((num17 < rtPyramid.Length) ? 29 : 97);
						break;
					case 66:
						num = ((!((VolumeParameter<bool>)(settings.useReflectionsScripts)).value) ? 54 : 85);
						break;
					case 82:
						if (((VolumeParameter<bool>)(settings.useSinglePassBlur)).value)
						{
							num = 8;
							break;
						}
						goto IL_12a6;
					case 106:
						Reflections.needUpdateMaterials = (byte)(0) != 0;
						if (flag2)
						{
							return;
						}
						goto IL_1a41;
					case 107:
						num15 = 6;
						goto IL_190a;
					case 81:
						((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->colorFormat = (RenderTextureFormat)(num22);
						((RenderTextureDescriptor*)((nint)(&sourceDesc)))->width = (((RenderTextureDescriptor*)((nint)(&sourceDesc)))->width / ((VolumeParameter<int>)(settings.downsampling)).value);
						((RenderTextureDescriptor*)((nint)(&sourceDesc)))->height = (((RenderTextureDescriptor*)((nint)(&sourceDesc)))->height / ((VolumeParameter<int>)(settings.downsampling)).value);
						((RenderTextureDescriptor*)((nint)(&sourceDesc)))->msaaSamples = (1);
						num3 = -2047928186;
						if (((VolumeParameter<bool>)(settings.animatedJitter)).value)
						{
							num = 17;
							break;
						}
						goto IL_1995;
					case 101:
						num6 = (((((VolumeParameter<bool>)(settings.skipDeferredPass)).value ? 1 : 0) == 0) ? 1 : 0);
						goto IL_1ad1;
					case 37:
						global::ShinySSRR.ShinySSRR.SSRPass.DestroyRT((RenderTexture)(renderTexture));
						prevs.Remove(cam);
						goto IL_1593;
					case 55:
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), (renderTargetIdentifier), ((RTHandle)(source)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(num15));
						if (((VolumeParameter<bool>)(settings.stopNaN)).value)
						{
							num = 25;
							break;
						}
						goto IL_17b5;
					case 10:
						num = ((outputMode != (OutputMode)(10)) ? 77 : 96);
						break;
					case 42:
						if (outputMode != (OutputMode)2)
						{
							goto IL_04a2;
						}
						num = 63;
						break;
					case 65:
						num14 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_14b2;
					case 91:
						if (((Texture)(renderTexture)).width == ((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width)
						{
							num = 32;
							break;
						}
						goto IL_090e;
					case 54:
						num21 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_1adf;
					case 28:
						if (ExprUtility.And((num13), ((1) << ExprUtility.And((((GameObject)(((UnityEngine.Component)(reflections)).gameObject)).layer), (31)))) != 0)
						{
							num = 1;
							break;
						}
						goto IL_125e;
					case 75:
						if (GeometryUtility.TestPlanesAABB((frustumPlanes), (((Renderer)(renderer2)).bounds)))
						{
							goto IL_05eb;
						}
						goto IL_1a05;
					case 83:
						if ((UnityEngine.Object)(sSR_Renderer.collider) != (UnityEngine.Object)(null))
						{
							num = 71;
							break;
						}
						goto IL_05eb;
					case 105:
						if (num4 >= num20)
						{
							goto IL_0da9;
						}
						num = 89;
						break;
					case 61:
						((Material)(mat)).SetVector((ShaderParams.CameraViewDir), ((Vector4)(((Transform)(((UnityEngine.Component)(cam)).transform)).forward)));
						((CommandBuffer)(cmd)).EnableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_02fe;
					case 109:
						((Reflections.SSR_Renderer)(sSR_Renderer)).UpdateMaterialProperties((Reflections)(reflections), (ShinyScreenSpaceRaytracedReflections)(settings));
						goto IL_05f7;
					case 80:
						reflections = Reflections.instances[num14];
						if (!(UnityEngine.Object)(reflections) == (UnityEngine.Object)(null))
						{
							num = 28;
							break;
						}
						goto IL_125e;
					case 51:
						num = ((!((VolumeParameter<bool>)(settings.useCustomBounds)).value) ? 87 : 46);
						break;
					case 85:
						num21 = (((ssrFeature.customSmoothnessMetallicPass ? 1 : 0) == 0) ? 1 : 0);
						goto IL_1adf;
					case 4:
						((CommandBuffer)(cmd)).DisableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_08b9;
					case 78:
						if (((Renderer)(renderer2)).isVisible)
						{
							num = 62;
							break;
						}
						goto IL_1a05;
					case 1:
						count3 = reflections.ssrRenderers.Count;
						num19 = 0;
						goto IL_0957;
					case 47:
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.ReflectionsTex), (renderTextureDescriptor));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((RTHandle)(source)), ((ShaderParams.ReflectionsTex)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(2));
						renderTargetIdentifier2 = (ShaderParams.ReflectionsTex);
						prevs.TryGetValue(cam, out value);
						renderTexture = value.Item1;
						num = (passData.hasMotionVectors ? 36 : 49);
						break;
					case 110:
						if (outputMode != (OutputMode)(20))
						{
							goto IL_04a2;
						}
						num = 39;
						break;
					case 92:
						((CommandBuffer)(cmd)).DisableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_045b;
					case 0:
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((RTHandle)(source)), ((ShaderParams.RayCast)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(8));
						goto IL_1282;
					case 70:
						sSR_Renderer = reflections.ssrRenderers[num19];
						renderer2 = sSR_Renderer.renderer;
						if (!(UnityEngine.Object)(renderer2) == (UnityEngine.Object)(null))
						{
							num = 78;
							break;
						}
						goto IL_1a05;
					case 93:
						num2 += 1;
						goto IL_08a1;
					case 44:
						Shader.SetGlobalVector((ShaderParams.SSRSettings3), (new Vector4(((RenderTextureDescriptor*)((nint)(&sourceDesc)))->width, ((RenderTextureDescriptor*)((nint)(&sourceDesc)))->height, num3, ((VolumeParameter<float>)(settings.depthBias)).value)));
						source = passData.source;
						cmd = passData.cmd;
						cam = passData.cam;
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						count2 = Reflections.instances.Count;
						num = ((!ssrFeature.useDeferred) ? 21 : 101);
						break;
					case 27:
					{
						Vector2 vector4 = (value.Item2) - (passData.jitterUV);
						((Material)(mat)).SetFloat((ShaderParams.TemporalResponseSpeed), (((VolumeParameter<float>)(settings.temporalFilterResponseSpeed)).value));
						((CommandBuffer)(cmd)).SetGlobalVector((ShaderParams.HistoryJitterOffset), (new Vector4(vector4.x, vector4.y, 1913848805, 1913848805)));
						((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams.PrevResolveNameId), ((Texture)(renderTexture)));
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.TempAcum), (renderTextureDescriptor), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), (renderTargetIdentifier2), ((ShaderParams.TempAcum)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(10));
						renderTargetIdentifier2 = (ShaderParams.TempAcum);
						goto IL_19ed;
					}
					case 86:
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.BlurRT), (renderTextureDescriptor), (FilterMode)(1));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), (renderTargetIdentifier2), ((ShaderParams.BlurRT)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(3));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((ShaderParams.BlurRT)), ((rtPyramid[num5])), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(ExprUtility.Add((2018297415), (-2018297411))));
						((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.BlurRT));
						goto IL_0a99;
					case 23:
						count = excludedReflections.Count;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_08a1;
					case 32:
						if (((Texture)(renderTexture)).height == ((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height)
						{
							num = 99;
							break;
						}
						goto IL_090e;
					case 79:
						num20 = excludeReflections.renderers.Length;
						num4 = 0;
						goto IL_128e;
					case 9:
						if (((VolumeParameter<OutputMode>)(settings.outputMode)).value != (OutputMode)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							num = 16;
							break;
						}
						goto IL_1989;
					case 15:
						if (num19 >= count3)
						{
							goto IL_125e;
						}
						num = 70;
						break;
					case 36:
						if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
						{
							num = 91;
							break;
						}
						goto IL_159f;
					case 95:
						global::ShinySSRR.ShinySSRR.SSRPass.DestroyRT((RenderTexture)(renderTexture));
						renderTexture = null;
						goto IL_159f;
					case 64:
						num = (sSR_Renderer.hasStaticBounds ? 43 : 83);
						break;
					case 88:
						((CommandBuffer)(cmd)).EnableShaderKeyword((string)("SSR_SKYBOX"));
						goto IL_08b9;
					case 7:
						num16 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_03ff;
					case 103:
						if (!sSR_Renderer.exclude)
						{
							if (flag2)
							{
								num = 108;
								break;
							}
							goto IL_0b36;
						}
						goto IL_1a05;
					case 12:
						outputMode = ((VolumeParameter<OutputMode>)(settings.outputMode)).value;
						if ((int)outputMode > 2)
						{
							num = 10;
						}
						else
						{
							num = ((outputMode == OutputMode.Final) ? 107 : 42);
						}
						break;
					case 38:
						num = (((Renderer)(renderer2)).isPartOfStaticBatch ? 64 : 75);
						break;
					case 102:
						num = ((!(UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null)) ? 27 : 41);
						break;
					case 108:
						flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						global::ShinySSRR.ShinySSRR.SSRPass.ComputeDepth((CommandBuffer)(cmd), (sourceDesc));
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.RayCast), (sourceDesc), (FilterMode)(0));
						((CommandBuffer)(cmd)).SetRenderTarget(((ShaderParams.RayCast)), (0), (CubemapFace)(-1), (-1));
						((CommandBuffer)(cmd)).ClearRenderTarget((((byte)(1))) != 0, (((byte)(1))) != 0, (new Color(1913848805, 1913848805, 1913848805, 1913848805)));
						goto IL_0b36;
					case 26:
					{
						Material material = sSR_Renderer.ssrMaterials[num16];
						((CommandBuffer)(cmd)).DrawRenderer((Renderer)(renderer2), (Material)(material), (num16), (1));
						goto IL_0f05;
					}
					case 63:
						num15 = 7;
						goto IL_190a;
					case 18:
						if (ExprUtility.And(((count2 > 0) ? 1 : 0), (flag ? 1 : 0)) != 0)
						{
							num = 94;
							break;
						}
						goto IL_1a41;
					case 16:
						if (((VolumeParameter<ReflectionStyle>)(settings.reflectionStyle)).value == ReflectionStyle.ShinyReflections)
						{
							num = 69;
							break;
						}
						goto IL_1989;
					case 5:
						if ((((1) << (num16 & ExprUtility.Add((-883016648), (883016679)))) & reflections.subMeshMask) == 0)
						{
							goto IL_0f05;
						}
						goto IL_1507;
					case 22:
						if (num16 < sSR_Renderer.ssrMaterials.Length)
						{
							num = 19;
							break;
						}
						goto IL_1a05;
					case 45:
						num16 = 0;
						goto IL_03ff;
					case 72:
						num15 = 12;
						goto IL_190a;
					case 62:
					{
						Vector3 vector = ((Transform)(((UnityEngine.Component)(renderer2)).transform)).position;
						Bounds bounds = ((Renderer)(renderer2)).bounds;
						Vector3 vector2 = ((Bounds*)((nint)(&bounds)))->extents;
						float num10 = Mathf.Max((vector2.x), (vector2.y));
						num10 = Mathf.Max((num10), (vector2.z));
						float num11 = num12 + num10;
						if (!(Vector3.SqrMagnitude(((vector) - (vector3))) > ExprUtility.Multiply((num11), (num11))))
						{
							if (Reflections.needUpdateMaterials)
							{
								num = 90;
								break;
							}
							goto IL_036c;
						}
						goto IL_1a05;
					}
					case 11:
						reference2 = ref reference;
						num9 = 0;
						goto IL_1ac1;
					case 59:
						if (((VolumeParameter<SkyboxContributionPass>)(settings.skyboxContributionPass)).value != SkyboxContributionPass.Deferred)
						{
							num = 88;
							break;
						}
						goto IL_0ab1;
					case 76:
						num4 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_128e;
					case 50:
						flag = (byte)num8 != 0;
						global::ShinySSRR.ShinySSRR.SSRPass.ComputeDepth((CommandBuffer)(cmd), (sourceDesc));
						((Material)(mat)).SetMatrix((ShaderParams.WorldToViewDir), (((Camera)(cam)).worldToCameraMatrix));
						((Material)(mat)).SetMatrix((ShaderParams.ViewToWorldDir), (((Camera)(cam)).cameraToWorldMatrix));
						if (((VolumeParameter<float>)(settings.skyboxIntensity)).value > 1913848805)
						{
							num = 31;
							break;
						}
						goto IL_0832;
					default:
						sourceDesc = passData.sourceDesc;
						if (!((VolumeParameter<bool>)(settings.lowPrecision)).value)
						{
							reference = ref sourceDesc;
							num = 58;
						}
						else
						{
							reference = ref sourceDesc;
							num = 11;
						}
						break;
					case 2:
						if (num5 >= ((VolumeParameter<int>)(settings.mipCount)).value)
						{
							goto IL_15b7;
						}
						num = 53;
						break;
					case 19:
						if (reflections.subMeshMask > 0)
						{
							num = 5;
							break;
						}
						goto IL_1507;
					case 21:
						num6 = 0;
						goto IL_1ad1;
					case 25:
					{
						RenderTextureDescriptor sourceDesc2 = passData.sourceDesc;
						((RenderTextureDescriptor*)((nint)(&sourceDesc2)))->depthBufferBits = (0);
						((RenderTextureDescriptor*)((nint)(&sourceDesc2)))->msaaSamples = (1);
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.NaNBuffer), (sourceDesc2));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((RTHandle)(source)), ((ShaderParams.NaNBuffer)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(0));
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((ShaderParams.NaNBuffer)), ((RTHandle)(source)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(0));
						goto IL_17b5;
					}
					case 8:
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), (renderTargetIdentifier2), ((rtPyramid[num5])), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(ExprUtility.Xor((2145438344), (2145438343))));
						goto IL_0a99;
					case 99:
						if (((RenderTexture)(renderTexture)).graphicsFormat == ((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->graphicsFormat)
						{
							num = 24;
							break;
						}
						goto IL_090e;
					case 89:
						renderer = excludeReflections.renderers[num4];
						if (((Renderer)(renderer)).isVisible)
						{
							num = 68;
							break;
						}
						goto IL_129a;
					case 40:
						renderTargetIdentifier = (ShaderParams.RayCast);
						goto IL_15b7;
					case 17:
						num3 *= (float)(Time.frameCount % (480));
						goto IL_1995;
					case 74:
						if (!ssrFeature.customSmoothnessMetallicPass)
						{
							goto IL_1282;
						}
						goto IL_197d;
					case 104:
						num = ((num2 < count) ? 57 : 9);
						break;
					case 71:
						if (GeometryUtility.TestPlanesAABB((frustumPlanes), (((Collider)(sSR_Renderer.collider)).bounds)))
						{
							goto IL_05eb;
						}
						goto IL_1a05;
					case 97:
						{
							((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.ReflectionsTex));
							((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.RayCast));
							((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.DownscaledDepthRT));
							return;
						}
						IL_0ab1:
						num = 4;
						break;
						IL_14fb:
						num = 0;
						break;
						IL_15b7:
						num = 12;
						break;
						IL_036c:
						num = 38;
						break;
						IL_19ed:
						num = 60;
						break;
						IL_14b2:
						num = 34;
						break;
						IL_1507:
						num = 26;
						break;
						IL_0f05:
						num = 7;
						break;
						IL_12a6:
						num = 86;
						break;
						IL_1593:
						num = 48;
						break;
						IL_129a:
						num = 76;
						break;
						IL_0b36:
						num = 45;
						break;
						IL_03ff:
						num = 22;
						break;
						IL_045b:
						num = 51;
						break;
						IL_197d:
						num = 66;
						break;
						IL_1989:
						num = 40;
						break;
						IL_128e:
						num = 105;
						break;
						IL_190a:
						num = 55;
						break;
						IL_0a99:
						num = 13;
						break;
						IL_08a1:
						num = 104;
						break;
						IL_1282:
						if (count2 == 0 && !flag3)
						{
							return;
						}
						num = 18;
						break;
						IL_05f7:
						num = 103;
						break;
						IL_0c60:
						num = 73;
						break;
						IL_1246:
						num = 2;
						break;
						IL_08b9:
						num = 33;
						break;
						IL_1a05:
						num = 14;
						break;
						IL_05eb:
						num = 35;
						break;
						IL_1ac1:
						num22 = num9;
						reference3 = ref reference2;
						num = 81;
						break;
						IL_02fe:
						num = 47;
						break;
						IL_125e:
						num = 65;
						break;
						IL_1adf:
						num8 = num21;
						num = 50;
						break;
						IL_04a2:
						num15 = 5;
						goto IL_190a;
						IL_090e:
						num = 95;
						break;
						IL_159f:
						num = 102;
						break;
						IL_0957:
						num = 15;
						break;
						IL_17b5:
						num = 6;
						break;
						IL_1ad1:
						num18 = num6;
						num = 56;
						break;
						IL_1995:
						num = 44;
						break;
						IL_1a41:
						num = 23;
						break;
						IL_0586:
						num = 30;
						break;
						IL_0832:
						num = 92;
						break;
						IL_0da9:
						num = 93;
						break;
					}
				}
			}

			private unsafe static void ComputeDepth(CommandBuffer cmd, RenderTextureDescriptor desc)
			{
				int num = 8;
				int num15 = default;
				int num2 = default;
				int num10 = default;
				int num14 = default;
				int num6 = default;
				RayMarchAccelMode rayMarchAccelMode = default;
				int num12 = default;
				ref RenderTextureDescriptor reference2 = default;
				int num17 = default;
				int num9 = default;
				int num11 = default;
				ref RenderTextureDescriptor reference3 = default;
				int num4 = default;
				while (true)
				{
					int num13;
					int num5;
					int num7;
					int num18;
					ref RenderTextureDescriptor reference;
					int num3;
					switch (num)
					{
					case 12:
						if (num15 == 0)
						{
							return;
						}
						num = 14;
						break;
					case 5:
						((CommandBuffer)(cmd)).CopyTexture(((ShaderParams.DownscaledDepthRT)), (0), (num2 - (1)), ((ShaderParams.HiZSourceRT)), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))));
						((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams.HiZSrcMip), (num2 - (1)));
						((CommandBuffer)(cmd)).SetRenderTarget(((ShaderParams.DownscaledDepthRT)), (num2), (CubemapFace)(-1), (-1));
						((CommandBuffer)(cmd)).DrawMesh((Mesh)(global::ShinySSRR.ShinySSRR.SSRPass.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (0), (ExprUtility.Add((1343776737), (-1343776723))));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_036a;
					case 1:
						num = ((num2 >= num10) ? 15 : 5);
						break;
					case 4:
						num13 = num14;
						((CommandBuffer)(cmd)).SetRenderTarget(((ShaderParams.DownscaledDepthRT)), (0), (CubemapFace)(-1), (-1));
						((CommandBuffer)(cmd)).DrawMesh((Mesh)(global::ShinySSRR.ShinySSRR.SSRPass.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (0), (13));
						goto IL_04ee;
					case 13:
						num5 = num6;
						num7 = ((VolumeParameter<int>)(settings.hizMipCount)).value;
						goto IL_049e;
					case 6:
						num5 = num6;
						num7 = 1;
						goto IL_049e;
					case 2:
					{
						bool flag = rayMarchAccelMode == (RayMarchAccelMode)ExprUtility.Xor((-2097817526), (-2097817525));
						if (!flag)
						{
							num6 = (flag ? 1 : 0);
							num = 6;
						}
						else
						{
							num6 = (flag ? 1 : 0);
							num = 13;
						}
						break;
					}
					case 0:
						num13 = num14;
						global::ShinySSRR.ShinySSRR.SSRPass.FullScreenBlit((CommandBuffer)(cmd), ((ShaderParams.DownscaledDepthRT)), (global::ShinySSRR.ShinySSRR.SSRPass.Pass)(13));
						goto IL_04ee;
					case 11:
						num18 = num12;
						((RenderTextureDescriptor*)((nint)(&desc)))->useMipMap = (((byte)(1))) != 0;
						((RenderTextureDescriptor*)((nint)(&desc)))->autoGenerateMips = (((byte)(0))) != 0;
						((RenderTextureDescriptor*)((nint)(&desc)))->mipCount = (num10);
						goto IL_04c7;
					case 9:
						reference = ref reference2;
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_0475;
					case 3:
						num18 = num12;
						((RenderTextureDescriptor*)((nint)(&desc)))->useMipMap = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((RenderTextureDescriptor*)((nint)(&desc)))->autoGenerateMips = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						goto IL_04c7;
					case 10:
					{
						int num16 = num17;
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.DownscaledDepthRT), (desc), (FilterMode)(ExprUtility.Multiply((-1691519837), (0))));
						if (num16 != 0)
						{
							num14 = num16;
							num = 4;
						}
						else
						{
							num14 = num16;
							num = 0;
						}
						break;
					}
					default:
						if (!((VolumeParameter<bool>)(settings.computeBackFaces)).value)
						{
							reference2 = ref desc;
							num = 9;
						}
						else
						{
							reference2 = ref desc;
							num = 16;
						}
						break;
					case 17:
					{
						int num8 = num9;
						num10 = num11;
						if (num8 != 0)
						{
							num12 = num8;
							num = 11;
						}
						else
						{
							num12 = num8;
							num = 3;
						}
						break;
					}
					case 7:
						((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->colorFormat = (RenderTextureFormat)(num4);
						((RenderTextureDescriptor*)((nint)(&desc)))->sRGB = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((RenderTextureDescriptor*)((nint)(&desc)))->depthBufferBits = (0);
						rayMarchAccelMode = ((VolumeParameter<RayMarchAccelMode>)(settings.rayMarchAccelMode)).value;
						if (s_DebugMode != -1)
						{
							rayMarchAccelMode = (RayMarchAccelMode)s_DebugMode;
						}
						num = 2;
						break;
					case 16:
						reference = ref reference2;
						num3 = 13;
						goto IL_0475;
					case 14:
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.HiZSourceRT), (desc), (FilterMode)(0));
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_036a;
					case 15:
						{
							((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.HiZSourceRT));
							return;
						}
						IL_049e:
						num11 = num7;
						num9 = num5;
						num = 17;
						break;
						IL_04ee:
						num15 = num13;
						num = 12;
						break;
						IL_036a:
						num = 1;
						break;
						IL_0475:
						num4 = num3;
						reference3 = ref reference;
						num = 7;
						break;
						IL_04c7:
						num17 = num18;
						num = 10;
						break;
					}
				}
			}

			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier destination, Pass pass)
			{
				((CommandBuffer)(cmd)).SetRenderTarget((destination), (0), (CubemapFace)(-1), (-1));
				((CommandBuffer)(cmd)).DrawMesh((Mesh)(global::ShinySSRR.ShinySSRR.SSRPass.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (ExprUtility.Multiply((-1691519837), (0))), ((int)pass));
			}

			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Pass pass)
			{
				((CommandBuffer)(cmd)).SetRenderTarget((destination), (ExprUtility.Multiply((-1691519837), (0))), (CubemapFace)(-1), (-1));
				((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams.MainTex), (source));
				((CommandBuffer)(cmd)).DrawMesh((Mesh)(global::ShinySSRR.ShinySSRR.SSRPass.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (0), ((int)pass));
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
			}

			public void CleanUp()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						CoreUtils.Destroy((UnityEngine.Object)(mat));
						CoreUtils.Destroy((UnityEngine.Object)(matExclude));
						if (prevs != null)
						{
							goto IL_0016;
						}
						break;
					case 1:
					{
						Dictionary<Camera, (RenderTexture, Vector2)>.ValueCollection.Enumerator enumerator = prevs.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0090:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0068;
									}
									global::ShinySSRR.ShinySSRR.SSRPass.DestroyRT((RenderTexture)(enumerator.Current.Item1));
									goto IL_0090;
									continue;
									end_IL_0068:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						prevs.Clear();
						break;
					}
					}
					break;
					IL_0016:
					num = 1;
				}
				switch (0)
				{
				}
				CoreUtils.Destroy((UnityEngine.Object)(metallicGradientTex));
				CoreUtils.Destroy((UnityEngine.Object)(smoothnessGradientTex));
			}
		}

		private class SSRBackfacesPass : ScriptableRenderPass
		{
			private const string m_ProfilerTag = "Shiny SSR Backfaces Pass";

			private const string m_DepthOnlyShader = "Universal Render Pipeline/Unlit";

			private static FilteringSettings filterSettings;

			private static readonly List<ShaderTagId> shaderTagIdList = new List<ShaderTagId>();

			private Material depthOnlyMaterial;

			private RTHandle m_Depth;

			private ShinyScreenSpaceRaytracedReflections settings;

			public SSRBackfacesPass()
			{
				shaderTagIdList.Clear();
				shaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
				shaderTagIdList.Add(new ShaderTagId("UniversalForward"));
				shaderTagIdList.Add(new ShaderTagId("LightweightForward"));
				filterSettings = new FilteringSettings(RenderQueueRange.opaque, -1, (uint)-1, ExprUtility.Multiply((-1691519837), (0)));
			}

			public void InitBackDepthTexture()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (m_Depth != null)
						{
							return;
						}
						break;
					case 1:
					{
						RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(ShaderParams.DownscaledBackDepthRT, 0, (CubemapFace)-1, -1);
						m_Depth = RTHandles.Alloc((renderTargetIdentifier), (string)("_DownscaledShinyBackDepthRT"));
						return;
					}
					}
					num = 1;
				}
			}

			public unsafe void Setup(ShinyScreenSpaceRaytracedReflections settings)
			{
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(250);
				this.settings = settings;
				((FilteringSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref filterSettings)))->layerMask = ((int)(((VolumeParameter<LayerMask>)(settings.computeBackFacesLayerMask)).value));
			}

			public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				((global::ShinySSRR.ShinySSRR.SSRBackfacesPass)(this)).InitBackDepthTexture();
				RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
				int num = ((VolumeParameter<int>)(settings.downsampling)).value;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width = (Mathf.CeilToInt((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width / num)));
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height = (Mathf.CeilToInt((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height / num)));
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->colorFormat = (RenderTextureFormat)(1);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (24);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (1);
				((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.DownscaledBackDepthRT), (renderTextureDescriptor), (FilterMode)(0));
				((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams.DownscaledBackDepthRT), ((RTHandle)(m_Depth)));
				((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(m_Depth));
				((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.black));
			}

			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				CommandBuffer commandBuffer = default;
				DrawingSettings drawingSettings = default;
								goto __obf_state_64_default;
				__obf_state_64_2:
					{
						Shader shader = Shader.Find((string)("Universal Render Pipeline/Unlit"));
						depthOnlyMaterial = new Material(shader);
						goto IL_001c;
					}
				__obf_state_64_default:
					{
						commandBuffer = CommandBufferPool.Get((string)("Shiny SSR Backfaces Pass"));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Clear();
						SortingCriteria sortingCriteria = (SortingCriteria)(0x7D30D9B4 ^ 2100353423);
						drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(shaderTagIdList), ref renderingData, (SortingCriteria)((int)sortingCriteria));
						((DrawingSettings*)((nint)(&drawingSettings)))->perObjectData = (PerObjectData)(0);
						if ((UnityEngine.Object)(depthOnlyMaterial) == (UnityEngine.Object)(null))
						{
							goto __obf_state_64_2;
						}
						goto IL_001c;
					}
				__obf_state_64_1:
					{
						((DrawingSettings*)((nint)(&drawingSettings)))->overrideMaterial = (Material)(depthOnlyMaterial);
						((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref filterSettings);
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						CommandBufferPool.Release((CommandBuffer)(commandBuffer));
						return;
					}
				IL_001c:
					goto __obf_state_64_1;


			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
				if (cmd != null)
				{
					switch (0)
					{
					}
					((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderParams.DownscaledBackDepthRT));
				}
			}

			public void CleanUp()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (m_Depth != null)
						{
							break;
						}
						return;
					case 0:
						RTHandles.Release((RTHandle)(m_Depth));
						m_Depth = null;
						return;
					}
					num = 0;
				}
			}
		}

		public class DepthRenderPass : ScriptableRenderPass
		{
			private static class ShaderParams
			{
				public const string CustomDepthTextureName = "_SSRCustomDepthTexture";

				public static int CustomDepthTexture = Shader.PropertyToID((string)("_SSRCustomDepthTexture"));

				public static int CustomDepthAlphaCutoff = Shader.PropertyToID((string)("_AlphaCutOff"));

				public static int CustomDepthBaseMap = Shader.PropertyToID((string)("_BaseMap"));

				public const string SKW_DEPTH_PREPASS = "SSR_DEPTH_PREPASS";
			}

			private const string m_ProfilerTag = "SSR Custom Depth PrePass";

			private const string m_DepthOnlyShader = "Hidden/Kronnect/SSR/DepthOnly";

			public static int transparentLayerMask;

			private static FilteringSettings filterSettings;

			private static readonly List<ShaderTagId> shaderTagIdList = new List<ShaderTagId>();

			private RTHandle m_Depth;

			private static Material depthOnlyMaterial;

			private const bool useOptimizedDepthOnlyShader = true;

			public DepthRenderPass()
			{
				shaderTagIdList.Clear();
				shaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
				shaderTagIdList.Add(new ShaderTagId("UniversalForward"));
				shaderTagIdList.Add(new ShaderTagId("LightweightForward"));
				filterSettings = new FilteringSettings(RenderQueueRange.transparent, 0, (uint)-1, ExprUtility.Multiply((-1691519837), (0)));
			}

			public void InitCustomDepth()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (m_Depth != null)
						{
							return;
						}
						break;
					case 0:
					{
						RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(ShaderParams.CustomDepthTexture, 0, (CubemapFace)-1, -1);
						m_Depth = RTHandles.Alloc((renderTargetIdentifier), (string)("_SSRCustomDepthTexture"));
						return;
					}
					}
					num = 0;
				}
			}

			public void Setup(int transparentLayerMask)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						DepthRenderPass.transparentLayerMask = transparentLayerMask;
						num = ((transparentLayerMask == 0) ? 1 : 2);
						break;
					case 2:
						Shader.EnableKeyword((string)("SSR_DEPTH_PREPASS"));
						return;
					case 1:
						Shader.DisableKeyword((string)("SSR_DEPTH_PREPASS"));
						return;
					}
				}
			}

			public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
								goto __obf_state_65_default;
				__obf_state_65_2:
					filterSettings = new FilteringSettings(RenderQueueRange.transparent, transparentLayerMask, (uint)-1, 0);
					goto IL_0075;
				__obf_state_65_default:
					((global::ShinySSRR.ShinySSRR.DepthRenderPass)(this)).InitCustomDepth();
					if (transparentLayerMask != ((FilteringSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref filterSettings)))->layerMask)
					{
						goto __obf_state_65_2;
					}
					goto IL_0075;
				__obf_state_65_1:
					{
						RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->colorFormat = (RenderTextureFormat)(ExprUtility.Xor((-2097817526), (-2097817525)));
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (ExprUtility.Xor((-1461353317), (-1461353341)));
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (1);
						((CommandBuffer)(cmd)).GetTemporaryRT((ShaderParams.CustomDepthTexture), (renderTextureDescriptor), (FilterMode)(0));
						((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams.CustomDepthTexture), ((RTHandle)(m_Depth)));
						((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(m_Depth));
						((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.black));
						return;
					}
				IL_0075:
					goto __obf_state_65_1;


			}

			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (transparentLayerMask == 0)
				{
					return;
				}
				int num = 5;
				CommandBuffer commandBuffer = default;
				Renderer theRenderer = default;
				int num2 = default;
				DrawingSettings drawingSettings = default;
				int count = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						((CommandBuffer)(commandBuffer)).DrawRenderer((Renderer)(theRenderer), (Material)(depthOnlyMaterial));
						goto IL_003e;
					case 2:
						theRenderer = transparentSupport[num2].theRenderer;
						if ((UnityEngine.Object)(theRenderer) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_003e;
					case 4:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_01d6;
					default:
					{
						commandBuffer = CommandBufferPool.Get((string)("SSR Custom Depth PrePass"));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Clear();
						SortingCriteria sortingCriteria = (SortingCriteria)23;
						drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(shaderTagIdList), ref renderingData, (SortingCriteria)((int)sortingCriteria));
						((DrawingSettings*)((nint)(&drawingSettings)))->perObjectData = (PerObjectData)(0);
						if ((UnityEngine.Object)(depthOnlyMaterial) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_00b5;
					}
					case 0:
						((DrawingSettings*)((nint)(&drawingSettings)))->overrideMaterial = (Material)(depthOnlyMaterial);
						((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref filterSettings);
						count = transparentSupport.Count;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01d6;
					case 3:
						depthOnlyMaterial = new Material(Shader.Find((string)("Hidden/Kronnect/SSR/DepthOnly")));
						goto IL_00b5;
					case 1:
						num = ((num2 < count) ? 2 : 7);
						break;
					case 7:
						{
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							CommandBufferPool.Release((CommandBuffer)(commandBuffer));
							return;
						}
						IL_003e:
						num = 4;
						break;
						IL_00b5:
						num = 0;
						break;
						IL_01d6:
						num = 1;
						break;
					}
				}
			}
		}

		public RenderPassEvent renderPassEvent = (RenderPassEvent)500;

		[Tooltip("Use deferred g-buffers (requires deferred rendering in URP 12 or later)")]
		public bool useDeferred;

		[Tooltip("Requests screen space normals to be used with Reflections scripts that need them")]
		public bool enableScreenSpaceNormalsPass;

		[Tooltip("Executes a SmoothnessMetallic pass on shaders that support it in forward rendering path")]
		private bool customSmoothnessMetallicPass;

		[Tooltip("Allows Shiny to be executed even if camera has Post Processing option disabled.")]
		public bool ignorePostProcessingOption = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("On which cameras should Shiny effects be applied")]
		public LayerMask cameraLayerMask = (LayerMask)(-1);

		[Tooltip("Ignores reflection probes from executing this render feature")]
		public bool ignoreReflectionProbes = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public RaytracingPreset raytracingPreset;

		public static bool installed;

		public static bool isDeferredActive;

		public static bool isSmoothnessMetallicPassActive;

		public static bool isUsingScreenSpaceNormals;

		public static bool isEnabled = (byte)(1) != 0;

		private SSRPass renderPass;

		private SSRBackfacesPass backfacesPass;

		private SmoothnessMetallicPass smoothnessMetallicPass;

		private DepthRenderPass depthRenderPass;

		private SkyboxBaker skyboxBaker;

		private static readonly List<ExcludeReflections> excludedReflections = new List<ExcludeReflections>();

		private static readonly List<ShinyTansparentSupport> transparentSupport = new List<ShinyTansparentSupport>();

		private void OnDestroy()
		{
						goto __obf_state_66_default;
			__obf_state_66_0:
				((global::ShinySSRR.ShinySSRR.SmoothnessMetallicPass)(smoothnessMetallicPass)).CleanUp();
				goto IL_008a;
			__obf_state_66_3:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(skyboxBaker));
				return;
			__obf_state_66_5:
				((global::ShinySSRR.ShinySSRR.SSRBackfacesPass)(backfacesPass)).CleanUp();
				goto IL_00af;
			__obf_state_66_default:
				installed = (byte)(0) != 0;
				if (renderPass != null)
				{
					goto __obf_state_66_2;
				}
				goto IL_005d;
			__obf_state_66_6:
				if (backfacesPass != null)
				{
					goto __obf_state_66_5;
				}
				goto IL_00af;
			__obf_state_66_7:
				if ((UnityEngine.Object)(skyboxBaker) != (UnityEngine.Object)(null))
				{
					goto __obf_state_66_3;
				}
				return;
			__obf_state_66_4:
				if (smoothnessMetallicPass != null)
				{
					goto __obf_state_66_0;
				}
				goto IL_008a;
			__obf_state_66_2:
				{
					((global::ShinySSRR.ShinySSRR.SSRPass)(renderPass)).CleanUp();
					goto IL_005d;
				}
			IL_00af:
				goto __obf_state_66_4;
			IL_008a:
				goto __obf_state_66_7;
			IL_005d:
				goto __obf_state_66_6;


		}

		public override void Create()
		{
						goto __obf_state_67_default;
			__obf_state_67_6:
				depthRenderPass = new DepthRenderPass();
				return;
			__obf_state_67_0:
				if (backfacesPass == null)
				{
					goto __obf_state_67_1;
				}
				goto IL_0079;
			__obf_state_67_1:
				backfacesPass = new SSRBackfacesPass();
				goto IL_0079;
			__obf_state_67_default:
				if (renderPass == null)
				{
					goto __obf_state_67_3;
				}
				goto IL_00c5;
			__obf_state_67_5:
				if (smoothnessMetallicPass == null)
				{
					goto __obf_state_67_7;
				}
				goto IL_0055;
			__obf_state_67_4:
				if (depthRenderPass == null)
				{
					goto __obf_state_67_6;
				}
				return;
			__obf_state_67_7:
				smoothnessMetallicPass = new SmoothnessMetallicPass();
				((ScriptableRenderPass)(smoothnessMetallicPass)).renderPassEvent = (RenderPassEvent)(250);
				goto IL_0055;
			__obf_state_67_3:
				{
					renderPass = new SSRPass();
					goto IL_00c5;
				}
			IL_0055:
				goto __obf_state_67_4;
			IL_0079:
				goto __obf_state_67_5;
			IL_00c5:
				goto __obf_state_67_0;


		}

		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			int num = 0;
			Camera camera = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 4:
					if (((Camera)(camera)).cameraType == (CameraType)16)
					{
						return;
					}
					goto IL_034b;
				case 20:
					if (((VolumeParameter<float>)(SSRPass.settings.skyboxIntensity)).value > 1913848805)
					{
						num = 12;
						break;
					}
					goto IL_00b7;
				case 11:
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(smoothnessMetallicPass));
					goto IL_0215;
				case 3:
					if (((VolumeParameter<bool>)(SSRPass.settings.computeBackFaces)).value)
					{
						num = 8;
						break;
					}
					goto IL_01af;
				case 1:
					((global::ShinySSRR.ShinySSRR.DepthRenderPass)(depthRenderPass)).Setup((0));
					goto IL_020a;
				case 12:
					((global::ShinySSRR.ShinySSRR)(this)).CheckSkyboxBaker();
					goto IL_00b7;
				case 10:
					if (!renderingData.postProcessingEnabled)
					{
						num = 22;
						break;
					}
					goto IL_00a1;
				case 8:
					((global::ShinySSRR.ShinySSRR.SSRBackfacesPass)(backfacesPass)).Setup((ShinyScreenSpaceRaytracedReflections)(SSRPass.settings));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(backfacesPass));
					goto IL_01af;
				case 21:
					if (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->colorFormat == (RenderTextureFormat)(1))
					{
						return;
					}
					num = 6;
					break;
				case 7:
					num2 = 0;
					goto IL_046a;
				case 13:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0476;
				case 19:
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(renderPass));
					return;
				case 6:
					if (((global::ShinySSRR.ShinySSRR.SSRPass)(renderPass)).Setup((ScriptableRenderer)(renderer), (global::ShinySSRR.ShinySSRR)(this), (RaytracingPreset)((int)raytracingPreset), (Camera)(camera)))
					{
						num = 20;
						break;
					}
					return;
				case 5:
					isSmoothnessMetallicPassActive = (byte)num5 != 0;
					num = ((!enableScreenSpaceNormalsPass) ? 13 : 16);
					break;
				case 16:
					num4 = (((useDeferred ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0476;
				default:
					installed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					global::ShinySSRR.ShinySSRR.SSRPass.PurgeDeadCameras();
					if (isEnabled)
					{
						num = 17;
						break;
					}
					return;
				case 15:
					if (((VolumeParameter<bool>)(SSRPass.settings.transparencySupport)).value)
					{
						num = 14;
						break;
					}
					goto IL_0265;
				case 17:
					isDeferredActive = useDeferred;
					num = ((!customSmoothnessMetallicPass) ? 7 : 9);
					break;
				case 14:
					if ((int)(((VolumeParameter<LayerMask>)(SSRPass.settings.transparentLayerMask)).value) != 0)
					{
						num = 2;
						break;
					}
					goto IL_0265;
				case 23:
					isUsingScreenSpaceNormals = (byte)num3 != 0;
					camera = renderingData.cameraData.camera;
					if ((((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraLayerMask)))->value & ((1) << ExprUtility.And((((GameObject)(((UnityEngine.Component)(camera)).gameObject)).layer), (31)))) != 0)
					{
						num = 10;
						break;
					}
					return;
				case 2:
					((global::ShinySSRR.ShinySSRR.DepthRenderPass)(depthRenderPass)).Setup(((int)(((VolumeParameter<LayerMask>)(SSRPass.settings.transparentLayerMask)).value)));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(depthRenderPass));
					goto IL_020a;
				case 22:
					if (!ignorePostProcessingOption)
					{
						return;
					}
					goto IL_00a1;
				case 9:
					num2 = (((useDeferred ? 1 : 0) == 0) ? 1 : 0);
					goto IL_046a;
				case 18:
					{
						if (ignoreReflectionProbes)
						{
							num = 4;
							break;
						}
						goto IL_034b;
					}
					IL_00a1:
					num = 18;
					break;
					IL_020a:
					num = 3;
					break;
					IL_0215:
					num = 15;
					break;
					IL_0265:
					num = 1;
					break;
					IL_01af:
					num = 19;
					break;
					IL_0476:
					num3 = num4;
					num = 23;
					break;
					IL_046a:
					num5 = num2;
					num = 5;
					break;
					IL_00b7:
					if (isSmoothnessMetallicPassActive)
					{
						num = 11;
						break;
					}
					goto IL_0215;
					IL_034b:
					num = 21;
					break;
				}
			}
		}

		private void CheckSkyboxBaker()
		{
			Camera camera = default;
						goto __obf_state_68_default;
			__obf_state_68_1:
				skyboxBaker = Misc.FindObjectOfType<SkyboxBaker>((((byte)(1))) != 0);
				if (!(UnityEngine.Object)(skyboxBaker) != (UnityEngine.Object)(null))
				{
					goto __obf_state_68_0;
				}
				return;
			__obf_state_68_0:
				camera = Camera.main;
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_68_2;
			__obf_state_68_default:
				if ((UnityEngine.Object)(skyboxBaker) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_68_1;
			__obf_state_68_2:
				skyboxBaker = ((GameObject)(((UnityEngine.Component)(camera)).gameObject)).AddComponent<SkyboxBaker>();
				return;


		}

		public void Refresh()
		{
			Reflections.needUpdateMaterials = (byte)(1) != 0;
		}

		public static void RegisterExcludeReflections(ExcludeReflections o)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!excludedReflections.Contains(o))
					{
						break;
					}
					return;
				case 0:
					excludedReflections.Add(o);
					return;
				}
				num = 0;
			}
		}

		public static void UnregisterExcludeReflections(ExcludeReflections o)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					excludedReflections.Remove(o);
					return;
				}
				if (excludedReflections.Contains(o))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void RegisterTransparentSupport(ShinyTansparentSupport o)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					transparentSupport.Add(o);
					return;
				}
				if (!transparentSupport.Contains(o))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void UnregisterTransparentSupport(ShinyTansparentSupport o)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (transparentSupport.Contains(o))
					{
						break;
					}
					return;
				case 0:
					transparentSupport.Remove(o);
					return;
				}
				num = 0;
			}
		}
	}
}

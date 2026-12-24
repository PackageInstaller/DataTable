namespace UnityEngine.Rendering.Universal
{
	public sealed class AdditionalLightBudget : IDisposable
	{
		internal const byte k_CandidateBit = 1;

		internal const byte k_ShadowBit = 2;

		internal const byte k_CulledBit = 4;

		internal const byte k_ShadowDeniedBit = 8;

		internal const byte k_ExemptBit = 16;

		internal const int k_PriorityShift = 5;

		public const float k_DefaultOverdrawBudget = 4f;

		public const int k_DefaultMaxShadowLights = 8;

		private static float s_OverdrawBudget = 4f;

		private static int s_MaxShadowLights = 8;

		private static readonly ProfilerMarker s_EvaluateMarker = new ProfilerMarker("AdditionalLightBudget.Evaluate");

		private static AdditionalLightBudget s_PendingShadows;

		private static bool[] s_ShadowDenied = Array.Empty<bool>();

		private static int s_ShadowDeniedCount;

		private readonly bool m_Enabled;

		private readonly int m_ExemptMask;

		private NativeArray<byte> m_Lights;

		private NativeArray<float4> m_LightParams;

		private NativeArray<float2> m_Measures;

		private NativeArray<float> m_MeanLit;

		private NativeArray<float4> m_SampleTable;

		private JobHandle m_Handle;

		private int m_LightOffset;

		private int m_LightCount;

		private int m_VisibleLightCount;

		public static float overdrawBudget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2303))
				{
					return WrappersManagerImpl.GetPatch(2303).__Gen_Wrap_388();
				}
				return s_OverdrawBudget;
			}
		}

		public static int maxShadowLights
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2304))
				{
					return WrappersManagerImpl.GetPatch(2304).__Gen_Wrap_396();
				}
				return s_MaxShadowLights;
			}
		}

		public static bool runtimeEnabled { get; set; } = true;

		public static void SetParams(float overdrawBudget, int maxShadowLights)
		{
			if (WrappersManagerImpl.IsPatched(2305))
			{
				WrappersManagerImpl.GetPatch(2305).__Gen_Wrap_766(overdrawBudget, maxShadowLights);
				return;
			}
			s_OverdrawBudget = overdrawBudget;
			s_MaxShadowLights = maxShadowLights;
		}

		private static bool ShouldEvaluate(Camera camera, CameraType cameraType, bool singleView, bool enabled)
		{
			if (WrappersManagerImpl.IsPatched(2306))
			{
				return WrappersManagerImpl.GetPatch(2306).__Gen_Wrap_767(camera, cameraType, singleView, enabled);
			}
			if (!singleView || !enabled || !runtimeEnabled)
			{
				return false;
			}
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			if (asset != null && asset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
			{
				return false;
			}
			if (s_OverdrawBudget < 0f && s_MaxShadowLights < 0)
			{
				return false;
			}
			switch (cameraType)
			{
			case CameraType.SceneView:
				return true;
			case CameraType.Game:
				if (Application.isPlaying)
				{
					return camera == Camera.main;
				}
				break;
			}
			return false;
		}

		private static bool IsExempt(Light light, int exemptMask)
		{
			if (WrappersManagerImpl.IsPatched(2308))
			{
				return WrappersManagerImpl.GetPatch(2308).__Gen_Wrap_229(light, exemptMask);
			}
			if (exemptMask != 0 && light != null)
			{
				return (light.cullingMask & ~exemptMask) == 0;
			}
			return false;
		}

		private static int GetPriority(Light light)
		{
			if (WrappersManagerImpl.IsPatched(2309))
			{
				return WrappersManagerImpl.GetPatch(2309).__Gen_Wrap_12(light);
			}
			if (light != null && light.TryGetComponent<UniversalAdditionalLightData>(out var component))
			{
				return (int)component.BudgetPriority;
			}
			return 1;
		}

		internal static void ResetShadows()
		{
			if (WrappersManagerImpl.IsPatched(2311))
			{
				WrappersManagerImpl.GetPatch(2311).__Gen_Wrap_262();
				return;
			}
			s_PendingShadows = null;
			s_ShadowDeniedCount = 0;
		}

		internal static bool IsShadowDenied(int visibleLightIndex)
		{
			if (WrappersManagerImpl.IsPatched(2312))
			{
				return WrappersManagerImpl.GetPatch(2312).__Gen_Wrap_714(visibleLightIndex);
			}
			if (s_PendingShadows != null)
			{
				AdditionalLightBudget additionalLightBudget = s_PendingShadows;
				s_PendingShadows = null;
				additionalLightBudget.ApplyShadows();
			}
			if (visibleLightIndex < s_ShadowDeniedCount)
			{
				return s_ShadowDenied[visibleLightIndex];
			}
			return false;
		}

		private void ApplyShadows()
		{
			if (WrappersManagerImpl.IsPatched(2313))
			{
				WrappersManagerImpl.GetPatch(2313).__Gen_Wrap_1(this);
				return;
			}
			m_Handle.Complete();
			if (s_ShadowDenied.Length < m_VisibleLightCount)
			{
				s_ShadowDenied = new bool[m_VisibleLightCount];
			}
			Array.Clear(s_ShadowDenied, 0, m_VisibleLightCount);
			for (int i = 0; i < m_LightCount; i++)
			{
				s_ShadowDenied[m_LightOffset + i] = (m_Lights[i] & 8) != 0;
			}
			s_ShadowDeniedCount = m_VisibleLightCount;
		}

		internal AdditionalLightBudget(bool enabled, int exemptMask)
		{
			m_Enabled = enabled;
			m_ExemptMask = exemptMask;
		}

		private void EnsureCapacity(int count)
		{
			if (WrappersManagerImpl.IsPatched(2314))
			{
				WrappersManagerImpl.GetPatch(2314).__Gen_Wrap_14(this, count);
				return;
			}
			if (!m_SampleTable.IsCreated)
			{
				m_SampleTable = CreateSampleTable();
			}
			if (!m_Lights.IsCreated || m_Lights.Length < count)
			{
				int length = math.max(32, (count + 31) & -32);
				DisposeArrays();
				m_Lights = new NativeArray<byte>(length, Allocator.Persistent);
				m_LightParams = new NativeArray<float4>(length, Allocator.Persistent);
				m_Measures = new NativeArray<float2>(length, Allocator.Persistent);
				m_MeanLit = new NativeArray<float>(length, Allocator.Persistent);
			}
		}

		private static NativeArray<float4> CreateSampleTable()
		{
			if (WrappersManagerImpl.IsPatched(2315))
			{
				return WrappersManagerImpl.GetPatch(2315).__Gen_Wrap_769();
			}
			NativeArray<float4> result = new NativeArray<float4>(16, Allocator.Persistent);
			for (int i = 0; i < 4; i++)
			{
				float4 value = 0f;
				float4 value2 = 0f;
				float4 value3 = 0f;
				float4 value4 = 0f;
				for (int j = 0; j < 4; j++)
				{
					int num = i * 4 + j;
					math.sincos((float)num * 2.3999631f, out var s, out var c);
					value[j] = c;
					value2[j] = s;
					value3[j] = math.pow(math.frac(((float)num + 0.5f) * 0.7548777f), 1f / 3f);
					value4[j] = ((float)num + 0.5f) / 16f;
				}
				result[i * 4] = value;
				result[i * 4 + 1] = value2;
				result[i * 4 + 2] = value3;
				result[i * 4 + 3] = value4;
			}
			return result;
		}

		private void DisposeArrays()
		{
			if (WrappersManagerImpl.IsPatched(2316))
			{
				WrappersManagerImpl.GetPatch(2316).__Gen_Wrap_1(this);
				return;
			}
			if (m_Lights.IsCreated)
			{
				m_Lights.Dispose();
			}
			if (m_LightParams.IsCreated)
			{
				m_LightParams.Dispose();
			}
			if (m_Measures.IsCreated)
			{
				m_Measures.Dispose();
			}
			if (m_MeanLit.IsCreated)
			{
				m_MeanLit.Dispose();
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2317))
			{
				WrappersManagerImpl.GetPatch(2317).__Gen_Wrap_1(this);
				return;
			}
			m_Handle.Complete();
			if (s_PendingShadows == this)
			{
				s_PendingShadows = null;
			}
			DisposeArrays();
			if (m_SampleTable.IsCreated)
			{
				m_SampleTable.Dispose();
			}
		}

		internal JobHandle Schedule(ref RenderingData renderingData, int viewCount, int lightOffset, int lightCount, NativeArray<InclusiveRange> tileRanges, int rangesPerItem, int2 screenResolution, int tileWidth, int2 tileResolution, float4x4 worldToView, float2 viewPlaneHalfSize, JobHandle dependency)
		{
			if (WrappersManagerImpl.IsPatched(2318))
			{
				return WrappersManagerImpl.GetPatch(2318).__Gen_Wrap_771(this, ref renderingData, viewCount, lightOffset, lightCount, tileRanges, rangesPerItem, screenResolution, tileWidth, tileResolution, worldToView, viewPlaneHalfSize, dependency);
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			Camera camera = cameraData.camera;
			bool flag = ShouldEvaluate(camera, cameraData.cameraType, viewCount == 1, m_Enabled);
			if (!flag)
			{
				return dependency;
			}
			using (s_EvaluateMarker.Auto())
			{
				m_Handle.Complete();
				EnsureCapacity(lightCount);
				NativeArray<VisibleLight> visibleLights = renderingData.lightData.visibleLights;
				for (int i = 0; i < lightCount; i++)
				{
					ref VisibleLight reference = ref visibleLights.UnsafeElementAt(lightOffset + i);
					bool flag2 = reference.lightType == LightType.Spot;
					byte value = 0;
					float4 value2 = float4.zero;
					if (flag2 || reference.lightType == LightType.Point)
					{
						value = 1;
						Light light = reference.light;
						if (light != null && light.shadows != LightShadows.None && !Mathf.Approximately(light.shadowStrength, 0f))
						{
							value |= 2;
						}
						if (IsExempt(light, m_ExemptMask))
						{
							value |= 0x10;
						}
						value |= (byte)(GetPriority(light) << 5);
						Color finalColor = reference.finalColor;
						float x = 0.2126f * finalColor.r + 0.7152f * finalColor.g + 0.0722f * finalColor.b;
						value2 = new float4(x, 0f, 1f, -1f);
						if (flag2)
						{
							Vector4 lightAttenuation = new Vector4(0f, 1f, 0f, 1f);
							UniversalRenderPipeline.GetSpotAngleAttenuation(reference.spotAngle, (light != null) ? new float?(light.innerSpotAngle) : ((float?)null), ref lightAttenuation);
							value2 = new float4(x, lightAttenuation.z, lightAttenuation.w, Mathf.Cos(reference.spotAngle * 0.5f * (MathF.PI / 180f)));
						}
					}
					m_Lights[i] = value;
					m_LightParams[i] = value2;
				}
				NativeArray<VisibleLight> subArray = visibleLights.GetSubArray(lightOffset, lightCount);
				JobHandle job = new AdditionalLightBudgetMeasureJob
				{
					visibleLights = subArray,
					lights = m_Lights,
					lightParams = m_LightParams,
					sampleTable = m_SampleTable,
					meanLit = m_MeanLit,
					worldToView = worldToView,
					viewPlaneHalfSize = viewPlaneHalfSize,
					near = camera.nearClipPlane,
					far = camera.farClipPlane,
					isOrthographic = camera.orthographic
				}.ScheduleParallel(lightCount, 4, default);
				AdditionalLightBudgetJob jobData = new AdditionalLightBudgetJob
				{
					tileRanges = tileRanges,
					lights = m_Lights,
					meanLit = m_MeanLit,
					measures = m_Measures,
					lightCount = lightCount,
					rangesPerItem = rangesPerItem,
					tileWidth = tileWidth,
					screenResolution = screenResolution,
					tileResolution = tileResolution,
					overdrawBudget = s_OverdrawBudget,
					maxShadowLights = s_MaxShadowLights,
					clearCulledRanges = flag
				};
				m_Handle = IJobExtensions.Schedule(jobData, JobHandle.CombineDependencies(job, dependency));
				m_LightOffset = lightOffset;
				m_LightCount = lightCount;
				m_VisibleLightCount = visibleLights.Length;
				if (flag)
				{
					s_PendingShadows = this;
				}
				return m_Handle;
			}
		}
	}
}

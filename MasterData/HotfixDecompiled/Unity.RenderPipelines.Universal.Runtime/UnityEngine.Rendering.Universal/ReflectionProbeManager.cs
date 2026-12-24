namespace UnityEngine.Rendering.Universal
{
	internal struct ReflectionProbeManager : IDisposable
	{
		private struct CachedProbe
		{
			public uint updateCount;

			public Hash128 imageContentsHash;

			public int size;

			public int mipCount;

			public unsafe fixed int dataIndices[7];

			public unsafe fixed int levels[7];

			public Texture texture;

			public int lastUsed;

			public Vector4 hdrData;
		}

		private static class ShaderProperties
		{
			public static readonly int BoxMin = Shader.PropertyToID("urp_ReflProbes_BoxMin");

			public static readonly int BoxMax = Shader.PropertyToID("urp_ReflProbes_BoxMax");

			public static readonly int ProbePosition = Shader.PropertyToID("urp_ReflProbes_ProbePosition");

			public static readonly int MipScaleOffset = Shader.PropertyToID("urp_ReflProbes_MipScaleOffset");

			public static readonly int Count = Shader.PropertyToID("urp_ReflProbes_Count");

			public static readonly int Atlas = Shader.PropertyToID("urp_ReflProbes_Atlas");
		}

		private int2 m_Resolution;

		private RenderTexture m_AtlasTexture0;

		private RenderTexture m_AtlasTexture1;

		private BuddyAllocator m_AtlasAllocator;

		private Dictionary<int, CachedProbe> m_Cache;

		private Dictionary<int, int> m_WarningCache;

		private List<int> m_NeedsUpdate;

		private List<int> m_NeedsRemove;

		private Vector4[] m_BoxMax;

		private Vector4[] m_BoxMin;

		private Vector4[] m_ProbePosition;

		private Vector4[] m_MipScaleOffset;

		private const int k_MaxMipCount = 7;

		public RenderTexture atlasRT
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2094))
				{
					return WrappersManagerImpl.GetPatch(2094).__Gen_Wrap_680(ref this);
				}
				return m_AtlasTexture0;
			}
		}

		public static ReflectionProbeManager Create()
		{
			if (WrappersManagerImpl.IsPatched(2095))
			{
				return WrappersManagerImpl.GetPatch(2095).__Gen_Wrap_682();
			}
			ReflectionProbeManager result = default;
			result.Init();
			return result;
		}

		private void Init()
		{
			if (WrappersManagerImpl.IsPatched(2096))
			{
				WrappersManagerImpl.GetPatch(2096).__Gen_Wrap_681(ref this);
				return;
			}
			int maxVisibleReflectionProbes = UniversalRenderPipeline.maxVisibleReflectionProbes;
			m_Resolution = 1;
			GraphicsFormat graphicsFormat = GraphicsFormat.B10G11R11_UFloatPack32;
			if (!SystemInfo.IsFormatSupported(graphicsFormat, FormatUsage.Render))
			{
				graphicsFormat = GraphicsFormat.R16G16B16A16_SFloat;
			}
			m_AtlasTexture0 = new RenderTexture(new RenderTextureDescriptor
			{
				width = m_Resolution.x,
				height = m_Resolution.y,
				volumeDepth = 1,
				dimension = TextureDimension.Tex2D,
				graphicsFormat = graphicsFormat,
				useMipMap = false,
				msaaSamples = 1
			});
			m_AtlasTexture0.name = "URP Reflection Probe Atlas";
			m_AtlasTexture0.filterMode = FilterMode.Bilinear;
			m_AtlasTexture0.hideFlags = HideFlags.HideAndDontSave;
			m_AtlasTexture0.Create();
			m_AtlasTexture1 = new RenderTexture(m_AtlasTexture0.descriptor);
			m_AtlasTexture1.name = "URP Reflection Probe Atlas";
			m_AtlasTexture1.filterMode = FilterMode.Bilinear;
			m_AtlasTexture1.hideFlags = HideFlags.HideAndDontSave;
			m_AtlasAllocator = new BuddyAllocator(math.floorlog2(SystemInfo.maxTextureSize) - 2, 2);
			m_Cache = new Dictionary<int, CachedProbe>(maxVisibleReflectionProbes);
			m_WarningCache = new Dictionary<int, int>(maxVisibleReflectionProbes);
			m_NeedsUpdate = new List<int>(maxVisibleReflectionProbes);
			m_NeedsRemove = new List<int>(maxVisibleReflectionProbes);
			m_BoxMax = new Vector4[maxVisibleReflectionProbes];
			m_BoxMin = new Vector4[maxVisibleReflectionProbes];
			m_ProbePosition = new Vector4[maxVisibleReflectionProbes];
			m_MipScaleOffset = new Vector4[maxVisibleReflectionProbes * 7];
		}

		public unsafe void UpdateGpuData(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2098))
			{
				WrappersManagerImpl.GetPatch(2098).__Gen_Wrap_683(ref this, cmd, ref renderingData);
				return;
			}
			NativeArray<VisibleReflectionProbe> visibleReflectionProbes = renderingData.cullResults.visibleReflectionProbes;
			int num = math.min(visibleReflectionProbes.Length, UniversalRenderPipeline.maxVisibleReflectionProbes);
			int renderedFrameCount = Time.renderedFrameCount;
			int key;
			foreach (KeyValuePair<int, CachedProbe> item3 in m_Cache)
			{
				item3.Deconstruct(out key, out var value);
				int item = key;
				CachedProbe cachedProbe = value;
				if (Math.Abs(cachedProbe.lastUsed - renderedFrameCount) <= 1 && (bool)cachedProbe.texture && cachedProbe.size == cachedProbe.texture.width)
				{
					continue;
				}
				m_NeedsRemove.Add(item);
				for (int i = 0; i < 7; i++)
				{
					if (cachedProbe.dataIndices[i] != -1)
					{
						m_AtlasAllocator.Free(new BuddyAllocation(cachedProbe.levels[i], cachedProbe.dataIndices[i]));
					}
				}
			}
			foreach (int item4 in m_NeedsRemove)
			{
				m_Cache.Remove(item4);
			}
			m_NeedsRemove.Clear();
			foreach (KeyValuePair<int, int> item5 in m_WarningCache)
			{
				item5.Deconstruct(out key, out var value2);
				int item2 = key;
				if (Math.Abs(value2 - renderedFrameCount) > 1)
				{
					m_NeedsRemove.Add(item2);
				}
			}
			foreach (int item6 in m_NeedsRemove)
			{
				m_WarningCache.Remove(item6);
			}
			m_NeedsRemove.Clear();
			bool flag = false;
			int2 int5 = math.int2(0, 0);
			for (int j = 0; j < num; j++)
			{
				VisibleReflectionProbe visibleReflectionProbe = visibleReflectionProbes[j];
				Texture texture = visibleReflectionProbe.texture;
				int instanceID = visibleReflectionProbe.reflectionProbe.GetInstanceID();
				bool flag2 = m_Cache.TryGetValue(instanceID, out var value3);
				if (!texture)
				{
					continue;
				}
				if (!flag2)
				{
					value3.size = texture.width;
					int num2 = math.ceillog2(value3.size * 4) + 1;
					int num3 = m_AtlasAllocator.levelCount + 2 - num2;
					value3.mipCount = math.min(num2, 7);
					value3.texture = texture;
					int k;
					for (k = 0; k < value3.mipCount; k++)
					{
						int num4 = math.min(num3 + k, m_AtlasAllocator.levelCount - 1);
						if (!m_AtlasAllocator.TryAllocate(num4, out var allocation))
						{
							break;
						}
						value3.levels[k] = allocation.level;
						value3.dataIndices[k] = allocation.index;
						int4 int6 = (int4)(GetScaleOffset(num4, allocation.index, includePadding: true) * m_Resolution.xyxy);
						int5 = math.max(int5, int6.zw + int6.xy);
					}
					if (k < value3.mipCount)
					{
						if (!m_WarningCache.ContainsKey(instanceID))
						{
							flag = true;
						}
						m_WarningCache[instanceID] = renderedFrameCount;
						for (int l = 0; l < k; l++)
						{
							m_AtlasAllocator.Free(new BuddyAllocation(value3.levels[l], value3.dataIndices[l]));
						}
						for (int m = 0; m < 7; m++)
						{
							value3.dataIndices[m] = -1;
						}
						continue;
					}
					for (; k < 7; k++)
					{
						value3.dataIndices[k] = -1;
					}
				}
				if (!flag2 || value3.updateCount != texture.updateCount)
				{
					value3.updateCount = texture.updateCount;
					m_NeedsUpdate.Add(instanceID);
				}
				if (visibleReflectionProbe.reflectionProbe.refreshMode == ReflectionProbeRefreshMode.EveryFrame)
				{
					value3.lastUsed = -1;
				}
				else
				{
					value3.lastUsed = renderedFrameCount;
				}
				value3.hdrData = visibleReflectionProbe.hdrData;
				m_Cache[instanceID] = value3;
			}
			if (math.any(m_Resolution < int5))
			{
				int5 = math.max(m_Resolution, math.ceilpow2(int5));
				RenderTextureDescriptor descriptor = m_AtlasTexture0.descriptor;
				descriptor.width = int5.x;
				descriptor.height = int5.y;
				m_AtlasTexture1.width = int5.x;
				m_AtlasTexture1.height = int5.y;
				m_AtlasTexture1.Create();
				if (m_AtlasTexture0.width != 1)
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						Graphics.CopyTexture(m_AtlasTexture0, 0, 0, 0, 0, m_Resolution.x, m_Resolution.y, m_AtlasTexture1, 0, 0, 0, 0);
					}
					else
					{
						Graphics.Blit(m_AtlasTexture0, m_AtlasTexture1, (float2)m_Resolution / (float2)int5, Vector2.zero);
					}
				}
				m_AtlasTexture0.Release();
				RenderTexture atlasTexture = m_AtlasTexture1;
				RenderTexture atlasTexture2 = m_AtlasTexture0;
				m_AtlasTexture0 = atlasTexture;
				m_AtlasTexture1 = atlasTexture2;
				m_Resolution = int5;
			}
			for (int n = 0; n < num; n++)
			{
				VisibleReflectionProbe visibleReflectionProbe2 = visibleReflectionProbes[n];
				int instanceID2 = visibleReflectionProbe2.reflectionProbe.GetInstanceID();
				if (m_Cache.TryGetValue(instanceID2, out var value4))
				{
					m_BoxMax[n] = new Vector4(visibleReflectionProbe2.bounds.max.x, visibleReflectionProbe2.bounds.max.y, visibleReflectionProbe2.bounds.max.z, visibleReflectionProbe2.blendDistance);
					m_BoxMin[n] = new Vector4(visibleReflectionProbe2.bounds.min.x, visibleReflectionProbe2.bounds.min.y, visibleReflectionProbe2.bounds.min.z, visibleReflectionProbe2.importance);
					m_ProbePosition[n] = new Vector4(visibleReflectionProbe2.localToWorldMatrix.m03, visibleReflectionProbe2.localToWorldMatrix.m13, visibleReflectionProbe2.localToWorldMatrix.m23, (visibleReflectionProbe2.isBoxProjection ? 1 : (-1)) * value4.mipCount);
					for (int num5 = 0; num5 < value4.mipCount; num5++)
					{
						m_MipScaleOffset[n * 7 + num5] = GetScaleOffset(value4.levels[num5], value4.dataIndices[num5], includePadding: false);
					}
				}
			}
			if (flag)
			{
				Debug.LogWarning("A number of reflection probes have been skipped due to the reflection probe atlas being full.\nTo fix this, you can decrease the number or resolution of probes.");
			}
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.UpdateReflectionProbeAtlas)))
			{
				cmd.SetRenderTarget(m_AtlasTexture0);
				foreach (int item7 in m_NeedsUpdate)
				{
					CachedProbe cachedProbe2 = m_Cache[item7];
					for (int num6 = 0; num6 < cachedProbe2.mipCount; num6++)
					{
						int num7 = cachedProbe2.levels[num6];
						int dataIndex = cachedProbe2.dataIndices[num6];
						float4 scaleOffset = GetScaleOffset(num7, dataIndex, includePadding: true);
						int num8 = (1 << m_AtlasAllocator.levelCount + 1 - num7) - 2;
						Blitter.BlitCubeToOctahedral2DQuadWithPadding(cmd, cachedProbe2.texture, new Vector2(num8, num8), scaleOffset, num6, bilinear: true, 2, cachedProbe2.hdrData);
					}
				}
				cmd.SetGlobalVectorArray(ShaderProperties.BoxMin, m_BoxMin);
				cmd.SetGlobalVectorArray(ShaderProperties.BoxMax, m_BoxMax);
				cmd.SetGlobalVectorArray(ShaderProperties.ProbePosition, m_ProbePosition);
				cmd.SetGlobalVectorArray(ShaderProperties.MipScaleOffset, m_MipScaleOffset);
				cmd.SetGlobalFloat(ShaderProperties.Count, num);
				cmd.SetGlobalTexture(ShaderProperties.Atlas, m_AtlasTexture0);
			}
			m_NeedsUpdate.Clear();
		}

		private float4 GetScaleOffset(int level, int dataIndex, bool includePadding)
		{
			if (WrappersManagerImpl.IsPatched(2099))
			{
				return WrappersManagerImpl.GetPatch(2099).__Gen_Wrap_684(ref this, level, dataIndex, includePadding);
			}
			int num = 1 << m_AtlasAllocator.levelCount + 1 - level;
			uint2 uint5 = SpaceFillingCurves.DecodeMorton2D((uint)dataIndex);
			float2 xy = (float)(num - ((!includePadding) ? 2 : 0)) / (float2)m_Resolution;
			float2 zw = ((float2)uint5 * (float)num + ((!includePadding) ? 1 : 0)) / m_Resolution;
			return math.float4(xy, zw);
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2100))
			{
				WrappersManagerImpl.GetPatch(2100).__Gen_Wrap_681(ref this);
				return;
			}
			if ((bool)m_AtlasTexture0)
			{
				m_AtlasTexture0.Release();
			}
			this = default;
		}
	}
}

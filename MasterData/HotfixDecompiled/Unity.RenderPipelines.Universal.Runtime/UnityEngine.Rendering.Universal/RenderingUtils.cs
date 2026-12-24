namespace UnityEngine.Rendering.Universal
{
	public static class RenderingUtils
	{
		private static List<ShaderTagId> m_LegacyShaderPassNames = new List<ShaderTagId>
		{
			new ShaderTagId("Always"),
			new ShaderTagId("ForwardBase"),
			new ShaderTagId("PrepassBase"),
			new ShaderTagId("Vertex"),
			new ShaderTagId("VertexLMRGBM"),
			new ShaderTagId("VertexLM")
		};

		private static AttachmentDescriptor s_EmptyAttachment = new AttachmentDescriptor(GraphicsFormat.None);

		private static Mesh s_FullscreenMesh = null;

		public static bool overlayCamClearOptimize = true;

		public static bool overlayCameraCopyColorOptimize = true;

		public static bool motionVectorsOptimize = false;

		public static bool depthNormalPassForceClose = false;

		public static bool fixGPUProjectionDoubleJitter = true;

		public static bool fixGPUProjectionJitterFlip = true;

		private static bool s_EnableDepthRTReuseFix = true;

		private static Material s_ErrorMaterial;

		private static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport = new Dictionary<RenderTextureFormat, bool>();

		private static Dictionary<GraphicsFormat, Dictionary<FormatUsage, bool>> m_GraphicsFormatSupport = new Dictionary<GraphicsFormat, Dictionary<FormatUsage, bool>>();

		private static readonly Dictionary<(GraphicsFormat format, int samples, bool shadowMap), DepthBits> s_AllocatedDepthBits = new Dictionary<(GraphicsFormat, int, bool), DepthBits>();

		internal static AttachmentDescriptor emptyAttachment
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1655))
				{
					return WrappersManagerImpl.GetPatch(1655).__Gen_Wrap_498();
				}
				return s_EmptyAttachment;
			}
		}

		public static bool EnableDepthRTReuseFix
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(143))
				{
					return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_40();
				}
				return s_EnableDepthRTReuseFix;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2198))
				{
					WrappersManagerImpl.GetPatch(2198).__Gen_Wrap_52(value);
				}
				else if (s_EnableDepthRTReuseFix != value)
				{
					s_EnableDepthRTReuseFix = value;
					if (!value)
					{
						s_AllocatedDepthBits.Clear();
					}
				}
			}
		}

		[Obsolete("Use Blitter.BlitCameraTexture instead of CommandBuffer.DrawMesh(fullscreenMesh, ...)")]
		public static Mesh fullscreenMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(120))
				{
					return WrappersManagerImpl.GetPatch(120).__Gen_Wrap_32();
				}
				if (s_FullscreenMesh != null)
				{
					return s_FullscreenMesh;
				}
				float y = 1f;
				float y2 = 0f;
				s_FullscreenMesh = new Mesh
				{
					name = "Fullscreen Quad"
				};
				s_FullscreenMesh.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(1f, 1f, 0f)
				});
				s_FullscreenMesh.SetUVs(0, new List<Vector2>
				{
					new Vector2(0f, y2),
					new Vector2(0f, y),
					new Vector2(1f, y2),
					new Vector2(1f, y)
				});
				s_FullscreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
				s_FullscreenMesh.UploadMeshData(markNoLongerReadable: true);
				return s_FullscreenMesh;
			}
		}

		internal static bool useStructuredBuffer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1805))
				{
					return WrappersManagerImpl.GetPatch(1805).__Gen_Wrap_40();
				}
				return false;
			}
		}

		private static Material errorMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2200))
				{
					return WrappersManagerImpl.GetPatch(2200).__Gen_Wrap_28();
				}
				if (s_ErrorMaterial == null)
				{
					try
					{
						s_ErrorMaterial = new Material(Shader.Find("Hidden/Universal Render Pipeline/FallbackError"));
					}
					catch
					{
					}
				}
				return s_ErrorMaterial;
			}
		}

		internal static bool SupportsLightLayers(GraphicsDeviceType type)
		{
			if (WrappersManagerImpl.IsPatched(2199))
			{
				return WrappersManagerImpl.GetPatch(2199).__Gen_Wrap_707(type);
			}
			return type != GraphicsDeviceType.OpenGLES2;
		}

		public static void SetViewAndProjectionMatrices(CommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices)
		{
			if (WrappersManagerImpl.IsPatched(233))
			{
				WrappersManagerImpl.GetPatch(233).__Gen_Wrap_75(cmd, viewMatrix, projectionMatrix, setInverseMatrices);
				return;
			}
			Matrix4x4 value = projectionMatrix * viewMatrix;
			cmd.SetGlobalMatrix(ShaderPropertyId.viewMatrix, viewMatrix);
			cmd.SetGlobalMatrix(ShaderPropertyId.projectionMatrix, projectionMatrix);
			cmd.SetGlobalMatrix(ShaderPropertyId.viewAndProjectionMatrix, value);
			if (setInverseMatrices)
			{
				Matrix4x4 matrix4x = Matrix4x4.Inverse(viewMatrix);
				Matrix4x4 matrix4x2 = Matrix4x4.Inverse(projectionMatrix);
				Matrix4x4 value2 = matrix4x * matrix4x2;
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewMatrix, matrix4x);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseProjectionMatrix, matrix4x2);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewAndProjectionMatrix, value2);
			}
		}

		internal static void SetScaleBiasRt(CommandBuffer cmd, in RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1577))
			{
				WrappersManagerImpl.GetPatch(1577).__Gen_Wrap_468(cmd, ref renderingData);
				return;
			}
			ScriptableRenderer renderer = renderingData.cameraData.renderer;
			CameraData cameraData = renderingData.cameraData;
			float num = ((cameraData.cameraType != CameraType.Game || !(renderer.cameraColorTargetHandle.nameID == BuiltinRenderTextureType.CameraTarget) || !(cameraData.camera.targetTexture == null)) ? (-1f) : 1f);
			Vector4 value = ((num < 0f) ? new Vector4(num, 1f, -1f, 1f) : new Vector4(num, 0f, 1f, 1f));
			cmd.SetGlobalVector(Shader.PropertyToID("_ScaleBiasRt"), value);
		}

		[IDTag(1)]
		internal static void Blit(CommandBuffer cmd, RTHandle source, Rect viewport, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, Material material, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1962))
			{
				WrappersManagerImpl.GetPatch(1962).__Gen_Wrap_626(cmd, source, viewport, destination, loadAction, storeAction, clearFlag, clearColor, material, passIndex);
				return;
			}
			Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
			CoreUtils.SetRenderTarget(cmd, destination, loadAction, storeAction, ClearFlag.None, Color.clear);
			cmd.SetViewport(viewport);
			Blitter.BlitTexture(cmd, source, vector, material, passIndex);
		}

		[IDTag(0)]
		internal static void Blit(CommandBuffer cmd, RTHandle source, Rect viewport, RTHandle destinationColor, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle destinationDepthStencil, RenderBufferLoadAction depthStencilLoadAction, RenderBufferStoreAction depthStencilStoreAction, ClearFlag clearFlag, Color clearColor, Material material, int passIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1961))
			{
				WrappersManagerImpl.GetPatch(1961).__Gen_Wrap_625(cmd, source, viewport, destinationColor, colorLoadAction, colorStoreAction, destinationDepthStencil, depthStencilLoadAction, depthStencilStoreAction, clearFlag, clearColor, material, passIndex);
				return;
			}
			Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
			CoreUtils.SetRenderTarget(cmd, destinationColor, colorLoadAction, colorStoreAction, destinationDepthStencil, depthStencilLoadAction, depthStencilStoreAction, clearFlag, clearColor);
			cmd.SetViewport(viewport);
			Blitter.BlitTexture(cmd, source, vector, material, passIndex);
		}

		internal static void FinalBlit(CommandBuffer cmd, ref CameraData cameraData, RTHandle source, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int passIndex)
		{
			if (WrappersManagerImpl.IsPatched(1912))
			{
				WrappersManagerImpl.GetPatch(1912).__Gen_Wrap_608(cmd, ref cameraData, source, destination, loadAction, storeAction, material, passIndex);
				return;
			}
			bool flag = !cameraData.isSceneViewCamera;
			Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
			Vector4 scaleBias = ((flag && cameraData.targetTexture == null && SystemInfo.graphicsUVStartsAtTop) ? new Vector4(vector.x, 0f - vector.y, 0f, vector.y) : new Vector4(vector.x, vector.y, 0f, 0f));
			CoreUtils.SetRenderTarget(cmd, destination, loadAction, storeAction, ClearFlag.None, Color.clear);
			if (flag)
			{
				cmd.SetViewport(cameraData.pixelRect);
			}
			if (GL.wireframe && cameraData.isSceneViewCamera)
			{
				cmd.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, loadAction, storeAction, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				cmd.Blit(source.nameID, destination.nameID);
			}
			else if (source.rt == null)
			{
				Blitter.BlitTexture(cmd, source.nameID, scaleBias, material, passIndex);
			}
			else
			{
				Blitter.BlitTexture(cmd, source, scaleBias, material, passIndex);
			}
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal static void RenderObjectsWithError(ScriptableRenderContext context, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags)
		{
			if (WrappersManagerImpl.IsPatched(2201))
			{
				WrappersManagerImpl.GetPatch(2201).__Gen_Wrap_708(context, ref cullResults, camera, filterSettings, sortFlags);
			}
			else if (!(errorMaterial == null))
			{
				SortingSettings sortingSettings = new SortingSettings(camera);
				sortingSettings.criteria = sortFlags;
				SortingSettings sortingSettings2 = sortingSettings;
				DrawingSettings drawingSettings = new DrawingSettings(m_LegacyShaderPassNames[0], sortingSettings2);
				drawingSettings.perObjectData = PerObjectData.None;
				drawingSettings.overrideMaterial = errorMaterial;
				drawingSettings.overrideMaterialPassIndex = 0;
				DrawingSettings drawingSettings2 = drawingSettings;
				for (int i = 1; i < m_LegacyShaderPassNames.Count; i++)
				{
					drawingSettings2.SetShaderPassName(i, m_LegacyShaderPassNames[i]);
				}
				context.DrawRenderers(cullResults, ref drawingSettings2, ref filterSettings);
			}
		}

		internal static void ClearSystemInfoCache()
		{
			if (WrappersManagerImpl.IsPatched(2202))
			{
				WrappersManagerImpl.GetPatch(2202).__Gen_Wrap_262();
				return;
			}
			s_AllocatedDepthBits.Clear();
			m_RenderTextureFormatSupport.Clear();
			m_GraphicsFormatSupport.Clear();
		}

		public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			if (WrappersManagerImpl.IsPatched(2203))
			{
				return WrappersManagerImpl.GetPatch(2203).__Gen_Wrap_709(format);
			}
			if (!m_RenderTextureFormatSupport.TryGetValue(format, out var value))
			{
				value = SystemInfo.SupportsRenderTextureFormat(format);
				m_RenderTextureFormatSupport.Add(format, value);
			}
			return value;
		}

		public static bool SupportsGraphicsFormat(GraphicsFormat format, FormatUsage usage)
		{
			if (WrappersManagerImpl.IsPatched(700))
			{
				return WrappersManagerImpl.GetPatch(700).__Gen_Wrap_279(format, usage);
			}
			bool value = false;
			if (!m_GraphicsFormatSupport.TryGetValue(format, out var value2))
			{
				value2 = new Dictionary<FormatUsage, bool>();
				value = SystemInfo.IsFormatSupported(format, usage);
				value2.Add(usage, value);
				m_GraphicsFormatSupport.Add(format, value2);
			}
			else if (!value2.TryGetValue(usage, out value))
			{
				value = SystemInfo.IsFormatSupported(format, usage);
				value2.Add(usage, value);
			}
			return value;
		}

		internal static int GetLastValidColorBufferIndex(RenderTargetIdentifier[] colorBuffers)
		{
			if (WrappersManagerImpl.IsPatched(2204))
			{
				return WrappersManagerImpl.GetPatch(2204).__Gen_Wrap_12(colorBuffers);
			}
			int num = colorBuffers.Length - 1;
			while (num >= 0 && !(colorBuffers[num] != 0))
			{
				num--;
			}
			return num;
		}

		[Obsolete("Use RTHandles for colorBuffers")]
		[IDTag(1)]
		internal static uint GetValidColorBufferCount(RenderTargetIdentifier[] colorBuffers)
		{
			if (WrappersManagerImpl.IsPatched(1601))
			{
				return WrappersManagerImpl.GetPatch(1601).__Gen_Wrap_289(colorBuffers);
			}
			uint num = 0u;
			if (colorBuffers != null)
			{
				RenderTargetIdentifier renderTargetIdentifier = 0;
				for (int i = 0; i < colorBuffers.Length; i++)
				{
					if (colorBuffers[i] != renderTargetIdentifier)
					{
						num++;
					}
				}
			}
			return num;
		}

		[IDTag(0)]
		internal static uint GetValidColorBufferCount(RTHandle[] colorBuffers)
		{
			if (WrappersManagerImpl.IsPatched(1445))
			{
				return WrappersManagerImpl.GetPatch(1445).__Gen_Wrap_289(colorBuffers);
			}
			uint num = 0u;
			if (colorBuffers != null)
			{
				foreach (RTHandle rTHandle in colorBuffers)
				{
					if (rTHandle != null && rTHandle.nameID != 0)
					{
						num++;
					}
				}
			}
			return num;
		}

		[Obsolete("Use RTHandles for colorBuffers")]
		[IDTag(0)]
		internal static bool IsMRT(RenderTargetIdentifier[] colorBuffers)
		{
			if (WrappersManagerImpl.IsPatched(2205))
			{
				return WrappersManagerImpl.GetPatch(2205).__Gen_Wrap_0(colorBuffers);
			}
			return GetValidColorBufferCount(colorBuffers) > 1;
		}

		[IDTag(1)]
		internal static bool IsMRT(RTHandle[] colorBuffers)
		{
			if (WrappersManagerImpl.IsPatched(2206))
			{
				return WrappersManagerImpl.GetPatch(2206).__Gen_Wrap_0(colorBuffers);
			}
			return GetValidColorBufferCount(colorBuffers) > 1;
		}

		[IDTag(0)]
		internal static bool Contains(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
		{
			if (WrappersManagerImpl.IsPatched(2207))
			{
				return WrappersManagerImpl.GetPatch(2207).__Gen_Wrap_710(source, value);
			}
			for (int i = 0; i < source.Length; i++)
			{
				if (source[i] == value)
				{
					return true;
				}
			}
			return false;
		}

		internal static int IndexOf(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
		{
			if (WrappersManagerImpl.IsPatched(1713))
			{
				return WrappersManagerImpl.GetPatch(1713).__Gen_Wrap_522(source, value);
			}
			for (int i = 0; i < source.Length; i++)
			{
				if (source[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		internal static uint CountDistinct(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
		{
			if (WrappersManagerImpl.IsPatched(1715))
			{
				return WrappersManagerImpl.GetPatch(1715).__Gen_Wrap_523(source, value);
			}
			uint num = 0u;
			for (int i = 0; i < source.Length; i++)
			{
				if (source[i] != value && source[i] != 0)
				{
					num++;
				}
			}
			return num;
		}

		internal static int LastValid(RenderTargetIdentifier[] source)
		{
			if (WrappersManagerImpl.IsPatched(1718))
			{
				return WrappersManagerImpl.GetPatch(1718).__Gen_Wrap_12(source);
			}
			for (int num = source.Length - 1; num >= 0; num--)
			{
				if (source[num] != 0)
				{
					return num;
				}
			}
			return -1;
		}

		[IDTag(1)]
		internal static bool Contains(ClearFlag a, ClearFlag b)
		{
			if (WrappersManagerImpl.IsPatched(2208))
			{
				return WrappersManagerImpl.GetPatch(2208).__Gen_Wrap_711(a, b);
			}
			return (a & b) == b;
		}

		internal static bool SequenceEqual(RenderTargetIdentifier[] left, RenderTargetIdentifier[] right)
		{
			if (WrappersManagerImpl.IsPatched(1717))
			{
				return WrappersManagerImpl.GetPatch(1717).__Gen_Wrap_129(left, right);
			}
			if (left.Length != right.Length)
			{
				return false;
			}
			for (int i = 0; i < left.Length; i++)
			{
				if (left[i] != right[i])
				{
					return false;
				}
			}
			return true;
		}

		internal static bool MultisampleDepthResolveSupported()
		{
			if (WrappersManagerImpl.IsPatched(1650))
			{
				return WrappersManagerImpl.GetPatch(1650).__Gen_Wrap_40();
			}
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				return false;
			}
			if (SystemInfo.supportsMultisampleResolveDepth)
			{
				return SystemInfo.supportsMultisampleResolveStencil;
			}
			return false;
		}

		internal static bool RTHandleNeedsReAlloc(RTHandle handle, in TextureDesc descriptor, bool scaled)
		{
			if (WrappersManagerImpl.IsPatched(144))
			{
				return WrappersManagerImpl.GetPatch(144).__Gen_Wrap_42(handle, ref descriptor, scaled);
			}
			if (handle == null || handle.rt == null)
			{
				return true;
			}
			if (handle.useScaling != scaled)
			{
				return true;
			}
			if (!scaled && (handle.rt.width != descriptor.width || handle.rt.height != descriptor.height))
			{
				return true;
			}
			RenderTextureDescriptor descriptor2 = handle.rt.descriptor;
			if (descriptor2.depthBufferBits == (int)descriptor.depthBufferBits && (descriptor2.depthBufferBits != 0 || descriptor.isShadowMap || descriptor2.graphicsFormat == descriptor.colorFormat) && descriptor2.dimension == descriptor.dimension && descriptor2.enableRandomWrite == descriptor.enableRandomWrite && descriptor2.useMipMap == descriptor.useMipMap && descriptor2.autoGenerateMips == descriptor.autoGenerateMips && descriptor2.msaaSamples == (int)descriptor.msaaSamples && descriptor2.bindMS == descriptor.bindTextureMS && descriptor2.useDynamicScale == descriptor.useDynamicScale && descriptor2.memoryless == descriptor.memoryless && handle.rt.filterMode == descriptor.filterMode && handle.rt.wrapMode == descriptor.wrapMode && handle.rt.anisoLevel == descriptor.anisoLevel && handle.rt.mipMapBias == descriptor.mipMapBias)
			{
				return handle.name != descriptor.name;
			}
			return true;
		}

		internal static bool RTHandleNeedsReAllocNoName(RTHandle handle, in TextureDesc descriptor, bool scaled)
		{
			if (WrappersManagerImpl.IsPatched(2209))
			{
				return WrappersManagerImpl.GetPatch(2209).__Gen_Wrap_42(handle, ref descriptor, scaled);
			}
			if (handle == null || handle.rt == null)
			{
				return true;
			}
			if (handle.useScaling != scaled)
			{
				return true;
			}
			if (!scaled && (handle.rt.width != descriptor.width || handle.rt.height != descriptor.height))
			{
				return true;
			}
			RenderTextureDescriptor descriptor2 = handle.rt.descriptor;
			if (descriptor2.depthBufferBits == (int)descriptor.depthBufferBits && (descriptor2.depthBufferBits != 0 || descriptor.isShadowMap || descriptor2.graphicsFormat == descriptor.colorFormat) && descriptor2.dimension == descriptor.dimension && descriptor2.enableRandomWrite == descriptor.enableRandomWrite && descriptor2.useMipMap == descriptor.useMipMap && descriptor2.autoGenerateMips == descriptor.autoGenerateMips && descriptor2.msaaSamples == (int)descriptor.msaaSamples && descriptor2.bindMS == descriptor.bindTextureMS && descriptor2.useDynamicScale == descriptor.useDynamicScale && descriptor2.memoryless == descriptor.memoryless && handle.rt.filterMode == descriptor.filterMode && handle.rt.wrapMode == descriptor.wrapMode && handle.rt.anisoLevel == descriptor.anisoLevel)
			{
				return handle.rt.mipMapBias != descriptor.mipMapBias;
			}
			return true;
		}

		internal static RenderTargetIdentifier GetCameraTargetIdentifier(ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1892))
			{
				return WrappersManagerImpl.GetPatch(1892).__Gen_Wrap_597(ref renderingData);
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			if (!(cameraData.targetTexture != null))
			{
				return BuiltinRenderTextureType.CameraTarget;
			}
			return new RenderTargetIdentifier(cameraData.targetTexture);
		}

		private static void ApplyDepthBitsForReuse(ref TextureDesc request, in RenderTextureDescriptor descriptor, bool isShadowMap)
		{
			DepthBits value;
			if (WrappersManagerImpl.IsPatched(142))
			{
				WrappersManagerImpl.GetPatch(142).__Gen_Wrap_41(ref request, ref descriptor, isShadowMap);
			}
			else if (EnableDepthRTReuseFix && request.depthBufferBits != DepthBits.None && s_AllocatedDepthBits.TryGetValue((descriptor.depthStencilFormat, descriptor.msaaSamples, isShadowMap), out value))
			{
				request.depthBufferBits = value;
			}
		}

		private static void RecordAllocatedDepthBits(in RenderTextureDescriptor descriptor, bool isShadowMap, RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(149))
			{
				WrappersManagerImpl.GetPatch(149).__Gen_Wrap_47(ref descriptor, isShadowMap, handle);
			}
			else if (EnableDepthRTReuseFix && descriptor.depthBufferBits != 0 && !(handle?.rt == null))
			{
				(GraphicsFormat, int, bool) key = (descriptor.depthStencilFormat, descriptor.msaaSamples, isShadowMap);
				int depthBufferBits = handle.rt.descriptor.depthBufferBits;
				if (depthBufferBits > descriptor.depthBufferBits)
				{
					s_AllocatedDepthBits[key] = (DepthBits)depthBufferBits;
				}
				else
				{
					s_AllocatedDepthBits.Remove(key);
				}
			}
		}

		[IDTag(0)]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(140))
			{
				return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_48(ref handle, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			TextureDesc request = RTHandleResourcePool.CreateTextureDesc(descriptor, TextureSizeMode.Explicit, anisoLevel, 0f, filterMode, wrapMode, name);
			ApplyDepthBitsForReuse(ref request, in descriptor, isShadowMap);
			if (RTHandleNeedsReAlloc(handle, in request, scaled: false))
			{
				if (handle != null && handle.rt != null)
				{
					AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, TextureSizeMode.Explicit, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode, handle.name), handle);
				}
				if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in request, out handle))
				{
					return true;
				}
				handle = RTHandles.Alloc(in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
				RecordAllocatedDepthBits(in descriptor, isShadowMap, handle);
				return true;
			}
			return false;
		}

		public static bool ReAllocateIfNeededNoName(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(2210))
			{
				return WrappersManagerImpl.GetPatch(2210).__Gen_Wrap_48(ref handle, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			TextureDesc request = RTHandleResourcePool.CreateTextureDesc(descriptor, TextureSizeMode.Explicit, anisoLevel, 0f, filterMode, wrapMode, name);
			ApplyDepthBitsForReuse(ref request, in descriptor, isShadowMap);
			if (RTHandleNeedsReAllocNoName(handle, in request, scaled: false))
			{
				if (handle != null && handle.rt != null)
				{
					AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, TextureSizeMode.Explicit, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode, handle.name), handle);
				}
				if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in request, out handle))
				{
					return true;
				}
				handle = RTHandles.Alloc(in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
				RecordAllocatedDepthBits(in descriptor, isShadowMap, handle);
				return true;
			}
			return false;
		}

		[IDTag(1)]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(2211))
			{
				return WrappersManagerImpl.GetPatch(2211).__Gen_Wrap_712(ref handle, scaleFactor, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			bool num = handle != null && handle.useScaling && handle.scaleFactor == scaleFactor;
			TextureDesc request = RTHandleResourcePool.CreateTextureDesc(descriptor, TextureSizeMode.Scale, anisoLevel, 0f, filterMode, wrapMode);
			ApplyDepthBitsForReuse(ref request, in descriptor, isShadowMap);
			if (!num || RTHandleNeedsReAlloc(handle, in request, scaled: true))
			{
				if (handle != null && handle.rt != null)
				{
					AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, TextureSizeMode.Scale, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode), handle);
				}
				if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in request, out handle))
				{
					return true;
				}
				handle = RTHandles.Alloc(scaleFactor, in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
				RecordAllocatedDepthBits(in descriptor, isShadowMap, handle);
				return true;
			}
			return false;
		}

		[IDTag(2)]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(2212))
			{
				return WrappersManagerImpl.GetPatch(2212).__Gen_Wrap_713(ref handle, scaleFunc, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			bool num = handle != null && handle.useScaling && handle.scaleFactor == Vector2.zero;
			TextureDesc request = RTHandleResourcePool.CreateTextureDesc(descriptor, TextureSizeMode.Functor, anisoLevel, 0f, filterMode, wrapMode);
			ApplyDepthBitsForReuse(ref request, in descriptor, isShadowMap);
			if (!num || RTHandleNeedsReAlloc(handle, in request, scaled: true))
			{
				if (handle != null && handle.rt != null)
				{
					AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, TextureSizeMode.Functor, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode), handle);
				}
				if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in request, out handle))
				{
					return true;
				}
				handle = RTHandles.Alloc(scaleFunc, in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
				RecordAllocatedDepthBits(in descriptor, isShadowMap, handle);
				return true;
			}
			return false;
		}

		public static bool SetMaxRTHandlePoolCapacity(int capacity)
		{
			if (WrappersManagerImpl.IsPatched(2213))
			{
				return WrappersManagerImpl.GetPatch(2213).__Gen_Wrap_714(capacity);
			}
			if (UniversalRenderPipeline.s_RTHandlePool == null)
			{
				return false;
			}
			UniversalRenderPipeline.s_RTHandlePool.staleResourceCapacity = capacity;
			return true;
		}

		internal static void AddStaleResourceToPoolOrRelease(TextureDesc desc, RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(145))
			{
				WrappersManagerImpl.GetPatch(145).__Gen_Wrap_45(desc, handle);
			}
			else if (!UniversalRenderPipeline.s_RTHandlePool.AddResourceToPool(in desc, handle, Time.frameCount))
			{
				RTHandles.Release(handle);
			}
		}

		[IDTag(0)]
		public static DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			if (WrappersManagerImpl.IsPatched(223))
			{
				return WrappersManagerImpl.GetPatch(223).__Gen_Wrap_68(shaderTagId, ref renderingData, sortingCriteria);
			}
			Camera camera = renderingData.cameraData.camera;
			SortingSettings sortingSettings = new SortingSettings(camera);
			sortingSettings.criteria = sortingCriteria;
			SortingSettings sortingSettings2 = sortingSettings;
			DrawingSettings result = new DrawingSettings(shaderTagId, sortingSettings2);
			result.perObjectData = renderingData.perObjectData;
			result.mainLightIndex = renderingData.lightData.mainLightIndex;
			result.enableDynamicBatching = renderingData.supportsDynamicBatching;
			result.enableInstancing = camera.cameraType != CameraType.Preview;
			return result;
		}

		[IDTag(1)]
		public static DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			if (WrappersManagerImpl.IsPatched(222))
			{
				return WrappersManagerImpl.GetPatch(222).__Gen_Wrap_69(shaderTagIdList, ref renderingData, sortingCriteria);
			}
			if (shaderTagIdList == null || shaderTagIdList.Count == 0)
			{
				Debug.LogWarning("ShaderTagId list is invalid. DrawingSettings is created with default pipeline ShaderTagId");
				return CreateDrawingSettings(new ShaderTagId("UniversalPipeline"), ref renderingData, sortingCriteria);
			}
			DrawingSettings result = CreateDrawingSettings(shaderTagIdList[0], ref renderingData, sortingCriteria);
			for (int i = 1; i < shaderTagIdList.Count; i++)
			{
				result.SetShaderPassName(i, shaderTagIdList[i]);
			}
			return result;
		}

		public static float GetRenderScale()
		{
			if (WrappersManagerImpl.IsPatched(2216))
			{
				return WrappersManagerImpl.GetPatch(2216).__Gen_Wrap_388();
			}
			UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
			if (universalRenderPipelineAsset != null)
			{
				return universalRenderPipelineAsset.renderScale;
			}
			return 1f;
		}
	}
}

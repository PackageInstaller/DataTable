namespace UnityEngine.Rendering
{
	public static class RTHandles
	{
		private static RTHandleSystem s_DefaultInstance = new RTHandleSystem();

		public static int maxWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1337))
				{
					return WrappersManagerImpl.GetPatch(1337).__Gen_Wrap_25();
				}
				return s_DefaultInstance.GetMaxWidth();
			}
		}

		public static int maxHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1338))
				{
					return WrappersManagerImpl.GetPatch(1338).__Gen_Wrap_25();
				}
				return s_DefaultInstance.GetMaxHeight();
			}
		}

		public static RTHandleProperties rtHandleProperties
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1339))
				{
					return WrappersManagerImpl.GetPatch(1339).__Gen_Wrap_442();
				}
				return s_DefaultInstance.rtHandleProperties;
			}
		}

		[IDTag(1)]
		public static RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(439))
			{
				return WrappersManagerImpl.GetPatch(439).__Gen_Wrap_185(width, height, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			return s_DefaultInstance.Alloc(width, height, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		[IDTag(5)]
		public static RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = TextureWrapMode.Repeat, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(1340))
			{
				return WrappersManagerImpl.GetPatch(1340).__Gen_Wrap_443(width, height, wrapModeU, wrapModeV, wrapModeW, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			return s_DefaultInstance.Alloc(width, height, wrapModeU, wrapModeV, wrapModeW, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		[IDTag(6)]
		public static RTHandle Alloc(in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(1341))
			{
				return WrappersManagerImpl.GetPatch(1341).__Gen_Wrap_444(ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			return s_DefaultInstance.Alloc(descriptor.width, descriptor.height, descriptor.volumeDepth, (DepthBits)descriptor.depthBufferBits, descriptor.graphicsFormat, filterMode, wrapMode, descriptor.dimension, descriptor.enableRandomWrite, descriptor.useMipMap, descriptor.autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, (MSAASamples)descriptor.msaaSamples, descriptor.bindMS, descriptor.useDynamicScale, descriptor.memoryless, descriptor.vrUsage, name);
		}

		[IDTag(2)]
		public static RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(447))
			{
				return WrappersManagerImpl.GetPatch(447).__Gen_Wrap_187(scaleFactor, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			return s_DefaultInstance.Alloc(scaleFactor, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		[IDTag(7)]
		public static RTHandle Alloc(Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(1342))
			{
				return WrappersManagerImpl.GetPatch(1342).__Gen_Wrap_445(scaleFactor, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			return s_DefaultInstance.Alloc(scaleFactor, descriptor.volumeDepth, (DepthBits)descriptor.depthBufferBits, descriptor.graphicsFormat, filterMode, wrapMode, descriptor.dimension, descriptor.enableRandomWrite, descriptor.useMipMap, descriptor.autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, (MSAASamples)descriptor.msaaSamples, descriptor.bindMS, descriptor.useDynamicScale, descriptor.memoryless, descriptor.vrUsage, name);
		}

		[IDTag(3)]
		public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(453))
			{
				return WrappersManagerImpl.GetPatch(453).__Gen_Wrap_189(scaleFunc, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			return s_DefaultInstance.Alloc(scaleFunc, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		[IDTag(8)]
		public static RTHandle Alloc(ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(1343))
			{
				return WrappersManagerImpl.GetPatch(1343).__Gen_Wrap_446(scaleFunc, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			return s_DefaultInstance.Alloc(scaleFunc, descriptor.volumeDepth, (DepthBits)descriptor.depthBufferBits, descriptor.graphicsFormat, filterMode, wrapMode, descriptor.dimension, descriptor.enableRandomWrite, descriptor.useMipMap, descriptor.autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, (MSAASamples)descriptor.msaaSamples, descriptor.bindMS, descriptor.useDynamicScale, descriptor.memoryless, descriptor.vrUsage, name);
		}

		[IDTag(9)]
		public static RTHandle Alloc(Texture tex)
		{
			if (WrappersManagerImpl.IsPatched(1344))
			{
				return WrappersManagerImpl.GetPatch(1344).__Gen_Wrap_448(tex);
			}
			return s_DefaultInstance.Alloc(tex);
		}

		[IDTag(10)]
		public static RTHandle Alloc(RenderTexture tex)
		{
			if (WrappersManagerImpl.IsPatched(1346))
			{
				return WrappersManagerImpl.GetPatch(1346).__Gen_Wrap_448(tex);
			}
			return s_DefaultInstance.Alloc(tex);
		}

		[IDTag(4)]
		public static RTHandle Alloc(RenderTargetIdentifier tex)
		{
			if (WrappersManagerImpl.IsPatched(1327))
			{
				return WrappersManagerImpl.GetPatch(1327).__Gen_Wrap_437(tex);
			}
			return s_DefaultInstance.Alloc(tex);
		}

		[IDTag(0)]
		public static RTHandle Alloc(RenderTargetIdentifier tex, string name)
		{
			if (WrappersManagerImpl.IsPatched(280))
			{
				return WrappersManagerImpl.GetPatch(280).__Gen_Wrap_113(tex, name);
			}
			return s_DefaultInstance.Alloc(tex, name);
		}

		[IDTag(11)]
		private static RTHandle Alloc(RTHandle tex)
		{
			if (WrappersManagerImpl.IsPatched(1348))
			{
				return WrappersManagerImpl.GetPatch(1348).__Gen_Wrap_448(tex);
			}
			Debug.LogError("Allocation a RTHandle from another one is forbidden.");
			return null;
		}

		public static void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
			if (WrappersManagerImpl.IsPatched(1349))
			{
				WrappersManagerImpl.GetPatch(1349).__Gen_Wrap_449(width, height, useLegacyDynamicResControl);
			}
			else
			{
				s_DefaultInstance.Initialize(width, height, useLegacyDynamicResControl);
			}
		}

		public static void Release(RTHandle rth)
		{
			if (WrappersManagerImpl.IsPatched(258))
			{
				WrappersManagerImpl.GetPatch(258).__Gen_Wrap_12(rth);
			}
			else
			{
				s_DefaultInstance.Release(rth);
			}
		}

		public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested)
		{
			if (WrappersManagerImpl.IsPatched(1351))
			{
				WrappersManagerImpl.GetPatch(1351).__Gen_Wrap_104(hwDynamicResRequested);
			}
			else
			{
				s_DefaultInstance.SetHardwareDynamicResolutionState(hwDynamicResRequested);
			}
		}

		public static void SetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1353))
			{
				WrappersManagerImpl.GetPatch(1353).__Gen_Wrap_450(width, height);
			}
			else
			{
				s_DefaultInstance.SetReferenceSize(width, height);
			}
		}

		public static void ResetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1354))
			{
				WrappersManagerImpl.GetPatch(1354).__Gen_Wrap_450(width, height);
			}
			else
			{
				s_DefaultInstance.ResetReferenceSize(width, height);
			}
		}

		public static Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1355))
			{
				return WrappersManagerImpl.GetPatch(1355).__Gen_Wrap_451(width, height);
			}
			return s_DefaultInstance.CalculateRatioAgainstMaxSize(new Vector2Int(width, height));
		}
	}
}

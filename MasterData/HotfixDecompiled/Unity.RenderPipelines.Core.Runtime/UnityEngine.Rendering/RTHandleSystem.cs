namespace UnityEngine.Rendering
{
	public class RTHandleSystem : IDisposable
	{
		internal enum ResizeMode
		{
			Auto,
			OnDemand
		}

		private bool m_HardwareDynamicResRequested;

		private HashSet<RTHandle> m_AutoSizedRTs;

		private RTHandle[] m_AutoSizedRTsArray;

		private HashSet<RTHandle> m_ResizeOnDemandRTs;

		private RTHandleProperties m_RTHandleProperties;

		private int m_MaxWidths;

		private int m_MaxHeights;

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(190))
				{
					return WrappersManagerImpl.GetPatch(190).__Gen_Wrap_83(this);
				}
				return m_RTHandleProperties;
			}
		}

		public RTHandleSystem()
		{
			m_AutoSizedRTs = new HashSet<RTHandle>();
			m_ResizeOnDemandRTs = new HashSet<RTHandle>();
			m_MaxWidths = 1;
			m_MaxHeights = 1;
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1270))
			{
				WrappersManagerImpl.GetPatch(1270).__Gen_Wrap_12(this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		public void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
			if (WrappersManagerImpl.IsPatched(1350))
			{
				WrappersManagerImpl.GetPatch(1350).__Gen_Wrap_406(this, width, height, useLegacyDynamicResControl);
				return;
			}
			if (m_AutoSizedRTs.Count != 0)
			{
				string arg = "Unreleased RTHandles:";
				foreach (RTHandle autoSizedRT in m_AutoSizedRTs)
				{
					arg = $"{arg}\n    {autoSizedRT.name}";
				}
				Debug.LogError($"RTHandle.Initialize should only be called once before allocating any Render Texture. This may be caused by an unreleased RTHandle resource.\n{arg}\n");
			}
			m_MaxWidths = width;
			m_MaxHeights = height;
			if (useLegacyDynamicResControl)
			{
				m_HardwareDynamicResRequested = true;
			}
			else
			{
				m_HardwareDynamicResRequested = DynamicResolutionHandler.instance.RequestsHardwareDynamicResolution();
			}
		}

		public void Release(RTHandle rth)
		{
			if (WrappersManagerImpl.IsPatched(259))
			{
				WrappersManagerImpl.GetPatch(259).__Gen_Wrap_7(this, rth);
			}
			else
			{
				rth?.Release();
			}
		}

		internal void Remove(RTHandle rth)
		{
			if (WrappersManagerImpl.IsPatched(261))
			{
				WrappersManagerImpl.GetPatch(261).__Gen_Wrap_7(this, rth);
			}
			else
			{
				m_AutoSizedRTs.Remove(rth);
			}
		}

		public void ResetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1265))
			{
				WrappersManagerImpl.GetPatch(1265).__Gen_Wrap_77(this, width, height);
				return;
			}
			m_MaxWidths = width;
			m_MaxHeights = height;
			SetReferenceSize(width, height, reset: true);
		}

		[IDTag(1)]
		public void SetReferenceSize(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1259))
			{
				WrappersManagerImpl.GetPatch(1259).__Gen_Wrap_77(this, width, height);
			}
			else
			{
				SetReferenceSize(width, height, reset: false);
			}
		}

		[IDTag(0)]
		public void SetReferenceSize(int width, int height, bool reset)
		{
			if (WrappersManagerImpl.IsPatched(1260))
			{
				WrappersManagerImpl.GetPatch(1260).__Gen_Wrap_406(this, width, height, reset);
				return;
			}
			m_RTHandleProperties.previousViewportSize = m_RTHandleProperties.currentViewportSize;
			m_RTHandleProperties.previousRenderTargetSize = m_RTHandleProperties.currentRenderTargetSize;
			Vector2 vector = new Vector2(GetMaxWidth(), GetMaxHeight());
			width = Mathf.Max(width, 1);
			height = Mathf.Max(height, 1);
			bool flag = (width > GetMaxWidth() || height > GetMaxHeight()) | reset;
			if (flag)
			{
				Resize(width, height, flag);
			}
			m_RTHandleProperties.currentViewportSize = new Vector2Int(width, height);
			m_RTHandleProperties.currentRenderTargetSize = new Vector2Int(GetMaxWidth(), GetMaxHeight());
			if (m_RTHandleProperties.previousViewportSize.x == 0)
			{
				m_RTHandleProperties.previousViewportSize = m_RTHandleProperties.currentViewportSize;
				m_RTHandleProperties.previousRenderTargetSize = m_RTHandleProperties.currentRenderTargetSize;
				vector = new Vector2(GetMaxWidth(), GetMaxHeight());
			}
			Vector2 vector2 = CalculateRatioAgainstMaxSize(in m_RTHandleProperties.currentViewportSize);
			if (DynamicResolutionHandler.instance.HardwareDynamicResIsEnabled() && m_HardwareDynamicResRequested)
			{
				m_RTHandleProperties.rtHandleScale = new Vector4(vector2.x, vector2.y, m_RTHandleProperties.rtHandleScale.x, m_RTHandleProperties.rtHandleScale.y);
				return;
			}
			Vector2 vector3 = m_RTHandleProperties.previousViewportSize / vector;
			m_RTHandleProperties.rtHandleScale = new Vector4(vector2.x, vector2.y, vector3.x, vector3.y);
		}

		internal Vector2 CalculateRatioAgainstMaxSize(in Vector2Int viewportSize)
		{
			if (WrappersManagerImpl.IsPatched(1262))
			{
				return WrappersManagerImpl.GetPatch(1262).__Gen_Wrap_407(this, ref viewportSize);
			}
			Vector2 vector = new Vector2(GetMaxWidth(), GetMaxHeight());
			if (DynamicResolutionHandler.instance.HardwareDynamicResIsEnabled() && m_HardwareDynamicResRequested && viewportSize != DynamicResolutionHandler.instance.finalViewport)
			{
				Vector2 scales = (Vector2)viewportSize / (Vector2)DynamicResolutionHandler.instance.finalViewport;
				vector = DynamicResolutionHandler.instance.ApplyScalesOnSize(new Vector2Int(GetMaxWidth(), GetMaxHeight()), scales);
			}
			return new Vector2((float)viewportSize.x / vector.x, (float)viewportSize.y / vector.y);
		}

		public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes)
		{
			if (WrappersManagerImpl.IsPatched(1352))
			{
				WrappersManagerImpl.GetPatch(1352).__Gen_Wrap_101(this, enableHWDynamicRes);
			}
			else
			{
				if (enableHWDynamicRes == m_HardwareDynamicResRequested)
				{
					return;
				}
				m_HardwareDynamicResRequested = enableHWDynamicRes;
				Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
				m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
				int i = 0;
				for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
				{
					RTHandle rTHandle = m_AutoSizedRTsArray[i];
					RenderTexture rT = rTHandle.m_RT;
					if ((bool)rT)
					{
						rT.Release();
						rT.useDynamicScale = m_HardwareDynamicResRequested && rTHandle.m_EnableHWDynamicScale;
						rT.Create();
					}
				}
			}
		}

		internal void SwitchResizeMode(RTHandle rth, ResizeMode mode)
		{
			if (WrappersManagerImpl.IsPatched(1253))
			{
				WrappersManagerImpl.GetPatch(1253).__Gen_Wrap_404(this, rth, mode);
			}
			else
			{
				if (!rth.useScaling)
				{
					return;
				}
				switch (mode)
				{
				case ResizeMode.OnDemand:
					m_AutoSizedRTs.Remove(rth);
					m_ResizeOnDemandRTs.Add(rth);
					break;
				case ResizeMode.Auto:
					if (m_ResizeOnDemandRTs.Contains(rth))
					{
						DemandResize(rth);
					}
					m_ResizeOnDemandRTs.Remove(rth);
					m_AutoSizedRTs.Add(rth);
					break;
				}
			}
		}

		private void DemandResize(RTHandle rth)
		{
			if (WrappersManagerImpl.IsPatched(1254))
			{
				WrappersManagerImpl.GetPatch(1254).__Gen_Wrap_7(this, rth);
				return;
			}
			RenderTexture rT = rth.m_RT;
			rth.referenceSize = new Vector2Int(m_MaxWidths, m_MaxHeights);
			Vector2Int scaledSize = rth.GetScaledSize(rth.referenceSize);
			scaledSize = Vector2Int.Max(Vector2Int.one, scaledSize);
			if (rT.width != scaledSize.x || rT.height != scaledSize.y)
			{
				rT.Release();
				rT.width = scaledSize.x;
				rT.height = scaledSize.y;
				rT.name = CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, rT.graphicsFormat, rT.dimension, rth.m_Name, rT.useMipMap, rth.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
				rT.Create();
			}
		}

		public int GetMaxWidth()
		{
			if (WrappersManagerImpl.IsPatched(449))
			{
				return WrappersManagerImpl.GetPatch(449).__Gen_Wrap_18(this);
			}
			return m_MaxWidths;
		}

		public int GetMaxHeight()
		{
			if (WrappersManagerImpl.IsPatched(450))
			{
				return WrappersManagerImpl.GetPatch(450).__Gen_Wrap_18(this);
			}
			return m_MaxHeights;
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(1271))
			{
				WrappersManagerImpl.GetPatch(1271).__Gen_Wrap_101(this, disposing);
			}
			else if (disposing)
			{
				Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
				m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
				int i = 0;
				for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
				{
					RTHandle rth = m_AutoSizedRTsArray[i];
					Release(rth);
				}
				m_AutoSizedRTs.Clear();
				Array.Resize(ref m_AutoSizedRTsArray, m_ResizeOnDemandRTs.Count);
				m_ResizeOnDemandRTs.CopyTo(m_AutoSizedRTsArray);
				int j = 0;
				for (int num2 = m_AutoSizedRTsArray.Length; j < num2; j++)
				{
					RTHandle rth2 = m_AutoSizedRTsArray[j];
					Release(rth2);
				}
				m_ResizeOnDemandRTs.Clear();
				m_AutoSizedRTsArray = null;
			}
		}

		private void Resize(int width, int height, bool sizeChanged)
		{
			if (WrappersManagerImpl.IsPatched(1261))
			{
				WrappersManagerImpl.GetPatch(1261).__Gen_Wrap_406(this, width, height, sizeChanged);
				return;
			}
			m_MaxWidths = Math.Max(width, m_MaxWidths);
			m_MaxHeights = Math.Max(height, m_MaxHeights);
			Vector2Int vector2Int = new Vector2Int(m_MaxWidths, m_MaxHeights);
			Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			int i = 0;
			for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
			{
				RTHandle rTHandle = m_AutoSizedRTsArray[i];
				rTHandle.referenceSize = vector2Int;
				RenderTexture rT = rTHandle.m_RT;
				rT.Release();
				Vector2Int scaledSize = rTHandle.GetScaledSize(vector2Int);
				rT.width = Mathf.Max(scaledSize.x, 1);
				rT.height = Mathf.Max(scaledSize.y, 1);
				rT.name = CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, rT.graphicsFormat, rT.dimension, rTHandle.m_Name, rT.useMipMap, rTHandle.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
				rT.Create();
			}
		}

		[IDTag(2)]
		public RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(440))
			{
				return WrappersManagerImpl.GetPatch(440).__Gen_Wrap_184(this, width, height, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			return Alloc(width, height, wrapMode, wrapMode, wrapMode, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		[IDTag(1)]
		public RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = TextureWrapMode.Repeat, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(441))
			{
				return WrappersManagerImpl.GetPatch(441).__Gen_Wrap_183(this, width, height, wrapModeU, wrapModeV, wrapModeW, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			bool flag = msaaSamples != MSAASamples.None;
			if (!flag && bindTextureMS)
			{
				Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
				bindTextureMS = false;
			}
			RenderTexture renderTexture;
			if (isShadowMap || depthBufferBits != DepthBits.None)
			{
				RenderTextureFormat format = ((!isShadowMap) ? RenderTextureFormat.Depth : RenderTextureFormat.Shadowmap);
				GraphicsFormat stencilFormat = ((!isShadowMap && SystemInfo.IsFormatSupported(GraphicsFormat.R8_UInt, FormatUsage.StencilSampling)) ? GraphicsFormat.R8_UInt : GraphicsFormat.None);
				renderTexture = new RenderTexture(width, height, (int)depthBufferBits, format, RenderTextureReadWrite.Linear)
				{
					hideFlags = HideFlags.HideAndDontSave,
					volumeDepth = slices,
					filterMode = filterMode,
					wrapModeU = wrapModeU,
					wrapModeV = wrapModeV,
					wrapModeW = wrapModeW,
					dimension = dimension,
					enableRandomWrite = enableRandomWrite,
					useMipMap = useMipMap,
					autoGenerateMips = autoGenerateMips,
					anisoLevel = anisoLevel,
					mipMapBias = mipMapBias,
					stencilFormat = stencilFormat,
					antiAliasing = (int)msaaSamples,
					bindTextureMS = bindTextureMS,
					useDynamicScale = (m_HardwareDynamicResRequested & useDynamicScale),
					memorylessMode = memoryless,
					vrUsage = vrUsage,
					name = CoreUtils.GetRenderTargetAutoName(width, height, slices, format, name, useMipMap, flag, msaaSamples)
				};
			}
			else
			{
				renderTexture = new RenderTexture(width, height, (int)depthBufferBits, colorFormat)
				{
					hideFlags = HideFlags.HideAndDontSave,
					volumeDepth = slices,
					filterMode = filterMode,
					wrapModeU = wrapModeU,
					wrapModeV = wrapModeV,
					wrapModeW = wrapModeW,
					dimension = dimension,
					enableRandomWrite = enableRandomWrite,
					useMipMap = useMipMap,
					autoGenerateMips = autoGenerateMips,
					anisoLevel = anisoLevel,
					mipMapBias = mipMapBias,
					antiAliasing = (int)msaaSamples,
					bindTextureMS = bindTextureMS,
					useDynamicScale = (m_HardwareDynamicResRequested & useDynamicScale),
					memorylessMode = memoryless,
					vrUsage = vrUsage,
					name = CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
				};
			}
			renderTexture.Create();
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(renderTexture);
			rTHandle.useScaling = false;
			rTHandle.m_EnableRandomWrite = enableRandomWrite;
			rTHandle.m_EnableMSAA = flag;
			rTHandle.m_EnableHWDynamicScale = useDynamicScale;
			rTHandle.m_Name = name;
			rTHandle.referenceSize = new Vector2Int(width, height);
			return rTHandle;
		}

		[IDTag(3)]
		public RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(448))
			{
				return WrappersManagerImpl.GetPatch(448).__Gen_Wrap_186(this, scaleFactor, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			int num = Mathf.Max(Mathf.RoundToInt(scaleFactor.x * (float)GetMaxWidth()), 1);
			int num2 = Mathf.Max(Mathf.RoundToInt(scaleFactor.y * (float)GetMaxHeight()), 1);
			RTHandle rTHandle = AllocAutoSizedRenderTexture(num, num2, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			rTHandle.referenceSize = new Vector2Int(num, num2);
			rTHandle.scaleFactor = scaleFactor;
			return rTHandle;
		}

		[IDTag(4)]
		public RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(454))
			{
				return WrappersManagerImpl.GetPatch(454).__Gen_Wrap_188(this, scaleFunc, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			Vector2Int vector2Int = scaleFunc(new Vector2Int(GetMaxWidth(), GetMaxHeight()));
			int num = Mathf.Max(vector2Int.x, 1);
			int num2 = Mathf.Max(vector2Int.y, 1);
			RTHandle rTHandle = AllocAutoSizedRenderTexture(num, num2, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			rTHandle.referenceSize = new Vector2Int(num, num2);
			rTHandle.scaleFunc = scaleFunc;
			return rTHandle;
		}

		private RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, DepthBits depthBufferBits, GraphicsFormat colorFormat, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, string name)
		{
			if (WrappersManagerImpl.IsPatched(451))
			{
				return WrappersManagerImpl.GetPatch(451).__Gen_Wrap_184(this, width, height, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			}
			bool flag = msaaSamples != MSAASamples.None;
			if (!flag && bindTextureMS)
			{
				Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
				bindTextureMS = false;
			}
			if (flag && enableRandomWrite)
			{
				Debug.LogWarning("RTHandle that is MSAA-enabled cannot allocate MSAA RT with 'enableRandomWrite = true'.");
				enableRandomWrite = false;
			}
			RenderTexture renderTexture;
			if (isShadowMap || depthBufferBits != DepthBits.None)
			{
				RenderTextureFormat format = ((!isShadowMap) ? RenderTextureFormat.Depth : RenderTextureFormat.Shadowmap);
				GraphicsFormat stencilFormat = ((!isShadowMap && SystemInfo.IsFormatSupported(GraphicsFormat.R8_UInt, FormatUsage.StencilSampling)) ? GraphicsFormat.R8_UInt : GraphicsFormat.None);
				renderTexture = new RenderTexture(width, height, (int)depthBufferBits, format, RenderTextureReadWrite.Linear)
				{
					hideFlags = HideFlags.HideAndDontSave,
					volumeDepth = slices,
					filterMode = filterMode,
					wrapMode = wrapMode,
					dimension = dimension,
					enableRandomWrite = enableRandomWrite,
					useMipMap = useMipMap,
					autoGenerateMips = autoGenerateMips,
					anisoLevel = anisoLevel,
					mipMapBias = mipMapBias,
					antiAliasing = (int)msaaSamples,
					bindTextureMS = bindTextureMS,
					useDynamicScale = (m_HardwareDynamicResRequested & useDynamicScale),
					memorylessMode = memoryless,
					stencilFormat = stencilFormat,
					vrUsage = vrUsage,
					name = CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
				};
			}
			else
			{
				renderTexture = new RenderTexture(width, height, (int)depthBufferBits, colorFormat)
				{
					hideFlags = HideFlags.HideAndDontSave,
					volumeDepth = slices,
					filterMode = filterMode,
					wrapMode = wrapMode,
					dimension = dimension,
					enableRandomWrite = enableRandomWrite,
					useMipMap = useMipMap,
					autoGenerateMips = autoGenerateMips,
					anisoLevel = anisoLevel,
					mipMapBias = mipMapBias,
					antiAliasing = (int)msaaSamples,
					bindTextureMS = bindTextureMS,
					useDynamicScale = (m_HardwareDynamicResRequested & useDynamicScale),
					memorylessMode = memoryless,
					vrUsage = vrUsage,
					name = CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
				};
			}
			renderTexture.Create();
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(renderTexture);
			rTHandle.m_EnableMSAA = flag;
			rTHandle.m_EnableRandomWrite = enableRandomWrite;
			rTHandle.useScaling = true;
			rTHandle.m_EnableHWDynamicScale = useDynamicScale;
			rTHandle.m_Name = name;
			m_AutoSizedRTs.Add(rTHandle);
			return rTHandle;
		}

		[IDTag(7)]
		public RTHandle Alloc(RenderTexture texture)
		{
			if (WrappersManagerImpl.IsPatched(1347))
			{
				return WrappersManagerImpl.GetPatch(1347).__Gen_Wrap_447(this, texture);
			}
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(texture);
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_Name = texture.name;
			return rTHandle;
		}

		[IDTag(6)]
		public RTHandle Alloc(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1345))
			{
				return WrappersManagerImpl.GetPatch(1345).__Gen_Wrap_447(this, texture);
			}
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetTexture(texture);
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_Name = texture.name;
			return rTHandle;
		}

		[IDTag(5)]
		public RTHandle Alloc(RenderTargetIdentifier texture)
		{
			if (WrappersManagerImpl.IsPatched(1328))
			{
				return WrappersManagerImpl.GetPatch(1328).__Gen_Wrap_436(this, texture);
			}
			return Alloc(texture, "");
		}

		[IDTag(0)]
		public RTHandle Alloc(RenderTargetIdentifier texture, string name)
		{
			if (WrappersManagerImpl.IsPatched(281))
			{
				return WrappersManagerImpl.GetPatch(281).__Gen_Wrap_112(this, texture, name);
			}
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetTexture(texture);
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_Name = name;
			return rTHandle;
		}

		[IDTag(8)]
		private static RTHandle Alloc(RTHandle tex)
		{
			if (WrappersManagerImpl.IsPatched(1356))
			{
				return WrappersManagerImpl.GetPatch(1356).__Gen_Wrap_448(tex);
			}
			Debug.LogError("Allocation a RTHandle from another one is forbidden.");
			return null;
		}

		internal string DumpRTInfo()
		{
			if (WrappersManagerImpl.IsPatched(1357))
			{
				return WrappersManagerImpl.GetPatch(1357).__Gen_Wrap_70(this);
			}
			string text = "";
			Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			int i = 0;
			for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
			{
				RenderTexture rt = m_AutoSizedRTsArray[i].rt;
				text = $"{text}\nRT ({i})\t Format: {rt.format} W: {rt.width} H {rt.height}\n";
			}
			return text;
		}
	}
}

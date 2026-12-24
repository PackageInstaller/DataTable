namespace UnityEngine.Rendering.Universal
{
	public abstract class ScriptableRenderer : IDisposable
	{
		private static class Profiling
		{
			public static class RenderBlock
			{
				private const string k_Name = "RenderPassBlock";

				public static readonly ProfilingSampler beforeRendering = new ProfilingSampler("RenderPassBlock.BeforeRendering");

				public static readonly ProfilingSampler mainRenderingOpaque = new ProfilingSampler("RenderPassBlock.MainRenderingOpaque");

				public static readonly ProfilingSampler mainRenderingTransparent = new ProfilingSampler("RenderPassBlock.MainRenderingTransparent");

				public static readonly ProfilingSampler afterRendering = new ProfilingSampler("RenderPassBlock.AfterRendering");
			}

			public static class RenderPass
			{
				private const string k_Name = "ScriptableRenderPass";

				public static readonly ProfilingSampler configure = new ProfilingSampler("ScriptableRenderPass.Configure");

				public static readonly ProfilingSampler setRenderPassAttachments = new ProfilingSampler("ScriptableRenderPass.SetRenderPassAttachments");
			}

			public static readonly ProfilingSampler setMRTAttachmentsList = new ProfilingSampler("NativeRenderPass SetNativeRenderPassMRTAttachmentList");

			public static readonly ProfilingSampler setAttachmentList = new ProfilingSampler("NativeRenderPass SetNativeRenderPassAttachmentList");

			public static readonly ProfilingSampler execute = new ProfilingSampler("NativeRenderPass ExecuteNativeRenderPass");

			public static readonly ProfilingSampler setupFrameData = new ProfilingSampler("NativeRenderPass SetupNativeRenderPassFrameData");

			private const string k_Name = "ScriptableRenderer";

			public static readonly ProfilingSampler setPerCameraShaderVariables = new ProfilingSampler("ScriptableRenderer.SetPerCameraShaderVariables");

			public static readonly ProfilingSampler sortRenderPasses = new ProfilingSampler("Sort Render Passes");

			public static readonly ProfilingSampler setupLights = new ProfilingSampler("ScriptableRenderer.SetupLights");

			public static readonly ProfilingSampler setupCamera = new ProfilingSampler("Setup Camera Parameters");

			public static readonly ProfilingSampler vfxProcessCamera = new ProfilingSampler("VFX Process Camera");

			public static readonly ProfilingSampler addRenderPasses = new ProfilingSampler("ScriptableRenderer.AddRenderPasses");

			public static readonly ProfilingSampler setupRenderPasses = new ProfilingSampler("ScriptableRenderer.SetupRenderPasses");

			public static readonly ProfilingSampler clearRenderingState = new ProfilingSampler("ScriptableRenderer.ClearRenderingState");

			public static readonly ProfilingSampler internalStartRendering = new ProfilingSampler("ScriptableRenderer.InternalStartRendering");

			public static readonly ProfilingSampler internalFinishRendering = new ProfilingSampler("ScriptableRenderer.InternalFinishRendering");

			public static readonly ProfilingSampler drawGizmos = new ProfilingSampler("DrawGizmos");

			internal static readonly ProfilingSampler beginXRRendering = new ProfilingSampler("Begin XR Rendering");

			internal static readonly ProfilingSampler endXRRendering = new ProfilingSampler("End XR Rendering");
		}

		internal struct RenderPassDescriptor
		{
			internal int w;

			internal int h;

			internal int samples;

			internal int depthID;

			internal RenderPassDescriptor(int width, int height, int sampleCount, int rtID)
			{
				w = width;
				h = height;
				samples = sampleCount;
				depthID = rtID;
			}
		}

		public class RenderingFeatures
		{
			[Obsolete("cameraStacking has been deprecated use SupportedCameraRenderTypes() in ScriptableRenderer instead.", false)]
			public bool cameraStacking { get; set; }

			public bool msaa { get; set; } = true;
		}

		private static class RenderPassBlock
		{
			public static readonly int BeforeRendering = 0;

			public static readonly int MainRenderingOpaque = 1;

			public static readonly int MainRenderingTransparent = 2;

			public static readonly int AfterRendering = 3;
		}

		internal struct RTHandleRenderTargetIdentifierCompat
		{
			public RTHandle handle;

			public RenderTargetIdentifier fallback;

			public RenderTargetIdentifier nameID;

			public bool useRTHandle
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(1720))
					{
						return WrappersManagerImpl.GetPatch(1720).__Gen_Wrap_526(ref this);
					}
					return handle != null;
				}
			}

			public RTHandleRenderTargetIdentifierCompat(RTHandle rtHandle)
			{
				handle = rtHandle;
				fallback = 0;
				if (handle != null)
				{
					nameID = new RenderTargetIdentifier(handle.nameID, 0);
				}
				else
				{
					nameID = fallback;
				}
			}

			public RTHandleRenderTargetIdentifierCompat(RenderTargetIdentifier fallbackIdentifier)
			{
				handle = null;
				fallback = fallbackIdentifier;
				if (handle != null)
				{
					nameID = new RenderTargetIdentifier(handle.nameID, 0);
				}
				else
				{
					nameID = fallback;
				}
			}
		}

		private class VFXProcessCameraPassData
		{
			internal CullingResults cullResults;

			internal Camera camera;
		}

		private class DrawGizmosPassData
		{
			public RenderingData renderingData;

			public ScriptableRenderer renderer;

			public GizmoSubset gizmoSubset;
		}

		private class BeginXRPassData
		{
			public RenderingData renderingData;

			public CameraData cameraData;
		}

		private class EndXRPassData
		{
			public RenderingData renderingData;

			public CameraData cameraData;
		}

		private class PassData
		{
			internal RenderingData renderingData;

			internal ScriptableRenderer renderer;

			internal CameraData cameraData;

			internal bool isTargetBackbuffer;
		}

		internal struct RenderBlocks : IDisposable
		{
			public struct BlockRange : IDisposable
			{
				private int m_Current;

				private int m_End;

				public int Current
				{
					get
					{
						if (WrappersManagerImpl.IsPatched(1709))
						{
							return WrappersManagerImpl.GetPatch(1709).__Gen_Wrap_520(ref this);
						}
						return m_Current;
					}
				}

				public BlockRange(int begin, int end)
				{
					m_Current = ((begin < end) ? begin : end);
					m_End = ((end >= begin) ? end : begin);
					m_Current--;
				}

				public BlockRange GetEnumerator()
				{
					if (WrappersManagerImpl.IsPatched(1708))
					{
						return WrappersManagerImpl.GetPatch(1708).__Gen_Wrap_519(ref this);
					}
					return this;
				}

				public bool MoveNext()
				{
					if (WrappersManagerImpl.IsPatched(1726))
					{
						return WrappersManagerImpl.GetPatch(1726).__Gen_Wrap_533(ref this);
					}
					return ++m_Current < m_End;
				}

				public void Dispose()
				{
					if (WrappersManagerImpl.IsPatched(1727))
					{
						WrappersManagerImpl.GetPatch(1727).__Gen_Wrap_534(ref this);
					}
				}
			}

			private NativeArray<RenderPassEvent> m_BlockEventLimits;

			private NativeArray<int> m_BlockRanges;

			private NativeArray<int> m_BlockRangeLengths;

			public RenderBlocks(List<ScriptableRenderPass> activeRenderPassQueue)
			{
				m_BlockEventLimits = new NativeArray<RenderPassEvent>(4, Allocator.Temp);
				m_BlockRanges = new NativeArray<int>(m_BlockEventLimits.Length + 1, Allocator.Temp);
				m_BlockRangeLengths = new NativeArray<int>(m_BlockRanges.Length, Allocator.Temp);
				m_BlockEventLimits[RenderPassBlock.BeforeRendering] = RenderPassEvent.BeforeRenderingPrePasses;
				m_BlockEventLimits[RenderPassBlock.MainRenderingOpaque] = RenderPassEvent.AfterRenderingOpaques;
				m_BlockEventLimits[RenderPassBlock.MainRenderingTransparent] = RenderPassEvent.AfterRenderingPostProcessing;
				m_BlockEventLimits[RenderPassBlock.AfterRendering] = (RenderPassEvent)int.MaxValue;
				FillBlockRanges(activeRenderPassQueue);
				m_BlockEventLimits.Dispose();
				for (int i = 0; i < m_BlockRanges.Length - 1; i++)
				{
					m_BlockRangeLengths[i] = m_BlockRanges[i + 1] - m_BlockRanges[i];
				}
			}

			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(1731))
				{
					WrappersManagerImpl.GetPatch(1731).__Gen_Wrap_538(ref this);
					return;
				}
				m_BlockRangeLengths.Dispose();
				m_BlockRanges.Dispose();
			}

			private void FillBlockRanges(List<ScriptableRenderPass> activeRenderPassQueue)
			{
				if (WrappersManagerImpl.IsPatched(1745))
				{
					WrappersManagerImpl.GetPatch(1745).__Gen_Wrap_545(ref this, activeRenderPassQueue);
					return;
				}
				int index = 0;
				int i = 0;
				m_BlockRanges[index++] = 0;
				for (int j = 0; j < m_BlockEventLimits.Length - 1; j++)
				{
					for (; i < activeRenderPassQueue.Count && activeRenderPassQueue[i].renderPassEvent < m_BlockEventLimits[j]; i++)
					{
					}
					m_BlockRanges[index++] = i;
				}
				m_BlockRanges[index] = activeRenderPassQueue.Count;
			}

			public int GetLength(int index)
			{
				if (WrappersManagerImpl.IsPatched(1705))
				{
					return WrappersManagerImpl.GetPatch(1705).__Gen_Wrap_517(ref this, index);
				}
				return m_BlockRangeLengths[index];
			}

			public BlockRange GetRange(int index)
			{
				if (WrappersManagerImpl.IsPatched(1707))
				{
					return WrappersManagerImpl.GetPatch(1707).__Gen_Wrap_518(ref this, index);
				}
				return new BlockRange(m_BlockRanges[index], m_BlockRanges[index + 1]);
			}
		}

		private const int kRenderPassMapSize = 10;

		private const int kRenderPassMaxCount = 20;

		private int m_LastBeginSubpassPassIndex;

		private Dictionary<Hash128, int[]> m_MergeableRenderPassesMap = new Dictionary<Hash128, int[]>(10);

		private int[][] m_MergeableRenderPassesMapArrays;

		private Hash128[] m_PassIndexToPassHash = new Hash128[20];

		private Dictionary<Hash128, int> m_RenderPassesAttachmentCount = new Dictionary<Hash128, int>(10);

		private AttachmentDescriptor[] m_ActiveColorAttachmentDescriptors = new AttachmentDescriptor[8]
		{
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment,
			RenderingUtils.emptyAttachment
		};

		private AttachmentDescriptor m_ActiveDepthAttachmentDescriptor;

		private bool[] m_IsActiveColorAttachmentTransient = new bool[8];

		internal RenderBufferStoreAction[] m_FinalColorStoreAction = new RenderBufferStoreAction[8];

		internal RenderBufferStoreAction m_FinalDepthStoreAction;

		internal bool hasReleasedRTs = true;

		internal static ScriptableRenderer current = null;

		private StoreActionsOptimization m_StoreActionsOptimizationSetting;

		private static bool m_UseOptimizedStoreActions = false;

		private const int k_RenderPassBlockCount = 4;

		protected static readonly RTHandle k_CameraTarget = RTHandles.Alloc(BuiltinRenderTextureType.CameraTarget);

		private List<ScriptableRenderPass> m_ActiveRenderPassQueue = new List<ScriptableRenderPass>(32);

		private List<ScriptableRendererFeature> m_RendererFeatures = new List<ScriptableRendererFeature>(10);

		private RTHandleRenderTargetIdentifierCompat m_CameraColorTarget;

		private RTHandleRenderTargetIdentifierCompat m_CameraDepthTarget;

		private RTHandleRenderTargetIdentifierCompat m_CameraResolveTarget;

		private bool m_FirstTimeCameraColorTargetIsBound = true;

		private bool m_FirstTimeCameraDepthTargetIsBound = true;

		private bool m_IsPipelineExecuting;

		internal bool disableNativeRenderPassInFeatures;

		internal bool useRenderPassEnabled;

		private static RenderTargetIdentifier[] m_ActiveColorAttachments = new RenderTargetIdentifier[8] { 0, 0, 0, 0, 0, 0, 0, 0 };

		private static RenderTargetIdentifier m_ActiveDepthAttachment;

		private static RenderBufferStoreAction[] m_ActiveColorStoreActions = new RenderBufferStoreAction[8];

		private static RenderBufferStoreAction m_ActiveDepthStoreAction = RenderBufferStoreAction.Store;

		private static RenderTargetIdentifier[][] m_TrimmedColorAttachmentCopies = new RenderTargetIdentifier[9][]
		{
			new RenderTargetIdentifier[0],
			new RenderTargetIdentifier[1] { 0 },
			new RenderTargetIdentifier[2] { 0, 0 },
			new RenderTargetIdentifier[3] { 0, 0, 0 },
			new RenderTargetIdentifier[4] { 0, 0, 0, 0 },
			new RenderTargetIdentifier[5] { 0, 0, 0, 0, 0 },
			new RenderTargetIdentifier[6] { 0, 0, 0, 0, 0, 0 },
			new RenderTargetIdentifier[7] { 0, 0, 0, 0, 0, 0, 0 },
			new RenderTargetIdentifier[8] { 0, 0, 0, 0, 0, 0, 0, 0 }
		};

		private static Plane[] s_Planes = new Plane[6];

		private static Vector4[] s_VectorPlanes = new Vector4[6];

		[Obsolete("cameraDepth has been renamed to cameraDepthTarget. (UnityUpgradable) -> cameraDepthTarget")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public RenderTargetIdentifier cameraDepth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1627))
				{
					return WrappersManagerImpl.GetPatch(1627).__Gen_Wrap_71(this);
				}
				return m_CameraDepthTarget.nameID;
			}
		}

		protected ProfilingSampler profilingExecute { get; set; }

		internal DebugHandler DebugHandler { get; }

		[Obsolete("Use cameraColorTargetHandle")]
		public RenderTargetIdentifier cameraColorTarget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(230))
				{
					return WrappersManagerImpl.GetPatch(230).__Gen_Wrap_71(this);
				}
				if (!m_IsPipelineExecuting)
				{
					Debug.LogError("You can only call cameraColorTarget inside the scope of a ScriptableRenderPass. Otherwise the pipeline camera target texture might have not been created or might have already been disposed.");
					return BuiltinRenderTextureType.None;
				}
				return m_CameraColorTarget.nameID;
			}
		}

		public RTHandle cameraColorTargetHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(118))
				{
					return WrappersManagerImpl.GetPatch(118).__Gen_Wrap_31(this);
				}
				if (!m_IsPipelineExecuting)
				{
					Debug.LogError("You can only call cameraColorTarget inside the scope of a ScriptableRenderPass. Otherwise the pipeline camera target texture might have not been created or might have already been disposed.");
					return null;
				}
				return m_CameraColorTarget.handle;
			}
		}

		[Obsolete("Use cameraDepthTargetHandle")]
		public RenderTargetIdentifier cameraDepthTarget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1669))
				{
					return WrappersManagerImpl.GetPatch(1669).__Gen_Wrap_71(this);
				}
				if (!m_IsPipelineExecuting)
				{
					Debug.LogError("You can only call cameraDepthTarget inside the scope of a ScriptableRenderPass. Otherwise the pipeline camera target texture might have not been created or might have already been disposed.");
					return BuiltinRenderTextureType.None;
				}
				return m_CameraDepthTarget.nameID;
			}
		}

		public RTHandle cameraDepthTargetHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(119))
				{
					return WrappersManagerImpl.GetPatch(119).__Gen_Wrap_31(this);
				}
				if (!m_IsPipelineExecuting)
				{
					Debug.LogError("You can only call cameraDepthTarget inside the scope of a ScriptableRenderPass. Otherwise the pipeline camera target texture might have not been created or might have already been disposed.");
					return null;
				}
				return m_CameraDepthTarget.handle;
			}
		}

		public List<ScriptableRendererFeature> rendererFeatures
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(795))
				{
					return WrappersManagerImpl.GetPatch(795).__Gen_Wrap_314(this);
				}
				return m_RendererFeatures;
			}
		}

		protected List<ScriptableRenderPass> activeRenderPassQueue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(772))
				{
					return WrappersManagerImpl.GetPatch(772).__Gen_Wrap_307(this);
				}
				return m_ActiveRenderPassQueue;
			}
		}

		public RenderingFeatures supportedRenderingFeatures { get; set; } = new RenderingFeatures();

		public GraphicsDeviceType[] unsupportedGraphicsDeviceTypes { get; set; } = new GraphicsDeviceType[0];

		internal bool useDepthPriming { get; set; }

		internal bool stripShadowsOffVariants { get; set; }

		internal bool stripAdditionalLightOffVariants { get; set; }

		internal void ResetNativeRenderPassFrameData()
		{
			if (WrappersManagerImpl.IsPatched(1628))
			{
				WrappersManagerImpl.GetPatch(1628).__Gen_Wrap_1(this);
				return;
			}
			if (m_MergeableRenderPassesMapArrays == null)
			{
				m_MergeableRenderPassesMapArrays = new int[10][];
			}
			for (int i = 0; i < 10; i++)
			{
				if (m_MergeableRenderPassesMapArrays[i] == null)
				{
					m_MergeableRenderPassesMapArrays[i] = new int[20];
				}
				for (int j = 0; j < 20; j++)
				{
					m_MergeableRenderPassesMapArrays[i][j] = -1;
				}
			}
		}

		internal void SetupNativeRenderPassFrameData(ref CameraData cameraData, bool isRenderPassEnabled)
		{
			if (WrappersManagerImpl.IsPatched(1629))
			{
				WrappersManagerImpl.GetPatch(1629).__Gen_Wrap_491(this, ref cameraData, isRenderPassEnabled);
				return;
			}
			using (new ProfilingScope(null, Profiling.setupFrameData))
			{
				_ = m_ActiveRenderPassQueue.Count;
				m_MergeableRenderPassesMap.Clear();
				m_RenderPassesAttachmentCount.Clear();
				uint num = 0u;
				for (int i = 0; i < m_ActiveRenderPassQueue.Count; i++)
				{
					ScriptableRenderPass scriptableRenderPass = m_ActiveRenderPassQueue[i];
					scriptableRenderPass.renderPassQueueIndex = i;
					if (IsRenderPassEnabled(scriptableRenderPass))
					{
						RenderPassDescriptor desc = InitializeRenderPassDescriptor(ref cameraData, scriptableRenderPass);
						Hash128 hash = CreateRenderPassHash(desc, num);
						m_PassIndexToPassHash[i] = hash;
						if (!m_MergeableRenderPassesMap.ContainsKey(hash))
						{
							m_MergeableRenderPassesMap.Add(hash, m_MergeableRenderPassesMapArrays[m_MergeableRenderPassesMap.Count]);
							m_RenderPassesAttachmentCount.Add(hash, 0);
						}
						else if (m_MergeableRenderPassesMap[hash][GetValidPassIndexCount(m_MergeableRenderPassesMap[hash]) - 1] != i - 1)
						{
							num++;
							hash = CreateRenderPassHash(desc, num);
							m_PassIndexToPassHash[i] = hash;
							m_MergeableRenderPassesMap.Add(hash, m_MergeableRenderPassesMapArrays[m_MergeableRenderPassesMap.Count]);
							m_RenderPassesAttachmentCount.Add(hash, 0);
						}
						m_MergeableRenderPassesMap[hash][GetValidPassIndexCount(m_MergeableRenderPassesMap[hash])] = i;
					}
				}
				for (int j = 0; j < m_ActiveRenderPassQueue.Count; j++)
				{
					m_ActiveRenderPassQueue[j].m_ColorAttachmentIndices = new NativeArray<int>(8, Allocator.Temp);
					m_ActiveRenderPassQueue[j].m_InputAttachmentIndices = new NativeArray<int>(8, Allocator.Temp);
				}
			}
		}

		internal void UpdateFinalStoreActions(int[] currentMergeablePasses, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1639))
			{
				WrappersManagerImpl.GetPatch(1639).__Gen_Wrap_492(this, currentMergeablePasses, ref cameraData);
				return;
			}
			for (int i = 0; i < m_FinalColorStoreAction.Length; i++)
			{
				m_FinalColorStoreAction[i] = RenderBufferStoreAction.Store;
			}
			m_FinalDepthStoreAction = RenderBufferStoreAction.Store;
			foreach (int num in currentMergeablePasses)
			{
				if (!m_UseOptimizedStoreActions || num == -1)
				{
					break;
				}
				ScriptableRenderPass scriptableRenderPass = m_ActiveRenderPassQueue[num];
				int num2;
				if (scriptableRenderPass.overrideCameraTarget)
				{
					num2 = GetFirstAllocatedRTHandle(scriptableRenderPass).rt.descriptor.msaaSamples;
				}
				else
				{
					num2 = ((cameraData.targetTexture != null) ? cameraData.targetTexture.descriptor.msaaSamples : cameraData.cameraTargetDescriptor.msaaSamples);
				}
				for (int k = 0; k < m_FinalColorStoreAction.Length; k++)
				{
					if (m_FinalColorStoreAction[k] == RenderBufferStoreAction.Store || m_FinalColorStoreAction[k] == RenderBufferStoreAction.StoreAndResolve || scriptableRenderPass.overriddenColorStoreActions[k])
					{
						m_FinalColorStoreAction[k] = scriptableRenderPass.colorStoreActions[k];
					}
					if (num2 > 1)
					{
						if (m_FinalColorStoreAction[k] == RenderBufferStoreAction.Store)
						{
							m_FinalColorStoreAction[k] = RenderBufferStoreAction.StoreAndResolve;
						}
						else if (m_FinalColorStoreAction[k] == RenderBufferStoreAction.DontCare)
						{
							m_FinalColorStoreAction[k] = RenderBufferStoreAction.Resolve;
						}
					}
				}
				if (m_FinalDepthStoreAction == RenderBufferStoreAction.Store || (m_FinalDepthStoreAction == RenderBufferStoreAction.StoreAndResolve && scriptableRenderPass.depthStoreAction == RenderBufferStoreAction.Resolve) || scriptableRenderPass.overriddenDepthStoreAction)
				{
					m_FinalDepthStoreAction = scriptableRenderPass.depthStoreAction;
				}
			}
		}

		internal void SetNativeRenderPassMRTAttachmentList(ScriptableRenderPass renderPass, ref CameraData cameraData, bool needCustomCameraColorClear, ClearFlag cameraClearFlag)
		{
			if (WrappersManagerImpl.IsPatched(1640))
			{
				WrappersManagerImpl.GetPatch(1640).__Gen_Wrap_495(this, renderPass, ref cameraData, needCustomCameraColorClear, cameraClearFlag);
				return;
			}
			using (new ProfilingScope(null, Profiling.setMRTAttachmentsList))
			{
				int renderPassQueueIndex = renderPass.renderPassQueueIndex;
				Hash128 key = m_PassIndexToPassHash[renderPassQueueIndex];
				int[] array = m_MergeableRenderPassesMap[key];
				if (array.First() != renderPassQueueIndex)
				{
					return;
				}
				m_RenderPassesAttachmentCount[key] = 0;
				UpdateFinalStoreActions(array, ref cameraData);
				int num = 0;
				bool flag = false;
				int[] array2 = array;
				foreach (int num2 in array2)
				{
					if (num2 == -1)
					{
						break;
					}
					ScriptableRenderPass scriptableRenderPass = m_ActiveRenderPassQueue[num2];
					for (int j = 0; j < scriptableRenderPass.m_ColorAttachmentIndices.Length; j++)
					{
						scriptableRenderPass.m_ColorAttachmentIndices[j] = -1;
					}
					for (int k = 0; k < scriptableRenderPass.m_InputAttachmentIndices.Length; k++)
					{
						scriptableRenderPass.m_InputAttachmentIndices[k] = -1;
					}
					uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(scriptableRenderPass.colorAttachmentHandles);
					for (int l = 0; l < validColorBufferCount; l++)
					{
						AttachmentDescriptor attachmentDescriptor = new AttachmentDescriptor((scriptableRenderPass.renderTargetFormat[l] != GraphicsFormat.None) ? scriptableRenderPass.renderTargetFormat[l] : UniversalRenderPipeline.MakeRenderTextureGraphicsFormat(cameraData.isHdrEnabled, cameraData.hdrColorBufferPrecision, Graphics.preserveFramebufferAlpha));
						RTHandle rTHandle = (scriptableRenderPass.overrideCameraTarget ? scriptableRenderPass.colorAttachmentHandles[l] : m_CameraColorTarget.handle);
						int num3 = FindAttachmentDescriptorIndexInList(rTHandle.nameID, m_ActiveColorAttachmentDescriptors);
						if (m_UseOptimizedStoreActions)
						{
							attachmentDescriptor.storeAction = m_FinalColorStoreAction[l];
						}
						if (num3 == -1)
						{
							m_ActiveColorAttachmentDescriptors[num] = attachmentDescriptor;
							bool flag2 = (scriptableRenderPass.clearFlag & ClearFlag.Color) != 0;
							m_ActiveColorAttachmentDescriptors[num].ConfigureTarget(rTHandle.nameID, !flag2, storeResults: true);
							if (((scriptableRenderPass.colorAttachmentHandles[l] == m_CameraColorTarget.handle) & needCustomCameraColorClear) && (cameraClearFlag & ClearFlag.Color) != 0)
							{
								m_ActiveColorAttachmentDescriptors[num].ConfigureClear(cameraData.backgroundColor);
							}
							else if (flag2)
							{
								m_ActiveColorAttachmentDescriptors[num].ConfigureClear(CoreUtils.ConvertSRGBToActiveColorSpace(scriptableRenderPass.clearColor));
							}
							scriptableRenderPass.m_ColorAttachmentIndices[l] = num;
							num++;
							m_RenderPassesAttachmentCount[key]++;
						}
						else
						{
							scriptableRenderPass.m_ColorAttachmentIndices[l] = num3;
						}
					}
					if (PassHasInputAttachments(scriptableRenderPass))
					{
						flag = true;
						SetupInputAttachmentIndices(scriptableRenderPass);
					}
					m_ActiveDepthAttachmentDescriptor = new AttachmentDescriptor(SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil));
					bool flag3 = (cameraClearFlag & ClearFlag.DepthStencil) != 0;
					m_ActiveDepthAttachmentDescriptor.ConfigureTarget(scriptableRenderPass.overrideCameraTarget ? scriptableRenderPass.depthAttachmentHandle.nameID : m_CameraDepthTarget.nameID, !flag3, storeResults: true);
					if (flag3)
					{
						m_ActiveDepthAttachmentDescriptor.ConfigureClear(Color.black);
					}
					if (m_UseOptimizedStoreActions)
					{
						m_ActiveDepthAttachmentDescriptor.storeAction = m_FinalDepthStoreAction;
					}
				}
				if (flag)
				{
					SetupTransientInputAttachments(m_RenderPassesAttachmentCount[key]);
				}
			}
		}

		private bool IsDepthOnlyRenderTexture(RenderTexture t)
		{
			if (WrappersManagerImpl.IsPatched(1648))
			{
				return WrappersManagerImpl.GetPatch(1648).__Gen_Wrap_129(this, t);
			}
			if (t.graphicsFormat == GraphicsFormat.None)
			{
				return true;
			}
			return false;
		}

		internal void SetNativeRenderPassAttachmentList(ScriptableRenderPass renderPass, ref CameraData cameraData, RTHandle passColorAttachment, RTHandle passDepthAttachment, ClearFlag finalClearFlag, Color finalClearColor)
		{
			if (WrappersManagerImpl.IsPatched(1649))
			{
				WrappersManagerImpl.GetPatch(1649).__Gen_Wrap_497(this, renderPass, ref cameraData, passColorAttachment, passDepthAttachment, finalClearFlag, finalClearColor);
				return;
			}
			using (new ProfilingScope(null, Profiling.setAttachmentList))
			{
				int renderPassQueueIndex = renderPass.renderPassQueueIndex;
				Hash128 key = m_PassIndexToPassHash[renderPassQueueIndex];
				int[] array = m_MergeableRenderPassesMap[key];
				if (array.First() != renderPassQueueIndex)
				{
					return;
				}
				m_RenderPassesAttachmentCount[key] = 0;
				UpdateFinalStoreActions(array, ref cameraData);
				int num = 0;
				int[] array2 = array;
				foreach (int num2 in array2)
				{
					if (num2 == -1)
					{
						break;
					}
					ScriptableRenderPass scriptableRenderPass = m_ActiveRenderPassQueue[num2];
					for (int j = 0; j < scriptableRenderPass.m_ColorAttachmentIndices.Length; j++)
					{
						scriptableRenderPass.m_ColorAttachmentIndices[j] = -1;
					}
					bool flag = cameraData.targetTexture != null;
					bool flag2 = (scriptableRenderPass.colorAttachmentHandle.rt != null && IsDepthOnlyRenderTexture(scriptableRenderPass.colorAttachmentHandle.rt)) || (flag && IsDepthOnlyRenderTexture(cameraData.targetTexture));
					AttachmentDescriptor attachmentDescriptor;
					int msaaSamples;
					RenderTargetIdentifier target;
					if (new RenderTargetIdentifier(passColorAttachment.nameID, 0) != BuiltinRenderTextureType.CameraTarget)
					{
						attachmentDescriptor = new AttachmentDescriptor(flag2 ? passColorAttachment.rt.descriptor.depthStencilFormat : passColorAttachment.rt.descriptor.graphicsFormat);
						msaaSamples = passColorAttachment.rt.descriptor.msaaSamples;
						target = passColorAttachment.nameID;
					}
					else
					{
						attachmentDescriptor = new AttachmentDescriptor((scriptableRenderPass.renderTargetFormat[0] != GraphicsFormat.None) ? scriptableRenderPass.renderTargetFormat[0] : UniversalRenderPipeline.MakeRenderTextureGraphicsFormat(cameraData.isHdrEnabled, cameraData.hdrColorBufferPrecision, Graphics.preserveFramebufferAlpha));
						msaaSamples = cameraData.cameraTargetDescriptor.msaaSamples;
						target = (flag ? new RenderTargetIdentifier(cameraData.targetTexture) : ((RenderTargetIdentifier)BuiltinRenderTextureType.CameraTarget));
					}
					attachmentDescriptor.ConfigureTarget(target, (finalClearFlag & ClearFlag.Color) == 0, storeResults: true);
					if (PassHasInputAttachments(scriptableRenderPass))
					{
						SetupInputAttachmentIndices(scriptableRenderPass);
					}
					m_ActiveDepthAttachmentDescriptor = new AttachmentDescriptor(SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil));
					ref AttachmentDescriptor activeDepthAttachmentDescriptor = ref m_ActiveDepthAttachmentDescriptor;
					RenderTargetIdentifier target2;
					if (passDepthAttachment.nameID != BuiltinRenderTextureType.CameraTarget)
					{
						target2 = passDepthAttachment.nameID;
					}
					else
					{
						target2 = (flag ? new RenderTargetIdentifier(cameraData.targetTexture.depthBuffer) : ((RenderTargetIdentifier)BuiltinRenderTextureType.Depth));
					}
					activeDepthAttachmentDescriptor.ConfigureTarget(target2, (finalClearFlag & ClearFlag.Depth) == 0, storeResults: true);
					if (finalClearFlag != ClearFlag.None)
					{
						if (cameraData.renderType != CameraRenderType.Overlay || (flag2 && (finalClearFlag & ClearFlag.Color) != 0))
						{
							attachmentDescriptor.ConfigureClear(finalClearColor);
						}
						if ((finalClearFlag & ClearFlag.Depth) != 0)
						{
							m_ActiveDepthAttachmentDescriptor.ConfigureClear(Color.black);
						}
					}
					if (msaaSamples > 1)
					{
						attachmentDescriptor.ConfigureResolveTarget(target);
						if (RenderingUtils.MultisampleDepthResolveSupported())
						{
							m_ActiveDepthAttachmentDescriptor.ConfigureResolveTarget(m_ActiveDepthAttachmentDescriptor.loadStoreTarget);
						}
					}
					if (m_UseOptimizedStoreActions)
					{
						attachmentDescriptor.storeAction = m_FinalColorStoreAction[0];
						m_ActiveDepthAttachmentDescriptor.storeAction = m_FinalDepthStoreAction;
					}
					int num3 = FindAttachmentDescriptorIndexInList(num, attachmentDescriptor, m_ActiveColorAttachmentDescriptors);
					if (num3 == -1)
					{
						scriptableRenderPass.m_ColorAttachmentIndices[0] = num;
						m_ActiveColorAttachmentDescriptors[num] = attachmentDescriptor;
						num++;
						m_RenderPassesAttachmentCount[key]++;
					}
					else
					{
						scriptableRenderPass.m_ColorAttachmentIndices[0] = num3;
					}
				}
			}
		}

		internal void ExecuteNativeRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, ref CameraData cameraData, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1652))
			{
				WrappersManagerImpl.GetPatch(1652).__Gen_Wrap_499(this, context, renderPass, ref cameraData, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.execute))
			{
				int renderPassQueueIndex = renderPass.renderPassQueueIndex;
				Hash128 key = m_PassIndexToPassHash[renderPassQueueIndex];
				int[] array = m_MergeableRenderPassesMap[key];
				int num = m_RenderPassesAttachmentCount[key];
				bool flag = (renderPass.colorAttachmentHandle.rt != null && IsDepthOnlyRenderTexture(renderPass.colorAttachmentHandle.rt)) || (cameraData.targetTexture != null && IsDepthOnlyRenderTexture(cameraData.targetTexture));
				bool flag2 = flag || !renderPass.overrideCameraTarget || (renderPass.overrideCameraTarget && renderPass.depthAttachmentHandle.nameID != BuiltinRenderTextureType.CameraTarget);
				NativeArray<AttachmentDescriptor> attachments = new NativeArray<AttachmentDescriptor>((!flag2 || flag) ? 1 : (num + 1), Allocator.Temp);
				for (int i = 0; i < num; i++)
				{
					attachments[i] = m_ActiveColorAttachmentDescriptors[i];
				}
				if (flag2 && !flag)
				{
					attachments[num] = m_ActiveDepthAttachmentDescriptor;
				}
				RenderPassDescriptor renderPassDescriptor = InitializeRenderPassDescriptor(ref cameraData, renderPass);
				int validPassIndexCount = GetValidPassIndexCount(array);
				uint subPassAttachmentIndicesCount = GetSubPassAttachmentIndicesCount(renderPass);
				NativeArray<int> colors = new NativeArray<int>((int)((!flag) ? subPassAttachmentIndicesCount : 0), Allocator.Temp);
				if (!flag)
				{
					for (int j = 0; j < subPassAttachmentIndicesCount; j++)
					{
						colors[j] = renderPass.m_ColorAttachmentIndices[j];
					}
				}
				if (validPassIndexCount == 1 || array[0] == renderPassQueueIndex)
				{
					if (PassHasInputAttachments(renderPass))
					{
						Debug.LogWarning("First pass in a RenderPass should not have input attachments.");
					}
					context.BeginRenderPass(renderPassDescriptor.w, renderPassDescriptor.h, Math.Max(renderPassDescriptor.samples, 1), attachments, (!flag2) ? (-1) : ((!flag) ? num : 0));
					attachments.Dispose();
					context.BeginSubPass(colors);
					m_LastBeginSubpassPassIndex = renderPassQueueIndex;
				}
				else if (!AreAttachmentIndicesCompatible(m_ActiveRenderPassQueue[m_LastBeginSubpassPassIndex], m_ActiveRenderPassQueue[renderPassQueueIndex]))
				{
					context.EndSubPass();
					if (PassHasInputAttachments(m_ActiveRenderPassQueue[renderPassQueueIndex]))
					{
						context.BeginSubPass(colors, m_ActiveRenderPassQueue[renderPassQueueIndex].m_InputAttachmentIndices);
					}
					else
					{
						context.BeginSubPass(colors);
					}
					m_LastBeginSubpassPassIndex = renderPassQueueIndex;
				}
				else if (PassHasInputAttachments(m_ActiveRenderPassQueue[renderPassQueueIndex]))
				{
					context.EndSubPass();
					context.BeginSubPass(colors, m_ActiveRenderPassQueue[renderPassQueueIndex].m_InputAttachmentIndices);
					m_LastBeginSubpassPassIndex = renderPassQueueIndex;
				}
				colors.Dispose();
				renderPass.Execute(context, ref renderingData);
				context.ExecuteCommandBuffer(renderingData.commandBuffer);
				renderingData.commandBuffer.Clear();
				if (validPassIndexCount == 1 || array[validPassIndexCount - 1] == renderPassQueueIndex)
				{
					context.EndSubPass();
					context.EndRenderPass();
					m_LastBeginSubpassPassIndex = 0;
				}
				for (int k = 0; k < m_ActiveColorAttachmentDescriptors.Length; k++)
				{
					m_ActiveColorAttachmentDescriptors[k] = RenderingUtils.emptyAttachment;
					m_IsActiveColorAttachmentTransient[k] = false;
				}
				m_ActiveDepthAttachmentDescriptor = RenderingUtils.emptyAttachment;
			}
		}

		internal void SetupInputAttachmentIndices(ScriptableRenderPass pass)
		{
			if (WrappersManagerImpl.IsPatched(1645))
			{
				WrappersManagerImpl.GetPatch(1645).__Gen_Wrap_38(this, pass);
				return;
			}
			int validInputAttachmentCount = GetValidInputAttachmentCount(pass);
			pass.m_InputAttachmentIndices = new NativeArray<int>(validInputAttachmentCount, Allocator.Temp);
			for (int i = 0; i < validInputAttachmentCount; i++)
			{
				pass.m_InputAttachmentIndices[i] = FindAttachmentDescriptorIndexInList(pass.m_InputAttachments[i], m_ActiveColorAttachmentDescriptors);
				if (pass.m_InputAttachmentIndices[i] == -1)
				{
					Debug.LogWarning("RenderPass Input attachment not found in the current RenderPass");
				}
				else if (!m_IsActiveColorAttachmentTransient[pass.m_InputAttachmentIndices[i]])
				{
					m_IsActiveColorAttachmentTransient[pass.m_InputAttachmentIndices[i]] = pass.IsInputAttachmentTransient(i);
				}
			}
		}

		internal void SetupTransientInputAttachments(int attachmentCount)
		{
			if (WrappersManagerImpl.IsPatched(1647))
			{
				WrappersManagerImpl.GetPatch(1647).__Gen_Wrap_14(this, attachmentCount);
				return;
			}
			for (int i = 0; i < attachmentCount; i++)
			{
				if (m_IsActiveColorAttachmentTransient[i])
				{
					m_ActiveColorAttachmentDescriptors[i].loadAction = RenderBufferLoadAction.DontCare;
					m_ActiveColorAttachmentDescriptors[i].storeAction = RenderBufferStoreAction.DontCare;
					m_ActiveColorAttachmentDescriptors[i].loadStoreTarget = BuiltinRenderTextureType.None;
				}
			}
		}

		internal static uint GetSubPassAttachmentIndicesCount(ScriptableRenderPass pass)
		{
			if (WrappersManagerImpl.IsPatched(1653))
			{
				return WrappersManagerImpl.GetPatch(1653).__Gen_Wrap_289(pass);
			}
			uint num = 0u;
			foreach (int colorAttachmentIndex in pass.m_ColorAttachmentIndices)
			{
				if (colorAttachmentIndex >= 0)
				{
					num++;
				}
			}
			return num;
		}

		internal static bool AreAttachmentIndicesCompatible(ScriptableRenderPass lastSubPass, ScriptableRenderPass currentSubPass)
		{
			if (WrappersManagerImpl.IsPatched(1654))
			{
				return WrappersManagerImpl.GetPatch(1654).__Gen_Wrap_129(lastSubPass, currentSubPass);
			}
			uint subPassAttachmentIndicesCount = GetSubPassAttachmentIndicesCount(lastSubPass);
			uint subPassAttachmentIndicesCount2 = GetSubPassAttachmentIndicesCount(currentSubPass);
			if (subPassAttachmentIndicesCount2 > subPassAttachmentIndicesCount)
			{
				return false;
			}
			uint num = 0u;
			for (int i = 0; i < subPassAttachmentIndicesCount2; i++)
			{
				for (int j = 0; j < subPassAttachmentIndicesCount; j++)
				{
					if (currentSubPass.m_ColorAttachmentIndices[i] == lastSubPass.m_ColorAttachmentIndices[j])
					{
						num++;
					}
				}
			}
			return num == subPassAttachmentIndicesCount2;
		}

		internal static uint GetValidColorAttachmentCount(AttachmentDescriptor[] colorAttachments)
		{
			if (WrappersManagerImpl.IsPatched(1656))
			{
				return WrappersManagerImpl.GetPatch(1656).__Gen_Wrap_289(colorAttachments);
			}
			uint num = 0u;
			if (colorAttachments != null)
			{
				for (int i = 0; i < colorAttachments.Length; i++)
				{
					if (colorAttachments[i] != RenderingUtils.emptyAttachment)
					{
						num++;
					}
				}
			}
			return num;
		}

		internal static int GetValidInputAttachmentCount(ScriptableRenderPass renderPass)
		{
			if (WrappersManagerImpl.IsPatched(1646))
			{
				return WrappersManagerImpl.GetPatch(1646).__Gen_Wrap_12(renderPass);
			}
			int num = renderPass.m_InputAttachments.Length;
			if (num != 8)
			{
				return num;
			}
			for (int i = 0; i < num; i++)
			{
				if (renderPass.m_InputAttachments[i] == null)
				{
					return i;
				}
			}
			return num;
		}

		[IDTag(1)]
		internal static int FindAttachmentDescriptorIndexInList(int attachmentIdx, AttachmentDescriptor attachmentDescriptor, AttachmentDescriptor[] attachmentDescriptors)
		{
			if (WrappersManagerImpl.IsPatched(1651))
			{
				return WrappersManagerImpl.GetPatch(1651).__Gen_Wrap_496(attachmentIdx, attachmentDescriptor, attachmentDescriptors);
			}
			int result = -1;
			for (int i = 0; i <= attachmentIdx; i++)
			{
				AttachmentDescriptor attachmentDescriptor2 = attachmentDescriptors[i];
				if (attachmentDescriptor2.loadStoreTarget == attachmentDescriptor.loadStoreTarget && attachmentDescriptor2.graphicsFormat == attachmentDescriptor.graphicsFormat)
				{
					result = i;
					break;
				}
			}
			return result;
		}

		[IDTag(0)]
		internal static int FindAttachmentDescriptorIndexInList(RenderTargetIdentifier target, AttachmentDescriptor[] attachmentDescriptors)
		{
			if (WrappersManagerImpl.IsPatched(1643))
			{
				return WrappersManagerImpl.GetPatch(1643).__Gen_Wrap_494(target, attachmentDescriptors);
			}
			for (int i = 0; i < attachmentDescriptors.Length; i++)
			{
				AttachmentDescriptor attachmentDescriptor = attachmentDescriptors[i];
				if (attachmentDescriptor.loadStoreTarget == target)
				{
					return i;
				}
			}
			return -1;
		}

		internal static int GetValidPassIndexCount(int[] array)
		{
			if (WrappersManagerImpl.IsPatched(1638))
			{
				return WrappersManagerImpl.GetPatch(1638).__Gen_Wrap_12(array);
			}
			if (array == null)
			{
				return 0;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == -1)
				{
					return i;
				}
			}
			return array.Length - 1;
		}

		internal static RTHandle GetFirstAllocatedRTHandle(ScriptableRenderPass pass)
		{
			if (WrappersManagerImpl.IsPatched(1635))
			{
				return WrappersManagerImpl.GetPatch(1635).__Gen_Wrap_31(pass);
			}
			for (int i = 0; i < pass.colorAttachmentHandles.Length; i++)
			{
				if (pass.colorAttachmentHandles[i].rt != null)
				{
					return pass.colorAttachmentHandles[i];
				}
			}
			return pass.colorAttachmentHandles[0];
		}

		internal static bool PassHasInputAttachments(ScriptableRenderPass renderPass)
		{
			if (WrappersManagerImpl.IsPatched(1644))
			{
				return WrappersManagerImpl.GetPatch(1644).__Gen_Wrap_0(renderPass);
			}
			if (renderPass.m_InputAttachments.Length == 8)
			{
				return renderPass.m_InputAttachments[0] != null;
			}
			return true;
		}

		[IDTag(0)]
		internal static Hash128 CreateRenderPassHash(int width, int height, int depthID, int sample, uint hashIndex)
		{
			if (WrappersManagerImpl.IsPatched(1637))
			{
				return WrappersManagerImpl.GetPatch(1637).__Gen_Wrap_489(width, height, depthID, sample, hashIndex);
			}
			return new Hash128((uint)((width << 4) + height), (uint)depthID, (uint)sample, hashIndex);
		}

		[IDTag(1)]
		internal static Hash128 CreateRenderPassHash(RenderPassDescriptor desc, uint hashIndex)
		{
			if (WrappersManagerImpl.IsPatched(1636))
			{
				return WrappersManagerImpl.GetPatch(1636).__Gen_Wrap_490(desc, hashIndex);
			}
			return CreateRenderPassHash(desc.w, desc.h, desc.depthID, desc.samples, hashIndex);
		}

		private RenderPassDescriptor InitializeRenderPassDescriptor(ref CameraData cameraData, ScriptableRenderPass renderPass)
		{
			if (WrappersManagerImpl.IsPatched(1633))
			{
				return WrappersManagerImpl.GetPatch(1633).__Gen_Wrap_488(this, ref cameraData, renderPass);
			}
			RenderTextureDescriptor renderTextureDescriptor;
			if (!renderPass.overrideCameraTarget || (renderPass.colorAttachmentHandle.rt == null && renderPass.depthAttachmentHandle.rt == null))
			{
				renderTextureDescriptor = cameraData.cameraTargetDescriptor;
				if (cameraData.targetTexture != null)
				{
					renderTextureDescriptor.width = cameraData.pixelWidth;
					renderTextureDescriptor.height = cameraData.pixelHeight;
				}
			}
			else
			{
				RTHandle firstAllocatedRTHandle = GetFirstAllocatedRTHandle(renderPass);
				renderTextureDescriptor = ((firstAllocatedRTHandle.rt != null) ? firstAllocatedRTHandle.rt.descriptor : renderPass.depthAttachmentHandle.rt.descriptor);
			}
			RTHandle rTHandle = (renderPass.overrideCameraTarget ? renderPass.depthAttachmentHandle : cameraDepthTargetHandle);
			int rtID = ((renderTextureDescriptor.graphicsFormat == GraphicsFormat.None && renderTextureDescriptor.depthStencilFormat != GraphicsFormat.None) ? renderPass.colorAttachmentHandle.GetHashCode() : rTHandle.GetHashCode());
			return new RenderPassDescriptor(renderTextureDescriptor.width, renderTextureDescriptor.height, renderTextureDescriptor.msaaSamples, rtID);
		}

		public virtual int SupportedCameraStackingTypes()
		{
			if (WrappersManagerImpl.IsPatched(1657))
			{
				return WrappersManagerImpl.GetPatch(1657).__Gen_Wrap_12(this);
			}
			return 0;
		}

		public bool SupportsCameraStackingType(CameraRenderType cameraRenderType)
		{
			if (WrappersManagerImpl.IsPatched(1658))
			{
				return WrappersManagerImpl.GetPatch(1658).__Gen_Wrap_500(this, cameraRenderType);
			}
			return (SupportedCameraStackingTypes() & (1 << (int)cameraRenderType)) != 0;
		}

		[IDTag(1)]
		public static void SetCameraMatrices(CommandBuffer cmd, ref CameraData cameraData, bool setInverseMatrices)
		{
			if (WrappersManagerImpl.IsPatched(1659))
			{
				WrappersManagerImpl.GetPatch(1659).__Gen_Wrap_491(cmd, ref cameraData, setInverseMatrices);
			}
			else
			{
				SetCameraMatrices(cmd, ref cameraData, setInverseMatrices, cameraData.IsCameraProjectionMatrixFlipped());
			}
		}

		[IDTag(0)]
		internal static void SetCameraMatrices(CommandBuffer cmd, ref CameraData cameraData, bool setInverseMatrices, bool isTargetFlipped)
		{
			if (WrappersManagerImpl.IsPatched(1660))
			{
				WrappersManagerImpl.GetPatch(1660).__Gen_Wrap_502(cmd, ref cameraData, setInverseMatrices, isTargetFlipped);
				return;
			}
			Matrix4x4 viewMatrix = cameraData.GetViewMatrix();
			Matrix4x4 projectionMatrix = cameraData.GetProjectionMatrix();
			cmd.SetViewProjectionMatrices(viewMatrix, projectionMatrix);
			if (setInverseMatrices)
			{
				Matrix4x4 gPUProjectionMatrix = cameraData.GetGPUProjectionMatrix(isTargetFlipped);
				_ = gPUProjectionMatrix * viewMatrix;
				Matrix4x4 matrix4x = Matrix4x4.Inverse(viewMatrix);
				Matrix4x4 matrix4x2 = Matrix4x4.Inverse(gPUProjectionMatrix);
				Matrix4x4 value = matrix4x * matrix4x2;
				Matrix4x4 value2 = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * viewMatrix;
				Matrix4x4 inverse = value2.inverse;
				cmd.SetGlobalMatrix(ShaderPropertyId.worldToCameraMatrix, value2);
				cmd.SetGlobalMatrix(ShaderPropertyId.cameraToWorldMatrix, inverse);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewMatrix, matrix4x);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseProjectionMatrix, matrix4x2);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewAndProjectionMatrix, value);
			}
		}

		[IDTag(1)]
		private void SetPerCameraShaderVariables(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1662))
			{
				WrappersManagerImpl.GetPatch(1662).__Gen_Wrap_492(this, cmd, ref cameraData);
			}
			else
			{
				SetPerCameraShaderVariables(cmd, ref cameraData, cameraData.IsCameraProjectionMatrixFlipped());
			}
		}

		[IDTag(0)]
		private void SetPerCameraShaderVariables(CommandBuffer cmd, ref CameraData cameraData, bool isTargetFlipped)
		{
			if (WrappersManagerImpl.IsPatched(1663))
			{
				WrappersManagerImpl.GetPatch(1663).__Gen_Wrap_440(this, cmd, ref cameraData, isTargetFlipped);
				return;
			}
			using (new ProfilingScope(null, Profiling.setPerCameraShaderVariables))
			{
				Camera camera = cameraData.camera;
				float num = cameraData.cameraTargetDescriptor.width;
				float num2 = cameraData.cameraTargetDescriptor.height;
				float num3 = camera.pixelWidth;
				float num4 = camera.pixelHeight;
				if (cameraData.xr.enabled)
				{
					num3 = cameraData.cameraTargetDescriptor.width;
					num4 = cameraData.cameraTargetDescriptor.height;
					useRenderPassEnabled = false;
				}
				if (camera.allowDynamicResolution)
				{
					num *= ScalableBufferManager.widthScaleFactor;
					num2 *= ScalableBufferManager.heightScaleFactor;
				}
				float nearClipPlane = camera.nearClipPlane;
				float farClipPlane = camera.farClipPlane;
				float num5 = (Mathf.Approximately(nearClipPlane, 0f) ? 0f : (1f / nearClipPlane));
				float num6 = (Mathf.Approximately(farClipPlane, 0f) ? 0f : (1f / farClipPlane));
				float w = (camera.orthographic ? 1f : 0f);
				float num7 = 1f - farClipPlane * num5;
				float num8 = farClipPlane * num5;
				Vector4 value = new Vector4(num7, num8, num7 * num6, num8 * num6);
				if (SystemInfo.usesReversedZBuffer)
				{
					value.y += value.x;
					value.x = 0f - value.x;
					value.w += value.z;
					value.z = 0f - value.z;
				}
				float x = (isTargetFlipped ? (-1f) : 1f);
				Vector4 value2 = new Vector4(x, nearClipPlane, farClipPlane, 1f * num6);
				cmd.SetGlobalVector(ShaderPropertyId.projectionParams, value2);
				Vector4 value3 = new Vector4(camera.orthographicSize * cameraData.aspectRatio, camera.orthographicSize, 0f, w);
				cmd.SetGlobalVector(ShaderPropertyId.worldSpaceCameraPos, cameraData.worldSpaceCameraPos);
				cmd.SetGlobalVector(ShaderPropertyId.screenParams, new Vector4(num3, num4, 1f + 1f / num3, 1f + 1f / num4));
				cmd.SetGlobalVector(ShaderPropertyId.scaledScreenParams, new Vector4(num, num2, 1f + 1f / num, 1f + 1f / num2));
				cmd.SetGlobalVector(ShaderPropertyId.zBufferParams, value);
				cmd.SetGlobalVector(ShaderPropertyId.orthoParams, value3);
				cmd.SetGlobalVector(ShaderPropertyId.screenSize, new Vector4(num, num2, 1f / num, 1f / num2));
				CoreUtils.SetKeyword(cmd, "SCREEN_COORD_OVERRIDE", cameraData.useScreenCoordOverride);
				cmd.SetGlobalVector(ShaderPropertyId.screenSizeOverride, cameraData.screenSizeOverride);
				cmd.SetGlobalVector(ShaderPropertyId.screenCoordScaleBias, cameraData.screenCoordScaleBias);
				float val = Math.Min((float)(0.0 - Math.Log(num3 / num, 2.0)), 0f);
				float val2 = Math.Min(cameraData.taaSettings.mipBias, 0f);
				val = Math.Min(val, val2);
				cmd.SetGlobalVector(ShaderPropertyId.globalMipBias, new Vector2(val, Mathf.Pow(2f, val)));
				SetCameraMatrices(cmd, ref cameraData, setInverseMatrices: true, isTargetFlipped);
			}
		}

		private void SetPerCameraBillboardProperties(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1664))
			{
				WrappersManagerImpl.GetPatch(1664).__Gen_Wrap_492(this, cmd, ref cameraData);
				return;
			}
			Matrix4x4 worldToCameraMatrix = cameraData.GetViewMatrix();
			Vector3 worldSpaceCameraPos = cameraData.worldSpaceCameraPos;
			CoreUtils.SetKeyword(cmd, "BILLBOARD_FACE_CAMERA_POS", QualitySettings.billboardsFaceCameraPosition);
			CalculateBillboardProperties(in worldToCameraMatrix, out var billboardTangent, out var billboardNormal, out var cameraXZAngle);
			cmd.SetGlobalVector(ShaderPropertyId.billboardNormal, new Vector4(billboardNormal.x, billboardNormal.y, billboardNormal.z, 0f));
			cmd.SetGlobalVector(ShaderPropertyId.billboardTangent, new Vector4(billboardTangent.x, billboardTangent.y, billboardTangent.z, 0f));
			cmd.SetGlobalVector(ShaderPropertyId.billboardCameraParams, new Vector4(worldSpaceCameraPos.x, worldSpaceCameraPos.y, worldSpaceCameraPos.z, cameraXZAngle));
		}

		private static void CalculateBillboardProperties(in Matrix4x4 worldToCameraMatrix, out Vector3 billboardTangent, out Vector3 billboardNormal, out float cameraXZAngle)
		{
			if (WrappersManagerImpl.IsPatched(1665))
			{
				WrappersManagerImpl.GetPatch(1665).__Gen_Wrap_503(ref worldToCameraMatrix, out billboardTangent, out billboardNormal, out cameraXZAngle);
				return;
			}
			Matrix4x4 transpose = worldToCameraMatrix.transpose;
			Vector3 vector = new Vector3(transpose.m00, transpose.m10, transpose.m20);
			Vector3 vector2 = new Vector3(transpose.m01, transpose.m11, transpose.m21);
			Vector3 lhs = new Vector3(transpose.m02, transpose.m12, transpose.m22);
			Vector3 up = Vector3.up;
			Vector3 vector3 = Vector3.Cross(lhs, up);
			billboardTangent = ((!Mathf.Approximately(vector3.sqrMagnitude, 0f)) ? vector3.normalized : vector);
			billboardNormal = Vector3.Cross(up, billboardTangent);
			billboardNormal = ((!Mathf.Approximately(billboardNormal.sqrMagnitude, 0f)) ? billboardNormal.normalized : vector2);
			Vector3 vector4 = new Vector3(0f, 0f, 1f);
			float y = vector4.x * billboardTangent.z - vector4.z * billboardTangent.x;
			float x = vector4.x * billboardTangent.x + vector4.z * billboardTangent.z;
			cameraXZAngle = Mathf.Atan2(y, x);
			if (cameraXZAngle < 0f)
			{
				cameraXZAngle += MathF.PI * 2f;
			}
		}

		[IDTag(1)]
		private void SetPerCameraClippingPlaneProperties(CommandBuffer cmd, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1666))
			{
				WrappersManagerImpl.GetPatch(1666).__Gen_Wrap_492(this, cmd, ref cameraData);
			}
			else
			{
				SetPerCameraClippingPlaneProperties(cmd, in cameraData, cameraData.IsCameraProjectionMatrixFlipped());
			}
		}

		[IDTag(0)]
		private void SetPerCameraClippingPlaneProperties(CommandBuffer cmd, in CameraData cameraData, bool isTargetFlipped)
		{
			if (WrappersManagerImpl.IsPatched(1667))
			{
				WrappersManagerImpl.GetPatch(1667).__Gen_Wrap_504(this, cmd, ref cameraData, isTargetFlipped);
				return;
			}
			Matrix4x4 gPUProjectionMatrix = cameraData.GetGPUProjectionMatrix(isTargetFlipped);
			Matrix4x4 viewMatrix = cameraData.GetViewMatrix();
			Matrix4x4 worldToProjectionMatrix = CoreMatrixUtils.MultiplyProjectionMatrix(gPUProjectionMatrix, viewMatrix, cameraData.camera.orthographic);
			Plane[] array = s_Planes;
			GeometryUtility.CalculateFrustumPlanes(worldToProjectionMatrix, array);
			Vector4[] array2 = s_VectorPlanes;
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = new Vector4(array[i].normal.x, array[i].normal.y, array[i].normal.z, array[i].distance);
			}
			cmd.SetGlobalVectorArray(ShaderPropertyId.cameraWorldClipPlanes, array2);
		}

		private static void SetShaderTimeValues(CommandBuffer cmd, float time, float deltaTime, float smoothDeltaTime)
		{
			if (WrappersManagerImpl.IsPatched(1668))
			{
				WrappersManagerImpl.GetPatch(1668).__Gen_Wrap_354(cmd, time, deltaTime, smoothDeltaTime);
				return;
			}
			float f = time / 8f;
			float f2 = time / 4f;
			float f3 = time / 2f;
			Vector4 value = time * new Vector4(0.05f, 1f, 2f, 3f);
			Vector4 value2 = new Vector4(Mathf.Sin(f), Mathf.Sin(f2), Mathf.Sin(f3), Mathf.Sin(time));
			Vector4 value3 = new Vector4(Mathf.Cos(f), Mathf.Cos(f2), Mathf.Cos(f3), Mathf.Cos(time));
			Vector4 value4 = new Vector4(deltaTime, 1f / deltaTime, smoothDeltaTime, 1f / smoothDeltaTime);
			Vector4 value5 = new Vector4(time, Mathf.Sin(time), Mathf.Cos(time), 0f);
			cmd.SetGlobalVector(ShaderPropertyId.time, value);
			cmd.SetGlobalVector(ShaderPropertyId.sinTime, value2);
			cmd.SetGlobalVector(ShaderPropertyId.cosTime, value3);
			cmd.SetGlobalVector(ShaderPropertyId.deltaTime, value4);
			cmd.SetGlobalVector(ShaderPropertyId.timeParameters, value5);
		}

		public virtual RTHandle GetCameraColorFrontBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1615))
			{
				return WrappersManagerImpl.GetPatch(1615).__Gen_Wrap_34(this, cmd);
			}
			return null;
		}

		public virtual RTHandle GetCameraColorBackBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(123))
			{
				return WrappersManagerImpl.GetPatch(123).__Gen_Wrap_34(this, cmd);
			}
			return null;
		}

		internal static void ConfigureActiveTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(1670))
			{
				WrappersManagerImpl.GetPatch(1670).__Gen_Wrap_505(colorAttachment, depthAttachment);
				return;
			}
			m_ActiveColorAttachments[0] = colorAttachment;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveDepthAttachment = depthAttachment;
		}

		public ScriptableRenderer(ScriptableRendererData data)
		{
			profilingExecute = new ProfilingSampler("ScriptableRenderer.Execute: " + data.name);
			foreach (ScriptableRendererFeature rendererFeature in data.rendererFeatures)
			{
				if (!(rendererFeature == null))
				{
					rendererFeature.Create();
					m_RendererFeatures.Add(rendererFeature);
				}
			}
			ResetNativeRenderPassFrameData();
			useRenderPassEnabled = data.useNativeRenderPass && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
			Clear(CameraRenderType.Base);
			m_ActiveRenderPassQueue.Clear();
			if ((bool)UniversalRenderPipeline.asset)
			{
				m_StoreActionsOptimizationSetting = UniversalRenderPipeline.asset.storeActionsOptimization;
			}
			m_UseOptimizedStoreActions = m_StoreActionsOptimizationSetting != StoreActionsOptimization.Store;
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(794))
			{
				WrappersManagerImpl.GetPatch(794).__Gen_Wrap_1(this);
				return;
			}
			for (int i = 0; i < m_RendererFeatures.Count; i++)
			{
				if (!(rendererFeatures[i] == null))
				{
					rendererFeatures[i].Dispose();
				}
			}
			Dispose(disposing: true);
			hasReleasedRTs = true;
			GC.SuppressFinalize(this);
		}

		[IDTag(0)]
		protected virtual void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(760))
			{
				WrappersManagerImpl.GetPatch(760).__Gen_Wrap_30(this, disposing);
			}
			else
			{
				DebugHandler?.Dispose();
			}
		}

		internal virtual void ReleaseRenderTargets()
		{
			if (WrappersManagerImpl.IsPatched(757))
			{
				WrappersManagerImpl.GetPatch(757).__Gen_Wrap_1(this);
			}
		}

		[IDTag(1)]
		[Obsolete("Use RTHandles for colorTarget and depthTarget")]
		public void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget)
		{
			if (WrappersManagerImpl.IsPatched(1671))
			{
				WrappersManagerImpl.GetPatch(1671).__Gen_Wrap_479(this, colorTarget, depthTarget);
				return;
			}
			m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			m_CameraDepthTarget = new RTHandleRenderTargetIdentifierCompat(depthTarget);
		}

		[IDTag(0)]
		public void ConfigureCameraTarget(RTHandle colorTarget, RTHandle depthTarget)
		{
			if (WrappersManagerImpl.IsPatched(816))
			{
				WrappersManagerImpl.GetPatch(816).__Gen_Wrap_125(this, colorTarget, depthTarget);
				return;
			}
			m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			m_CameraDepthTarget = new RTHandleRenderTargetIdentifierCompat(depthTarget);
		}

		[Obsolete("Use RTHandles for colorTarget, depthTarget and resolveTarget")]
		[IDTag(2)]
		internal void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget, RenderTargetIdentifier resolveTarget)
		{
			if (WrappersManagerImpl.IsPatched(1672))
			{
				WrappersManagerImpl.GetPatch(1672).__Gen_Wrap_506(this, colorTarget, depthTarget, resolveTarget);
				return;
			}
			m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			m_CameraDepthTarget = new RTHandleRenderTargetIdentifierCompat(depthTarget);
			m_CameraResolveTarget = new RTHandleRenderTargetIdentifierCompat(resolveTarget);
		}

		[IDTag(3)]
		internal void ConfigureCameraTarget(RTHandle colorTarget, RTHandle depthTarget, RTHandle resolveTarget)
		{
			if (WrappersManagerImpl.IsPatched(1673))
			{
				WrappersManagerImpl.GetPatch(1673).__Gen_Wrap_282(this, colorTarget, depthTarget, resolveTarget);
				return;
			}
			m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			m_CameraDepthTarget = new RTHandleRenderTargetIdentifierCompat(depthTarget);
			m_CameraResolveTarget = new RTHandleRenderTargetIdentifierCompat(resolveTarget);
		}

		[IDTag(1)]
		[Obsolete("Use RTHandle for colorTarget")]
		internal void ConfigureCameraColorTarget(RenderTargetIdentifier colorTarget)
		{
			if (WrappersManagerImpl.IsPatched(1674))
			{
				WrappersManagerImpl.GetPatch(1674).__Gen_Wrap_478(this, colorTarget);
			}
			else
			{
				m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			}
		}

		[IDTag(0)]
		internal void ConfigureCameraColorTarget(RTHandle colorTarget)
		{
			if (WrappersManagerImpl.IsPatched(836))
			{
				WrappersManagerImpl.GetPatch(836).__Gen_Wrap_38(this, colorTarget);
			}
			else
			{
				m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(colorTarget);
			}
		}

		public abstract void Setup(ScriptableRenderContext context, ref RenderingData renderingData);

		public virtual void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1675))
			{
				WrappersManagerImpl.GetPatch(1675).__Gen_Wrap_33(this, context, ref renderingData);
			}
		}

		public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1676))
			{
				WrappersManagerImpl.GetPatch(1676).__Gen_Wrap_334(this, ref cullingParameters, ref cameraData);
			}
		}

		public virtual void FinishRendering(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1677))
			{
				WrappersManagerImpl.GetPatch(1677).__Gen_Wrap_38(this, cmd);
			}
		}

		internal virtual void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1678))
			{
				WrappersManagerImpl.GetPatch(1678).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
			}
		}

		private void InitRenderGraphFrame(RenderGraph renderGraph, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1679))
			{
				WrappersManagerImpl.GetPatch(1679).__Gen_Wrap_29(this, renderGraph, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("InitFrame", out passData, Profiling.setupFrameData);
			passData.renderingData = renderingData;
			passData.renderer = this;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext rgContext) =>
			{
				CommandBuffer cmd = rgContext.cmd;
				float time = Time.time;
				float deltaTime = Time.deltaTime;
				float smoothDeltaTime = Time.smoothDeltaTime;
				ClearRenderingState(cmd);
				SetShaderTimeValues(cmd, time, deltaTime, smoothDeltaTime);
				data.renderer.SetupLights(rgContext.renderContext, ref data.renderingData);
			});
		}

		internal void ProcessVFXCameraCommand(RenderGraph renderGraph, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1687))
			{
				WrappersManagerImpl.GetPatch(1687).__Gen_Wrap_29(this, renderGraph, ref renderingData);
				return;
			}
			VFXProcessCameraPassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<VFXProcessCameraPassData>("ProcessVFXCameraCommand", out passData, Profiling.vfxProcessCamera);
			passData.camera = renderingData.cameraData.camera;
			passData.cullResults = renderingData.cullResults;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((VFXProcessCameraPassData data, RenderGraphContext context) =>
			{
				VFXManager.ProcessCameraCommand(data.camera, context.cmd, default, data.cullResults);
			});
		}

		internal void SetupRenderGraphCameraProperties(RenderGraph renderGraph, ref RenderingData renderingData, bool isTargetBackbuffer)
		{
			if (WrappersManagerImpl.IsPatched(1688))
			{
				WrappersManagerImpl.GetPatch(1688).__Gen_Wrap_510(this, renderGraph, ref renderingData, isTargetBackbuffer);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("SetupCameraProperties", out passData, Profiling.setupCamera);
			passData.renderer = this;
			passData.renderingData = renderingData;
			passData.cameraData = renderingData.cameraData;
			passData.isTargetBackbuffer = isTargetBackbuffer;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				if (data.cameraData.renderType == CameraRenderType.Base)
				{
					context.renderContext.SetupCameraProperties(data.cameraData.camera);
					data.renderer.SetPerCameraShaderVariables(context.cmd, ref data.cameraData, !data.isTargetBackbuffer);
				}
				else
				{
					data.renderer.SetPerCameraShaderVariables(context.cmd, ref data.cameraData, !data.isTargetBackbuffer);
					data.renderer.SetPerCameraClippingPlaneProperties(context.cmd, in data.cameraData, !data.isTargetBackbuffer);
					data.renderer.SetPerCameraBillboardProperties(context.cmd, ref data.cameraData);
				}
				float time = Time.time;
				float deltaTime = Time.deltaTime;
				float smoothDeltaTime = Time.smoothDeltaTime;
				SetShaderTimeValues(context.cmd, time, deltaTime, smoothDeltaTime);
			});
		}

		internal void DrawRenderGraphGizmos(RenderGraph renderGraph, TextureHandle color, TextureHandle depth, GizmoSubset gizmoSubset, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1689))
			{
				WrappersManagerImpl.GetPatch(1689).__Gen_Wrap_512(this, renderGraph, color, depth, gizmoSubset, ref renderingData);
				return;
			}
			DrawGizmosPassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<DrawGizmosPassData>("Draw Gizmos Pass", out passData, Profiling.drawGizmos);
			renderGraphBuilder.UseColorBuffer(in color, 0);
			renderGraphBuilder.UseDepthBuffer(in depth, DepthAccess.Read);
			passData.renderingData = renderingData;
			passData.renderer = this;
			passData.gizmoSubset = gizmoSubset;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((DrawGizmosPassData data, RenderGraphContext rgContext) =>
			{
				_ = data.renderingData;
			});
		}

		private void BeginRenderGraphXRRendering(RenderGraph renderGraph, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1690))
			{
				WrappersManagerImpl.GetPatch(1690).__Gen_Wrap_29(this, renderGraph, ref renderingData);
			}
		}

		private void EndRenderGraphXRRendering(RenderGraph renderGraph, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1691))
			{
				WrappersManagerImpl.GetPatch(1691).__Gen_Wrap_29(this, renderGraph, ref renderingData);
			}
		}

		internal void RecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1692))
			{
				WrappersManagerImpl.GetPatch(1692).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.sortRenderPasses))
			{
				SortStable(m_ActiveRenderPassQueue);
			}
			InitRenderGraphFrame(renderGraph, ref renderingData);
			BeginRenderGraphXRRendering(renderGraph, ref renderingData);
			OnRecordRenderGraph(renderGraph, context, ref renderingData);
			EndRenderGraphXRRendering(renderGraph, ref renderingData);
		}

		internal void FinishRenderGraphRendering(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1694))
			{
				WrappersManagerImpl.GetPatch(1694).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			OnFinishRenderGraphRendering(context, ref renderingData);
			InternalFinishRendering(renderingData.cameraData.resolveFinalTarget, renderingData);
		}

		internal virtual void OnFinishRenderGraphRendering(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1695))
			{
				WrappersManagerImpl.GetPatch(1695).__Gen_Wrap_33(this, context, ref renderingData);
			}
		}

		internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData, RenderPassEvent injectionPoint)
		{
			if (WrappersManagerImpl.IsPatched(1697))
			{
				WrappersManagerImpl.GetPatch(1697).__Gen_Wrap_514(this, renderGraph, context, ref renderingData, injectionPoint);
				return;
			}
			int renderPassEventRange = ScriptableRenderPass.GetRenderPassEventRange(injectionPoint);
			int num = (int)(injectionPoint + renderPassEventRange);
			foreach (ScriptableRenderPass item in m_ActiveRenderPassQueue)
			{
				if (item.renderPassEvent >= injectionPoint && (int)item.renderPassEvent < num)
				{
					item.RecordRenderGraph(renderGraph, ref renderingData);
				}
			}
		}

		internal void SetPerCameraProperties(ScriptableRenderContext context, ref CameraData cameraData, Camera camera, CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1698))
			{
				WrappersManagerImpl.GetPatch(1698).__Gen_Wrap_515(this, context, ref cameraData, camera, cmd);
			}
			else if (cameraData.renderType == CameraRenderType.Base)
			{
				context.SetupCameraProperties(camera);
				SetPerCameraShaderVariables(cmd, ref cameraData);
			}
			else
			{
				SetPerCameraShaderVariables(cmd, ref cameraData);
				SetPerCameraClippingPlaneProperties(cmd, ref cameraData);
				SetPerCameraBillboardProperties(cmd, ref cameraData);
			}
		}

		public void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1699))
			{
				WrappersManagerImpl.GetPatch(1699).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			bool flag = DebugDisplaySettings<UniversalRenderPipelineDebugDisplaySettings>.Instance.renderingSettings.sceneOverrideMode == DebugSceneOverrideMode.None;
			hasReleasedRTs = false;
			m_IsPipelineExecuting = true;
			ref CameraData cameraData = ref renderingData.cameraData;
			Camera camera = cameraData.camera;
			if (rendererFeatures.Count != 0 && !renderingData.cameraData.isPreviewCamera)
			{
				SetupRenderPasses(in renderingData);
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			CommandBuffer cmd = (renderingData.cameraData.xr.enabled ? null : commandBuffer);
			using (new ProfilingScope(cmd, profilingExecute))
			{
				InternalStartRendering(context, ref renderingData);
				float time = Time.time;
				float deltaTime = Time.deltaTime;
				float smoothDeltaTime = Time.smoothDeltaTime;
				ClearRenderingState(commandBuffer);
				SetShaderTimeValues(commandBuffer, time, deltaTime, smoothDeltaTime);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				using (new ProfilingScope(null, Profiling.sortRenderPasses))
				{
					SortStable(m_ActiveRenderPassQueue);
				}
				using (new ProfilingScope(null, Profiling.RenderPass.configure))
				{
					foreach (ScriptableRenderPass item in activeRenderPassQueue)
					{
						item.Configure(commandBuffer, cameraData.cameraTargetDescriptor);
					}
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				SetupNativeRenderPassFrameData(ref cameraData, useRenderPassEnabled);
				using RenderBlocks renderBlocks = new RenderBlocks(m_ActiveRenderPassQueue);
				using (new ProfilingScope(null, Profiling.setupLights))
				{
					SetupLights(context, ref renderingData);
				}
				if (renderBlocks.GetLength(RenderPassBlock.BeforeRendering) > 0)
				{
					using (new ProfilingScope(null, Profiling.RenderBlock.beforeRendering))
					{
						ExecuteBlock(RenderPassBlock.BeforeRendering, in renderBlocks, context, ref renderingData);
					}
				}
				using (new ProfilingScope(null, Profiling.setupCamera))
				{
					SetPerCameraProperties(context, ref cameraData, camera, commandBuffer);
					SetShaderTimeValues(commandBuffer, time, deltaTime, smoothDeltaTime);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				BeginXRRendering(commandBuffer, context, ref renderingData.cameraData);
				if (renderBlocks.GetLength(RenderPassBlock.MainRenderingOpaque) > 0)
				{
					using (new ProfilingScope(null, Profiling.RenderBlock.mainRenderingOpaque))
					{
						ExecuteBlock(RenderPassBlock.MainRenderingOpaque, in renderBlocks, context, ref renderingData);
					}
				}
				if (renderBlocks.GetLength(RenderPassBlock.MainRenderingTransparent) > 0)
				{
					using (new ProfilingScope(null, Profiling.RenderBlock.mainRenderingTransparent))
					{
						ExecuteBlock(RenderPassBlock.MainRenderingTransparent, in renderBlocks, context, ref renderingData);
					}
				}
				if (renderBlocks.GetLength(RenderPassBlock.AfterRendering) > 0)
				{
					using (new ProfilingScope(null, Profiling.RenderBlock.afterRendering))
					{
						ExecuteBlock(RenderPassBlock.AfterRendering, in renderBlocks, context, ref renderingData);
					}
				}
				EndXRRendering(commandBuffer, context, ref renderingData.cameraData);
				InternalFinishRendering(context, cameraData.resolveFinalTarget, renderingData);
				for (int i = 0; i < m_ActiveRenderPassQueue.Count; i++)
				{
					m_ActiveRenderPassQueue[i].m_ColorAttachmentIndices.Dispose();
					m_ActiveRenderPassQueue[i].m_InputAttachmentIndices.Dispose();
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public void EnqueuePass(ScriptableRenderPass pass)
		{
			if (WrappersManagerImpl.IsPatched(129))
			{
				WrappersManagerImpl.GetPatch(129).__Gen_Wrap_38(this, pass);
				return;
			}
			m_ActiveRenderPassQueue.Add(pass);
			if (disableNativeRenderPassInFeatures)
			{
				pass.useNativeRenderPass = false;
			}
		}

		protected static ClearFlag GetCameraClearFlag(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1712))
			{
				return WrappersManagerImpl.GetPatch(1712).__Gen_Wrap_521(ref cameraData);
			}
			CameraClearFlags clearFlags = cameraData.camera.clearFlags;
			if (cameraData.renderType == CameraRenderType.Overlay)
			{
				if (!cameraData.clearDepth)
				{
					return ClearFlag.None;
				}
				return ClearFlag.DepthStencil;
			}
			DebugHandler debugHandler = cameraData.renderer.DebugHandler;
			if (debugHandler != null && debugHandler.IsActiveForCamera(ref cameraData) && debugHandler.IsScreenClearNeeded)
			{
				return ClearFlag.All;
			}
			if (clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null && cameraData.postProcessEnabled && cameraData.xr.enabled)
			{
				return ClearFlag.All;
			}
			if ((clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null) || clearFlags == CameraClearFlags.Nothing)
			{
				return ClearFlag.DepthStencil;
			}
			return ClearFlag.All;
		}

		internal void OnPreCullRenderPasses(in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1732))
			{
				WrappersManagerImpl.GetPatch(1732).__Gen_Wrap_447(this, ref cameraData);
				return;
			}
			for (int i = 0; i < rendererFeatures.Count; i++)
			{
				if (rendererFeatures[i].isActive)
				{
					rendererFeatures[i].OnCameraPreCull(this, in cameraData);
				}
			}
		}

		internal void AddRenderPasses(ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1734))
			{
				WrappersManagerImpl.GetPatch(1734).__Gen_Wrap_540(this, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.addRenderPasses))
			{
				for (int i = 0; i < rendererFeatures.Count; i++)
				{
					if (rendererFeatures[i].isActive)
					{
						if (!rendererFeatures[i].SupportsNativeRenderPass())
						{
							disableNativeRenderPassInFeatures = true;
						}
						rendererFeatures[i].AddRenderPasses(this, ref renderingData);
						disableNativeRenderPassInFeatures = false;
					}
				}
				int count = activeRenderPassQueue.Count;
				for (int num = count - 1; num >= 0; num--)
				{
					if (activeRenderPassQueue[num] == null)
					{
						activeRenderPassQueue.RemoveAt(num);
					}
				}
				if (count > 0 && m_StoreActionsOptimizationSetting == StoreActionsOptimization.Auto)
				{
					m_UseOptimizedStoreActions = false;
				}
			}
		}

		protected void SetupRenderPasses(in RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1700))
			{
				WrappersManagerImpl.GetPatch(1700).__Gen_Wrap_468(this, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.setupRenderPasses))
			{
				for (int i = 0; i < rendererFeatures.Count; i++)
				{
					if (rendererFeatures[i].isActive)
					{
						rendererFeatures[i].SetupRenderPasses(this, in renderingData);
					}
				}
			}
		}

		private static void ClearRenderingState(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1683))
			{
				WrappersManagerImpl.GetPatch(1683).__Gen_Wrap_1(cmd);
				return;
			}
			using (new ProfilingScope(null, Profiling.clearRenderingState))
			{
				cmd.DisableShaderKeyword("_MAIN_LIGHT_SHADOWS");
				cmd.DisableShaderKeyword("_MAIN_LIGHT_SHADOWS_CASCADE");
				cmd.DisableShaderKeyword("_ADDITIONAL_LIGHTS_VERTEX");
				cmd.DisableShaderKeyword("_ADDITIONAL_LIGHTS");
				cmd.DisableShaderKeyword("_FORWARD_PLUS");
				cmd.DisableShaderKeyword("_ADDITIONAL_LIGHT_SHADOWS");
				cmd.DisableShaderKeyword("_REFLECTION_PROBE_BLENDING");
				cmd.DisableShaderKeyword("_REFLECTION_PROBE_BOX_PROJECTION");
				cmd.DisableShaderKeyword("_SHADOWS_SOFT");
				cmd.DisableShaderKeyword("_SHADOWS_SOFT_LOW");
				cmd.DisableShaderKeyword("_SHADOWS_SOFT_MEDIUM");
				cmd.DisableShaderKeyword("_SHADOWS_SOFT_HIGH");
				cmd.DisableShaderKeyword("_MIXED_LIGHTING_SUBTRACTIVE");
				cmd.DisableShaderKeyword("LIGHTMAP_SHADOW_MIXING");
				cmd.DisableShaderKeyword("SHADOWS_SHADOWMASK");
				cmd.DisableShaderKeyword("_LINEAR_TO_SRGB_CONVERSION");
				cmd.DisableShaderKeyword("_LIGHT_LAYERS");
			}
		}

		internal void Clear(CameraRenderType cameraType)
		{
			if (WrappersManagerImpl.IsPatched(1736))
			{
				WrappersManagerImpl.GetPatch(1736).__Gen_Wrap_541(this, cameraType);
				return;
			}
			m_ActiveColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveDepthAttachment = BuiltinRenderTextureType.CameraTarget;
			m_FirstTimeCameraColorTargetIsBound = cameraType == CameraRenderType.Base;
			m_FirstTimeCameraDepthTargetIsBound = true;
			m_CameraColorTarget = new RTHandleRenderTargetIdentifierCompat(BuiltinRenderTextureType.CameraTarget);
			m_CameraDepthTarget = new RTHandleRenderTargetIdentifierCompat(BuiltinRenderTextureType.CameraTarget);
		}

		private void ExecuteBlock(int blockIndex, in RenderBlocks renderBlocks, ScriptableRenderContext context, ref RenderingData renderingData, bool submit = false)
		{
			if (WrappersManagerImpl.IsPatched(1706))
			{
				WrappersManagerImpl.GetPatch(1706).__Gen_Wrap_535(this, blockIndex, ref renderBlocks, context, ref renderingData, submit);
				return;
			}
			foreach (int item in renderBlocks.GetRange(blockIndex))
			{
				ScriptableRenderPass renderPass = m_ActiveRenderPassQueue[item];
				ExecuteRenderPass(context, renderPass, ref renderingData);
			}
			if (submit)
			{
				context.Submit();
			}
		}

		private bool IsRenderPassEnabled(ScriptableRenderPass renderPass)
		{
			if (WrappersManagerImpl.IsPatched(1631))
			{
				return WrappersManagerImpl.GetPatch(1631).__Gen_Wrap_129(this, renderPass);
			}
			if (renderPass.useNativeRenderPass && renderPass.m_UsesRTHandles)
			{
				return useRenderPassEnabled;
			}
			return false;
		}

		private void ExecuteRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1710))
			{
				WrappersManagerImpl.GetPatch(1710).__Gen_Wrap_532(this, context, renderPass, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, renderPass.profilingSampler))
			{
				ref CameraData cameraData = ref renderingData.cameraData;
				CommandBuffer commandBuffer = renderingData.commandBuffer;
				using (new ProfilingScope(null, Profiling.RenderPass.setRenderPassAttachments))
				{
					SetRenderPassAttachments(commandBuffer, renderPass, ref cameraData);
				}
				if (cameraData.xr.supportsFoveatedRendering && renderPass.renderPassEvent >= RenderPassEvent.BeforeRenderingPrePasses && renderPass.renderPassEvent < RenderPassEvent.BeforeRenderingPostProcessing)
				{
					commandBuffer.SetFoveatedRenderingMode(FoveatedRenderingMode.Enabled);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				if (IsRenderPassEnabled(renderPass) && cameraData.isRenderPassSupportedCamera)
				{
					ExecuteNativeRenderPass(context, renderPass, ref cameraData, ref renderingData);
				}
				else
				{
					renderPass.Execute(context, ref renderingData);
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				if (cameraData.xr.enabled)
				{
					if (cameraData.xr.supportsFoveatedRendering)
					{
						commandBuffer.SetFoveatedRenderingMode(FoveatedRenderingMode.Disabled);
					}
					XRSystemUniversal.UnmarkShaderProperties(commandBuffer, cameraData.xrUniversal);
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
			}
		}

		private void SetRenderPassAttachments(CommandBuffer cmd, ScriptableRenderPass renderPass, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1711))
			{
				WrappersManagerImpl.GetPatch(1711).__Gen_Wrap_530(this, cmd, renderPass, ref cameraData);
				return;
			}
			ClearFlag cameraClearFlag = GetCameraClearFlag(ref cameraData);
			switch (RenderingUtils.GetValidColorBufferCount(renderPass.colorAttachments))
			{
			case 0u:
				return;
			case 1u:
			{
				RTHandleRenderTargetIdentifierCompat rTHandleRenderTargetIdentifierCompat = (renderPass.m_UsesRTHandles ? new RTHandleRenderTargetIdentifierCompat(renderPass.colorAttachmentHandle) : new RTHandleRenderTargetIdentifierCompat(renderPass.colorAttachment));
				RTHandleRenderTargetIdentifierCompat rTHandleRenderTargetIdentifierCompat2 = (renderPass.m_UsesRTHandles ? new RTHandleRenderTargetIdentifierCompat(renderPass.depthAttachmentHandle) : new RTHandleRenderTargetIdentifierCompat(renderPass.depthAttachment));
				if (!renderPass.overrideCameraTarget)
				{
					if (renderPass.renderPassEvent < RenderPassEvent.BeforeRenderingPrePasses)
					{
						return;
					}
					rTHandleRenderTargetIdentifierCompat = m_CameraColorTarget;
					rTHandleRenderTargetIdentifierCompat2 = m_CameraDepthTarget;
				}
				ClearFlag clearFlag = ClearFlag.None;
				Color color;
				if (rTHandleRenderTargetIdentifierCompat.nameID == m_CameraColorTarget.nameID && m_FirstTimeCameraColorTargetIsBound)
				{
					m_FirstTimeCameraColorTargetIsBound = false;
					clearFlag |= cameraClearFlag & ClearFlag.Color;
					if (SystemInfo.usesLoadStoreActions && new RenderTargetIdentifier(rTHandleRenderTargetIdentifierCompat.nameID, 0) != BuiltinRenderTextureType.CameraTarget)
					{
						clearFlag |= renderPass.clearFlag;
					}
					color = cameraData.backgroundColor;
					if (m_FirstTimeCameraDepthTargetIsBound)
					{
						m_FirstTimeCameraDepthTargetIsBound = false;
						clearFlag |= cameraClearFlag & ClearFlag.DepthStencil;
					}
				}
				else
				{
					clearFlag |= renderPass.clearFlag & ClearFlag.Color;
					color = renderPass.clearColor;
				}
				if (new RenderTargetIdentifier(m_CameraDepthTarget.nameID, 0) != BuiltinRenderTextureType.CameraTarget && (rTHandleRenderTargetIdentifierCompat2.nameID == m_CameraDepthTarget.nameID || rTHandleRenderTargetIdentifierCompat.nameID == m_CameraDepthTarget.nameID) && m_FirstTimeCameraDepthTargetIsBound)
				{
					m_FirstTimeCameraDepthTargetIsBound = false;
					clearFlag |= cameraClearFlag & ClearFlag.DepthStencil;
				}
				else
				{
					clearFlag |= renderPass.clearFlag & ClearFlag.DepthStencil;
				}
				if (DebugHandler != null && DebugHandler.IsActiveForCamera(ref cameraData))
				{
					DebugHandler.TryGetScreenClearColor(ref color);
				}
				if (IsRenderPassEnabled(renderPass) && cameraData.isRenderPassSupportedCamera && renderPass.m_UsesRTHandles)
				{
					SetNativeRenderPassAttachmentList(renderPass, ref cameraData, rTHandleRenderTargetIdentifierCompat.handle, rTHandleRenderTargetIdentifierCompat2.handle, clearFlag, color);
				}
				else if (false || rTHandleRenderTargetIdentifierCompat.nameID != m_ActiveColorAttachments[0] || rTHandleRenderTargetIdentifierCompat2.nameID != m_ActiveDepthAttachment || clearFlag != ClearFlag.None || (renderPass.colorStoreActions[0] != m_ActiveColorStoreActions[0] && renderPass.overrideCameraTarget) || (renderPass.depthStoreAction != m_ActiveDepthStoreAction && renderPass.overrideCameraTarget))
				{
					if (rTHandleRenderTargetIdentifierCompat.useRTHandle && rTHandleRenderTargetIdentifierCompat2.useRTHandle)
					{
						SetRenderTarget(cmd, rTHandleRenderTargetIdentifierCompat.handle, rTHandleRenderTargetIdentifierCompat2.handle, clearFlag, color, renderPass.colorStoreActions[0], renderPass.depthStoreAction);
					}
					else
					{
						SetRenderTarget(cmd, rTHandleRenderTargetIdentifierCompat.fallback, rTHandleRenderTargetIdentifierCompat2.fallback, clearFlag, color, renderPass.colorStoreActions[0], renderPass.depthStoreAction);
					}
				}
				return;
			}
			}
			bool flag = false;
			bool flag2 = false;
			int num = RenderingUtils.IndexOf(renderPass.colorAttachments, m_CameraColorTarget.nameID);
			if (num != -1 && m_FirstTimeCameraColorTargetIsBound)
			{
				m_FirstTimeCameraColorTargetIsBound = false;
				if (renderPass.renderPassEvent != RenderPassEvent.BeforeRenderingGbuffer)
				{
					flag = (cameraClearFlag & ClearFlag.Color) != (renderPass.clearFlag & ClearFlag.Color) || cameraData.backgroundColor != renderPass.clearColor;
				}
			}
			RenderTargetIdentifier nameID = m_CameraDepthTarget.nameID;
			if (renderPass.depthAttachment == nameID && m_FirstTimeCameraDepthTargetIsBound)
			{
				m_FirstTimeCameraDepthTargetIsBound = false;
				flag2 = (cameraClearFlag & ClearFlag.DepthStencil) != (renderPass.clearFlag & ClearFlag.DepthStencil);
			}
			if (flag)
			{
				if ((cameraClearFlag & ClearFlag.Color) != 0 && (!IsRenderPassEnabled(renderPass) || !cameraData.isRenderPassSupportedCamera))
				{
					SetRenderTarget(cmd, renderPass.colorAttachments[num], renderPass.depthAttachment, ClearFlag.Color, cameraData.backgroundColor);
				}
				if ((renderPass.clearFlag & ClearFlag.Color) != 0)
				{
					uint num2 = RenderingUtils.CountDistinct(renderPass.colorAttachments, m_CameraColorTarget.nameID);
					RenderTargetIdentifier[] array = m_TrimmedColorAttachmentCopies[num2];
					int num3 = 0;
					for (int i = 0; i < renderPass.colorAttachments.Length; i++)
					{
						if (renderPass.colorAttachments[i] != m_CameraColorTarget.nameID && renderPass.colorAttachments[i] != 0)
						{
							array[num3] = renderPass.colorAttachments[i];
							num3++;
						}
					}
					if (num3 != num2)
					{
						Debug.LogError("writeIndex and otherTargetsCount values differed. writeIndex:" + num3 + " otherTargetsCount:" + num2);
					}
					if (!IsRenderPassEnabled(renderPass) || !cameraData.isRenderPassSupportedCamera)
					{
						SetRenderTarget(cmd, array, m_CameraDepthTarget.nameID, ClearFlag.Color, renderPass.clearColor);
					}
				}
			}
			ClearFlag clearFlag2 = ClearFlag.None;
			clearFlag2 |= (flag2 ? (cameraClearFlag & ClearFlag.DepthStencil) : (renderPass.clearFlag & ClearFlag.DepthStencil));
			clearFlag2 |= ((!flag) ? (renderPass.clearFlag & ClearFlag.Color) : (IsRenderPassEnabled(renderPass) ? (cameraClearFlag & ClearFlag.Color) : ClearFlag.None));
			if (IsRenderPassEnabled(renderPass) && cameraData.isRenderPassSupportedCamera)
			{
				SetNativeRenderPassMRTAttachmentList(renderPass, ref cameraData, flag, clearFlag2);
			}
			if (RenderingUtils.SequenceEqual(renderPass.colorAttachments, m_ActiveColorAttachments) && !(renderPass.depthAttachment != m_ActiveDepthAttachment) && clearFlag2 == ClearFlag.None)
			{
				return;
			}
			int num4 = RenderingUtils.LastValid(renderPass.colorAttachments);
			if (num4 < 0)
			{
				return;
			}
			int num5 = num4 + 1;
			RenderTargetIdentifier[] array2 = m_TrimmedColorAttachmentCopies[num5];
			for (int j = 0; j < num5; j++)
			{
				array2[j] = renderPass.colorAttachments[j];
			}
			if (IsRenderPassEnabled(renderPass) && cameraData.isRenderPassSupportedCamera)
			{
				return;
			}
			if (renderPass.m_UsesRTHandles)
			{
				RTHandle depthAttachment = m_CameraDepthTarget.handle;
				if (renderPass.overrideCameraTarget)
				{
					depthAttachment = renderPass.depthAttachmentHandle;
				}
				else
				{
					m_FirstTimeCameraDepthTargetIsBound = false;
				}
				SetRenderTarget(cmd, array2, depthAttachment, clearFlag2, renderPass.clearColor);
			}
			else
			{
				RenderTargetIdentifier depthAttachment2 = m_CameraDepthTarget.nameID;
				if (renderPass.overrideCameraTarget)
				{
					depthAttachment2 = renderPass.depthAttachment;
				}
				else
				{
					m_FirstTimeCameraDepthTargetIsBound = false;
				}
				SetRenderTarget(cmd, array2, depthAttachment2, clearFlag2, renderPass.clearColor);
			}
		}

		private void BeginXRRendering(CommandBuffer cmd, ScriptableRenderContext context, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1728))
			{
				WrappersManagerImpl.GetPatch(1728).__Gen_Wrap_536(this, cmd, context, ref cameraData);
			}
		}

		private void EndXRRendering(CommandBuffer cmd, ScriptableRenderContext context, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1729))
			{
				WrappersManagerImpl.GetPatch(1729).__Gen_Wrap_536(this, cmd, context, ref cameraData);
			}
		}

		[Obsolete("Use RTHandles for colorAttachment and depthAttachment")]
		[IDTag(1)]
		internal static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1612))
			{
				WrappersManagerImpl.GetPatch(1612).__Gen_Wrap_483(cmd, colorAttachment, depthAttachment, clearFlag, clearColor);
				return;
			}
			m_ActiveColorAttachments[0] = colorAttachment;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveColorStoreActions[0] = RenderBufferStoreAction.Store;
			m_ActiveDepthStoreAction = RenderBufferStoreAction.Store;
			for (int j = 1; j < m_ActiveColorStoreActions.Length; j++)
			{
				m_ActiveColorStoreActions[j] = RenderBufferStoreAction.Store;
			}
			m_ActiveDepthAttachment = depthAttachment;
			RenderBufferLoadAction colorLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0 || (clearFlag & ClearFlag.Stencil) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			SetRenderTarget(cmd, colorAttachment, colorLoadAction, RenderBufferStoreAction.Store, depthAttachment, depthLoadAction, RenderBufferStoreAction.Store, clearFlag, clearColor);
		}

		[IDTag(7)]
		internal static void SetRenderTarget(CommandBuffer cmd, RTHandle colorAttachment, RTHandle depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1737))
			{
				WrappersManagerImpl.GetPatch(1737).__Gen_Wrap_525(cmd, colorAttachment, depthAttachment, clearFlag, clearColor);
				return;
			}
			m_ActiveColorAttachments[0] = colorAttachment;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveColorStoreActions[0] = RenderBufferStoreAction.Store;
			m_ActiveDepthStoreAction = RenderBufferStoreAction.Store;
			for (int j = 1; j < m_ActiveColorStoreActions.Length; j++)
			{
				m_ActiveColorStoreActions[j] = RenderBufferStoreAction.Store;
			}
			m_ActiveDepthAttachment = depthAttachment;
			RenderBufferLoadAction colorLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0 || (clearFlag & ClearFlag.Stencil) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			if (colorAttachment.rt == null && depthAttachment.rt == null && depthAttachment.nameID == k_CameraTarget.nameID)
			{
				SetRenderTarget(cmd, colorAttachment, colorLoadAction, RenderBufferStoreAction.Store, colorAttachment, depthLoadAction, RenderBufferStoreAction.Store, clearFlag, clearColor);
			}
			else
			{
				SetRenderTarget(cmd, colorAttachment, colorLoadAction, RenderBufferStoreAction.Store, depthAttachment, depthLoadAction, RenderBufferStoreAction.Store, clearFlag, clearColor);
			}
		}

		[Obsolete("Use RTHandles for colorAttachment and depthAttachment")]
		[IDTag(6)]
		internal static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor, RenderBufferStoreAction colorStoreAction, RenderBufferStoreAction depthStoreAction)
		{
			if (WrappersManagerImpl.IsPatched(1723))
			{
				WrappersManagerImpl.GetPatch(1723).__Gen_Wrap_529(cmd, colorAttachment, depthAttachment, clearFlag, clearColor, colorStoreAction, depthStoreAction);
				return;
			}
			m_ActiveColorAttachments[0] = colorAttachment;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveColorStoreActions[0] = colorStoreAction;
			m_ActiveDepthStoreAction = depthStoreAction;
			for (int j = 1; j < m_ActiveColorStoreActions.Length; j++)
			{
				m_ActiveColorStoreActions[j] = RenderBufferStoreAction.Store;
			}
			m_ActiveDepthAttachment = depthAttachment;
			RenderBufferLoadAction colorLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			if (!m_UseOptimizedStoreActions)
			{
				if (colorStoreAction != RenderBufferStoreAction.StoreAndResolve)
				{
					colorStoreAction = RenderBufferStoreAction.Store;
				}
				if (depthStoreAction != RenderBufferStoreAction.StoreAndResolve)
				{
					depthStoreAction = RenderBufferStoreAction.Store;
				}
			}
			SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlag, clearColor);
		}

		[IDTag(5)]
		internal static void SetRenderTarget(CommandBuffer cmd, RTHandle colorAttachment, RTHandle depthAttachment, ClearFlag clearFlag, Color clearColor, RenderBufferStoreAction colorStoreAction, RenderBufferStoreAction depthStoreAction)
		{
			if (WrappersManagerImpl.IsPatched(1721))
			{
				WrappersManagerImpl.GetPatch(1721).__Gen_Wrap_528(cmd, colorAttachment, depthAttachment, clearFlag, clearColor, colorStoreAction, depthStoreAction);
				return;
			}
			m_ActiveColorAttachments[0] = colorAttachment;
			for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = 0;
			}
			m_ActiveColorStoreActions[0] = colorStoreAction;
			m_ActiveDepthStoreAction = depthStoreAction;
			for (int j = 1; j < m_ActiveColorStoreActions.Length; j++)
			{
				m_ActiveColorStoreActions[j] = RenderBufferStoreAction.Store;
			}
			m_ActiveDepthAttachment = depthAttachment;
			RenderBufferLoadAction colorLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			if (!m_UseOptimizedStoreActions)
			{
				if (colorStoreAction != RenderBufferStoreAction.StoreAndResolve)
				{
					colorStoreAction = RenderBufferStoreAction.Store;
				}
				if (depthStoreAction != RenderBufferStoreAction.StoreAndResolve)
				{
					depthStoreAction = RenderBufferStoreAction.Store;
				}
			}
			SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlag, clearColor);
		}

		[Obsolete("Use RTHandle for colorAttachment")]
		[IDTag(8)]
		private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1738))
			{
				WrappersManagerImpl.GetPatch(1738).__Gen_Wrap_542(cmd, colorAttachment, colorLoadAction, colorStoreAction, clearFlags, clearColor);
			}
			else
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, clearFlags, clearColor);
			}
		}

		[IDTag(9)]
		private static void SetRenderTarget(CommandBuffer cmd, RTHandle colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1739))
			{
				WrappersManagerImpl.GetPatch(1739).__Gen_Wrap_543(cmd, colorAttachment, colorLoadAction, colorStoreAction, clearFlags, clearColor);
			}
			else
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, clearFlags, clearColor);
			}
		}

		[Obsolete("Use RTHandles for colorAttachment and depthAttachment")]
		[IDTag(0)]
		private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1613))
			{
				WrappersManagerImpl.GetPatch(1613).__Gen_Wrap_482(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
			else if (depthAttachment == BuiltinRenderTextureType.CameraTarget)
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
			else
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
		}

		[IDTag(4)]
		private static void SetRenderTarget(CommandBuffer cmd, RTHandle colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1722))
			{
				WrappersManagerImpl.GetPatch(1722).__Gen_Wrap_527(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
			else if (depthAttachment.nameID == BuiltinRenderTextureType.CameraTarget)
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, colorAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
			else
			{
				CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
			}
		}

		[IDTag(2)]
		[Obsolete("Use RTHandles for colorAttachments and depthAttachment")]
		private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1716))
			{
				WrappersManagerImpl.GetPatch(1716).__Gen_Wrap_524(cmd, colorAttachments, depthAttachment, clearFlag, clearColor);
				return;
			}
			m_ActiveColorAttachments = colorAttachments;
			m_ActiveDepthAttachment = depthAttachment;
			CoreUtils.SetRenderTarget(cmd, colorAttachments, depthAttachment, clearFlag, clearColor);
		}

		[IDTag(3)]
		[Obsolete("Use RTHandle for colorAttachments")]
		private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorAttachments, RTHandle depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1719))
			{
				WrappersManagerImpl.GetPatch(1719).__Gen_Wrap_525(cmd, colorAttachments, depthAttachment, clearFlag, clearColor);
				return;
			}
			m_ActiveColorAttachments = colorAttachments;
			m_ActiveDepthAttachment = depthAttachment.nameID;
			CoreUtils.SetRenderTarget(cmd, m_ActiveColorAttachments, depthAttachment, clearFlag, clearColor);
		}

		[IDTag(10)]
		private static void SetRenderTarget(CommandBuffer cmd, RTHandle[] colorAttachments, RTHandle depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			if (WrappersManagerImpl.IsPatched(1740))
			{
				WrappersManagerImpl.GetPatch(1740).__Gen_Wrap_525(cmd, colorAttachments, depthAttachment, clearFlag, clearColor);
				return;
			}
			if (m_ActiveColorAttachments.Length != colorAttachments.Length)
			{
				m_ActiveColorAttachments = new RenderTargetIdentifier[colorAttachments.Length];
			}
			for (int i = 0; i < colorAttachments.Length; i++)
			{
				m_ActiveColorAttachments[i] = colorAttachments[i].nameID;
			}
			m_ActiveDepthAttachment = depthAttachment.nameID;
			CoreUtils.SetRenderTarget(cmd, m_ActiveColorAttachments, depthAttachment, clearFlag, clearColor);
		}

		internal virtual void SwapColorBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1616))
			{
				WrappersManagerImpl.GetPatch(1616).__Gen_Wrap_38(this, cmd);
			}
		}

		internal virtual void DisableLowResPass()
		{
			if (WrappersManagerImpl.IsPatched(1741))
			{
				WrappersManagerImpl.GetPatch(1741).__Gen_Wrap_1(this);
			}
		}

		internal virtual void EnableSwapBufferMSAA(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(1742))
			{
				WrappersManagerImpl.GetPatch(1742).__Gen_Wrap_30(this, enable);
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void DrawGizmos(ScriptableRenderContext context, Camera camera, GizmoSubset gizmoSubset, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1743))
			{
				WrappersManagerImpl.GetPatch(1743).__Gen_Wrap_544(this, context, camera, gizmoSubset, ref renderingData);
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void DrawWireOverlay(ScriptableRenderContext context, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1744))
			{
				WrappersManagerImpl.GetPatch(1744).__Gen_Wrap_65(this, context, camera);
			}
			else
			{
				context.DrawWireOverlay(camera);
			}
		}

		private void InternalStartRendering(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1704))
			{
				WrappersManagerImpl.GetPatch(1704).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.internalStartRendering))
			{
				for (int i = 0; i < m_ActiveRenderPassQueue.Count; i++)
				{
					m_ActiveRenderPassQueue[i].OnCameraSetup(renderingData.commandBuffer, ref renderingData);
				}
			}
			context.ExecuteCommandBuffer(renderingData.commandBuffer);
			renderingData.commandBuffer.Clear();
		}

		[IDTag(0)]
		private void InternalFinishRendering(bool resolveFinalTarget, RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1696))
			{
				WrappersManagerImpl.GetPatch(1696).__Gen_Wrap_513(this, resolveFinalTarget, renderingData);
				return;
			}
			using (new ProfilingScope(null, Profiling.internalFinishRendering))
			{
				for (int i = 0; i < m_ActiveRenderPassQueue.Count; i++)
				{
					m_ActiveRenderPassQueue[i].FrameCleanup(renderingData.commandBuffer);
				}
				if (resolveFinalTarget)
				{
					for (int j = 0; j < m_ActiveRenderPassQueue.Count; j++)
					{
						m_ActiveRenderPassQueue[j].OnFinishCameraStackRendering(renderingData.commandBuffer);
					}
					FinishRendering(renderingData.commandBuffer);
					m_IsPipelineExecuting = false;
				}
				m_ActiveRenderPassQueue.Clear();
			}
		}

		[IDTag(1)]
		private void InternalFinishRendering(ScriptableRenderContext context, bool resolveFinalTarget, RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1730))
			{
				WrappersManagerImpl.GetPatch(1730).__Gen_Wrap_537(this, context, resolveFinalTarget, renderingData);
				return;
			}
			InternalFinishRendering(resolveFinalTarget, renderingData);
			ResetNativeRenderPassFrameData();
			context.ExecuteCommandBuffer(renderingData.commandBuffer);
			renderingData.commandBuffer.Clear();
		}

		internal static void SortStable(List<ScriptableRenderPass> list)
		{
			if (WrappersManagerImpl.IsPatched(1693))
			{
				WrappersManagerImpl.GetPatch(1693).__Gen_Wrap_1(list);
				return;
			}
			for (int i = 1; i < list.Count; i++)
			{
				ScriptableRenderPass scriptableRenderPass = list[i];
				int num = i - 1;
				while (num >= 0 && scriptableRenderPass < list[num])
				{
					list[num + 1] = list[num];
					num--;
				}
				list[num + 1] = scriptableRenderPass;
			}
		}
	}
}

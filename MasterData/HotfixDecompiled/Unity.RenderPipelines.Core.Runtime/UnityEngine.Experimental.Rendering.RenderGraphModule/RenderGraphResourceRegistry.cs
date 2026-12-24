namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphResourceRegistry
	{
		private delegate void ResourceCallback(RenderGraphContext rgContext, IRenderGraphResource res);

		private class RenderGraphResourcesData
		{
			public DynamicArray<IRenderGraphResource> resourceArray = new DynamicArray<IRenderGraphResource>();

			public int sharedResourcesCount;

			public IRenderGraphResourcePool pool;

			public ResourceCallback createResourceCallback;

			public ResourceCallback releaseResourceCallback;

			public void Clear(bool onException, int frameIndex)
			{
				if (WrappersManagerImpl.IsPatched(223))
				{
					WrappersManagerImpl.GetPatch(223).__Gen_Wrap_100(this, onException, frameIndex);
					return;
				}
				resourceArray.Resize(sharedResourcesCount);
				pool.CheckFrameAllocation(onException, frameIndex);
			}

			public void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(257))
				{
					WrappersManagerImpl.GetPatch(257).__Gen_Wrap_12(this);
					return;
				}
				for (int i = 0; i < sharedResourcesCount; i++)
				{
					resourceArray[i]?.ReleaseGraphicsResource();
				}
				pool.Cleanup();
			}

			public void PurgeUnusedGraphicsResources(int frameIndex)
			{
				if (WrappersManagerImpl.IsPatched(272))
				{
					WrappersManagerImpl.GetPatch(272).__Gen_Wrap_53(this, frameIndex);
				}
				else
				{
					pool.PurgeUnusedResources(frameIndex);
				}
			}

			public int AddNewRenderGraphResource<ResType>(out ResType outRes, bool pooledResource = true) where ResType : IRenderGraphResource, new()
			{
				int size = resourceArray.size;
				resourceArray.Resize(resourceArray.size + 1, keepContent: true);
				if (resourceArray[size] == null)
				{
					resourceArray[size] = new ResType();
				}
				outRes = resourceArray[size] as ResType;
				IRenderGraphResourcePool obj = (pooledResource ? pool : null);
				outRes.Reset(obj);
				return size;
			}
		}

		private const int kSharedResourceLifetime = 30;

		private static RenderGraphResourceRegistry m_CurrentRegistry;

		private RenderGraphResourcesData[] m_RenderGraphResources = new RenderGraphResourcesData[2];

		private DynamicArray<RendererListResource> m_RendererListResources = new DynamicArray<RendererListResource>();

		private RenderGraphDebugParams m_RenderGraphDebug;

		private RenderGraphLogger m_ResourceLogger = new RenderGraphLogger();

		private RenderGraphLogger m_FrameInformationLogger;

		private int m_CurrentFrameIndex;

		private int m_ExecutionCount;

		private RTHandle m_CurrentBackbuffer;

		private const int kInitialRendererListCount = 256;

		private List<RendererList> m_ActiveRendererLists = new List<RendererList>(256);

		internal static RenderGraphResourceRegistry current
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(400))
				{
					return WrappersManagerImpl.GetPatch(400).__Gen_Wrap_162();
				}
				return m_CurrentRegistry;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(169))
				{
					WrappersManagerImpl.GetPatch(169).__Gen_Wrap_12(value);
				}
				else
				{
					m_CurrentRegistry = value;
				}
			}
		}

		internal RTHandle GetTexture(in TextureHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(153))
			{
				return WrappersManagerImpl.GetPatch(153).__Gen_Wrap_71(this, ref handle);
			}
			if (!handle.IsValid())
			{
				return null;
			}
			TextureResource textureResource = GetTextureResource(in handle.handle);
			RTHandle graphicsResource = textureResource.graphicsResource;
			if (graphicsResource == null && !textureResource.imported)
			{
				throw new InvalidOperationException("Trying to use a texture (" + textureResource.GetName() + ") that was already released or not yet created. Make sure you declare it for reading in your pass or you don't read it before it's been written to at least once.");
			}
			return graphicsResource;
		}

		internal bool TextureNeedsFallback(in TextureHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(365))
			{
				return WrappersManagerImpl.GetPatch(365).__Gen_Wrap_149(this, ref handle);
			}
			if (!handle.IsValid())
			{
				return false;
			}
			return GetTextureResource(in handle.handle).NeedsFallBack();
		}

		internal RendererList GetRendererList(in RendererListHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(134))
			{
				return WrappersManagerImpl.GetPatch(134).__Gen_Wrap_59(this, ref handle);
			}
			if (!handle.IsValid() || (int)handle >= m_RendererListResources.size)
			{
				return RendererList.nullRendererList;
			}
			return m_RendererListResources[handle].rendererList;
		}

		internal ComputeBuffer GetComputeBuffer(in ComputeBufferHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(401))
			{
				return WrappersManagerImpl.GetPatch(401).__Gen_Wrap_164(this, ref handle);
			}
			if (!handle.IsValid())
			{
				return null;
			}
			return GetComputeBufferResource(in handle.handle).graphicsResource ?? throw new InvalidOperationException("Trying to use a compute buffer ({bufferResource.GetName()}) that was already released or not yet created. Make sure you declare it for reading in your pass or you don't read it before it's been written to at least once.");
		}

		private RenderGraphResourceRegistry()
		{
		}

		internal RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug, RenderGraphLogger frameInformationLogger)
		{
			m_RenderGraphDebug = renderGraphDebug;
			m_FrameInformationLogger = frameInformationLogger;
			for (int i = 0; i < 2; i++)
			{
				m_RenderGraphResources[i] = new RenderGraphResourcesData();
			}
			m_RenderGraphResources[0].createResourceCallback = CreateTextureCallback;
			m_RenderGraphResources[0].releaseResourceCallback = ReleaseTextureCallback;
			m_RenderGraphResources[0].pool = new TexturePool();
			m_RenderGraphResources[1].pool = new ComputeBufferPool();
		}

		internal void BeginRenderGraph(int executionCount)
		{
			if (WrappersManagerImpl.IsPatched(309))
			{
				WrappersManagerImpl.GetPatch(309).__Gen_Wrap_53(this, executionCount);
				return;
			}
			m_ExecutionCount = executionCount;
			ResourceHandle.NewFrame(executionCount);
			if (m_RenderGraphDebug.enableLogging)
			{
				m_ResourceLogger.Initialize("RenderGraph Resources");
			}
		}

		internal void BeginExecute(int currentFrameIndex)
		{
			if (WrappersManagerImpl.IsPatched(164))
			{
				WrappersManagerImpl.GetPatch(164).__Gen_Wrap_53(this, currentFrameIndex);
				return;
			}
			m_CurrentFrameIndex = currentFrameIndex;
			ManageSharedRenderGraphResources();
			current = this;
		}

		internal void EndExecute()
		{
			if (WrappersManagerImpl.IsPatched(224))
			{
				WrappersManagerImpl.GetPatch(224).__Gen_Wrap_12(this);
			}
			else
			{
				current = null;
			}
		}

		[IDTag(1)]
		private void CheckHandleValidity(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(113))
			{
				WrappersManagerImpl.GetPatch(113).__Gen_Wrap_50(this, ref res);
			}
			else
			{
				CheckHandleValidity(res.type, res.index);
			}
		}

		[IDTag(0)]
		private void CheckHandleValidity(RenderGraphResourceType type, int index)
		{
			if (WrappersManagerImpl.IsPatched(115))
			{
				WrappersManagerImpl.GetPatch(115).__Gen_Wrap_49(this, type, index);
				return;
			}
			DynamicArray<IRenderGraphResource> resourceArray = m_RenderGraphResources[(int)type].resourceArray;
			if (index < resourceArray.size)
			{
				return;
			}
			throw new ArgumentException($"Trying to access resource of type {type} with an invalid resource index {index}");
		}

		internal void IncrementWriteCount(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(359))
			{
				WrappersManagerImpl.GetPatch(359).__Gen_Wrap_50(this, ref res);
				return;
			}
			CheckHandleValidity(in res);
			m_RenderGraphResources[res.iType].resourceArray[res.index].IncrementWriteCount();
		}

		[IDTag(1)]
		internal string GetRenderGraphResourceName(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(417))
			{
				return WrappersManagerImpl.GetPatch(417).__Gen_Wrap_168(this, ref res);
			}
			CheckHandleValidity(in res);
			return m_RenderGraphResources[res.iType].resourceArray[res.index].GetName();
		}

		[IDTag(0)]
		internal string GetRenderGraphResourceName(RenderGraphResourceType type, int index)
		{
			if (WrappersManagerImpl.IsPatched(214))
			{
				return WrappersManagerImpl.GetPatch(214).__Gen_Wrap_98(this, type, index);
			}
			CheckHandleValidity(type, index);
			return m_RenderGraphResources[(int)type].resourceArray[index].GetName();
		}

		[IDTag(0)]
		internal bool IsRenderGraphResourceImported(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(112))
			{
				return WrappersManagerImpl.GetPatch(112).__Gen_Wrap_51(this, ref res);
			}
			CheckHandleValidity(in res);
			return m_RenderGraphResources[res.iType].resourceArray[res.index].imported;
		}

		internal bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index)
		{
			if (WrappersManagerImpl.IsPatched(158))
			{
				return WrappersManagerImpl.GetPatch(158).__Gen_Wrap_75(this, type, index);
			}
			CheckHandleValidity(type, index);
			return index < m_RenderGraphResources[(int)type].sharedResourcesCount;
		}

		internal bool IsGraphicsResourceCreated(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(350))
			{
				return WrappersManagerImpl.GetPatch(350).__Gen_Wrap_51(this, ref res);
			}
			CheckHandleValidity(in res);
			return m_RenderGraphResources[res.iType].resourceArray[res.index].IsCreated();
		}

		internal bool IsRendererListCreated(in RendererListHandle res)
		{
			if (WrappersManagerImpl.IsPatched(351))
			{
				return WrappersManagerImpl.GetPatch(351).__Gen_Wrap_139(this, ref res);
			}
			return m_RendererListResources[res].rendererList.isValid;
		}

		[IDTag(1)]
		internal bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index)
		{
			if (WrappersManagerImpl.IsPatched(215))
			{
				return WrappersManagerImpl.GetPatch(215).__Gen_Wrap_75(this, type, index);
			}
			CheckHandleValidity(type, index);
			return m_RenderGraphResources[(int)type].resourceArray[index].imported;
		}

		internal int GetRenderGraphResourceTransientIndex(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(418))
			{
				return WrappersManagerImpl.GetPatch(418).__Gen_Wrap_169(this, ref res);
			}
			CheckHandleValidity(in res);
			return m_RenderGraphResources[res.iType].resourceArray[res.index].transientPassIndex;
		}

		internal TextureHandle ImportTexture(RTHandle rt)
		{
			if (WrappersManagerImpl.IsPatched(276))
			{
				return WrappersManagerImpl.GetPatch(276).__Gen_Wrap_110(this, rt);
			}
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			outRes.graphicsResource = rt;
			outRes.imported = true;
			return new TextureHandle(handle);
		}

		internal TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease)
		{
			if (WrappersManagerImpl.IsPatched(287))
			{
				return WrappersManagerImpl.GetPatch(287).__Gen_Wrap_118(this, ref desc, explicitRelease);
			}
			RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[0];
			int sharedResourcesCount = renderGraphResourcesData.sharedResourcesCount;
			TextureResource outRes = null;
			int handle = -1;
			for (int i = 0; i < sharedResourcesCount; i++)
			{
				if (!renderGraphResourcesData.resourceArray[i].shared)
				{
					outRes = (TextureResource)renderGraphResourcesData.resourceArray[i];
					handle = i;
					break;
				}
			}
			if (outRes == null)
			{
				handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out outRes, pooledResource: false);
				renderGraphResourcesData.sharedResourcesCount++;
			}
			outRes.imported = true;
			outRes.shared = true;
			outRes.sharedExplicitRelease = explicitRelease;
			outRes.desc = desc;
			return new TextureHandle(handle, shared: true);
		}

		internal void RefreshSharedTextureDesc(TextureHandle texture, in TextureDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(289))
			{
				WrappersManagerImpl.GetPatch(289).__Gen_Wrap_119(this, texture, ref desc);
				return;
			}
			if (!IsRenderGraphResourceShared(RenderGraphResourceType.Texture, texture.handle))
			{
				throw new InvalidOperationException($"Trying to refresh texture {texture} that is not a shared resource.");
			}
			TextureResource textureResource = GetTextureResource(in texture.handle);
			textureResource.ReleaseGraphicsResource();
			textureResource.desc = desc;
		}

		internal void ReleaseSharedTexture(TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(291))
			{
				WrappersManagerImpl.GetPatch(291).__Gen_Wrap_120(this, texture);
				return;
			}
			RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[0];
			if ((int)texture.handle >= renderGraphResourcesData.sharedResourcesCount)
			{
				throw new InvalidOperationException("Tried to release a non shared texture.");
			}
			if ((int)texture.handle == renderGraphResourcesData.sharedResourcesCount - 1)
			{
				renderGraphResourcesData.sharedResourcesCount--;
			}
			TextureResource textureResource = GetTextureResource(in texture.handle);
			textureResource.ReleaseGraphicsResource();
			textureResource.Reset(null);
		}

		internal TextureHandle ImportBackbuffer(RenderTargetIdentifier rt)
		{
			if (WrappersManagerImpl.IsPatched(278))
			{
				return WrappersManagerImpl.GetPatch(278).__Gen_Wrap_114(this, rt);
			}
			if (m_CurrentBackbuffer != null)
			{
				m_CurrentBackbuffer.SetTexture(rt);
			}
			else
			{
				m_CurrentBackbuffer = RTHandles.Alloc(rt, "Backbuffer");
			}
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			outRes.graphicsResource = m_CurrentBackbuffer;
			outRes.imported = true;
			return new TextureHandle(handle);
		}

		internal TextureHandle CreateTexture(in TextureDesc desc, int transientPassIndex = -1)
		{
			if (WrappersManagerImpl.IsPatched(284))
			{
				return WrappersManagerImpl.GetPatch(284).__Gen_Wrap_116(this, ref desc, transientPassIndex);
			}
			ValidateTextureDesc(in desc);
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			outRes.desc = desc;
			outRes.transientPassIndex = transientPassIndex;
			outRes.requestFallBack = desc.fallBackToBlackTexture;
			return new TextureHandle(handle);
		}

		internal int GetResourceCount(RenderGraphResourceType type)
		{
			if (WrappersManagerImpl.IsPatched(103))
			{
				return WrappersManagerImpl.GetPatch(103).__Gen_Wrap_43(this, type);
			}
			return m_RenderGraphResources[(int)type].resourceArray.size;
		}

		internal int GetTextureResourceCount()
		{
			if (WrappersManagerImpl.IsPatched(102))
			{
				return WrappersManagerImpl.GetPatch(102).__Gen_Wrap_18(this);
			}
			return GetResourceCount(RenderGraphResourceType.Texture);
		}

		internal TextureResource GetTextureResource(in ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(140))
			{
				return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_63(this, ref handle);
			}
			return m_RenderGraphResources[0].resourceArray[handle] as TextureResource;
		}

		internal TextureDesc GetTextureResourceDesc(in ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(294))
			{
				return WrappersManagerImpl.GetPatch(294).__Gen_Wrap_121(this, ref handle);
			}
			return (m_RenderGraphResources[0].resourceArray[handle] as TextureResource).desc;
		}

		internal RendererListHandle CreateRendererList(in RendererListDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(298))
			{
				return WrappersManagerImpl.GetPatch(298).__Gen_Wrap_126(this, ref desc);
			}
			ValidateRendererListDesc(in desc);
			return new RendererListHandle(m_RendererListResources.Add(new RendererListResource(in desc)));
		}

		internal ComputeBufferHandle ImportComputeBuffer(ComputeBuffer computeBuffer)
		{
			if (WrappersManagerImpl.IsPatched(301))
			{
				return WrappersManagerImpl.GetPatch(301).__Gen_Wrap_127(this, computeBuffer);
			}
			int handle = m_RenderGraphResources[1].AddNewRenderGraphResource<ComputeBufferResource>(out var outRes);
			outRes.graphicsResource = computeBuffer;
			outRes.imported = true;
			return new ComputeBufferHandle(handle);
		}

		internal ComputeBufferHandle CreateComputeBuffer(in ComputeBufferDesc desc, int transientPassIndex = -1)
		{
			if (WrappersManagerImpl.IsPatched(303))
			{
				return WrappersManagerImpl.GetPatch(303).__Gen_Wrap_129(this, ref desc, transientPassIndex);
			}
			ValidateComputeBufferDesc(in desc);
			int handle = m_RenderGraphResources[1].AddNewRenderGraphResource<ComputeBufferResource>(out var outRes);
			outRes.desc = desc;
			outRes.transientPassIndex = transientPassIndex;
			return new ComputeBufferHandle(handle);
		}

		internal ComputeBufferDesc GetComputeBufferResourceDesc(in ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(306))
			{
				return WrappersManagerImpl.GetPatch(306).__Gen_Wrap_131(this, ref handle);
			}
			return (m_RenderGraphResources[1].resourceArray[handle] as ComputeBufferResource).desc;
		}

		internal int GetComputeBufferResourceCount()
		{
			if (WrappersManagerImpl.IsPatched(106))
			{
				return WrappersManagerImpl.GetPatch(106).__Gen_Wrap_18(this);
			}
			return GetResourceCount(RenderGraphResourceType.ComputeBuffer);
		}

		private ComputeBufferResource GetComputeBufferResource(in ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(402))
			{
				return WrappersManagerImpl.GetPatch(402).__Gen_Wrap_163(this, ref handle);
			}
			return m_RenderGraphResources[1].resourceArray[handle] as ComputeBufferResource;
		}

		internal void UpdateSharedResourceLastFrameIndex(int type, int index)
		{
			if (WrappersManagerImpl.IsPatched(162))
			{
				WrappersManagerImpl.GetPatch(162).__Gen_Wrap_77(this, type, index);
			}
			else
			{
				m_RenderGraphResources[type].resourceArray[index].sharedResourceLastFrameUsed = m_ExecutionCount;
			}
		}

		private void ManageSharedRenderGraphResources()
		{
			if (WrappersManagerImpl.IsPatched(165))
			{
				WrappersManagerImpl.GetPatch(165).__Gen_Wrap_12(this);
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[i];
				for (int j = 0; j < renderGraphResourcesData.sharedResourcesCount; j++)
				{
					IRenderGraphResource renderGraphResource = m_RenderGraphResources[i].resourceArray[j];
					bool flag = renderGraphResource.IsCreated();
					if (renderGraphResource.sharedResourceLastFrameUsed == m_ExecutionCount && !flag)
					{
						renderGraphResource.CreateGraphicsResource(renderGraphResource.GetName());
					}
					else if (flag && !renderGraphResource.sharedExplicitRelease && renderGraphResource.sharedResourceLastFrameUsed + 30 < m_ExecutionCount)
					{
						renderGraphResource.ReleaseGraphicsResource();
					}
				}
			}
		}

		[IDTag(0)]
		internal void CreatePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			if (WrappersManagerImpl.IsPatched(175))
			{
				WrappersManagerImpl.GetPatch(175).__Gen_Wrap_79(this, rgContext, type, index);
				return;
			}
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[type].resourceArray[index];
			if (!renderGraphResource.imported)
			{
				renderGraphResource.CreatePooledGraphicsResource();
				if (m_RenderGraphDebug.enableLogging)
				{
					renderGraphResource.LogCreation(m_FrameInformationLogger);
				}
				m_RenderGraphResources[type].createResourceCallback?.Invoke(rgContext, renderGraphResource);
			}
		}

		[IDTag(1)]
		internal void CreatePooledResource(RenderGraphContext rgContext, ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(419))
			{
				WrappersManagerImpl.GetPatch(419).__Gen_Wrap_170(this, rgContext, handle);
			}
			else
			{
				CreatePooledResource(rgContext, handle.iType, handle.index);
			}
		}

		private void CreateTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			if (WrappersManagerImpl.IsPatched(420))
			{
				WrappersManagerImpl.GetPatch(420).__Gen_Wrap_21(this, rgContext, res);
				return;
			}
			TextureResource textureResource = res as TextureResource;
			FastMemoryDesc fastMemoryDesc = textureResource.desc.fastMemoryDesc;
			if (fastMemoryDesc.inFastMemory)
			{
				textureResource.graphicsResource.SwitchToFastMemory(rgContext.cmd, fastMemoryDesc.residencyFraction, fastMemoryDesc.flags);
			}
			if (!textureResource.desc.clearBuffer && !m_RenderGraphDebug.clearRenderTargetsAtCreation)
			{
				return;
			}
			bool flag = m_RenderGraphDebug.clearRenderTargetsAtCreation && !textureResource.desc.clearBuffer;
			using (new ProfilingScope(rgContext.cmd, ProfilingSampler.Get(flag ? RenderGraphProfileId.RenderGraphClearDebug : RenderGraphProfileId.RenderGraphClear)))
			{
				ClearFlag clearFlag = ((textureResource.desc.depthBufferBits == DepthBits.None) ? ClearFlag.Color : ClearFlag.DepthStencil);
				Color clearColor = (flag ? Color.magenta : textureResource.desc.clearColor);
				CoreUtils.SetRenderTarget(rgContext.cmd, textureResource.graphicsResource, clearFlag, clearColor);
			}
		}

		[IDTag(0)]
		internal void ReleasePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			if (WrappersManagerImpl.IsPatched(207))
			{
				WrappersManagerImpl.GetPatch(207).__Gen_Wrap_79(this, rgContext, type, index);
				return;
			}
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[type].resourceArray[index];
			if (!renderGraphResource.imported)
			{
				m_RenderGraphResources[type].releaseResourceCallback?.Invoke(rgContext, renderGraphResource);
				if (m_RenderGraphDebug.enableLogging)
				{
					renderGraphResource.LogRelease(m_FrameInformationLogger);
				}
				renderGraphResource.ReleasePooledGraphicsResource(m_CurrentFrameIndex);
			}
		}

		[IDTag(1)]
		internal void ReleasePooledResource(RenderGraphContext rgContext, ResourceHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(422))
			{
				WrappersManagerImpl.GetPatch(422).__Gen_Wrap_170(this, rgContext, handle);
			}
			else
			{
				ReleasePooledResource(rgContext, handle.iType, handle.index);
			}
		}

		private void ReleaseTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			if (WrappersManagerImpl.IsPatched(423))
			{
				WrappersManagerImpl.GetPatch(423).__Gen_Wrap_21(this, rgContext, res);
				return;
			}
			TextureResource textureResource = res as TextureResource;
			if (!m_RenderGraphDebug.clearRenderTargetsAtRelease)
			{
				return;
			}
			using (new ProfilingScope(rgContext.cmd, ProfilingSampler.Get(RenderGraphProfileId.RenderGraphClearDebug)))
			{
				ClearFlag clearFlag = ((textureResource.desc.depthBufferBits == DepthBits.None) ? ClearFlag.Color : ClearFlag.DepthStencil);
				CoreUtils.SetRenderTarget(rgContext.cmd, textureResource.graphicsResource, clearFlag, Color.magenta);
			}
		}

		private void ValidateTextureDesc(in TextureDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(285))
			{
				WrappersManagerImpl.GetPatch(285).__Gen_Wrap_115(this, ref desc);
			}
		}

		private void ValidateRendererListDesc(in RendererListDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(299))
			{
				WrappersManagerImpl.GetPatch(299).__Gen_Wrap_125(this, ref desc);
			}
		}

		private void ValidateComputeBufferDesc(in ComputeBufferDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(304))
			{
				WrappersManagerImpl.GetPatch(304).__Gen_Wrap_128(this, ref desc);
			}
		}

		internal void CreateRendererLists(List<RendererListHandle> rendererLists, ScriptableRenderContext context, bool manualDispatch = false)
		{
			if (WrappersManagerImpl.IsPatched(127))
			{
				WrappersManagerImpl.GetPatch(127).__Gen_Wrap_57(this, rendererLists, context, manualDispatch);
				return;
			}
			m_ActiveRendererLists.Clear();
			foreach (RendererListHandle rendererList in rendererLists)
			{
				ref RendererListResource reference = ref m_RendererListResources[rendererList];
				reference.rendererList = context.CreateRendererList(reference.desc);
				m_ActiveRendererLists.Add(reference.rendererList);
			}
			if (manualDispatch)
			{
				context.PrepareRendererListsAsync(m_ActiveRendererLists);
			}
		}

		internal void Clear(bool onException)
		{
			if (WrappersManagerImpl.IsPatched(221))
			{
				WrappersManagerImpl.GetPatch(221).__Gen_Wrap_101(this, onException);
				return;
			}
			LogResources();
			for (int i = 0; i < 2; i++)
			{
				m_RenderGraphResources[i].Clear(onException, m_CurrentFrameIndex);
			}
			m_RendererListResources.Clear();
			m_ActiveRendererLists.Clear();
		}

		internal void PurgeUnusedGraphicsResources()
		{
			if (WrappersManagerImpl.IsPatched(271))
			{
				WrappersManagerImpl.GetPatch(271).__Gen_Wrap_12(this);
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				m_RenderGraphResources[i].PurgeUnusedGraphicsResources(m_CurrentFrameIndex);
			}
		}

		internal void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(256))
			{
				WrappersManagerImpl.GetPatch(256).__Gen_Wrap_12(this);
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				m_RenderGraphResources[i].Cleanup();
			}
			RTHandles.Release(m_CurrentBackbuffer);
		}

		internal void FlushLogs()
		{
			if (WrappersManagerImpl.IsPatched(274))
			{
				WrappersManagerImpl.GetPatch(274).__Gen_Wrap_12(this);
			}
			else
			{
				Debug.Log(m_ResourceLogger.GetAllLogs());
			}
		}

		private void LogResources()
		{
			if (WrappersManagerImpl.IsPatched(222))
			{
				WrappersManagerImpl.GetPatch(222).__Gen_Wrap_12(this);
			}
			else if (m_RenderGraphDebug.enableLogging)
			{
				m_ResourceLogger.LogLine("==== Allocated Resources ====\n");
				for (int i = 0; i < 2; i++)
				{
					m_RenderGraphResources[i].pool.LogResources(m_ResourceLogger);
					m_ResourceLogger.LogLine("");
				}
			}
		}
	}
}

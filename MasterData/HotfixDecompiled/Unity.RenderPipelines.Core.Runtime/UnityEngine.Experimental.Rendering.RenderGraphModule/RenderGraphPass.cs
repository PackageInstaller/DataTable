namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	internal abstract class RenderGraphPass
	{
		public List<ResourceHandle>[] resourceReadLists = new List<ResourceHandle>[2];

		public List<ResourceHandle>[] resourceWriteLists = new List<ResourceHandle>[2];

		public List<ResourceHandle>[] transientResourceList = new List<ResourceHandle>[2];

		public List<RendererListHandle> usedRendererListList = new List<RendererListHandle>();

		public string name { get; protected set; }

		public int index { get; protected set; }

		public ProfilingSampler customSampler { get; protected set; }

		public bool enableAsyncCompute { get; protected set; }

		public bool allowPassCulling { get; protected set; }

		public TextureHandle depthBuffer { get; protected set; }

		public TextureHandle[] colorBuffers { get; protected set; } = new TextureHandle[RenderGraph.kMaxMRTCount];

		public int colorBufferMaxIndex { get; protected set; } = -1;

		public int refCount { get; protected set; }

		public bool generateDebugData { get; protected set; }

		public bool allowRendererListCulling { get; protected set; }

		public RenderFunc<PassData> GetExecuteDelegate<PassData>() where PassData : class, new()
		{
			return ((RenderGraphPass<PassData>)this).renderFunc;
		}

		public abstract void Execute(RenderGraphContext renderGraphContext);

		public abstract void Release(RenderGraphObjectPool pool);

		public abstract bool HasRenderFunc();

		public RenderGraphPass()
		{
			for (int i = 0; i < 2; i++)
			{
				resourceReadLists[i] = new List<ResourceHandle>();
				resourceWriteLists[i] = new List<ResourceHandle>();
				transientResourceList[i] = new List<ResourceHandle>();
			}
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(392))
			{
				WrappersManagerImpl.GetPatch(392).__Gen_Wrap_12(this);
				return;
			}
			name = "";
			index = -1;
			customSampler = null;
			for (int i = 0; i < 2; i++)
			{
				resourceReadLists[i].Clear();
				resourceWriteLists[i].Clear();
				transientResourceList[i].Clear();
			}
			usedRendererListList.Clear();
			enableAsyncCompute = false;
			allowPassCulling = true;
			allowRendererListCulling = true;
			generateDebugData = true;
			refCount = 0;
			colorBufferMaxIndex = -1;
			depthBuffer = TextureHandle.nullHandle;
			for (int j = 0; j < RenderGraph.kMaxMRTCount; j++)
			{
				colorBuffers[j] = TextureHandle.nullHandle;
			}
		}

		public void AddResourceWrite(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(363))
			{
				WrappersManagerImpl.GetPatch(363).__Gen_Wrap_50(this, ref res);
			}
			else
			{
				resourceWriteLists[res.iType].Add(res);
			}
		}

		public void AddResourceRead(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(370))
			{
				WrappersManagerImpl.GetPatch(370).__Gen_Wrap_50(this, ref res);
			}
			else
			{
				resourceReadLists[res.iType].Add(res);
			}
		}

		public void AddTransientResource(in ResourceHandle res)
		{
			if (WrappersManagerImpl.IsPatched(374))
			{
				WrappersManagerImpl.GetPatch(374).__Gen_Wrap_50(this, ref res);
			}
			else
			{
				transientResourceList[res.iType].Add(res);
			}
		}

		public void UseRendererList(RendererListHandle rendererList)
		{
			if (WrappersManagerImpl.IsPatched(377))
			{
				WrappersManagerImpl.GetPatch(377).__Gen_Wrap_154(this, rendererList);
			}
			else
			{
				usedRendererListList.Add(rendererList);
			}
		}

		public void EnableAsyncCompute(bool value)
		{
			if (WrappersManagerImpl.IsPatched(383))
			{
				WrappersManagerImpl.GetPatch(383).__Gen_Wrap_101(this, value);
			}
			else
			{
				enableAsyncCompute = value;
			}
		}

		public void AllowPassCulling(bool value)
		{
			if (WrappersManagerImpl.IsPatched(332))
			{
				WrappersManagerImpl.GetPatch(332).__Gen_Wrap_101(this, value);
			}
			else
			{
				allowPassCulling = value;
			}
		}

		public void AllowRendererListCulling(bool value)
		{
			if (WrappersManagerImpl.IsPatched(386))
			{
				WrappersManagerImpl.GetPatch(386).__Gen_Wrap_101(this, value);
			}
			else
			{
				allowRendererListCulling = value;
			}
		}

		public void GenerateDebugData(bool value)
		{
			if (WrappersManagerImpl.IsPatched(335))
			{
				WrappersManagerImpl.GetPatch(335).__Gen_Wrap_101(this, value);
			}
			else
			{
				generateDebugData = value;
			}
		}

		public void SetColorBuffer(TextureHandle resource, int index)
		{
			if (WrappersManagerImpl.IsPatched(361))
			{
				WrappersManagerImpl.GetPatch(361).__Gen_Wrap_147(this, resource, index);
				return;
			}
			colorBufferMaxIndex = Math.Max(colorBufferMaxIndex, index);
			colorBuffers[index] = resource;
			AddResourceWrite(in resource.handle);
		}

		public void SetDepthBuffer(TextureHandle resource, DepthAccess flags)
		{
			if (WrappersManagerImpl.IsPatched(368))
			{
				WrappersManagerImpl.GetPatch(368).__Gen_Wrap_151(this, resource, flags);
				return;
			}
			depthBuffer = resource;
			if ((flags & DepthAccess.Read) != 0)
			{
				AddResourceRead(in resource.handle);
			}
			if ((flags & DepthAccess.Write) != 0)
			{
				AddResourceWrite(in resource.handle);
			}
		}
	}
}

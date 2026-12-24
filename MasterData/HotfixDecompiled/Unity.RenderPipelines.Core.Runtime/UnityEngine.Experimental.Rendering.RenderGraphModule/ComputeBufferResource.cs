namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("ComputeBufferResource ({desc.name})")]
	internal class ComputeBufferResource : RenderGraphResource<ComputeBufferDesc, ComputeBuffer>
	{
		public override string GetName()
		{
			if (WrappersManagerImpl.IsPatched(404))
			{
				return WrappersManagerImpl.GetPatch(404).__Gen_Wrap_70(this);
			}
			if (imported)
			{
				return "ImportedComputeBuffer";
			}
			return desc.name;
		}

		public override void CreatePooledGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(405))
			{
				WrappersManagerImpl.GetPatch(405).__Gen_Wrap_12(this);
				return;
			}
			int hashCode = desc.GetHashCode();
			if (graphicsResource != null)
			{
				throw new InvalidOperationException($"ComputeBufferResource: Trying to create an already created resource ({GetName()}). Resource was probably declared for writing more than once in the same pass.");
			}
			ComputeBufferPool obj = m_Pool as ComputeBufferPool;
			if (!obj.TryGetResource(hashCode, out graphicsResource))
			{
				CreateGraphicsResource(desc.name);
			}
			cachedHash = hashCode;
			obj.RegisterFrameAllocation(cachedHash, graphicsResource);
			graphicsResource.name = desc.name;
		}

		public override void ReleasePooledGraphicsResource(int frameIndex)
		{
			if (WrappersManagerImpl.IsPatched(406))
			{
				WrappersManagerImpl.GetPatch(406).__Gen_Wrap_53(this, frameIndex);
				return;
			}
			if (graphicsResource == null)
			{
				throw new InvalidOperationException("ComputeBufferResource: Tried to release a resource (" + GetName() + ") that was never created. Check that there is at least one pass writing to it first.");
			}
			if (m_Pool is ComputeBufferPool computeBufferPool)
			{
				computeBufferPool.ReleaseResource(cachedHash, graphicsResource, frameIndex);
				computeBufferPool.UnregisterFrameAllocation(cachedHash, graphicsResource);
			}
			Reset(null);
		}

		public override void CreateGraphicsResource(string name = "")
		{
			if (WrappersManagerImpl.IsPatched(407))
			{
				WrappersManagerImpl.GetPatch(407).__Gen_Wrap_7(this, name);
				return;
			}
			graphicsResource = new ComputeBuffer(desc.count, desc.stride, desc.type);
			graphicsResource.name = ((name == "") ? $"RenderGraphComputeBuffer_{desc.count}_{desc.stride}_{desc.type}" : name);
		}

		public override void ReleaseGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(408))
			{
				WrappersManagerImpl.GetPatch(408).__Gen_Wrap_12(this);
				return;
			}
			if (graphicsResource != null)
			{
				graphicsResource.Release();
			}
			base.ReleaseGraphicsResource();
		}

		public override void LogCreation(RenderGraphLogger logger)
		{
			if (WrappersManagerImpl.IsPatched(409))
			{
				WrappersManagerImpl.GetPatch(409).__Gen_Wrap_7(this, logger);
			}
			else
			{
				logger.LogLine("Created ComputeBuffer: " + desc.name);
			}
		}

		public override void LogRelease(RenderGraphLogger logger)
		{
			if (WrappersManagerImpl.IsPatched(410))
			{
				WrappersManagerImpl.GetPatch(410).__Gen_Wrap_7(this, logger);
			}
			else
			{
				logger.LogLine("Released ComputeBuffer: " + desc.name);
			}
		}

		public string <>iFixBaseProxy_GetName()
		{
			return base.GetName();
		}

		public void <>iFixBaseProxy_CreatePooledGraphicsResource()
		{
			base.CreatePooledGraphicsResource();
		}

		public void <>iFixBaseProxy_ReleasePooledGraphicsResource(int P0)
		{
			base.ReleasePooledGraphicsResource(P0);
		}

		public void <>iFixBaseProxy_CreateGraphicsResource(string P0)
		{
			base.CreateGraphicsResource(P0);
		}

		public void <>iFixBaseProxy_ReleaseGraphicsResource()
		{
			ReleaseGraphicsResource();
		}

		public void <>iFixBaseProxy_LogCreation(RenderGraphLogger P0)
		{
			base.LogCreation(P0);
		}

		public void <>iFixBaseProxy_LogRelease(RenderGraphLogger P0)
		{
			base.LogRelease(P0);
		}
	}
}

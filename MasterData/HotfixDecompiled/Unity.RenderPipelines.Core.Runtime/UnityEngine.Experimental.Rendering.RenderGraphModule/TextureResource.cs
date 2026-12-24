namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("TextureResource ({desc.name})")]
	internal class TextureResource : RenderGraphResource<TextureDesc, RTHandle>
	{
		private static int m_TextureCreationIndex;

		public override string GetName()
		{
			if (WrappersManagerImpl.IsPatched(434))
			{
				return WrappersManagerImpl.GetPatch(434).__Gen_Wrap_70(this);
			}
			if (imported && !shared)
			{
				if (graphicsResource == null)
				{
					return "null resource";
				}
				return graphicsResource.name;
			}
			return desc.name;
		}

		public override void CreatePooledGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(436))
			{
				WrappersManagerImpl.GetPatch(436).__Gen_Wrap_12(this);
				return;
			}
			int hashCode = desc.GetHashCode();
			if (graphicsResource != null)
			{
				throw new InvalidOperationException($"TextureResource: Trying to create an already created resource ({GetName()}). Resource was probably declared for writing more than once in the same pass.");
			}
			TexturePool obj = m_Pool as TexturePool;
			if (!obj.TryGetResource(hashCode, out graphicsResource))
			{
				CreateGraphicsResource(desc.name);
			}
			cachedHash = hashCode;
			obj.RegisterFrameAllocation(cachedHash, graphicsResource);
			graphicsResource.m_Name = desc.name;
		}

		public override void ReleasePooledGraphicsResource(int frameIndex)
		{
			if (WrappersManagerImpl.IsPatched(437))
			{
				WrappersManagerImpl.GetPatch(437).__Gen_Wrap_53(this, frameIndex);
				return;
			}
			if (graphicsResource == null)
			{
				throw new InvalidOperationException("TextureResource: Tried to release a resource (" + GetName() + ") that was never created. Check that there is at least one pass writing to it first.");
			}
			if (m_Pool is TexturePool texturePool)
			{
				texturePool.ReleaseResource(cachedHash, graphicsResource, frameIndex);
				texturePool.UnregisterFrameAllocation(cachedHash, graphicsResource);
			}
			Reset(null);
		}

		public override void CreateGraphicsResource(string name = "")
		{
			if (WrappersManagerImpl.IsPatched(438))
			{
				WrappersManagerImpl.GetPatch(438).__Gen_Wrap_7(this, name);
				return;
			}
			if (name == "")
			{
				name = $"RenderGraphTexture_{m_TextureCreationIndex++}";
			}
			switch (desc.sizeMode)
			{
			case TextureSizeMode.Explicit:
				graphicsResource = RTHandles.Alloc(desc.width, desc.height, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name);
				break;
			case TextureSizeMode.Scale:
				graphicsResource = RTHandles.Alloc(desc.scale, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name);
				break;
			case TextureSizeMode.Functor:
				graphicsResource = RTHandles.Alloc(desc.func, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name);
				break;
			}
		}

		public override void ReleaseGraphicsResource()
		{
			if (WrappersManagerImpl.IsPatched(455))
			{
				WrappersManagerImpl.GetPatch(455).__Gen_Wrap_12(this);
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
			if (WrappersManagerImpl.IsPatched(456))
			{
				WrappersManagerImpl.GetPatch(456).__Gen_Wrap_7(this, logger);
			}
			else
			{
				logger.LogLine($"Created Texture: {desc.name} (Cleared: {desc.clearBuffer})");
			}
		}

		public override void LogRelease(RenderGraphLogger logger)
		{
			if (WrappersManagerImpl.IsPatched(457))
			{
				WrappersManagerImpl.GetPatch(457).__Gen_Wrap_7(this, logger);
			}
			else
			{
				logger.LogLine("Released Texture: " + desc.name);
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

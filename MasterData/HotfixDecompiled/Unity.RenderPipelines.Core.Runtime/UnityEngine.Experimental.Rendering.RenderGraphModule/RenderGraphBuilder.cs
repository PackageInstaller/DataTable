namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct RenderGraphBuilder : IDisposable
	{
		private RenderGraphPass m_RenderPass;

		private RenderGraphResourceRegistry m_Resources;

		private RenderGraph m_RenderGraph;

		private bool m_Disposed;

		public TextureHandle UseColorBuffer(in TextureHandle input, int index)
		{
			if (WrappersManagerImpl.IsPatched(357))
			{
				return WrappersManagerImpl.GetPatch(357).__Gen_Wrap_148(ref this, ref input, index);
			}
			CheckResource(in input.handle, dontCheckTransientReadWrite: true);
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.SetColorBuffer(input, index);
			return input;
		}

		public TextureHandle UseDepthBuffer(in TextureHandle input, DepthAccess flags)
		{
			if (WrappersManagerImpl.IsPatched(364))
			{
				return WrappersManagerImpl.GetPatch(364).__Gen_Wrap_152(ref this, ref input, flags);
			}
			CheckResource(in input.handle, dontCheckTransientReadWrite: true);
			if ((flags & DepthAccess.Write) != 0)
			{
				m_Resources.IncrementWriteCount(in input.handle);
			}
			if ((flags & DepthAccess.Read) != 0 && !m_Resources.IsRenderGraphResourceImported(in input.handle) && m_Resources.TextureNeedsFallback(in input))
			{
				WriteTexture(in input);
			}
			m_RenderPass.SetDepthBuffer(input, flags);
			return input;
		}

		public TextureHandle ReadTexture(in TextureHandle input)
		{
			if (WrappersManagerImpl.IsPatched(371))
			{
				return WrappersManagerImpl.GetPatch(371).__Gen_Wrap_150(ref this, ref input);
			}
			CheckResource(in input.handle);
			if (!m_Resources.IsRenderGraphResourceImported(in input.handle) && m_Resources.TextureNeedsFallback(in input))
			{
				TextureResource textureResource = m_Resources.GetTextureResource(in input.handle);
				textureResource.desc.clearBuffer = true;
				textureResource.desc.clearColor = Color.black;
				if (m_RenderGraph.GetImportedFallback(textureResource.desc, out var fallback))
				{
					return fallback;
				}
				WriteTexture(in input);
			}
			m_RenderPass.AddResourceRead(in input.handle);
			return input;
		}

		public TextureHandle WriteTexture(in TextureHandle input)
		{
			if (WrappersManagerImpl.IsPatched(367))
			{
				return WrappersManagerImpl.GetPatch(367).__Gen_Wrap_150(ref this, ref input);
			}
			CheckResource(in input.handle);
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.AddResourceWrite(in input.handle);
			return input;
		}

		public TextureHandle ReadWriteTexture(in TextureHandle input)
		{
			if (WrappersManagerImpl.IsPatched(372))
			{
				return WrappersManagerImpl.GetPatch(372).__Gen_Wrap_150(ref this, ref input);
			}
			CheckResource(in input.handle);
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.AddResourceWrite(in input.handle);
			m_RenderPass.AddResourceRead(in input.handle);
			return input;
		}

		[IDTag(0)]
		public TextureHandle CreateTransientTexture(in TextureDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(373))
			{
				return WrappersManagerImpl.GetPatch(373).__Gen_Wrap_153(ref this, ref desc);
			}
			TextureHandle result = m_Resources.CreateTexture(in desc, m_RenderPass.index);
			m_RenderPass.AddTransientResource(in result.handle);
			return result;
		}

		[IDTag(1)]
		public TextureHandle CreateTransientTexture(in TextureHandle texture)
		{
			if (WrappersManagerImpl.IsPatched(375))
			{
				return WrappersManagerImpl.GetPatch(375).__Gen_Wrap_150(ref this, ref texture);
			}
			TextureDesc desc = m_Resources.GetTextureResourceDesc(in texture.handle);
			TextureHandle result = m_Resources.CreateTexture(in desc, m_RenderPass.index);
			m_RenderPass.AddTransientResource(in result.handle);
			return result;
		}

		public RendererListHandle UseRendererList(in RendererListHandle input)
		{
			if (WrappersManagerImpl.IsPatched(376))
			{
				return WrappersManagerImpl.GetPatch(376).__Gen_Wrap_155(ref this, ref input);
			}
			m_RenderPass.UseRendererList(input);
			return input;
		}

		public ComputeBufferHandle ReadComputeBuffer(in ComputeBufferHandle input)
		{
			if (WrappersManagerImpl.IsPatched(378))
			{
				return WrappersManagerImpl.GetPatch(378).__Gen_Wrap_156(ref this, ref input);
			}
			CheckResource(in input.handle);
			m_RenderPass.AddResourceRead(in input.handle);
			return input;
		}

		public ComputeBufferHandle WriteComputeBuffer(in ComputeBufferHandle input)
		{
			if (WrappersManagerImpl.IsPatched(379))
			{
				return WrappersManagerImpl.GetPatch(379).__Gen_Wrap_156(ref this, ref input);
			}
			CheckResource(in input.handle);
			m_RenderPass.AddResourceWrite(in input.handle);
			m_Resources.IncrementWriteCount(in input.handle);
			return input;
		}

		[IDTag(0)]
		public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(380))
			{
				return WrappersManagerImpl.GetPatch(380).__Gen_Wrap_157(ref this, ref desc);
			}
			ComputeBufferHandle result = m_Resources.CreateComputeBuffer(in desc, m_RenderPass.index);
			m_RenderPass.AddTransientResource(in result.handle);
			return result;
		}

		[IDTag(1)]
		public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferHandle computebuffer)
		{
			if (WrappersManagerImpl.IsPatched(381))
			{
				return WrappersManagerImpl.GetPatch(381).__Gen_Wrap_156(ref this, ref computebuffer);
			}
			ComputeBufferDesc desc = m_Resources.GetComputeBufferResourceDesc(in computebuffer.handle);
			ComputeBufferHandle result = m_Resources.CreateComputeBuffer(in desc, m_RenderPass.index);
			m_RenderPass.AddTransientResource(in result.handle);
			return result;
		}

		public void SetRenderFunc<PassData>(RenderFunc<PassData> renderFunc) where PassData : class, new()
		{
			((RenderGraphPass<PassData>)m_RenderPass).renderFunc = renderFunc;
		}

		public void EnableAsyncCompute(bool value)
		{
			if (WrappersManagerImpl.IsPatched(382))
			{
				WrappersManagerImpl.GetPatch(382).__Gen_Wrap_137(ref this, value);
			}
			else
			{
				m_RenderPass.EnableAsyncCompute(value);
			}
		}

		public void AllowPassCulling(bool value)
		{
			if (WrappersManagerImpl.IsPatched(331))
			{
				WrappersManagerImpl.GetPatch(331).__Gen_Wrap_137(ref this, value);
			}
			else
			{
				m_RenderPass.AllowPassCulling(value);
			}
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(345))
			{
				WrappersManagerImpl.GetPatch(345).__Gen_Wrap_141(ref this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		public void AllowRendererListCulling(bool value)
		{
			if (WrappersManagerImpl.IsPatched(385))
			{
				WrappersManagerImpl.GetPatch(385).__Gen_Wrap_137(ref this, value);
			}
			else
			{
				m_RenderPass.AllowRendererListCulling(value);
			}
		}

		public RendererListHandle DependsOn(in RendererListHandle input)
		{
			if (WrappersManagerImpl.IsPatched(388))
			{
				return WrappersManagerImpl.GetPatch(388).__Gen_Wrap_155(ref this, ref input);
			}
			m_RenderPass.UseRendererList(input);
			return input;
		}

		internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
		{
			m_RenderPass = renderPass;
			m_Resources = resources;
			m_RenderGraph = renderGraph;
			m_Disposed = false;
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(346))
			{
				WrappersManagerImpl.GetPatch(346).__Gen_Wrap_137(ref this, disposing);
			}
			else if (!m_Disposed)
			{
				m_RenderGraph.OnPassAdded(m_RenderPass);
				m_Disposed = true;
			}
		}

		private void CheckResource(in ResourceHandle res, bool dontCheckTransientReadWrite = false)
		{
			if (WrappersManagerImpl.IsPatched(358))
			{
				WrappersManagerImpl.GetPatch(358).__Gen_Wrap_146(ref this, ref res, dontCheckTransientReadWrite);
			}
		}

		internal void GenerateDebugData(bool value)
		{
			if (WrappersManagerImpl.IsPatched(334))
			{
				WrappersManagerImpl.GetPatch(334).__Gen_Wrap_137(ref this, value);
			}
			else
			{
				m_RenderPass.GenerateDebugData(value);
			}
		}
	}
}

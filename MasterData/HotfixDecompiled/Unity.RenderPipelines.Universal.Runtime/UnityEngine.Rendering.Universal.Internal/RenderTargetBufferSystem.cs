namespace UnityEngine.Rendering.Universal.Internal
{
	internal sealed class RenderTargetBufferSystem
	{
		private struct SwapBuffer
		{
			public RTHandle rtMSAA;

			public RTHandle rtResolve;

			public string name;

			public int msaa;
		}

		private SwapBuffer m_A;

		private SwapBuffer m_B;

		private static bool m_AisBackBuffer = true;

		private RenderTextureDescriptor m_Desc;

		private FilterMode m_FilterMode;

		private bool m_AllowMSAA = true;

		private bool m_EnableSwapBuffer = true;

		private ref SwapBuffer backBuffer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(784))
				{
					return ref WrappersManagerImpl.GetPatch(784).__Gen_Wrap_311(this);
				}
				if (!m_EnableSwapBuffer)
				{
					return ref m_A;
				}
				if (!m_AisBackBuffer)
				{
					return ref m_B;
				}
				return ref m_A;
			}
		}

		private ref SwapBuffer frontBuffer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(839))
				{
					return ref WrappersManagerImpl.GetPatch(839).__Gen_Wrap_311(this);
				}
				if (!m_EnableSwapBuffer)
				{
					return ref m_A;
				}
				if (!m_AisBackBuffer)
				{
					return ref m_A;
				}
				return ref m_B;
			}
		}

		public bool HasAllocatedBuffers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2535))
				{
					return WrappersManagerImpl.GetPatch(2535).__Gen_Wrap_0(this);
				}
				if (m_A.rtMSAA == null && m_B.rtMSAA == null && m_A.rtResolve == null)
				{
					return m_B.rtResolve != null;
				}
				return true;
			}
		}

		public RenderTargetBufferSystem(string name)
		{
			m_A.name = name + "A";
			m_B.name = name + "B";
		}

		public RenderTargetBufferSystem(string name, bool enableSwapBuffer)
		{
			m_A.name = name + "A";
			m_B.name = name + "B";
			m_EnableSwapBuffer = enableSwapBuffer;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(764))
			{
				WrappersManagerImpl.GetPatch(764).__Gen_Wrap_1(this);
				return;
			}
			m_A.rtMSAA?.Release();
			m_B.rtMSAA?.Release();
			m_A.rtResolve?.Release();
			m_B.rtResolve?.Release();
		}

		public void ReleaseBuffers()
		{
			if (WrappersManagerImpl.IsPatched(2536))
			{
				WrappersManagerImpl.GetPatch(2536).__Gen_Wrap_1(this);
				return;
			}
			Dispose();
			m_A.rtMSAA = null;
			m_B.rtMSAA = null;
			m_A.rtResolve = null;
			m_B.rtResolve = null;
		}

		public RTHandle PeekBackBuffer()
		{
			if (WrappersManagerImpl.IsPatched(783))
			{
				return WrappersManagerImpl.GetPatch(783).__Gen_Wrap_31(this);
			}
			if (!m_AllowMSAA || backBuffer.msaa <= 1)
			{
				return backBuffer.rtResolve;
			}
			return backBuffer.rtMSAA;
		}

		public RTHandle GetBackBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(785))
			{
				return WrappersManagerImpl.GetPatch(785).__Gen_Wrap_34(this, cmd);
			}
			ReAllocate(cmd);
			return PeekBackBuffer();
		}

		public RTHandle GetFrontBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(838))
			{
				return WrappersManagerImpl.GetPatch(838).__Gen_Wrap_34(this, cmd);
			}
			if (!m_AllowMSAA && frontBuffer.msaa > 1)
			{
				frontBuffer.msaa = 1;
			}
			ReAllocate(cmd);
			if (!m_AllowMSAA || frontBuffer.msaa <= 1)
			{
				return frontBuffer.rtResolve;
			}
			return frontBuffer.rtMSAA;
		}

		public void Swap()
		{
			if (WrappersManagerImpl.IsPatched(835))
			{
				WrappersManagerImpl.GetPatch(835).__Gen_Wrap_1(this);
			}
			else if (m_EnableSwapBuffer)
			{
				m_AisBackBuffer = !m_AisBackBuffer;
			}
		}

		private void ReAllocate(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(786))
			{
				WrappersManagerImpl.GetPatch(786).__Gen_Wrap_38(this, cmd);
				return;
			}
			RenderTextureDescriptor descriptor = m_Desc;
			descriptor.msaaSamples = m_A.msaa;
			if (descriptor.msaaSamples > 1)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_A.rtMSAA, in descriptor, m_FilterMode, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_A.name);
			}
			if (m_EnableSwapBuffer)
			{
				descriptor.msaaSamples = m_B.msaa;
				if (descriptor.msaaSamples > 1)
				{
					RenderingUtils.ReAllocateIfNeeded(ref m_B.rtMSAA, in descriptor, m_FilterMode, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_B.name);
				}
			}
			descriptor.msaaSamples = 1;
			RenderingUtils.ReAllocateIfNeeded(ref m_A.rtResolve, in descriptor, m_FilterMode, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_A.name);
			cmd.SetGlobalTexture(m_A.name, m_A.rtResolve);
			if (m_EnableSwapBuffer)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_B.rtResolve, in descriptor, m_FilterMode, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_B.name);
				cmd.SetGlobalTexture(m_B.name, m_B.rtResolve);
			}
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(2600))
			{
				WrappersManagerImpl.GetPatch(2600).__Gen_Wrap_1(this);
				return;
			}
			m_AisBackBuffer = true;
			m_AllowMSAA = m_A.msaa > 1 || m_B.msaa > 1;
		}

		public void SetCameraSettings(RenderTextureDescriptor desc, FilterMode filterMode)
		{
			if (WrappersManagerImpl.IsPatched(781))
			{
				WrappersManagerImpl.GetPatch(781).__Gen_Wrap_310(this, desc, filterMode);
				return;
			}
			desc.depthBufferBits = 0;
			m_Desc = desc;
			m_FilterMode = filterMode;
			m_A.msaa = m_Desc.msaaSamples;
			m_B.msaa = m_Desc.msaaSamples;
			if (m_Desc.msaaSamples > 1)
			{
				EnableMSAA(enable: true);
			}
		}

		public RTHandle GetBufferA()
		{
			if (WrappersManagerImpl.IsPatched(2603))
			{
				return WrappersManagerImpl.GetPatch(2603).__Gen_Wrap_31(this);
			}
			if (!m_AllowMSAA || m_A.msaa <= 1)
			{
				return m_A.rtResolve;
			}
			return m_A.rtMSAA;
		}

		public void EnableMSAA(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(782))
			{
				WrappersManagerImpl.GetPatch(782).__Gen_Wrap_30(this, enable);
				return;
			}
			m_AllowMSAA = enable;
			if (enable)
			{
				m_A.msaa = m_Desc.msaaSamples;
				m_B.msaa = m_Desc.msaaSamples;
			}
		}
	}
}

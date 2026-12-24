namespace UnityEngine.Rendering.Universal
{
	internal struct PostProcessPasses : IDisposable
	{
		private ColorGradingLutPass m_ColorGradingLutPass;

		private PostProcessPass m_PostProcessPass;

		private PostProcessPass m_FinalPostProcessPass;

		internal RTHandle m_AfterPostProcessColor;

		internal RTHandle m_ColorGradingLut;

		internal RTHandle m_ColorGradingLut_Char;

		private PostProcessData m_RendererPostProcessData;

		private PostProcessData m_CurrentPostProcessData;

		private Material m_BlitMaterial;

		public ColorGradingLutPass colorGradingLutPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(741))
				{
					return WrappersManagerImpl.GetPatch(741).__Gen_Wrap_301(ref this);
				}
				return m_ColorGradingLutPass;
			}
		}

		public PostProcessPass postProcessPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(743))
				{
					return WrappersManagerImpl.GetPatch(743).__Gen_Wrap_303(ref this);
				}
				return m_PostProcessPass;
			}
		}

		public PostProcessPass finalPostProcessPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(745))
				{
					return WrappersManagerImpl.GetPatch(745).__Gen_Wrap_303(ref this);
				}
				return m_FinalPostProcessPass;
			}
		}

		public RTHandle afterPostProcessColor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(747))
				{
					return WrappersManagerImpl.GetPatch(747).__Gen_Wrap_305(ref this);
				}
				return m_AfterPostProcessColor;
			}
		}

		public RTHandle colorGradingLut
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(749))
				{
					return WrappersManagerImpl.GetPatch(749).__Gen_Wrap_305(ref this);
				}
				return m_ColorGradingLut;
			}
		}

		public RTHandle colorGradingLut_Char
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2090))
				{
					return WrappersManagerImpl.GetPatch(2090).__Gen_Wrap_305(ref this);
				}
				return m_ColorGradingLut_Char;
			}
		}

		public bool isCreated
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(803))
				{
					return WrappersManagerImpl.GetPatch(803).__Gen_Wrap_319(ref this);
				}
				return m_CurrentPostProcessData != null;
			}
		}

		public PostProcessPasses(PostProcessData rendererPostProcessData, ref PostProcessParams postProcessParams)
		{
			m_ColorGradingLutPass = null;
			m_ColorGradingLut_Char = null;
			m_PostProcessPass = null;
			m_FinalPostProcessPass = null;
			m_CurrentPostProcessData = null;
			m_AfterPostProcessColor = null;
			m_ColorGradingLut = null;
			m_RendererPostProcessData = rendererPostProcessData;
			m_BlitMaterial = postProcessParams.blitMaterial;
			Recreate(rendererPostProcessData, ref postProcessParams);
		}

		public void Recreate(PostProcessData data, ref PostProcessParams ppParams)
		{
			if (WrappersManagerImpl.IsPatched(2091))
			{
				WrappersManagerImpl.GetPatch(2091).__Gen_Wrap_678(ref this, data, ref ppParams);
				return;
			}
			if ((bool)m_RendererPostProcessData)
			{
				data = m_RendererPostProcessData;
			}
			if (!(data == m_CurrentPostProcessData))
			{
				if (m_CurrentPostProcessData != null)
				{
					m_ColorGradingLutPass?.Cleanup();
					m_PostProcessPass?.Cleanup();
					m_FinalPostProcessPass?.Cleanup();
					m_ColorGradingLutPass = null;
					m_PostProcessPass = null;
					m_FinalPostProcessPass = null;
					m_CurrentPostProcessData = null;
				}
				if (data != null)
				{
					m_ColorGradingLutPass = new ColorGradingLutPass(RenderPassEvent.BeforeRenderingPrePasses, data);
					m_PostProcessPass = new PostProcessPass(RenderPassEvent.BeforeRenderingPostProcessing, data, ref ppParams);
					m_FinalPostProcessPass = new PostProcessPass(RenderPassEvent.AfterRenderingPostProcessing, data, ref ppParams);
					m_CurrentPostProcessData = data;
				}
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(753))
			{
				WrappersManagerImpl.GetPatch(753).__Gen_Wrap_306(ref this);
				return;
			}
			m_ColorGradingLutPass?.Cleanup();
			m_PostProcessPass?.Cleanup();
			m_FinalPostProcessPass?.Cleanup();
			m_AfterPostProcessColor?.Release();
			m_ColorGradingLut?.Release();
		}

		internal void ReleaseRenderTargets()
		{
			if (WrappersManagerImpl.IsPatched(765))
			{
				WrappersManagerImpl.GetPatch(765).__Gen_Wrap_306(ref this);
				return;
			}
			m_AfterPostProcessColor?.Release();
			m_PostProcessPass?.Dispose();
			m_FinalPostProcessPass?.Dispose();
			m_ColorGradingLut?.Release();
		}
	}
}

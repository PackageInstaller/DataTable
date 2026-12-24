namespace UnityEngine.Rendering.Universal
{
	[DisallowMultipleRendererFeature("Screen Space Shadows")]
	[Tooltip("Screen Space Shadows")]
	internal class ScreenSpaceShadows : ScriptableRendererFeature
	{
		private class ScreenSpaceShadowsPass : ScriptableRenderPass
		{
			private static string m_ProfilerTag = "ScreenSpaceShadows";

			private static ProfilingSampler m_ProfilingSampler = new ProfilingSampler(m_ProfilerTag);

			private Material m_Material;

			private ScreenSpaceShadowsSettings m_CurrentSettings;

			private RTHandle m_RenderTarget;

			internal ScreenSpaceShadowsPass()
			{
				m_CurrentSettings = new ScreenSpaceShadowsSettings();
			}

			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(2178))
				{
					WrappersManagerImpl.GetPatch(2178).__Gen_Wrap_1(this);
				}
				else
				{
					m_RenderTarget?.Release();
				}
			}

			internal bool Setup(ScreenSpaceShadowsSettings featureSettings, Material material)
			{
				if (WrappersManagerImpl.IsPatched(2176))
				{
					return WrappersManagerImpl.GetPatch(2176).__Gen_Wrap_128(this, featureSettings, material);
				}
				m_CurrentSettings = featureSettings;
				m_Material = material;
				ConfigureInput(ScriptableRenderPassInput.Depth);
				return m_Material != null;
			}

			public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(2179))
				{
					WrappersManagerImpl.GetPatch(2179).__Gen_Wrap_29(this, cmd, ref renderingData);
					return;
				}
				RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
				descriptor.depthBufferBits = 0;
				descriptor.msaaSamples = 1;
				descriptor.graphicsFormat = (RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.R8_UNorm, FormatUsage.Blend) ? GraphicsFormat.R8_UNorm : GraphicsFormat.B8G8R8A8_UNorm);
				RenderingUtils.ReAllocateIfNeeded(ref m_RenderTarget, in descriptor, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_ScreenSpaceShadowmapTexture");
				cmd.SetGlobalTexture(m_RenderTarget.name, m_RenderTarget.nameID);
				ConfigureTarget(m_RenderTarget);
				ConfigureClear(ClearFlag.None, Color.white);
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(2180))
				{
					WrappersManagerImpl.GetPatch(2180).__Gen_Wrap_33(this, context, ref renderingData);
					return;
				}
				if (m_Material == null)
				{
					Debug.LogErrorFormat("{0}.Execute(): Missing material. ScreenSpaceShadows pass will not execute. Check for missing reference in the renderer resources.", GetType().Name);
					return;
				}
				CommandBuffer commandBuffer = renderingData.commandBuffer;
				using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
				{
					Blitter.BlitCameraTexture(commandBuffer, m_RenderTarget, m_RenderTarget, m_Material, 0);
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", state: false);
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_CASCADE", state: false);
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_SCREEN", state: true);
				}
			}

			public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
			{
				base.OnCameraSetup(P0, ref P1);
			}
		}

		private class ScreenSpaceShadowsPostPass : ScriptableRenderPass
		{
			private static string m_ProfilerTag = "ScreenSpaceShadows Post";

			private static ProfilingSampler m_ProfilingSampler = new ProfilingSampler(m_ProfilerTag);

			private static readonly RTHandle k_CurrentActive = RTHandles.Alloc(BuiltinRenderTextureType.CurrentActive);

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
				if (WrappersManagerImpl.IsPatched(2181))
				{
					WrappersManagerImpl.GetPatch(2181).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
				}
				else
				{
					ConfigureTarget(k_CurrentActive);
				}
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (WrappersManagerImpl.IsPatched(2182))
				{
					WrappersManagerImpl.GetPatch(2182).__Gen_Wrap_33(this, context, ref renderingData);
					return;
				}
				CommandBuffer commandBuffer = renderingData.commandBuffer;
				using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
				{
					int mainLightShadowCascadesCount = renderingData.shadowData.mainLightShadowCascadesCount;
					bool supportsMainLightShadows = renderingData.shadowData.supportsMainLightShadows;
					bool state = supportsMainLightShadows && mainLightShadowCascadesCount == 1;
					bool state2 = supportsMainLightShadows && mainLightShadowCascadesCount > 1;
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_SCREEN", state: false);
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", state);
					CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_CASCADE", state2);
				}
			}

			public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
			{
				base.Configure(P0, P1);
			}
		}

		[HideInInspector]
		[SerializeField]
		private Shader m_Shader;

		[SerializeField]
		private ScreenSpaceShadowsSettings m_Settings = new ScreenSpaceShadowsSettings();

		private Material m_Material;

		private ScreenSpaceShadowsPass m_SSShadowsPass;

		private ScreenSpaceShadowsPostPass m_SSShadowsPostPass;

		private const string k_ShaderName = "Hidden/Universal Render Pipeline/ScreenSpaceShadows";

		public override void Create()
		{
			if (WrappersManagerImpl.IsPatched(2173))
			{
				WrappersManagerImpl.GetPatch(2173).__Gen_Wrap_1(this);
				return;
			}
			if (m_SSShadowsPass == null)
			{
				m_SSShadowsPass = new ScreenSpaceShadowsPass();
			}
			if (m_SSShadowsPostPass == null)
			{
				m_SSShadowsPostPass = new ScreenSpaceShadowsPostPass();
			}
			LoadMaterial();
			m_SSShadowsPass.renderPassEvent = RenderPassEvent.AfterRenderingGbuffer;
			m_SSShadowsPostPass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2175))
			{
				WrappersManagerImpl.GetPatch(2175).__Gen_Wrap_29(this, renderer, ref renderingData);
			}
			else if (!LoadMaterial())
			{
				Debug.LogErrorFormat("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added. Check for missing reference in the renderer resources.", GetType().Name, name);
			}
			else if (renderingData.shadowData.supportsMainLightShadows && renderingData.lightData.mainLightIndex != -1 && m_SSShadowsPass.Setup(m_Settings, m_Material))
			{
				bool flag = renderer is UniversalRenderer && ((UniversalRenderer)renderer).renderingModeRequested == RenderingMode.Deferred;
				m_SSShadowsPass.renderPassEvent = (flag ? RenderPassEvent.AfterRenderingGbuffer : RenderPassEvent.AfterRenderingPrePasses);
				renderer.EnqueuePass(m_SSShadowsPass);
				renderer.EnqueuePass(m_SSShadowsPostPass);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(2177))
			{
				WrappersManagerImpl.GetPatch(2177).__Gen_Wrap_30(this, disposing);
				return;
			}
			m_SSShadowsPass?.Dispose();
			m_SSShadowsPass = null;
			CoreUtils.Destroy(m_Material);
		}

		private bool LoadMaterial()
		{
			if (WrappersManagerImpl.IsPatched(2174))
			{
				return WrappersManagerImpl.GetPatch(2174).__Gen_Wrap_0(this);
			}
			if (m_Material != null)
			{
				return true;
			}
			if (m_Shader == null)
			{
				m_Shader = Shader.Find("Hidden/Universal Render Pipeline/ScreenSpaceShadows");
				if (m_Shader == null)
				{
					return false;
				}
			}
			m_Material = CoreUtils.CreateEngineMaterial(m_Shader);
			return m_Material != null;
		}

		public void <>iFixBaseProxy_Dispose(bool P0)
		{
			base.Dispose(P0);
		}
	}
}

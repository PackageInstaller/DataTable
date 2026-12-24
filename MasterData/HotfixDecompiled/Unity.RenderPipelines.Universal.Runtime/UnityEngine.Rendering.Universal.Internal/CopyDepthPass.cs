namespace UnityEngine.Rendering.Universal.Internal
{
	public class CopyDepthPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle source;

			internal TextureHandle destination;

			internal CommandBuffer cmd;

			internal CameraData cameraData;

			internal Material copyDepthMaterial;

			internal int msaaSamples;

			internal bool copyResolvedDepth;

			internal bool copyToDepth;
		}

		private Material m_CopyDepthMaterial;

		internal bool m_CopyResolvedDepth;

		internal bool m_ShouldClear;

		private PassData m_PassData;

		private RTHandle source { get; set; }

		private RTHandle destination { get; set; }

		internal int MssaSamples { get; set; }

		internal bool CopyToDepth { get; set; }

		public CopyDepthPass(RenderPassEvent evt, Material copyDepthMaterial, bool shouldClear = false, bool copyToDepth = false, bool copyResolvedDepth = false)
		{
			profilingSampler = new ProfilingSampler("CopyDepthPass");
			m_PassData = new PassData();
			CopyToDepth = copyToDepth;
			m_CopyDepthMaterial = copyDepthMaterial;
			renderPassEvent = evt;
			m_CopyResolvedDepth = copyResolvedDepth;
			m_ShouldClear = shouldClear;
		}

		public void Setup(RTHandle source, RTHandle destination)
		{
			if (WrappersManagerImpl.IsPatched(2152))
			{
				WrappersManagerImpl.GetPatch(2152).__Gen_Wrap_125(this, source, destination);
				return;
			}
			this.source = source;
			this.destination = destination;
			MssaSamples = -1;
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2938))
			{
				WrappersManagerImpl.GetPatch(2938).__Gen_Wrap_29(this, cmd, ref renderingData);
				return;
			}
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			bool flag = (bool)destination.rt && destination.rt.graphicsFormat == GraphicsFormat.None;
			cameraTargetDescriptor.graphicsFormat = (flag ? GraphicsFormat.D32_SFloat_S8_UInt : GraphicsFormat.R32_SFloat);
			cameraTargetDescriptor.msaaSamples = 1;
			ConfigureTarget(destination);
			if (m_ShouldClear)
			{
				ConfigureClear(ClearFlag.All, Color.black);
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2940))
			{
				WrappersManagerImpl.GetPatch(2940).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_PassData.copyDepthMaterial = m_CopyDepthMaterial;
			m_PassData.msaaSamples = MssaSamples;
			m_PassData.copyResolvedDepth = m_CopyResolvedDepth;
			m_PassData.copyToDepth = CopyToDepth || !RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.R32_SFloat, FormatUsage.Render);
			renderingData.commandBuffer.SetGlobalTexture("_CameraDepthAttachment", source.nameID);
			ExecutePass(context, m_PassData, ref renderingData.commandBuffer, ref renderingData.cameraData, source, destination);
		}

		private static void ExecutePass(ScriptableRenderContext context, PassData passData, ref CommandBuffer cmd, ref CameraData cameraData, RTHandle source, RTHandle destination)
		{
			if (WrappersManagerImpl.IsPatched(2669))
			{
				WrappersManagerImpl.GetPatch(2669).__Gen_Wrap_854(context, passData, ref cmd, ref cameraData, source, destination);
				return;
			}
			Material copyDepthMaterial = passData.copyDepthMaterial;
			int msaaSamples = passData.msaaSamples;
			bool copyResolvedDepth = passData.copyResolvedDepth;
			bool copyToDepth = passData.copyToDepth;
			if (copyDepthMaterial == null)
			{
				Debug.LogErrorFormat("Missing {0}. Copy Depth render pass will not execute. Check for missing reference in the renderer resources.", copyDepthMaterial);
				return;
			}
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.CopyDepth)))
			{
				int num = 0;
				if (msaaSamples == -1)
				{
					RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
					num = cameraTargetDescriptor.msaaSamples;
				}
				else
				{
					num = msaaSamples;
				}
				if ((SystemInfo.supportsMultisampledTextures == 0) | copyResolvedDepth)
				{
					num = 1;
				}
				switch (num)
				{
				case 8:
					cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
					cmd.EnableShaderKeyword("_DEPTH_MSAA_8");
					break;
				case 4:
					cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
					cmd.EnableShaderKeyword("_DEPTH_MSAA_4");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
					break;
				case 2:
					cmd.EnableShaderKeyword("_DEPTH_MSAA_2");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
					break;
				default:
					cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
					break;
				}
				if (copyToDepth || destination.rt.graphicsFormat == GraphicsFormat.None)
				{
					cmd.EnableShaderKeyword("_OUTPUT_DEPTH");
				}
				else
				{
					cmd.DisableShaderKeyword("_OUTPUT_DEPTH");
				}
				Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
				bool num2 = cameraData.cameraType == CameraType.Game && destination.nameID == BuiltinRenderTextureType.CameraTarget;
				Vector4 scaleBias = ((cameraData.IsHandleYFlipped(source) != cameraData.IsHandleYFlipped(destination)) ? new Vector4(vector.x, 0f - vector.y, 0f, vector.y) : new Vector4(vector.x, vector.y, 0f, 0f));
				if (num2)
				{
					cmd.SetViewport(cameraData.pixelRect);
				}
				else
				{
					cmd.SetViewport(new Rect(0f, 0f, cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height));
				}
				Blitter.BlitTexture(cmd, source, scaleBias, copyDepthMaterial, 0);
			}
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2942))
			{
				WrappersManagerImpl.GetPatch(2942).__Gen_Wrap_38(this, cmd);
				return;
			}
			if (cmd == null)
			{
				throw new ArgumentNullException("cmd");
			}
			destination = ScriptableRenderPass.k_CameraTarget;
		}

		internal void Render(RenderGraph renderGraph, out TextureHandle destination, in TextureHandle source, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2664))
			{
				WrappersManagerImpl.GetPatch(2664).__Gen_Wrap_856(this, renderGraph, out destination, ref source, ref renderingData);
				return;
			}
			MssaSamples = -1;
			PassData passData;
			using (RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Setup Global Depth", out passData, profilingSampler))
			{
				passData.source = renderGraphBuilder.ReadTexture(in source);
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
				{
					context.cmd.SetGlobalTexture("_CameraDepthAttachment", data.source);
				});
			}
			PassData passData2;
			using (RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Copy Depth", out passData2, profilingSampler))
			{
				RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.graphicsFormat = GraphicsFormat.R32_SFloat;
				cameraTargetDescriptor.depthStencilFormat = GraphicsFormat.None;
				cameraTargetDescriptor.depthBufferBits = 0;
				cameraTargetDescriptor.msaaSamples = 1;
				destination = UniversalRenderer.CreateRenderGraphTexture(renderGraph, cameraTargetDescriptor, "_CameraDepthTexture", clear: true);
				passData2.copyDepthMaterial = m_CopyDepthMaterial;
				passData2.msaaSamples = MssaSamples;
				passData2.cameraData = renderingData.cameraData;
				passData2.cmd = renderingData.commandBuffer;
				passData2.copyResolvedDepth = m_CopyResolvedDepth;
				passData2.copyToDepth = CopyToDepth;
				passData2.source = renderGraphBuilder2.ReadTexture(in source);
				passData2.destination = renderGraphBuilder2.UseColorBuffer(in destination, 0);
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.SetRenderFunc((PassData data, RenderGraphContext context) =>
				{
					ExecutePass(context.renderContext, data, ref data.cmd, ref data.cameraData, data.source, data.destination);
				});
			}
			PassData passData3;
			using RenderGraphBuilder renderGraphBuilder3 = renderGraph.AddRenderPass<PassData>("Setup Global Copy Depth", out passData3, profilingSampler);
			passData3.cmd = renderingData.commandBuffer;
			passData3.destination = renderGraphBuilder3.UseColorBuffer(in destination, 0);
			renderGraphBuilder3.AllowPassCulling(value: false);
			renderGraphBuilder3.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				data.cmd.SetGlobalTexture("_CameraDepthTexture", data.destination);
			});
		}

		public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
		{
			base.OnCameraSetup(P0, ref P1);
		}

		public void <>iFixBaseProxy_OnCameraCleanup(CommandBuffer P0)
		{
			base.OnCameraCleanup(P0);
		}
	}
}

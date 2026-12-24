namespace UnityEngine.Rendering.Universal.Internal
{
	public class FinalBlitPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal Material blitMaterial;

			internal TextureHandle source;

			internal TextureHandle destination;

			internal int sourceID;

			internal Vector4 hdrOutputLuminanceParams;

			internal RenderingData renderingData;
		}

		private RTHandle m_Source;

		private Material m_BlitMaterial;

		private Material m_BlitHDRMaterial;

		private bool FIXINGGAMMA_ENABLE;

		public FinalBlitPass(RenderPassEvent evt, Material blitMaterial, Material blitHDRMaterial)
		{
			profilingSampler = new ProfilingSampler("FinalBlitPass");
			useNativeRenderPass = false;
			m_BlitMaterial = blitMaterial;
			m_BlitHDRMaterial = blitHDRMaterial;
			renderPassEvent = evt;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(758))
			{
				WrappersManagerImpl.GetPatch(758).__Gen_Wrap_1(this);
			}
		}

		[IDTag(1)]
		[Obsolete("Use RTHandles for colorHandle")]
		public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorHandle, bool FIXINGGAMMA_ENABLE)
		{
			if (WrappersManagerImpl.IsPatched(2958))
			{
				WrappersManagerImpl.GetPatch(2958).__Gen_Wrap_927(this, baseDescriptor, colorHandle, FIXINGGAMMA_ENABLE);
				return;
			}
			if (m_Source?.nameID != colorHandle.Identifier())
			{
				m_Source = RTHandles.Alloc(colorHandle.Identifier());
			}
			this.FIXINGGAMMA_ENABLE = FIXINGGAMMA_ENABLE;
		}

		[IDTag(0)]
		public void Setup(RenderTextureDescriptor baseDescriptor, RTHandle colorHandle, bool FIXINGGAMMA_ENABLE)
		{
			if (WrappersManagerImpl.IsPatched(832))
			{
				WrappersManagerImpl.GetPatch(832).__Gen_Wrap_333(this, baseDescriptor, colorHandle, FIXINGGAMMA_ENABLE);
				return;
			}
			m_Source = colorHandle;
			this.FIXINGGAMMA_ENABLE = FIXINGGAMMA_ENABLE;
		}

		private static void SetupHDROutput(ColorGamut hdrDisplayColorGamut, Material material, HDROutputUtils.Operation hdrOperation, Vector4 hdrOutputParameters)
		{
			if (WrappersManagerImpl.IsPatched(2710))
			{
				WrappersManagerImpl.GetPatch(2710).__Gen_Wrap_869(hdrDisplayColorGamut, material, hdrOperation, hdrOutputParameters);
				return;
			}
			material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, hdrOutputParameters);
			HDROutputUtils.ConfigureHDROutput(material, hdrDisplayColorGamut, hdrOperation);
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2959))
			{
				WrappersManagerImpl.GetPatch(2959).__Gen_Wrap_29(this, cmd, ref renderingData);
				return;
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			if (activeDebugHandler != null && activeDebugHandler.WriteToDebugScreenTexture(ref cameraData))
			{
				ConfigureTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2960))
			{
				WrappersManagerImpl.GetPatch(2960).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			bool isHDROutputActive = renderingData.cameraData.isHDROutputActive;
			Material material = (isHDROutputActive ? m_BlitHDRMaterial : m_BlitMaterial);
			if (material == null)
			{
				Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", material, GetType().Name);
				return;
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			RenderTargetIdentifier cameraTargetIdentifier = RenderingUtils.GetCameraTargetIdentifier(ref renderingData);
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			bool flag = activeDebugHandler?.WriteToDebugScreenTexture(ref cameraData) ?? false;
			RTHandleStaticHelpers.SetRTHandleStaticWrapper(cameraTargetIdentifier);
			RTHandle s_RTHandleWrapper = RTHandleStaticHelpers.s_RTHandleWrapper;
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (m_Source == cameraData.renderer.GetCameraColorFrontBuffer(commandBuffer))
			{
				m_Source = renderingData.cameraData.renderer.cameraColorTargetHandle;
			}
			m_Source = renderingData.cameraData.renderer.cameraColorTargetHandle;
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.FinalBlit)))
			{
				material.enabledKeywords = null;
				CoreUtils.SetKeyword(commandBuffer, "_LINEAR_TO_SRGB_CONVERSION", cameraData.requireSrgbConversion);
				if (isHDROutputActive)
				{
					Tonemapping component = VolumeManager.instance.stack.GetComponent<Tonemapping>();
					UniversalRenderPipeline.GetHDROutputLuminanceParameters(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, component, out var hdrOutputParameters);
					HDROutputUtils.Operation operation = HDROutputUtils.Operation.None;
					if (activeDebugHandler == null || !activeDebugHandler.HDRDebugViewIsActive(ref cameraData))
					{
						operation |= HDROutputUtils.Operation.ColorEncoding;
					}
					if (!cameraData.postProcessEnabled)
					{
						operation |= HDROutputUtils.Operation.ColorConversion;
					}
					SetupHDROutput(cameraData.hdrDisplayColorGamut, material, operation, hdrOutputParameters);
				}
				if (flag)
				{
					RenderTexture rt = m_Source.rt;
					int pass = (((object)rt != null && rt.filterMode == FilterMode.Bilinear) ? 1 : 0);
					Vector2 vector = (m_Source.useScaling ? new Vector2(m_Source.rtHandleProperties.rtHandleScale.x, m_Source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
					Blitter.BlitTexture(commandBuffer, m_Source, vector, material, pass);
					cameraData.renderer.ConfigureCameraTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
				}
				else
				{
					ExecutePass(ref renderingData, material, s_RTHandleWrapper, m_Source, FIXINGGAMMA_ENABLE);
					cameraData.renderer.ConfigureCameraTarget(s_RTHandleWrapper, s_RTHandleWrapper);
				}
			}
		}

		private static void ExecutePass(ref RenderingData renderingData, Material blitMaterial, RTHandle cameraTarget, RTHandle source, bool FIXINGGAMMA_ENABLE)
		{
			if (WrappersManagerImpl.IsPatched(2711))
			{
				WrappersManagerImpl.GetPatch(2711).__Gen_Wrap_870(ref renderingData, blitMaterial, cameraTarget, source, FIXINGGAMMA_ENABLE);
				return;
			}
			CameraData cameraData = renderingData.cameraData;
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			RenderBufferLoadAction renderBufferLoadAction = RenderBufferLoadAction.DontCare;
			if (!cameraData.isSceneViewCamera && !cameraData.isDefaultViewport)
			{
				renderBufferLoadAction = RenderBufferLoadAction.Load;
			}
			if ((renderingData.cameraData.renderType == CameraRenderType.Overlay) & FIXINGGAMMA_ENABLE)
			{
				commandBuffer.EnableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
			}
			RenderBufferLoadAction loadAction = renderBufferLoadAction;
			RenderTexture rt = source.rt;
			RenderingUtils.FinalBlit(commandBuffer, ref cameraData, source, cameraTarget, loadAction, RenderBufferStoreAction.Store, blitMaterial, ((object)rt != null && rt.filterMode == FilterMode.Bilinear) ? 1 : 0);
			if ((renderingData.cameraData.renderType == CameraRenderType.Overlay) & FIXINGGAMMA_ENABLE)
			{
				commandBuffer.DisableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
			}
		}

		internal void Render(RenderGraph renderGraph, ref RenderingData renderingData, TextureHandle src, TextureHandle dest, TextureHandle overlayUITexture)
		{
			if (WrappersManagerImpl.IsPatched(2706))
			{
				WrappersManagerImpl.GetPatch(2706).__Gen_Wrap_872(this, renderGraph, ref renderingData, src, dest, overlayUITexture);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Final Blit", out passData, profilingSampler);
			bool isHDROutputActive = renderingData.cameraData.isHDROutputActive;
			passData.blitMaterial = (isHDROutputActive ? m_BlitHDRMaterial : m_BlitMaterial);
			passData.source = src;
			passData.destination = dest;
			passData.renderingData = renderingData;
			passData.sourceID = ShaderPropertyId.sourceTex;
			renderGraphBuilder.UseColorBuffer(in passData.destination, 0);
			renderGraphBuilder.ReadTexture(in passData.source);
			if (isHDROutputActive && overlayUITexture.IsValid())
			{
				Tonemapping component = VolumeManager.instance.stack.GetComponent<Tonemapping>();
				ref CameraData cameraData = ref renderingData.cameraData;
				UniversalRenderPipeline.GetHDROutputLuminanceParameters(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, component, out passData.hdrOutputLuminanceParams);
				renderGraphBuilder.ReadTexture(in overlayUITexture);
			}
			else
			{
				passData.hdrOutputLuminanceParams = new Vector4(-1f, -1f, -1f, -1f);
			}
			CoreUtils.SetKeyword(renderingData.commandBuffer, "_LINEAR_TO_SRGB_CONVERSION", renderingData.cameraData.requireSrgbConversion);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				data.blitMaterial.SetTexture(data.sourceID, data.source);
				if (data.hdrOutputLuminanceParams.w >= 0f)
				{
					HDROutputUtils.Operation operation = HDROutputUtils.Operation.ColorEncoding;
					if (!data.renderingData.cameraData.postProcessEnabled)
					{
						operation |= HDROutputUtils.Operation.ColorConversion;
					}
					SetupHDROutput(data.renderingData.cameraData.hdrDisplayColorGamut, data.blitMaterial, operation, data.hdrOutputLuminanceParams);
				}
				ExecutePass(ref data.renderingData, data.blitMaterial, data.destination, data.source, FIXINGGAMMA_ENABLE: false);
			});
		}

		public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
		{
			base.OnCameraSetup(P0, ref P1);
		}
	}
}

namespace UnityEngine.Rendering.Universal
{
	internal sealed class MotionVectorRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle motionVectorColor;

			internal TextureHandle motionVectorDepth;

			internal TextureHandle cameraDepth;

			internal RenderingData renderingData;

			internal Material cameraMaterial;

			internal Material objectMaterial;
		}

		private const string kPreviousViewProjectionNoJitter = "_PrevViewProjMatrix";

		private const string kViewProjectionNoJitter = "_NonJitteredViewProjMatrix";

		internal const GraphicsFormat k_TargetFormat = GraphicsFormat.R16G16_SFloat;

		private static readonly string[] s_ShaderTags = new string[1] { "MotionVectors" };

		private static readonly ShaderTagId s_OutlineTag = new ShaderTagId("Outline");

		private static readonly int s_OutlineMotionVectors = Shader.PropertyToID("_CharacterOutlineMotionVectors");

		private static readonly ProfilingSampler s_OutlineSampler = new ProfilingSampler("CharacterOutlineMotionVectors");

		private RTHandle m_Color;

		private RTHandle m_Depth;

		private Camera m_RenderedCamera;

		private readonly Material m_CameraMaterial;

		private readonly Material m_ObjectMaterial;

		private PassData m_PassData;

		public RTHandle GetMVColorRT()
		{
			if (WrappersManagerImpl.IsPatched(1920))
			{
				return WrappersManagerImpl.GetPatch(1920).__Gen_Wrap_31(this);
			}
			return m_Color;
		}

		internal MotionVectorRenderPass(Material cameraMaterial, Material objectMaterial)
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
			m_CameraMaterial = cameraMaterial;
			m_ObjectMaterial = objectMaterial;
			m_PassData = new PassData();
			profilingSampler = ProfilingSampler.Get(URPProfileId.MotionVectors);
			ConfigureInput(ScriptableRenderPassInput.Depth);
		}

		internal void ResetRenderedCamera()
		{
			if (WrappersManagerImpl.IsPatched(1921))
			{
				WrappersManagerImpl.GetPatch(1921).__Gen_Wrap_1(this);
			}
			else
			{
				m_RenderedCamera = null;
			}
		}

		internal bool HasRenderedCamera(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1922))
			{
				return WrappersManagerImpl.GetPatch(1922).__Gen_Wrap_129(this, camera);
			}
			return m_RenderedCamera == camera;
		}

		internal void Setup(RTHandle color, RTHandle depth)
		{
			if (WrappersManagerImpl.IsPatched(1923))
			{
				WrappersManagerImpl.GetPatch(1923).__Gen_Wrap_125(this, color, depth);
				return;
			}
			m_Color = color;
			m_Depth = depth;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			if (WrappersManagerImpl.IsPatched(1924))
			{
				WrappersManagerImpl.GetPatch(1924).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
				return;
			}
			cmd.SetGlobalTexture(m_Color.name, m_Color.nameID);
			cmd.SetGlobalTexture(m_Depth.name, m_Depth.nameID);
			ConfigureTarget(m_Color, m_Depth);
			ConfigureClear(ClearFlag.Color | ClearFlag.Depth, Color.black);
			ConfigureDepthStoreAction(RenderBufferStoreAction.DontCare);
		}

		private static bool ExecutePass(ScriptableRenderContext context, PassData passData, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1925))
			{
				return WrappersManagerImpl.GetPatch(1925).__Gen_Wrap_615(context, passData, ref renderingData);
			}
			Material cameraMaterial = passData.cameraMaterial;
			Material objectMaterial = passData.objectMaterial;
			if (cameraMaterial == null || objectMaterial == null)
			{
				return false;
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			Camera camera = cameraData.camera;
			MotionVectorsPersistentData motionVectorsPersistentData = null;
			if (camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				motionVectorsPersistentData = component.motionVectorsPersistentData;
			}
			if (motionVectorsPersistentData == null)
			{
				return false;
			}
			if (camera.cameraType == CameraType.Preview)
			{
				return false;
			}
			bool flag = cameraData.IsSGSR2TemporalActive();
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.MotionVectors)))
			{
				int xRMultiPassId = motionVectorsPersistentData.GetXRMultiPassId(ref cameraData);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				commandBuffer.SetGlobalMatrix("_PrevViewProjMatrix", motionVectorsPersistentData.previousViewProjectionStereo[xRMultiPassId]);
				commandBuffer.SetGlobalMatrix("_NonJitteredViewProjMatrix", motionVectorsPersistentData.viewProjectionStereo[xRMultiPassId]);
				camera.depthTextureMode |= DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
				DrawCameraMotionVectors(context, commandBuffer, ref renderingData, camera, cameraMaterial);
				if (flag)
				{
					DrawOutlineMotionVectors(context, commandBuffer, ref renderingData);
				}
				DrawObjectMotionVectors(context, ref renderingData, camera, objectMaterial, commandBuffer);
			}
			return true;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1933))
			{
				WrappersManagerImpl.GetPatch(1933).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_PassData.cameraMaterial = m_CameraMaterial;
			m_PassData.objectMaterial = m_ObjectMaterial;
			m_RenderedCamera = (ExecutePass(context, m_PassData, ref renderingData) ? renderingData.cameraData.camera : null);
		}

		private static void DrawOutlineMotionVectors(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1930))
			{
				WrappersManagerImpl.GetPatch(1930).__Gen_Wrap_612(context, cmd, ref renderingData);
				return;
			}
			using (new ProfilingScope(cmd, s_OutlineSampler))
			{
				cmd.SetGlobalFloat(s_OutlineMotionVectors, 1f);
				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				try
				{
					DrawingSettings drawingSettings = new DrawingSettings(s_OutlineTag, new SortingSettings(renderingData.cameraData.camera)
					{
						criteria = SortingCriteria.CommonTransparent
					});
					drawingSettings.perObjectData = PerObjectData.MotionVectors;
					drawingSettings.enableDynamicBatching = false;
					drawingSettings.enableInstancing = false;
					DrawingSettings drawingSettings2 = drawingSettings;
					FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.opaque, renderingData.cameraData.camera.cullingMask);
					BlendState defaultValue = BlendState.defaultValue;
					defaultValue.blendState0 = new RenderTargetBlendState(ColorWriteMask.Green | ColorWriteMask.Red);
					RenderStateBlock renderStateBlock = new RenderStateBlock(RenderStateMask.Blend | RenderStateMask.Depth | RenderStateMask.Stencil);
					renderStateBlock.depthState = new DepthState(writeEnabled: true, CompareFunction.LessEqual);
					renderStateBlock.blendState = defaultValue;
					renderStateBlock.stencilState = new StencilState(enabled: false);
					RenderStateBlock stateBlock = renderStateBlock;
					context.DrawRenderers(renderingData.cullResults, ref drawingSettings2, ref filteringSettings, ref stateBlock);
				}
				finally
				{
					cmd.SetGlobalFloat(s_OutlineMotionVectors, 0f);
					context.ExecuteCommandBuffer(cmd);
					cmd.Clear();
				}
			}
		}

		private static DrawingSettings GetDrawingSettings(ref RenderingData renderingData, Material objectMaterial)
		{
			if (WrappersManagerImpl.IsPatched(1932))
			{
				return WrappersManagerImpl.GetPatch(1932).__Gen_Wrap_613(ref renderingData, objectMaterial);
			}
			Camera camera = renderingData.cameraData.camera;
			SortingSettings sortingSettings = new SortingSettings(camera);
			sortingSettings.criteria = SortingCriteria.CommonOpaque;
			SortingSettings sortingSettings2 = sortingSettings;
			DrawingSettings drawingSettings = new DrawingSettings(ShaderTagId.none, sortingSettings2);
			drawingSettings.perObjectData = PerObjectData.MotionVectors;
			drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
			drawingSettings.enableInstancing = true;
			DrawingSettings result = drawingSettings;
			for (int i = 0; i < s_ShaderTags.Length; i++)
			{
				result.SetShaderPassName(i, new ShaderTagId(s_ShaderTags[i]));
			}
			result.fallbackMaterial = objectMaterial;
			return result;
		}

		private static void DrawCameraMotionVectors(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, Camera camera, Material cameraMaterial)
		{
			if (WrappersManagerImpl.IsPatched(1929))
			{
				WrappersManagerImpl.GetPatch(1929).__Gen_Wrap_611(context, cmd, ref renderingData, camera, cameraMaterial);
				return;
			}
			cmd.DrawProcedural(Matrix4x4.identity, cameraMaterial, 0, MeshTopology.Triangles, 3, 1);
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
		}

		private static void DrawObjectMotionVectors(ScriptableRenderContext context, ref RenderingData renderingData, Camera camera, Material objectMaterial, CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1931))
			{
				WrappersManagerImpl.GetPatch(1931).__Gen_Wrap_614(context, ref renderingData, camera, objectMaterial, cmd);
				return;
			}
			DrawingSettings drawingSettings = GetDrawingSettings(ref renderingData, objectMaterial);
			FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.opaque, camera.cullingMask);
			RenderStateBlock stateBlock = new RenderStateBlock(RenderStateMask.Nothing);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings, ref stateBlock);
		}

		internal void Render(RenderGraph renderGraph, ref TextureHandle cameraDepthTexture, in TextureHandle motionVectorColor, in TextureHandle motionVectorDepth, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1934))
			{
				WrappersManagerImpl.GetPatch(1934).__Gen_Wrap_617(this, renderGraph, ref cameraDepthTexture, ref motionVectorColor, ref motionVectorDepth, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Motion Vector Pass", out passData, profilingSampler);
			renderGraphBuilder.AllowPassCulling(value: false);
			passData.motionVectorColor = renderGraphBuilder.UseColorBuffer(in motionVectorColor, 0);
			passData.motionVectorDepth = renderGraphBuilder.UseDepthBuffer(in motionVectorDepth, DepthAccess.Write);
			passData.cameraDepth = renderGraphBuilder.ReadTexture(in cameraDepthTexture);
			passData.renderingData = renderingData;
			passData.cameraMaterial = m_CameraMaterial;
			passData.objectMaterial = m_ObjectMaterial;
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				ExecutePass(context.renderContext, data, ref data.renderingData);
				data.renderingData.commandBuffer.SetGlobalTexture("_MotionVectorTexture", data.motionVectorColor);
			});
		}

		public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
		{
			base.Configure(P0, P1);
		}
	}
}

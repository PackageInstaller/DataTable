namespace DebugView
{
	public class OverdrawPass : DebugViewRenderPass
	{
		public OverdrawPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, bool isOpaque)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("UniversalForward"));
			tagIdList.Add(new ShaderTagId("LightweightForward"));
			tagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
			tagIdList.Add(new ShaderTagId("Character"));
			tagIdList.Add(new ShaderTagId("CharacterTransparent"));
			tagIdList.Add(new ShaderTagId("HairTrans"));
			tagIdList.Add(new ShaderTagId("Outline"));
			tagIdList.Add(new ShaderTagId("Outline_Red"));
			tagIdList.Add(new ShaderTagId("Outline_Blue"));
			tagIdList.Add(new ShaderTagId("EffectDefault"));
			tagIdList.Add(new ShaderTagId("EffectDefaultFront"));
			tagIdList.Add(new ShaderTagId("AuraOutline"));
			filteringSettings = new FilteringSettings(renderQueueRange, LayerMask.NameToLayer("Everything"));
			material = CoreUtils.CreateEngineMaterial(shader);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			using (new ProfilingScope(commandBuffer, sampler))
			{
				Camera camera = renderingData.cameraData.camera;
				if (isOpaque && (renderingData.cameraData.isSceneViewCamera || (camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) && component.renderType == CameraRenderType.Base)))
				{
					commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, Color.black);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				SortingCriteria sortingCriteria = (isOpaque ? renderingData.cameraData.defaultOpaqueSortFlags : SortingCriteria.CommonTransparent);
				DrawingSettings drawingSettings = CreateDrawingSettings(tagIdList, ref renderingData, sortingCriteria);
				drawingSettings.overrideMaterial = material;
				drawingSettings.overrideMaterialPassIndex = ((!isOpaque) ? 1 : 0);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}
}

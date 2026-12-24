namespace DebugView
{
	public class MeshInfoPass : DebugViewRenderPass
	{
		private int albedoID = Shader.PropertyToID("_BaseMap");

		private int albedoSTID = Shader.PropertyToID("_Albedo_ST");

		private MaterialPropertyBlock materialPropertyBlock;

		public MeshInfoPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, string Keyword, bool isOpaque)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("UniversalForward"));
			tagIdList.Add(new ShaderTagId("LightweightForward"));
			tagIdList.Add(new ShaderTagId("UniversalForwardOnly"));
			tagIdList.Add(new ShaderTagId("Character"));
			tagIdList.Add(new ShaderTagId("CharacterTransparent"));
			filteringSettings = new FilteringSettings(renderQueueRange, LayerMask.NameToLayer("Everything"));
			material = CoreUtils.CreateEngineMaterial(shader);
			material.EnableKeyword(Keyword);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			UpdateRenderers();
			if (materialPropertyBlock == null)
			{
				materialPropertyBlock = new MaterialPropertyBlock();
			}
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
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material);
			CommandBufferPool.Release(commandBuffer);
		}
	}
}

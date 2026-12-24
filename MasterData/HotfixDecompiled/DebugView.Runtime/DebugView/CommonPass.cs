namespace DebugView
{
	public class CommonPass : DebugViewRenderPass
	{
		private int albedoID = Shader.PropertyToID("_BaseMap");

		private int albedoSTID = Shader.PropertyToID("sampler_BaseMap");

		private int MRAID = Shader.PropertyToID("_MetallicGlossMap");

		private int MRASTID = Shader.PropertyToID("sampler_MetallicGlossMap");

		private int NormalTSID = Shader.PropertyToID("_BumpMap");

		private int NormalTSSTID = Shader.PropertyToID("sampler_BumpMap");

		private MaterialPropertyBlock materialPropertyBlock;

		public CommonPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, bool isOpaque)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("UniversalForward"));
			tagIdList.Add(new ShaderTagId("LightweightForward"));
			tagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
			filteringSettings = new FilteringSettings(renderQueueRange, LayerMask.NameToLayer("Everything"));
			material = CoreUtils.CreateEngineMaterial(shader);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (renderers == null)
			{
				UpdateRenderers();
			}
			if (materialPropertyBlock == null)
			{
				materialPropertyBlock = new MaterialPropertyBlock();
			}
			Renderer[] array = renderers;
			foreach (Renderer renderer in array)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				Vector4 vector = new Vector4(1f, 1f, 0f, 0f);
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Material material = sharedMaterials[j];
					if (material == null)
					{
						break;
					}
					if (material.HasTexture(albedoID))
					{
						Vector2 textureScale = material.GetTextureScale(albedoID);
						Vector2 textureOffset = material.GetTextureOffset(albedoID);
						vector = new Vector4(textureScale.x, textureScale.y, textureOffset.x, textureOffset.y);
						materialPropertyBlock.SetVector(albedoSTID, vector);
						renderer.SetPropertyBlock(materialPropertyBlock, j);
					}
				}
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
				drawingSettings.overrideMaterial = base.material;
				drawingSettings.overrideMaterialPassIndex = ((!isOpaque) ? 1 : 0);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}
}

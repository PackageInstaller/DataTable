namespace DebugView
{
	public class MipmapPass : DebugViewRenderPass
	{
		private int baseMapID = Shader.PropertyToID("_BaseMap");

		private int splatID = Shader.PropertyToID("_Splat0");

		private int albedoSizeID = Shader.PropertyToID("_AlbedoSize");

		private int albedoSTID = Shader.PropertyToID("_Albedo_ST");

		private int isTextureID = Shader.PropertyToID("_IsTexture");

		private int hasTextureID = Shader.PropertyToID("_HasTexture");

		private MaterialPropertyBlock materialPropertyBlock;

		public MipmapPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, bool isOpaque)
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
			tagIdList.Add(new ShaderTagId("EffectDefault"));
			tagIdList.Add(new ShaderTagId("EffectDefaultFront"));
			tagIdList.Add(new ShaderTagId("AuraOutline"));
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
					int nameID;
					if (material.HasTexture(baseMapID))
					{
						nameID = baseMapID;
					}
					else
					{
						if (!material.HasTexture(splatID))
						{
							materialPropertyBlock.SetFloat(hasTextureID, 0f);
							renderer.SetPropertyBlock(materialPropertyBlock, j);
							continue;
						}
						nameID = splatID;
					}
					materialPropertyBlock.SetFloat(hasTextureID, 1f);
					Texture texture = material.GetTexture(nameID);
					if (texture == null)
					{
						materialPropertyBlock.SetFloat(isTextureID, 1f);
						renderer.SetPropertyBlock(materialPropertyBlock, j);
						continue;
					}
					materialPropertyBlock.SetFloat(isTextureID, 0f);
					Vector2 textureScale = material.GetTextureScale(nameID);
					Vector2 textureOffset = material.GetTextureOffset(nameID);
					int num = Mathf.Max(texture.width, texture.height);
					vector = new Vector4(textureScale.x, textureScale.y, textureOffset.x, textureOffset.y);
					materialPropertyBlock.SetVector(albedoSTID, vector);
					materialPropertyBlock.SetFloat(albedoSizeID, num);
					renderer.SetPropertyBlock(materialPropertyBlock, j);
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

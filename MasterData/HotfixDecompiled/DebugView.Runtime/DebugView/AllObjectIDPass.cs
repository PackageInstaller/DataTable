namespace DebugView
{
	public class AllObjectIDPass : DebugViewRenderPass
	{
		private int objectID = Shader.PropertyToID("_ObjectID");

		private MaterialPropertyBlock materialPropertyBlock;

		private bool isMaterialID;

		public AllObjectIDPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, bool isOpaque, bool ShowMaterial)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			isMaterialID = ShowMaterial;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("UniversalForward"));
			tagIdList.Add(new ShaderTagId("LightweightForward"));
			tagIdList.Add(new ShaderTagId("UniversalForwardOnly"));
			tagIdList.Add(new ShaderTagId("Character"));
			tagIdList.Add(new ShaderTagId("CharacterTransparent"));
			tagIdList.Add(new ShaderTagId("Outline"));
			tagIdList.Add(new ShaderTagId(""));
			filteringSettings = new FilteringSettings(renderQueueRange, LayerMask.NameToLayer("Everything"));
			material = CoreUtils.CreateEngineMaterial(shader);
		}

		public static Color EnhanceContrast(Color color, float intensity)
		{
			Color.RGBToHSV(color, out var H, out var S, out var V);
			S = Mathf.Pow(S, 1f / intensity);
			S = Mathf.Clamp01(S);
			V = ((!(V > 0.5f)) ? (0.5f - (0.5f - V) * intensity) : (0.5f + (V - 0.5f) * intensity));
			V = Mathf.Clamp01(V);
			return Color.HSVToRGB(H, S, V);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			UpdateRenderers();
			if (renderers == null)
			{
				UpdateRenderers();
			}
			if (materialPropertyBlock == null)
			{
				materialPropertyBlock = new MaterialPropertyBlock();
			}
			int num = 0;
			Renderer[] array = renderers;
			foreach (Renderer renderer in array)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				Color color = new Color(0f, 0f, 0f);
				num = renderer.GetHashCode();
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Material material = sharedMaterials[j];
					if (material == null)
					{
						break;
					}
					uint num2 = (uint)num;
					if (isMaterialID)
					{
						num2 = (uint)material.GetHashCode();
					}
					num2 = ((num2 >> 16) ^ num2) * 73244475;
					num2 = ((num2 >> 16) ^ num2) * 73244475;
					num2 = (num2 >> 16) ^ num2;
					float r = (float)(int)(byte)(num2 & 0xFF) / 255f;
					float g = (float)(int)(byte)((num2 >> 8) & 0xFF) / 255f;
					float b = (float)(int)(byte)((num2 >> 16) & 0xFF) / 255f;
					color = new Color(r, g, b);
					color = EnhanceContrast(color, 0.9f);
					materialPropertyBlock.SetColor(objectID, color);
					renderer.SetPropertyBlock(materialPropertyBlock, j);
				}
				num++;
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

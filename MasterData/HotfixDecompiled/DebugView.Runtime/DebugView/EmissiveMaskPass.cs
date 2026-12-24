namespace DebugView
{
	public class EmissiveMaskPass : DebugViewRenderPass
	{
		private int emissiveID = Shader.PropertyToID("_Emissive");

		private int emissiveID2 = Shader.PropertyToID("_EmissionColor");

		private int emissiveID3 = Shader.PropertyToID("_Intensity");

		private int albedoSTID = Shader.PropertyToID("_Albedo_ST");

		public static readonly int _sourceTexID = Shader.PropertyToID("_sourceTex");

		internal Vector4 hdrOutputLuminanceParams;

		private MaterialPropertyBlock materialPropertyBlock;

		private const byte k_MaxByteForOverexposedColor = 191;

		private RTHandle m_CameraTargetHandle;

		public EmissiveMaskPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, string Keyword, bool isOpaque)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("UniversalForward"));
			tagIdList.Add(new ShaderTagId("LightweightForward"));
			tagIdList.Add(new ShaderTagId("EffectDefault"));
			tagIdList.Add(new ShaderTagId("UniversalForwardOnly"));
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
			float num = 0f;
			Color value = new Color(0f, 0f, 0f, 0f);
			Renderer[] array = renderers;
			foreach (Renderer renderer in array)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Material material = sharedMaterials[j];
					if (material == null || material.shader.name == "VGame/Scene/Lit")
					{
						break;
					}
					Color color = new Color(0f, 0f, 0f, 0f);
					if (material.HasProperty(emissiveID))
					{
						num = Mathf.Max(num, material.GetFloat(emissiveID));
					}
					if (material.HasProperty(emissiveID2))
					{
						color = material.GetColor(emissiveID2);
						value.r = Mathf.Max(value.r, color.r);
						value.g = Mathf.Max(value.g, color.g);
						value.b = Mathf.Max(value.b, color.b);
						value.a = Mathf.Max(value.a, color.a);
						num = Mathf.Max(num, 1f);
					}
					if (material.HasProperty(emissiveID3))
					{
						num = Mathf.Max(num, material.GetFloat(emissiveID3));
					}
					if (material.shader.name == "VGame/Effect/DefaultNew" && material.HasProperty(Shader.PropertyToID("_Color")))
					{
						color = material.GetColor(Shader.PropertyToID("_Color"));
						value.r = Mathf.Max(value.r, color.r);
						value.g = Mathf.Max(value.g, color.g);
						value.b = Mathf.Max(value.b, color.b);
						value.a = Mathf.Max(value.a, color.a);
						num = Mathf.Max(num, 1f);
					}
					materialPropertyBlock.SetFloat(emissiveID, num);
					materialPropertyBlock.SetColor(emissiveID2, value);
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
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, base.material);
			CommandBufferPool.Release(commandBuffer);
		}
	}
}

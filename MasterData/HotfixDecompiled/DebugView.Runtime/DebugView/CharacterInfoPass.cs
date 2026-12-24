namespace DebugView
{
	public class CharacterInfoPass : DebugViewRenderPass
	{
		private int outline_ID = Shader.PropertyToID("_Outline");

		private int outlineCol_ID = Shader.PropertyToID("_OutlineColor");

		private int outlineCol2_ID = Shader.PropertyToID("_OutlineColor2");

		private int outlineCol3_ID = Shader.PropertyToID("_OutlineColor3");

		private int outlineCol4_ID = Shader.PropertyToID("_OutlineColor4");

		private int outlineCol5_ID = Shader.PropertyToID("_OutlineColor5");

		private int outlineWidth_ID = Shader.PropertyToID("_OutlineWidth");

		private int outlineZOffset_ID = Shader.PropertyToID("_MaxOutlineZOffset");

		private int removalCenterPositionWS = Shader.PropertyToID("_RemovalCenterPositionWS");

		private int removalAmount = Shader.PropertyToID("_RemovalAmount");

		private int removalRadius = Shader.PropertyToID("_RemovalRadius");

		private int removalStartHeight = Shader.PropertyToID("_RemovalStartHeight");

		private int removalEndHeight = Shader.PropertyToID("_RemovalEndHeight");

		private int charaID_Color = Shader.PropertyToID("_CharaID");

		private float lastUpdateTime;

		private const float UPDATE_INTERVAL = 1f;

		public CharacterInfoPass(string profilerTag, RenderQueueRange renderQueueRange, Shader shader, string Keyword, bool isOpaque)
		{
			base.profilerTag = profilerTag;
			base.isOpaque = isOpaque;
			profilingSampler = new ProfilingSampler("OverdrawPass");
			sampler = new ProfilingSampler(profilerTag);
			tagIdList.Add(new ShaderTagId("Character"));
			tagIdList.Add(new ShaderTagId("CharacterTransparent"));
			tagIdList.Add(new ShaderTagId("Outline"));
			if (Keyword.Contains("DEPTH"))
			{
				tagIdList.Add(new ShaderTagId("UniversalForward"));
				tagIdList.Add(new ShaderTagId("LightweightForward"));
				tagIdList.Add(new ShaderTagId("UniversalForwardOnly"));
			}
			filteringSettings = new FilteringSettings(renderQueueRange, LayerMask.NameToLayer("Everything"));
			material = CoreUtils.CreateEngineMaterial(shader);
			material.EnableKeyword(Keyword);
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
			DelayedUpdateRenderers();
			foreach (CharMaterialController.CharacterRendererData rendererData in rendererDatas)
			{
				MaterialPropertyBlock propertyBlock = rendererData.propertyBlock;
				if (rendererData.renderer == null)
				{
					continue;
				}
				Material[] sharedMaterials = rendererData.renderer.sharedMaterials;
				for (int i = 0; i < sharedMaterials.Length; i++)
				{
					Material material = sharedMaterials[i];
					if (material == null || !material.shader.name.Contains("Character"))
					{
						break;
					}
					if (material.GetShaderPassEnabled("CharacterOutline"))
					{
						propertyBlock.SetFloat(outline_ID, 1f);
						if (material.HasProperty(outlineWidth_ID))
						{
							propertyBlock.SetFloat(outlineWidth_ID, material.GetFloat(outlineWidth_ID));
						}
						if (material.HasProperty(outlineZOffset_ID))
						{
							propertyBlock.SetFloat(outlineZOffset_ID, material.GetFloat(outlineZOffset_ID));
						}
						if (material.HasProperty(outlineCol_ID))
						{
							propertyBlock.SetColor(outlineCol_ID, material.GetColor(outlineCol_ID));
						}
						if (material.HasProperty(outlineCol2_ID))
						{
							propertyBlock.SetColor(outlineCol2_ID, material.GetColor(outlineCol2_ID));
						}
						if (material.HasProperty(outlineCol3_ID))
						{
							propertyBlock.SetColor(outlineCol3_ID, material.GetColor(outlineCol3_ID));
						}
						if (material.HasProperty(outlineCol4_ID))
						{
							propertyBlock.SetColor(outlineCol4_ID, material.GetColor(outlineCol4_ID));
						}
						if (material.HasProperty(outlineCol5_ID))
						{
							propertyBlock.SetColor(outlineCol5_ID, material.GetColor(outlineCol5_ID));
						}
					}
					else
					{
						if (material.HasProperty(outlineZOffset_ID))
						{
							propertyBlock.SetFloat(outlineZOffset_ID, 0f);
						}
						if (material.HasProperty(outlineWidth_ID))
						{
							propertyBlock.SetFloat(outlineWidth_ID, 0f);
						}
					}
					if (material.HasProperty(removalCenterPositionWS))
					{
						propertyBlock.SetVector(removalCenterPositionWS, material.GetVector(removalCenterPositionWS));
					}
					if (material.HasProperty(removalAmount))
					{
						propertyBlock.SetFloat(removalAmount, material.GetFloat(removalAmount));
					}
					if (material.HasProperty(removalRadius))
					{
						propertyBlock.SetFloat(removalRadius, material.GetFloat(removalRadius));
					}
					if (material.HasProperty(removalStartHeight))
					{
						propertyBlock.SetFloat(removalStartHeight, material.GetFloat(removalStartHeight));
					}
					if (material.HasProperty(removalEndHeight))
					{
						propertyBlock.SetFloat(removalEndHeight, material.GetFloat(removalEndHeight));
					}
					Color color = new Color(1f, 1f, 1f, 1f);
					string[] array = material.name.Split("_");
					bool flag = array.Length > 3;
					uint num = (flag ? array[2] : "0").ToUInt();
					num = ((num >> 16) ^ num) * 73244475;
					num = ((num >> 16) ^ num) * 73244475;
					num = (num >> 16) ^ num;
					float r = (float)(int)(byte)(num & 0xFF) / 255f;
					float g = (float)(int)(byte)((num >> 8) & 0xFF) / 255f;
					float b = (float)(int)(byte)((num >> 16) & 0xFF) / 255f;
					color = EnhanceContrast(new Color(r, g, b, 1f), 1.2f);
					color = (flag ? color : new Color(1f, 1f, 1f, 1f));
					propertyBlock.SetColor(charaID_Color, color);
					rendererData.renderer.SetPropertyBlock(propertyBlock, i);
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

		private void DelayedUpdateRenderers()
		{
			float time = Time.time;
			if (time - lastUpdateTime >= 1f)
			{
				UpdateRenderers();
				lastUpdateTime = time;
			}
		}
	}
}

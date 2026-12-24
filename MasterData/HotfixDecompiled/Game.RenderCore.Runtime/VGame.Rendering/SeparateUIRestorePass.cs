namespace VGame.Rendering
{
	internal class SeparateUIRestorePass : ScriptableRenderPass
	{
		private readonly Shader _blendShader;

		private Material _blendMaterial;

		public SeparateUIRestorePass(Shader blendShader)
		{
			_blendShader = blendShader;
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 4;
			CommandBuffer commandBuffer = default;
			RTHandle rTHandle = default;
			RenderTexture renderTexture = default;
			RenderTexture backgroundRT = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					commandBuffer = CommandBufferPool.Get((string)("SeparateUI_Restore"));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(((RTHandle)(rTHandle)).rt), ((Texture)(renderTexture)));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(backgroundRT), ((Texture)(((RTHandle)(rTHandle)).rt)));
					if ((UnityEngine.Object)(_blendMaterial) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01ab;
				case 1:
					renderTexture = SeparateUIFeature.SeparateUIRT;
					backgroundRT = SeparateUISaveBackgroundPass._backgroundRT;
					if ((UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 5:
					((Material)(_blendMaterial)).SetTexture((string)("_OverlayTex"), (Texture)(renderTexture));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(renderTexture), ((RTHandle)(rTHandle)), (Material)(_blendMaterial), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_01d0;
				case 6:
					_blendMaterial = CoreUtils.CreateEngineMaterial((Shader)(_blendShader));
					goto IL_01ab;
				case 7:
					UnityEngine.Debug.LogError(("[SeparateUIFeature] Missing SeparateUIPremultipliedBlend shader, UI overlay skipped."));
					goto IL_01d0;
				case 10:
					if ((UnityEngine.Object)(_blendShader) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01ab;
				case 3:
					if ((UnityEngine.Object)(((RTHandle)(rTHandle)).rt) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				default:
					rTHandle = ((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle;
					if (rTHandle != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num = ((UnityEngine.Object)(_blendMaterial) != (UnityEngine.Object)(null) ? 5 : 7);
					break;
				case 8:
					if ((UnityEngine.Object)(backgroundRT) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 0:
					{
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						CommandBufferPool.Release((CommandBuffer)(commandBuffer));
						return;
					}
					IL_01d0:
					num = 0;
					break;
					IL_01ab:
					num = 2;
					break;
				}
			}
		}

		public void Dispose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					CoreUtils.Destroy((UnityEngine.Object)(_blendMaterial));
					_blendMaterial = null;
					return;
				}
				if ((UnityEngine.Object)(_blendMaterial) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}

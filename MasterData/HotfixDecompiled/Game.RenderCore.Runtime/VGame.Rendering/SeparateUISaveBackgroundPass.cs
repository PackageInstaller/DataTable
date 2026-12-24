namespace VGame.Rendering
{
	internal class SeparateUISaveBackgroundPass : ScriptableRenderPass
	{
		internal static RenderTexture _backgroundRT;

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			RTHandle rTHandle2 = default;
			RTHandle rTHandle = default;
			CommandBuffer commandBuffer = default;
						goto __obf_state_105_default;
			__obf_state_105_0:
				if ((UnityEngine.Object)(((RTHandle)(rTHandle2)).rt) != (UnityEngine.Object)(null))
				{
					goto __obf_state_105_3;
				}
				goto IL_0210;
			__obf_state_105_default:
				rTHandle = ((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle;
				if (rTHandle != null)
				{
					goto __obf_state_105_6;
				}
				return;
			__obf_state_105_3:
				((CommandBuffer)(commandBuffer)).SetRenderTarget(((RTHandle)(rTHandle)), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(0), ((RTHandle)(rTHandle2)), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(0));
				goto IL_004d;
			__obf_state_105_2:
				{
					int num2 = ((Texture)(((RTHandle)(rTHandle)).rt)).width;
					int num3 = ((Texture)(((RTHandle)(rTHandle)).rt)).height;
					SeparateUIFeature.EnsureRT(ref _backgroundRT, (string)("_UIBackground"), (num2), (num3));
					SeparateUIFeature.EnsureSeparateUIRT((num2), (num3));
					commandBuffer = CommandBufferPool.Get((string)("SeparateUI_SaveBackground"));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(((RTHandle)(rTHandle)).rt), ((Texture)(_backgroundRT)));
					rTHandle2 = ((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraDepthTargetHandle;
					if (rTHandle2 != null)
					{
						goto __obf_state_105_0;
					}
					goto IL_0210;
				}
			__obf_state_105_4:
				((CommandBuffer)(commandBuffer)).SetRenderTarget(((RTHandle)(rTHandle)), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), ((RTHandle)(rTHandle)), (RenderBufferLoadAction)(ExprUtility.Multiply((-1691519837), (0))), (RenderBufferStoreAction)(0));
				goto IL_004d;
			__obf_state_105_6:
				if ((UnityEngine.Object)(((RTHandle)(rTHandle)).rt) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_105_2;
			__obf_state_105_1:
				{
					((CommandBuffer)(commandBuffer)).ClearRenderTarget((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (new Color(1913848805, 1913848805, 1913848805, 1913848805)));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					CommandBufferPool.Release((CommandBuffer)(commandBuffer));
					return;
				}
			IL_0210:
				goto __obf_state_105_4;
			IL_004d:
				goto __obf_state_105_1;


		}

		public void Dispose()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_backgroundRT) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((RenderTexture)(_backgroundRT)).Release();
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_backgroundRT));
					_backgroundRT = null;
					return;
				}
				num = 0;
			}
		}
	}
}

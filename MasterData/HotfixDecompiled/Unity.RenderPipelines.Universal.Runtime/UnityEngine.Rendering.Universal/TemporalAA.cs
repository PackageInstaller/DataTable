namespace UnityEngine.Rendering.Universal
{
	public static class TemporalAA
	{
		internal static class ShaderConstants
		{
			public static readonly int _TaaAccumulationTex = Shader.PropertyToID("_TaaAccumulationTex");

			public static readonly int _TaaMotionVectorTex = Shader.PropertyToID("_TaaMotionVectorTex");

			public static readonly int _TaaFilterWeights = Shader.PropertyToID("_TaaFilterWeights");

			public static readonly int _TaaFrameInfluence = Shader.PropertyToID("_TaaFrameInfluence");

			public static readonly int _TaaVarianceClampScale = Shader.PropertyToID("_TaaVarianceClampScale");

			public static readonly int _CameraDepthTexture = Shader.PropertyToID("_CameraDepthTexture");
		}

		internal static class ShaderKeywords
		{
			public static readonly string TAA_LOW_PRECISION_SOURCE = "TAA_LOW_PRECISION_SOURCE";
		}

		[Serializable]
		internal struct Settings
		{
			public TemporalAAQuality quality;

			public float frameInfluence;

			public float jitterScale;

			public float mipBias;

			public float varianceClampScale;

			public float contrastAdaptiveSharpening;

			[NonSerialized]
			public int resetHistoryFrames;

			[NonSerialized]
			public int jitterFrameCountOffset;

			public static Settings Create()
			{
				if (WrappersManagerImpl.IsPatched(2302))
				{
					return WrappersManagerImpl.GetPatch(2302).__Gen_Wrap_765();
				}
				Settings result = default;
				result.quality = TemporalAAQuality.High;
				result.frameInfluence = 0.1f;
				result.jitterScale = 1f;
				result.mipBias = 0f;
				result.varianceClampScale = 0.9f;
				result.contrastAdaptiveSharpening = 0f;
				result.resetHistoryFrames = 0;
				result.jitterFrameCountOffset = 0;
				return result;
			}
		}

		private class TaaPassData
		{
			internal TextureHandle dstTex;

			internal TextureHandle srcColorTex;

			internal TextureHandle srcDepthTex;

			internal TextureHandle srcMotionVectorTex;

			internal TextureHandle srcTaaAccumTex;

			internal Material material;

			internal int passIndex;

			internal float taaFrameInfluence;

			internal float taaVarianceClampScale;

			internal float[] taaFilterWeights;

			internal bool taaLowPrecisionSource;
		}

		public static float JitterLongSide;

		public static float JitterShortSide;

		private static readonly Vector2[] taaFilterOffsets = new Vector2[9]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 0f),
			new Vector2(-1f, 0f),
			new Vector2(0f, -1f),
			new Vector2(-1f, 1f),
			new Vector2(1f, -1f),
			new Vector2(1f, 1f),
			new Vector2(-1f, -1f)
		};

		private static readonly float[] taaFilterWeights = new float[taaFilterOffsets.Length + 1];

		internal static Matrix4x4 CalculateJitterMatrix(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2290))
			{
				return WrappersManagerImpl.GetPatch(2290).__Gen_Wrap_757(ref cameraData);
			}
			Matrix4x4 result = Matrix4x4.identity;
			cameraData.taaJitter = Vector2.zero;
			if (cameraData.IsTemporalAAEnabled() || UpscalerManager.NeedsTemporalInputs(ref cameraData))
			{
				int jitterFrameCountOffset = cameraData.taaSettings.jitterFrameCountOffset;
				int taaFrameIndex = Time.frameCount + jitterFrameCountOffset;
				float num = cameraData.cameraTargetDescriptor.width;
				float num2 = cameraData.cameraTargetDescriptor.height;
				float jitterScale = cameraData.taaSettings.jitterScale;
				if (UpscalerManager.NeedsTemporalInputs(ref cameraData))
				{
					cameraData.activeUpscaler.ConfigureJitter(ref taaFrameIndex, ref jitterScale);
				}
				Vector2 taaJitter = CalculateJitter(taaFrameIndex) * jitterScale;
				float x = taaJitter.x * (2f / num);
				float y = taaJitter.y * (2f / num2);
				cameraData.taaJitter = taaJitter;
				result = Matrix4x4.Translate(new Vector3(x, y, 0f));
			}
			return result;
		}

		internal static Vector2 CalculateJitter(int frameIndex)
		{
			if (WrappersManagerImpl.IsPatched(2291))
			{
				return WrappersManagerImpl.GetPatch(2291).__Gen_Wrap_756(frameIndex);
			}
			float num = HaltonSequence.Get((frameIndex & 0x3FF) + 1, 2) - 0.5f;
			float num2 = HaltonSequence.Get((frameIndex & 0x3FF) + 1, 3) - 0.5f;
			JitterLongSide = num;
			JitterShortSide = num2;
			return new Vector2(num, num2);
		}

		internal static float[] CalculateFilterWeights(float jitterScale)
		{
			if (WrappersManagerImpl.IsPatched(2292))
			{
				return WrappersManagerImpl.GetPatch(2292).__Gen_Wrap_758(jitterScale);
			}
			float num = 0f;
			for (int i = 0; i < 9; i++)
			{
				Vector2 vector = CalculateJitter(Time.frameCount) * jitterScale;
				float num2 = taaFilterOffsets[i].x - vector.x;
				float num3 = taaFilterOffsets[i].y - vector.y;
				float num4 = num2 * num2 + num3 * num3;
				taaFilterWeights[i] = Mathf.Exp(-2.2727273f * num4);
				num += taaFilterWeights[i];
			}
			for (int j = 0; j < 9; j++)
			{
				taaFilterWeights[j] /= num;
			}
			return taaFilterWeights;
		}

		internal static string ValidateAndWarn(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2293))
			{
				return WrappersManagerImpl.GetPatch(2293).__Gen_Wrap_761(ref cameraData);
			}
			string text = null;
			if (cameraData.taaPersistentData == null)
			{
				text = "Disabling TAA due to invalid persistent data.";
			}
			if (text == null && cameraData.cameraTargetDescriptor.msaaSamples != 1)
			{
				text = ((cameraData.xr == null || !cameraData.xr.enabled) ? "Disabling TAA because MSAA is on." : "Disabling TAA because MSAA is on. MSAA must be disabled globally for all cameras in XR mode.");
			}
			if (text == null && cameraData.camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) && (component.renderType == CameraRenderType.Overlay || component.cameraStack.Count > 0))
			{
				text = "Disabling TAA because camera is stacked.";
			}
			if (text == null && cameraData.camera.allowDynamicResolution)
			{
				text = "Disabling TAA because camera has dynamic resolution enabled. You can use a constant render scale instead.";
			}
			if (text == null && !cameraData.postProcessEnabled)
			{
				text = "Disabling TAA because camera has post-processing disabled.";
			}
			if (Time.frameCount % 60 == 0)
			{
				Debug.LogWarning(text);
			}
			return text;
		}

		internal static void ExecutePass(CommandBuffer cmd, Material taaMaterial, ref CameraData cameraData, RTHandle source, RTHandle destination, RenderTexture motionVectors)
		{
			if (WrappersManagerImpl.IsPatched(2296))
			{
				WrappersManagerImpl.GetPatch(2296).__Gen_Wrap_762(cmd, taaMaterial, ref cameraData, source, destination, motionVectors);
				return;
			}
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.TemporalAA)))
			{
				int index = 0;
				bool flag = cameraData.taaPersistentData.GetLastAccumFrameIndex(index) != Time.frameCount;
				RTHandle rTHandle = cameraData.taaPersistentData.accumulationTexture(index);
				taaMaterial.SetTexture(ShaderConstants._TaaAccumulationTex, rTHandle);
				taaMaterial.SetTexture(ShaderConstants._TaaMotionVectorTex, flag ? ((Texture)motionVectors) : ((Texture)Texture2D.blackTexture));
				ref Settings taaSettings = ref cameraData.taaSettings;
				float value = ((taaSettings.resetHistoryFrames == 0) ? taaSettings.frameInfluence : 1f);
				taaMaterial.SetFloat(ShaderConstants._TaaFrameInfluence, value);
				taaMaterial.SetFloat(ShaderConstants._TaaVarianceClampScale, taaSettings.varianceClampScale);
				if (taaSettings.quality == TemporalAAQuality.VeryHigh)
				{
					taaMaterial.SetFloatArray(ShaderConstants._TaaFilterWeights, CalculateFilterWeights(taaSettings.jitterScale));
				}
				GraphicsFormat graphicsFormat = rTHandle.rt.graphicsFormat;
				if (graphicsFormat == GraphicsFormat.R8G8B8A8_UNorm || graphicsFormat == GraphicsFormat.B8G8R8A8_UNorm || graphicsFormat == GraphicsFormat.B10G11R11_UFloatPack32)
				{
					taaMaterial.EnableKeyword(ShaderKeywords.TAA_LOW_PRECISION_SOURCE);
				}
				else
				{
					taaMaterial.DisableKeyword(ShaderKeywords.TAA_LOW_PRECISION_SOURCE);
				}
				if (Shader.IsKeywordEnabled("VG_DISABLE_TAA"))
				{
					Blitter.BlitCameraTexture(cmd, source, destination);
				}
				else
				{
					Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, taaMaterial, (int)taaSettings.quality);
				}
				if (flag)
				{
					int pass = taaMaterial.shader.passCount - 1;
					Blitter.BlitCameraTexture(cmd, destination, rTHandle, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, taaMaterial, pass);
					cameraData.taaPersistentData.SetLastAccumFrameIndex(index, Time.frameCount);
				}
			}
		}

		internal static void Render(RenderGraph renderGraph, Material taaMaterial, ref CameraData cameraData, ref TextureHandle srcColor, ref TextureHandle srcDepth, ref TextureHandle srcMotionVectors, ref TextureHandle dstColor)
		{
			if (WrappersManagerImpl.IsPatched(2297))
			{
				WrappersManagerImpl.GetPatch(2297).__Gen_Wrap_764(renderGraph, taaMaterial, ref cameraData, ref srcColor, ref srcDepth, ref srcMotionVectors, ref dstColor);
				return;
			}
			int index = 0;
			ref Settings taaSettings = ref cameraData.taaSettings;
			bool flag = cameraData.taaPersistentData.GetLastAccumFrameIndex(index) != Time.frameCount;
			float taaFrameInfluence = ((taaSettings.resetHistoryFrames == 0) ? taaSettings.frameInfluence : 1f);
			RTHandle rTHandle = cameraData.taaPersistentData.accumulationTexture(index);
			TextureHandle input = renderGraph.ImportTexture(rTHandle);
			TextureHandle input2 = (flag ? srcMotionVectors : renderGraph.defaultResources.blackTexture);
			TaaPassData passData;
			using (RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<TaaPassData>("Temporal Anti-aliasing", out passData, ProfilingSampler.Get(URPProfileId.TemporalAA)))
			{
				passData.dstTex = renderGraphBuilder.UseColorBuffer(in dstColor, 0);
				passData.srcColorTex = renderGraphBuilder.ReadTexture(in srcColor);
				passData.srcDepthTex = renderGraphBuilder.ReadTexture(in srcDepth);
				passData.srcMotionVectorTex = renderGraphBuilder.ReadTexture(in input2);
				passData.srcTaaAccumTex = renderGraphBuilder.ReadTexture(in input);
				passData.material = taaMaterial;
				passData.passIndex = (int)taaSettings.quality;
				passData.taaFrameInfluence = taaFrameInfluence;
				passData.taaVarianceClampScale = taaSettings.varianceClampScale;
				if (taaSettings.quality == TemporalAAQuality.VeryHigh)
				{
					passData.taaFilterWeights = CalculateFilterWeights(taaSettings.jitterScale);
				}
				else
				{
					passData.taaFilterWeights = null;
				}
				GraphicsFormat graphicsFormat = rTHandle.rt.graphicsFormat;
				if (graphicsFormat == GraphicsFormat.R8G8B8A8_UNorm || graphicsFormat == GraphicsFormat.B8G8R8A8_UNorm || graphicsFormat == GraphicsFormat.B10G11R11_UFloatPack32)
				{
					passData.taaLowPrecisionSource = true;
				}
				else
				{
					passData.taaLowPrecisionSource = false;
				}
				renderGraphBuilder.SetRenderFunc((TaaPassData data, RenderGraphContext context) =>
				{
					data.material.SetFloat(ShaderConstants._TaaFrameInfluence, data.taaFrameInfluence);
					data.material.SetFloat(ShaderConstants._TaaVarianceClampScale, data.taaVarianceClampScale);
					data.material.SetTexture(ShaderConstants._TaaAccumulationTex, data.srcTaaAccumTex);
					data.material.SetTexture(ShaderConstants._TaaMotionVectorTex, data.srcMotionVectorTex);
					data.material.SetTexture(ShaderConstants._CameraDepthTexture, data.srcDepthTex);
					CoreUtils.SetKeyword(data.material, ShaderKeywords.TAA_LOW_PRECISION_SOURCE, data.taaLowPrecisionSource);
					if (data.taaFilterWeights != null)
					{
						data.material.SetFloatArray(ShaderConstants._TaaFilterWeights, data.taaFilterWeights);
					}
					Blitter.BlitTexture(context.cmd, data.srcColorTex, Vector2.one, data.material, data.passIndex);
				});
			}
			if (!flag)
			{
				return;
			}
			int passIndex = taaMaterial.shader.passCount - 1;
			TaaPassData passData2;
			using RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<TaaPassData>("Temporal Anti-aliasing Copy History", out passData2, new ProfilingSampler("TemporalAAHistoryCopy"));
			passData2.dstTex = renderGraphBuilder2.UseColorBuffer(in input, 0);
			passData2.srcColorTex = renderGraphBuilder2.ReadTexture(in dstColor);
			passData2.material = taaMaterial;
			passData2.passIndex = passIndex;
			renderGraphBuilder2.SetRenderFunc((TaaPassData data, RenderGraphContext context) =>
			{
				Blitter.BlitTexture(context.cmd, data.srcColorTex, Vector2.one, data.material, data.passIndex);
			});
		}
	}
}

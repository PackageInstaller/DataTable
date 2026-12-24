namespace UnityEngine.Rendering.Universal.Internal
{
	public class ColorGradingLutPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal RenderingData renderingData;

			internal Material lutBuilderLdr;

			internal Material lutBuilderHdr;

			internal bool allowColorGradingACESHDR;

			internal TextureHandle internalLut;
		}

		private static class ShaderConstants
		{
			public static readonly int _Lut_Params = Shader.PropertyToID("_Lut_Params");

			public static readonly int _ColorBalance = Shader.PropertyToID("_ColorBalance");

			public static readonly int _ColorFilter = Shader.PropertyToID("_ColorFilter");

			public static readonly int _ChannelMixerRed = Shader.PropertyToID("_ChannelMixerRed");

			public static readonly int _ChannelMixerGreen = Shader.PropertyToID("_ChannelMixerGreen");

			public static readonly int _ChannelMixerBlue = Shader.PropertyToID("_ChannelMixerBlue");

			public static readonly int _HueSatCon = Shader.PropertyToID("_HueSatCon");

			public static readonly int _Lift = Shader.PropertyToID("_Lift");

			public static readonly int _Gamma = Shader.PropertyToID("_Gamma");

			public static readonly int _Gain = Shader.PropertyToID("_Gain");

			public static readonly int _Shadows = Shader.PropertyToID("_Shadows");

			public static readonly int _Midtones = Shader.PropertyToID("_Midtones");

			public static readonly int _Highlights = Shader.PropertyToID("_Highlights");

			public static readonly int _ShaHiLimits = Shader.PropertyToID("_ShaHiLimits");

			public static readonly int _SplitShadows = Shader.PropertyToID("_SplitShadows");

			public static readonly int _SplitHighlights = Shader.PropertyToID("_SplitHighlights");

			public static readonly int _CurveMaster = Shader.PropertyToID("_CurveMaster");

			public static readonly int _CurveRed = Shader.PropertyToID("_CurveRed");

			public static readonly int _CurveGreen = Shader.PropertyToID("_CurveGreen");

			public static readonly int _CurveBlue = Shader.PropertyToID("_CurveBlue");

			public static readonly int _CurveHueVsHue = Shader.PropertyToID("_CurveHueVsHue");

			public static readonly int _CurveHueVsSat = Shader.PropertyToID("_CurveHueVsSat");

			public static readonly int _CurveLumVsSat = Shader.PropertyToID("_CurveLumVsSat");

			public static readonly int _CurveSatVsSat = Shader.PropertyToID("_CurveSatVsSat");
		}

		private readonly Material m_LutBuilderLdr;

		private readonly Material m_LutBuilderHdr;

		internal readonly GraphicsFormat m_HdrLutFormat;

		internal readonly GraphicsFormat m_LdrLutFormat;

		private PassData m_PassData;

		private RTHandle m_InternalLut;

		private RTHandle m_InternalLut_Char;

		private bool m_AllowColorGradingACESHDR = true;

		public ColorGradingLutPass(RenderPassEvent evt, PostProcessData data)
		{
			profilingSampler = new ProfilingSampler("ColorGradingLutPass");
			renderPassEvent = evt;
			overrideCameraTarget = true;
			m_LutBuilderLdr = Load(data.shaders.lutBuilderLdrPS);
			m_LutBuilderHdr = Load(data.shaders.lutBuilderHdrPS);
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R16G16B16A16_SFloat, FormatUsage.Blend))
			{
				m_HdrLutFormat = GraphicsFormat.R16G16B16A16_SFloat;
			}
			else if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
			{
				m_HdrLutFormat = GraphicsFormat.B10G11R11_UFloatPack32;
			}
			else
			{
				m_HdrLutFormat = GraphicsFormat.R8G8B8A8_UNorm;
			}
			m_LdrLutFormat = GraphicsFormat.R8G8B8A8_UNorm;
			useNativeRenderPass = false;
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 && Graphics.minOpenGLESVersion <= OpenGLESVersion.OpenGLES30 && SystemInfo.graphicsDeviceName.StartsWith("Adreno (TM) 3"))
			{
				m_AllowColorGradingACESHDR = false;
			}
			m_PassData = new PassData();
			Material Load(Shader shader)
			{
				if (shader == null)
				{
					Debug.LogError("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
					return null;
				}
				return CoreUtils.CreateEngineMaterial(shader);
			}
		}

		[IDTag(0)]
		public void Setup(in RTHandle internalLut)
		{
			if (WrappersManagerImpl.IsPatched(818))
			{
				WrappersManagerImpl.GetPatch(818).__Gen_Wrap_328(this, ref internalLut);
			}
			else
			{
				m_InternalLut = internalLut;
			}
		}

		[IDTag(1)]
		public void Setup(in RTHandle internalLut, in RTHandle internalLut_Char)
		{
			if (WrappersManagerImpl.IsPatched(2561))
			{
				WrappersManagerImpl.GetPatch(2561).__Gen_Wrap_822(this, ref internalLut, ref internalLut_Char);
				return;
			}
			m_InternalLut = internalLut;
			m_InternalLut_Char = internalLut_Char;
		}

		public void ConfigureDescriptor(in PostProcessingData postProcessingData, out RenderTextureDescriptor descriptor, out FilterMode filterMode)
		{
			if (WrappersManagerImpl.IsPatched(817))
			{
				WrappersManagerImpl.GetPatch(817).__Gen_Wrap_327(this, ref postProcessingData, out descriptor, out filterMode);
				return;
			}
			bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
			int lutSize = postProcessingData.lutSize;
			int width = lutSize * lutSize;
			GraphicsFormat colorFormat = (flag ? m_HdrLutFormat : m_LdrLutFormat);
			descriptor = new RenderTextureDescriptor(width, lutSize, colorFormat, 0);
			descriptor.vrUsage = VRTextureUsage.None;
			filterMode = FilterMode.Bilinear;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2927))
			{
				WrappersManagerImpl.GetPatch(2927).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_PassData.lutBuilderLdr = m_LutBuilderLdr;
			m_PassData.lutBuilderHdr = m_LutBuilderHdr;
			m_PassData.allowColorGradingACESHDR = m_AllowColorGradingACESHDR;
			UniversalRenderPipelineAsset obj = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			CoreUtils.SetRenderTarget(renderingData.commandBuffer, m_InternalLut, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.None, Color.clear);
			ExecutePass(context, m_PassData, ref renderingData, m_InternalLut);
			if (obj.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
			{
				CoreUtils.SetRenderTarget(renderingData.commandBuffer, m_InternalLut_Char, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.None, Color.clear);
				ExecutePassChar(context, m_PassData, ref renderingData, m_InternalLut_Char, isChar: true);
			}
		}

		private static void ExecutePassChar(ScriptableRenderContext context, PassData passData, ref RenderingData renderingData, RTHandle internalLutTarget, bool isChar = false)
		{
			if (WrappersManagerImpl.IsPatched(2928))
			{
				WrappersManagerImpl.GetPatch(2928).__Gen_Wrap_849(context, passData, ref renderingData, internalLutTarget, isChar);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			Material lutBuilderLdr = passData.lutBuilderLdr;
			Material lutBuilderHdr = passData.lutBuilderHdr;
			_ = passData.allowColorGradingACESHDR;
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.CharColorGradingLUT)))
			{
				VolumeStack stack = VolumeManager.instance.stack;
				ExternalLutVolume component = stack.GetComponent<ExternalLutVolume>();
				if (component != null && component.useExternalLut.value)
				{
					Texture value = component.externalLut.value;
					if (value != null)
					{
						commandBuffer.Blit(value, internalLutTarget);
						commandBuffer.SetGlobalFloat("_UseExternalLut", 1f);
						return;
					}
				}
				else
				{
					commandBuffer.SetGlobalFloat("_UseExternalLut", 0f);
				}
				ChannelMixer component2 = stack.GetComponent<ChannelMixer>();
				ColorAdjustments component3 = stack.GetComponent<ColorAdjustments>();
				ColorCurves component4 = stack.GetComponent<ColorCurves>();
				LiftGammaGain component5 = stack.GetComponent<LiftGammaGain>();
				ShadowsMidtonesHighlights component6 = stack.GetComponent<ShadowsMidtonesHighlights>();
				SplitToning component7 = stack.GetComponent<SplitToning>();
				Tonemapping component8 = stack.GetComponent<Tonemapping>();
				WhiteBalance component9 = stack.GetComponent<WhiteBalance>();
				ref PostProcessingData postProcessingData = ref renderingData.postProcessingData;
				bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
				ref CameraData cameraData = ref renderingData.cameraData;
				Material material = new Material(flag ? lutBuilderHdr : lutBuilderLdr);
				Vector3 vector = ColorUtils.ColorBalanceToLMSCoeffs(component9.temperature.value, component9.tint.value);
				Vector4 value2 = new Vector4(component3.hueShift.value / 360f, component3.saturation.value / 100f + 1f, component3.contrast.value / 100f + 1f, 0f);
				Vector4 value3 = new Vector4(component2.redOutRedIn.value / 100f, component2.redOutGreenIn.value / 100f, component2.redOutBlueIn.value / 100f, 0f);
				Vector4 value4 = new Vector4(component2.greenOutRedIn.value / 100f, component2.greenOutGreenIn.value / 100f, component2.greenOutBlueIn.value / 100f, 0f);
				Vector4 value5 = new Vector4(component2.blueOutRedIn.value / 100f, component2.blueOutGreenIn.value / 100f, component2.blueOutBlueIn.value / 100f, 0f);
				Vector4 value6 = new Vector4(component6.shadowsStart.value, component6.shadowsEnd.value, component6.highlightsStart.value, component6.highlightsEnd.value);
				(Vector4, Vector4, Vector4) tuple = ColorUtils.PrepareShadowsMidtonesHighlights(component6.shadows.value, component6.midtones.value, component6.highlights.value);
				Vector4 item = tuple.Item1;
				Vector4 item2 = tuple.Item2;
				Vector4 item3 = tuple.Item3;
				(Vector4, Vector4, Vector4) tuple2 = ColorUtils.PrepareLiftGammaGain(component5.lift.value, component5.gamma.value, component5.gain.value);
				Vector4 item4 = tuple2.Item1;
				Vector4 item5 = tuple2.Item2;
				Vector4 item6 = tuple2.Item3;
				(Vector4, Vector4) tuple3 = ColorUtils.PrepareSplitToning((Vector4)component7.shadows.value, (Vector4)component7.highlights.value, component7.balance.value);
				Vector4 item7 = tuple3.Item1;
				Vector4 item8 = tuple3.Item2;
				int lutSize = postProcessingData.lutSize;
				int num = lutSize * lutSize;
				material.SetVector(value: new Vector4(lutSize, 0.5f / (float)num, 0.5f / (float)lutSize, (float)lutSize / ((float)lutSize - 1f)), nameID: ShaderConstants._Lut_Params);
				material.SetVector(ShaderConstants._ColorBalance, vector);
				material.SetVector(ShaderConstants._ColorFilter, component3.colorFilter.value.linear);
				material.SetVector(ShaderConstants._ChannelMixerRed, value3);
				material.SetVector(ShaderConstants._ChannelMixerGreen, value4);
				material.SetVector(ShaderConstants._ChannelMixerBlue, value5);
				material.SetVector(ShaderConstants._HueSatCon, value2);
				material.SetVector(ShaderConstants._Lift, item4);
				material.SetVector(ShaderConstants._Gamma, item5);
				material.SetVector(ShaderConstants._Gain, item6);
				material.SetVector(ShaderConstants._Shadows, item);
				material.SetVector(ShaderConstants._Midtones, item2);
				material.SetVector(ShaderConstants._Highlights, item3);
				material.SetVector(ShaderConstants._ShaHiLimits, value6);
				material.SetVector(ShaderConstants._SplitShadows, item7);
				material.SetVector(ShaderConstants._SplitHighlights, item8);
				material.SetTexture(ShaderConstants._CurveMaster, component4.masterChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveRed, component4.redChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveGreen, component4.greenChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveBlue, component4.blueChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveHueVsHue, component4.hueVsHueChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveHueVsSat, component4.hueVsSatChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveLumVsSat, component4.lumVsSatChar.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveSatVsSat, component4.satVsSatChar.value.GetTexture());
				if (flag)
				{
					material.shaderKeywords = null;
					if (component8.mode.value > TonemappingMode.None)
					{
						material.EnableKeyword("_TONEMAP_UE4");
					}
					else
					{
						material.DisableKeyword("_TONEMAP_UE4");
					}
					if (cameraData.isHDROutputActive)
					{
						UniversalRenderPipeline.GetHDROutputLuminanceParameters(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, component8, out var hdrOutputParameters);
						UniversalRenderPipeline.GetHDROutputGradingParameters(component8, out var hdrOutputParameters2);
						material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, hdrOutputParameters);
						material.SetVector(ShaderPropertyId.hdrOutputGradingParams, hdrOutputParameters2);
						HDROutputUtils.ConfigureHDROutput(material, cameraData.hdrDisplayColorGamut, HDROutputUtils.Operation.ColorConversion);
					}
				}
				cameraData.xr.StopSinglePass(commandBuffer);
				if (cameraData.xr.supportsFoveatedRendering)
				{
					commandBuffer.SetFoveatedRenderingMode(FoveatedRenderingMode.Disabled);
				}
				Blitter.BlitCameraTexture(commandBuffer, internalLutTarget, internalLutTarget, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, material, 0);
				cameraData.xr.StartSinglePass(commandBuffer);
			}
		}

		private static void ExecutePass(ScriptableRenderContext context, PassData passData, ref RenderingData renderingData, RTHandle internalLutTarget, bool isChar = false)
		{
			if (WrappersManagerImpl.IsPatched(2651))
			{
				WrappersManagerImpl.GetPatch(2651).__Gen_Wrap_849(context, passData, ref renderingData, internalLutTarget, isChar);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			Material lutBuilderLdr = passData.lutBuilderLdr;
			Material lutBuilderHdr = passData.lutBuilderHdr;
			_ = passData.allowColorGradingACESHDR;
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.ColorGradingLUT)))
			{
				VolumeStack stack = VolumeManager.instance.stack;
				ExternalLutVolume component = stack.GetComponent<ExternalLutVolume>();
				if (component != null && component.useExternalLut.value)
				{
					Texture value = component.externalLut.value;
					if (value != null)
					{
						commandBuffer.Blit(value, internalLutTarget);
						commandBuffer.SetGlobalFloat("_UseExternalLut", 1f);
						return;
					}
				}
				else
				{
					commandBuffer.SetGlobalFloat("_UseExternalLut", 0f);
				}
				ChannelMixer component2 = stack.GetComponent<ChannelMixer>();
				ColorAdjustments component3 = stack.GetComponent<ColorAdjustments>();
				ColorCurves component4 = stack.GetComponent<ColorCurves>();
				LiftGammaGain component5 = stack.GetComponent<LiftGammaGain>();
				ShadowsMidtonesHighlights component6 = stack.GetComponent<ShadowsMidtonesHighlights>();
				SplitToning component7 = stack.GetComponent<SplitToning>();
				Tonemapping component8 = stack.GetComponent<Tonemapping>();
				WhiteBalance component9 = stack.GetComponent<WhiteBalance>();
				ref PostProcessingData postProcessingData = ref renderingData.postProcessingData;
				bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
				ref CameraData cameraData = ref renderingData.cameraData;
				Material material = (flag ? lutBuilderHdr : lutBuilderLdr);
				Vector3 vector = ColorUtils.ColorBalanceToLMSCoeffs(component9.temperature.value, component9.tint.value);
				Vector4 value2 = new Vector4(component3.hueShift.value / 360f, component3.saturation.value / 100f + 1f, component3.contrast.value / 100f + 1f, 0f);
				Vector4 value3 = new Vector4(component2.redOutRedIn.value / 100f, component2.redOutGreenIn.value / 100f, component2.redOutBlueIn.value / 100f, 0f);
				Vector4 value4 = new Vector4(component2.greenOutRedIn.value / 100f, component2.greenOutGreenIn.value / 100f, component2.greenOutBlueIn.value / 100f, 0f);
				Vector4 value5 = new Vector4(component2.blueOutRedIn.value / 100f, component2.blueOutGreenIn.value / 100f, component2.blueOutBlueIn.value / 100f, 0f);
				Vector4 value6 = new Vector4(component6.shadowsStart.value, component6.shadowsEnd.value, component6.highlightsStart.value, component6.highlightsEnd.value);
				(Vector4, Vector4, Vector4) tuple = ColorUtils.PrepareShadowsMidtonesHighlights(component6.shadows.value, component6.midtones.value, component6.highlights.value);
				Vector4 item = tuple.Item1;
				Vector4 item2 = tuple.Item2;
				Vector4 item3 = tuple.Item3;
				(Vector4, Vector4, Vector4) tuple2 = ColorUtils.PrepareLiftGammaGain(component5.lift.value, component5.gamma.value, component5.gain.value);
				Vector4 item4 = tuple2.Item1;
				Vector4 item5 = tuple2.Item2;
				Vector4 item6 = tuple2.Item3;
				(Vector4, Vector4) tuple3 = ColorUtils.PrepareSplitToning((Vector4)component7.shadows.value, (Vector4)component7.highlights.value, component7.balance.value);
				Vector4 item7 = tuple3.Item1;
				Vector4 item8 = tuple3.Item2;
				int lutSize = postProcessingData.lutSize;
				int num = lutSize * lutSize;
				material.SetVector(value: new Vector4(lutSize, 0.5f / (float)num, 0.5f / (float)lutSize, (float)lutSize / ((float)lutSize - 1f)), nameID: ShaderConstants._Lut_Params);
				material.SetVector(ShaderConstants._ColorBalance, vector);
				material.SetVector(ShaderConstants._ColorFilter, component3.colorFilter.value.linear);
				material.SetVector(ShaderConstants._ChannelMixerRed, value3);
				material.SetVector(ShaderConstants._ChannelMixerGreen, value4);
				material.SetVector(ShaderConstants._ChannelMixerBlue, value5);
				material.SetVector(ShaderConstants._HueSatCon, value2);
				material.SetVector(ShaderConstants._Lift, item4);
				material.SetVector(ShaderConstants._Gamma, item5);
				material.SetVector(ShaderConstants._Gain, item6);
				material.SetVector(ShaderConstants._Shadows, item);
				material.SetVector(ShaderConstants._Midtones, item2);
				material.SetVector(ShaderConstants._Highlights, item3);
				material.SetVector(ShaderConstants._ShaHiLimits, value6);
				material.SetVector(ShaderConstants._SplitShadows, item7);
				material.SetVector(ShaderConstants._SplitHighlights, item8);
				material.SetTexture(ShaderConstants._CurveMaster, component4.master.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveRed, component4.red.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveGreen, component4.green.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveBlue, component4.blue.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveHueVsHue, component4.hueVsHue.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveHueVsSat, component4.hueVsSat.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveLumVsSat, component4.lumVsSat.value.GetTexture());
				material.SetTexture(ShaderConstants._CurveSatVsSat, component4.satVsSat.value.GetTexture());
				if (flag)
				{
					material.shaderKeywords = null;
					if (component8.mode.value > TonemappingMode.None)
					{
						material.EnableKeyword("_TONEMAP_UE4");
					}
					else
					{
						material.DisableKeyword("_TONEMAP_UE4");
					}
					if (cameraData.isHDROutputActive)
					{
						UniversalRenderPipeline.GetHDROutputLuminanceParameters(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, component8, out var hdrOutputParameters);
						UniversalRenderPipeline.GetHDROutputGradingParameters(component8, out var hdrOutputParameters2);
						material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, hdrOutputParameters);
						material.SetVector(ShaderPropertyId.hdrOutputGradingParams, hdrOutputParameters2);
						HDROutputUtils.ConfigureHDROutput(material, cameraData.hdrDisplayColorGamut, HDROutputUtils.Operation.ColorConversion);
					}
				}
				cameraData.xr.StopSinglePass(commandBuffer);
				if (cameraData.xr.supportsFoveatedRendering)
				{
					commandBuffer.SetFoveatedRenderingMode(FoveatedRenderingMode.Disabled);
				}
				Blitter.BlitCameraTexture(commandBuffer, internalLutTarget, internalLutTarget, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, material, 0);
				cameraData.xr.StartSinglePass(commandBuffer);
			}
		}

		internal void Render(RenderGraph renderGraph, out TextureHandle internalColorLut, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2647))
			{
				WrappersManagerImpl.GetPatch(2647).__Gen_Wrap_847(this, renderGraph, out internalColorLut, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Color Lut Pass", out passData, profilingSampler);
			ConfigureDescriptor(in renderingData.postProcessingData, out var descriptor, out var _);
			internalColorLut = UniversalRenderer.CreateRenderGraphTexture(renderGraph, descriptor, "_InternalGradingLut", clear: true);
			passData.internalLut = renderGraphBuilder.UseColorBuffer(in internalColorLut, 0);
			passData.lutBuilderLdr = m_LutBuilderLdr;
			passData.lutBuilderHdr = m_LutBuilderHdr;
			passData.renderingData = renderingData;
			passData.allowColorGradingACESHDR = m_AllowColorGradingACESHDR;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				ExecutePass(context.renderContext, data, ref data.renderingData, data.internalLut);
			});
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(754))
			{
				WrappersManagerImpl.GetPatch(754).__Gen_Wrap_1(this);
				return;
			}
			CoreUtils.Destroy(m_LutBuilderLdr);
			CoreUtils.Destroy(m_LutBuilderHdr);
		}
	}
}

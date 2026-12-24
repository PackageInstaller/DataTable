namespace UnityEngine.Rendering.Universal
{
	internal class PostProcessPass : ScriptableRenderPass
	{
		private class MaterialLibrary
		{
			public readonly Material stopNaN;

			public readonly Material subpixelMorphologicalAntialiasing;

			public readonly Material gaussianDepthOfField;

			public readonly Material bokehDepthOfField;

			public readonly Material bokehProDepthOfField;

			public readonly Material simpleDepthOfField;

			public readonly Material cameraMotionBlur;

			public readonly Material paniniProjection;

			public readonly Material bloom;

			public readonly Material temporalAntialiasing;

			public readonly Material scalingSetup;

			public readonly Material easu;

			public readonly Material uber;

			public readonly Material finalPass;

			public readonly Material lensFlareDataDriven;

			public readonly Material highqualityBloom45;

			public readonly Material highqualityBloom35;

			public readonly Material radialBlur;

			public readonly Material effectMerge;

			public MaterialLibrary(PostProcessData data)
			{
				stopNaN = Load(data.shaders.stopNanPS);
				subpixelMorphologicalAntialiasing = Load(data.shaders.subpixelMorphologicalAntialiasingPS);
				gaussianDepthOfField = Load(data.shaders.gaussianDepthOfFieldPS);
				bokehDepthOfField = Load(data.shaders.bokehDepthOfFieldPS);
				bokehProDepthOfField = Load(data.shaders.bokehProDepthOfFieldPS);
				simpleDepthOfField = Load(data.shaders.simpleDepthOfFieldPS);
				cameraMotionBlur = Load(data.shaders.cameraMotionBlurPS);
				paniniProjection = Load(data.shaders.paniniProjectionPS);
				bloom = Load(data.shaders.bloomPS);
				temporalAntialiasing = Load(data.shaders.temporalAntialiasingPS);
				scalingSetup = Load(data.shaders.scalingSetupPS);
				easu = Load(data.shaders.easuPS);
				uber = Load(data.shaders.uberPostPS);
				finalPass = Load(data.shaders.finalPostPassPS);
				lensFlareDataDriven = Load(data.shaders.LensFlareDataDrivenPS);
				highqualityBloom35 = Load(data.shaders.highQualityBloomPS35);
				radialBlur = Load(data.shaders.radialBlurPS);
				effectMerge = Load(data.shaders.effectMergePS);
			}

			private Material Load(Shader shader)
			{
				if (WrappersManagerImpl.IsPatched(2067))
				{
					return WrappersManagerImpl.GetPatch(2067).__Gen_Wrap_448(this, shader);
				}
				if (shader == null)
				{
					Debug.LogErrorFormat("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
					return null;
				}
				if (!shader.isSupported)
				{
					return null;
				}
				return CoreUtils.CreateEngineMaterial(shader);
			}

			internal void Cleanup()
			{
				if (WrappersManagerImpl.IsPatched(756))
				{
					WrappersManagerImpl.GetPatch(756).__Gen_Wrap_1(this);
					return;
				}
				CoreUtils.Destroy(stopNaN);
				CoreUtils.Destroy(subpixelMorphologicalAntialiasing);
				CoreUtils.Destroy(gaussianDepthOfField);
				CoreUtils.Destroy(bokehDepthOfField);
				CoreUtils.Destroy(bokehProDepthOfField);
				CoreUtils.Destroy(simpleDepthOfField);
				CoreUtils.Destroy(cameraMotionBlur);
				CoreUtils.Destroy(paniniProjection);
				CoreUtils.Destroy(bloom);
				CoreUtils.Destroy(temporalAntialiasing);
				CoreUtils.Destroy(scalingSetup);
				CoreUtils.Destroy(easu);
				CoreUtils.Destroy(uber);
				CoreUtils.Destroy(finalPass);
				CoreUtils.Destroy(lensFlareDataDriven);
				CoreUtils.Destroy(highqualityBloom35);
				CoreUtils.Destroy(radialBlur);
			}
		}

		public static class ShaderConstants
		{
			public static readonly int _TempTarget = Shader.PropertyToID("_TempTarget");

			public static readonly int _TempTarget2 = Shader.PropertyToID("_TempTarget2");

			public static readonly int _StencilRef = Shader.PropertyToID("_StencilRef");

			public static readonly int _StencilMask = Shader.PropertyToID("_StencilMask");

			public static readonly int _FullCoCTexture = Shader.PropertyToID("_FullCoCTexture");

			public static readonly int _HalfCoCTexture = Shader.PropertyToID("_HalfCoCTexture");

			public static readonly int _DofTexture = Shader.PropertyToID("_DofTexture");

			public static readonly int _CoCParams = Shader.PropertyToID("_CoCParams");

			public static readonly int _CoCParams2 = Shader.PropertyToID("_CoCParams2");

			public static readonly int _BokehKernel = Shader.PropertyToID("_BokehKernel");

			public static readonly int _BokehConstants = Shader.PropertyToID("_BokehConstants");

			public static readonly int _CoCClamp = Shader.PropertyToID("_CoCClamp");

			public static readonly int _BokehDebugShowRegions = Shader.PropertyToID("_BokehDebugShowRegions");

			public static readonly int _BokehProRcpAspect = Shader.PropertyToID("_BokehProRcpAspect");

			public static readonly int _BokehProNGon = Shader.PropertyToID("_BokehProNGon");

			public static readonly int _PongTexture = Shader.PropertyToID("_PongTexture");

			public static readonly int _PingTexture = Shader.PropertyToID("_PingTexture");

			public static readonly int _SourceSize = Shader.PropertyToID("_SourceSize");

			public static readonly int _Metrics = Shader.PropertyToID("_Metrics");

			public static readonly int _AreaTexture = Shader.PropertyToID("_AreaTexture");

			public static readonly int _SearchTexture = Shader.PropertyToID("_SearchTexture");

			public static readonly int _EdgeTexture = Shader.PropertyToID("_EdgeTexture");

			public static readonly int _BlendTexture = Shader.PropertyToID("_BlendTexture");

			public static readonly int _ColorTexture = Shader.PropertyToID("_ColorTexture");

			public static readonly int _Params = Shader.PropertyToID("_Params");

			public static readonly int _Params_CharacterOnly = Shader.PropertyToID("_Params_CharacterOnly");

			public static readonly int _SourceTexLowMip = Shader.PropertyToID("_SourceTexLowMip");

			public static readonly int _Bloom_Params = Shader.PropertyToID("_Bloom_Params");

			public static readonly int _Bloom_Params_CharacterOnly = Shader.PropertyToID("_Bloom_Params_CharacterOnly");

			public static readonly int _Bloom_RGBM = Shader.PropertyToID("_Bloom_RGBM");

			public static readonly int _Bloom_Texture = Shader.PropertyToID("_Bloom_Texture");

			public static readonly int _SceneBaseColorRT = Shader.PropertyToID("_SceneBaseColorRT");

			public static readonly int _SceneTempRT = Shader.PropertyToID("_SceneTempRT");

			public static readonly int _EffectTempRT = Shader.PropertyToID("_EffectTempRT");

			public static readonly int _EffectUnjitterUV = Shader.PropertyToID("_EffectUnjitterUV");

			public static readonly int _LensDirt_Texture = Shader.PropertyToID("_LensDirt_Texture");

			public static readonly int _LensDirt_Params = Shader.PropertyToID("_LensDirt_Params");

			public static readonly int _LensDirt_Intensity = Shader.PropertyToID("_LensDirt_Intensity");

			public static readonly int _Twitch_Params = Shader.PropertyToID("_Twitch_Params");

			public static readonly int _Distort_Custom_Params = Shader.PropertyToID("_Distort_Custom_Params");

			public static readonly int _Distort_VelocityFlow_Params = Shader.PropertyToID("_Distort_VelocityFlow_Params");

			public static readonly int _Distort_Custom_WarpTex = Shader.PropertyToID("_Distort_Custom_WarpTex");

			public static readonly int _Distort_Custom_WarpTexTilingOffset = Shader.PropertyToID("_Distort_Custom_WarpTexTilingOffset");

			public static readonly int _Distort_Custom_WarpMask = Shader.PropertyToID("_Distort_Custom_WarpMask");

			public static readonly int _Glitch_Params1 = Shader.PropertyToID("_Glitch_Params1");

			public static readonly int _Glitch_Line_Params = Shader.PropertyToID("_Glitch_Line_Params");

			public static readonly int _ScreenTex = Shader.PropertyToID("_ScreenTex");

			public static readonly int _Screen_Texture_Tiling = Shader.PropertyToID("_Screen_Texture_Tiling");

			public static readonly int _Screen_Tex_UV_Speed = Shader.PropertyToID("_Screen_Tex_UV_Speed");

			public static readonly int _StripesTex = Shader.PropertyToID("_StripesTex");

			public static readonly int _Screen_Texture_Color = Shader.PropertyToID("_Screen_Texture_Color");

			public static readonly int _Stripes_Texture_Tiling = Shader.PropertyToID("_Stripes_Texture_Tiling");

			public static readonly int _Stripes_Tex_UV_Speed = Shader.PropertyToID("_Stripes_Tex_UV_Speed");

			public static readonly int _Screen_Texture_Params = Shader.PropertyToID("_Screen_Texture_Params");

			public static readonly int _Screen_Texture_Params1 = Shader.PropertyToID("_Screen_Texture_Params1");

			public static readonly int _AlphaIntensity_Params = Shader.PropertyToID("_AlphaIntensity_Params");

			public static readonly int _Glitch_Block_AddTex1 = Shader.PropertyToID("_AddTex1");

			public static readonly int _Glitch_Block_AddTex2 = Shader.PropertyToID("_AddTex2");

			public static readonly int _Glitch_Block_Color1 = Shader.PropertyToID("_Glitch_Block_Color1");

			public static readonly int _Glitch_Block_Params1 = Shader.PropertyToID("_Glitch_Block_Params1");

			public static readonly int _Glitch_Block_Color2 = Shader.PropertyToID("_Glitch_Block_Color2");

			public static readonly int _Glitch_Block_Params2 = Shader.PropertyToID("_Glitch_Block_Params2");

			public static readonly int _Glitch_Block_Params3 = Shader.PropertyToID("_Glitch_Block_Params3");

			public static readonly int _Glitch_Block_Params4 = Shader.PropertyToID("_Glitch_Block_Params4");

			public static readonly int _Glitch_Block_Params5 = Shader.PropertyToID("_Glitch_Block_Params5");

			public static readonly int _RGB_SPLIT_Glitch_Params = Shader.PropertyToID("_RGB_SPLIT_Glitch_Params");

			public static readonly int _SCROLL_LINE_Params = Shader.PropertyToID("_SCROLL_LINE_Params");

			public static readonly int _SCROLL_MASK_Params = Shader.PropertyToID("_SCROLL_MASK_Params");

			public static readonly int _Distortion_Params1 = Shader.PropertyToID("_Distortion_Params1");

			public static readonly int _Distortion_Params2 = Shader.PropertyToID("_Distortion_Params2");

			public static readonly int _Chroma_Params = Shader.PropertyToID("_Chroma_Params");

			public static readonly int _Vignette_Params1 = Shader.PropertyToID("_Vignette_Params1");

			public static readonly int _Vignette_Params2 = Shader.PropertyToID("_Vignette_Params2");

			public static readonly int _Vignette_ParamsXR = Shader.PropertyToID("_Vignette_ParamsXR");

			public static readonly int _GrayScale_Params = Shader.PropertyToID("_GrayScale_Params");

			public static readonly int _GrayScale_Color1 = Shader.PropertyToID("_GrayScale_Color1");

			public static readonly int _GrayScale_Color2 = Shader.PropertyToID("_GrayScale_Color2");

			public static readonly int _Lut_Params = Shader.PropertyToID("_Lut_Params");

			public static readonly int _UserLut_Params = Shader.PropertyToID("_UserLut_Params");

			public static readonly int _InternalLut = Shader.PropertyToID("_InternalLut");

			public static readonly int _InternalLut_Char = Shader.PropertyToID("_InternalLut_Char");

			public static readonly int _UserLut = Shader.PropertyToID("_UserLut");

			public static readonly int _DownSampleScaleFactor = Shader.PropertyToID("_DownSampleScaleFactor");

			public static readonly int _FlareOcclusionRemapTex = Shader.PropertyToID("_FlareOcclusionRemapTex");

			public static readonly int _FlareOcclusionTex = Shader.PropertyToID("_FlareOcclusionTex");

			public static readonly int _FlareOcclusionIndex = Shader.PropertyToID("_FlareOcclusionIndex");

			public static readonly int _FlareTex = Shader.PropertyToID("_FlareTex");

			public static readonly int _FlareColorValue = Shader.PropertyToID("_FlareColorValue");

			public static readonly int _FlareData0 = Shader.PropertyToID("_FlareData0");

			public static readonly int _FlareData1 = Shader.PropertyToID("_FlareData1");

			public static readonly int _FlareData2 = Shader.PropertyToID("_FlareData2");

			public static readonly int _FlareData3 = Shader.PropertyToID("_FlareData3");

			public static readonly int _FlareData4 = Shader.PropertyToID("_FlareData4");

			public static readonly int _FlareData5 = Shader.PropertyToID("_FlareData5");

			public static readonly int _RRTSatFactor = Shader.PropertyToID("_RRTSatFactor");

			public static readonly int _ODTSatFactor = Shader.PropertyToID("_ODTSatFactor");

			public static readonly int _ACESParamA = Shader.PropertyToID("_ACESParamA");

			public static readonly int _ACESParamB = Shader.PropertyToID("_ACESParamB");

			public static readonly int _ACESParamC = Shader.PropertyToID("_ACESParamC");

			public static readonly int _ACESParamD = Shader.PropertyToID("_ACESParamD");

			public static readonly int _ACESParamE = Shader.PropertyToID("_ACESParamE");

			public static readonly int _CustomToneCurve = Shader.PropertyToID("_CustomToneCurve");

			public static readonly int _ToeSegmentA = Shader.PropertyToID("_ToeSegmentA");

			public static readonly int _ToeSegmentB = Shader.PropertyToID("_ToeSegmentB");

			public static readonly int _MidSegmentA = Shader.PropertyToID("_MidSegmentA");

			public static readonly int _MidSegmentB = Shader.PropertyToID("_MidSegmentB");

			public static readonly int _ShoSegmentA = Shader.PropertyToID("_ShoSegmentA");

			public static readonly int _ShoSegmentB = Shader.PropertyToID("_ShoSegmentB");

			public static readonly int _Variants = Shader.PropertyToID("_Variants");

			public static readonly int _FullscreenProjMat = Shader.PropertyToID("_FullscreenProjMat");

			public static readonly int _SpecialContrast = Shader.PropertyToID("_SpecialContrast");

			public static int[] _BloomMipUp;

			public static int[] _BloomMipDown;
		}

		private static class RadialBlurShaderParams
		{
			public static int center = Shader.PropertyToID("_Center");

			public static int intensity = Shader.PropertyToID("_Intensity");

			public static int delay = Shader.PropertyToID("_Delay");

			public static int sampleCount = Shader.PropertyToID("_SampleCount");
		}

		internal struct Keyword
		{
			internal string name;

			internal bool enabled;

			internal Keyword(string name, bool enabled)
			{
				this.name = name;
				this.enabled = enabled;
			}
		}

		public enum HighQualityBloomName
		{
			First,
			Second,
			Effect
		}

		internal enum ShaderRenderPass
		{
			Presample,
			Downsample,
			Upsample,
			Composite,
			Debug
		}

		internal enum MaterialKeywords
		{
			Bloom,
			LensSurface,
			LensFlare,
			Glare1,
			DebugRawBloom,
			DebugRawLensFlare,
			DebugRawGlare,
			DebugBloom,
			DebugLensFlare,
			DebugGlare,
			DebugComposite,
			LegacyBlit,
			RenderPriorityQuality,
			Natural,
			Glare2,
			Glare3,
			Glare4,
			Null,
			RenderPriorityBalanced,
			HQAntiFlickerFilter
		}

		internal static class ShaderProperties
		{
			internal class DefaultProperty
			{
				protected string _name;

				protected int _id;

				internal string name
				{
					get
					{
						if (WrappersManagerImpl.IsPatched(2068))
						{
							return WrappersManagerImpl.GetPatch(2068).__Gen_Wrap_671(this);
						}
						return _name;
					}
				}

				internal int id
				{
					get
					{
						if (WrappersManagerImpl.IsPatched(2030))
						{
							return WrappersManagerImpl.GetPatch(2030).__Gen_Wrap_12(this);
						}
						return _id;
					}
				}

				internal DefaultProperty(string name)
				{
					_name = name;
					_id = Shader.PropertyToID(name);
				}
			}

			internal sealed class CBufferProperty : DefaultProperty
			{
				private int _index;

				private int _size;

				internal int index
				{
					get
					{
						if (WrappersManagerImpl.IsPatched(2069))
						{
							return WrappersManagerImpl.GetPatch(2069).__Gen_Wrap_12(this);
						}
						return _index;
					}
				}

				internal int size
				{
					get
					{
						if (WrappersManagerImpl.IsPatched(2070))
						{
							return WrappersManagerImpl.GetPatch(2070).__Gen_Wrap_12(this);
						}
						return _size;
					}
				}

				internal CBufferProperty(string name, int index, int size)
					: base("")
				{
					_name = name;
					_id = Shader.PropertyToID(name);
					_index = index;
					_size = size;
				}
			}

			internal static readonly CBufferProperty screenSize = new CBufferProperty("_DisplaySize", 0, 2);

			internal static readonly CBufferProperty singlePassStereoScale = new CBufferProperty("_SinglePassStereoScale", 65, 1);

			internal static readonly CBufferProperty viewMatrix = new CBufferProperty("_MKViewMatrix", 49, 16);

			internal static readonly DefaultProperty cArgBuffer = new DefaultProperty("_CArgBuffer");

			internal static readonly DefaultProperty sourceTex = new DefaultProperty("_SourceTex");

			internal static readonly DefaultProperty targetTex = new DefaultProperty("_TargetTex");

			internal static readonly DefaultProperty copyTargetTex = new DefaultProperty("_CopyTargetTex");

			internal static readonly DefaultProperty bloomTex = new DefaultProperty("_BloomTex");

			internal static readonly DefaultProperty bloomTexSecond = new DefaultProperty("_BloomTexSecond");

			internal static readonly DefaultProperty bloomTexEffect = new DefaultProperty("_BloomTexEffect");

			internal static readonly DefaultProperty bloomPhoneMaskEnabled = new DefaultProperty("_BloomPhoneMaskEnabled");

			internal static readonly DefaultProperty bloomExcludeEffectEnabled = new DefaultProperty("_BloomExcludeEffectEnabled");

			internal static readonly DefaultProperty effectBloomCompositeEnabled = new DefaultProperty("_EffectBloomCompositeEnabled");

			internal static readonly DefaultProperty effectBloomIntensity = new DefaultProperty("_EffectBloomIntensity");

			internal static readonly DefaultProperty effectBlooming = new DefaultProperty("_EffectBlooming");

			internal static readonly DefaultProperty suppressCharacterOutlineBloom = new DefaultProperty("_SuppressCharacterOutlineBloom");

			internal static readonly DefaultProperty bloomTargetTex = new DefaultProperty("_BloomTargetTex");

			internal static readonly CBufferProperty bloomSpread = new CBufferProperty("_BloomSpread", 3, 1);

			internal static readonly CBufferProperty bloomThreshold = new CBufferProperty("_BloomThreshold", 0, 2);

			internal static readonly CBufferProperty lumaScale = new CBufferProperty("_LumaScale", 2, 1);

			internal static readonly CBufferProperty bloomIntensity = new CBufferProperty("_BloomIntensity", 4, 1);

			internal static readonly CBufferProperty blooming = new CBufferProperty("_Blooming", 5, 1);

			internal static readonly DefaultProperty higherMipBloomTex = new DefaultProperty("_HigherMipBloomTex");

			internal static readonly CBufferProperty resolutionScale = new CBufferProperty("_ResolutionScale", 38, 2);

			internal static readonly CBufferProperty renderTargetSize = new CBufferProperty("_RenderTargetSize", 38, 2);

			internal static readonly CBufferProperty bloomTint = new CBufferProperty("_BloomTint", 69, 3);

			internal static readonly CBufferProperty bloomingChar = new CBufferProperty("_BloomingChar", 72, 1);

			internal static readonly CBufferProperty bloomThresholdChar = new CBufferProperty("_BloomThreshold_Char", 73, 2);

			internal static readonly CBufferProperty bloomIntensityChar = new CBufferProperty("_BloomIntensity_Char", 75, 1);

			internal static readonly DefaultProperty lensSurfaceDirtTex = new DefaultProperty("_LensSurfaceDirtTex");

			internal static readonly DefaultProperty lensSurfaceDirtTex2 = new DefaultProperty("_LensSurfaceDirtTex2");

			internal static readonly DefaultProperty lensSurfaceDiffractionTex = new DefaultProperty("_LensSurfaceDiffractionTex");

			internal static readonly DefaultProperty lensSurfaceDiffractionTex2 = new DefaultProperty("_LensSurfaceDiffractionTex2");

			internal static readonly CBufferProperty lensSurfaceDirtIntensity = new CBufferProperty("_LensSurfaceDirtIntensity", 6, 1);

			internal static readonly CBufferProperty lensSurfaceDiffractionIntensity = new CBufferProperty("_LensSurfaceDiffractionIntensity", 7, 1);

			internal static readonly CBufferProperty lensSurfaceDirtTexST = new CBufferProperty("_LensSurfaceDirtTex_ST", 44, 4);

			internal static readonly CBufferProperty lensFlareThreshold = new CBufferProperty("_LensFlareThreshold", 8, 2);

			internal static readonly CBufferProperty lensFlareGhostParams = new CBufferProperty("_LensFlareGhostParams", 10, 4);

			internal static readonly CBufferProperty lensFlareHaloParams = new CBufferProperty("_LensFlareHaloParams", 14, 3);

			internal static readonly DefaultProperty lensFlareTex = new DefaultProperty("_LensFlareTex");

			internal static readonly DefaultProperty lensFlareTargetTex = new DefaultProperty("_LensFlareTargetTex");

			internal static readonly CBufferProperty lensFlareSpread = new CBufferProperty("_LensFlareSpread", 17, 1);

			internal static readonly CBufferProperty lensFlareChromaticAberration = new CBufferProperty("_LensFlareChromaticAberration", 18, 1);

			internal static readonly DefaultProperty lensFlareColorRamp = new DefaultProperty("_LensFlareColorRamp");

			internal static readonly CBufferProperty glareThreshold = new CBufferProperty("_GlareThreshold", 19, 2);

			internal static readonly CBufferProperty glareBlend = new CBufferProperty("_GlareBlend", 33, 1);

			internal static readonly CBufferProperty glareGlobalIntensity = new CBufferProperty("_GlareGlobalIntensity", 33, 1);

			internal static readonly CBufferProperty glareIntensity = new CBufferProperty("_GlareIntensity", 34, 4);

			internal static readonly CBufferProperty glareScattering = new CBufferProperty("_GlareScattering", 21, 4);

			internal static readonly CBufferProperty glareDirection01 = new CBufferProperty("_GlareDirection01", 25, 4);

			internal static readonly CBufferProperty glareDirection23 = new CBufferProperty("_GlareDirection23", 29, 4);

			internal static readonly CBufferProperty glareOffset = new CBufferProperty("_GlareOffset", 40, 4);

			internal static readonly DefaultProperty glare0Tex = new DefaultProperty("_Glare0Tex");

			internal static readonly DefaultProperty glare0TargetTex = new DefaultProperty("_Glare0TargetTex");

			internal static readonly DefaultProperty glare1Tex = new DefaultProperty("_Glare1Tex");

			internal static readonly DefaultProperty glare1TargetTex = new DefaultProperty("_Glare1TargetTex");

			internal static readonly DefaultProperty glare2Tex = new DefaultProperty("_Glare2Tex");

			internal static readonly DefaultProperty glare2TargetTex = new DefaultProperty("_Glare2TargetTex");

			internal static readonly DefaultProperty glare3Tex = new DefaultProperty("_Glare3Tex");

			internal static readonly DefaultProperty glare3TargetTex = new DefaultProperty("_Glare3TargetTex");
		}

		internal static class CommandBufferProperties
		{
			internal static readonly string commandBufferName = "MK Glow";

			internal static readonly string selectiveRenderBuffer = "_SelectiveRenderBuffer";

			internal static readonly string depthBuffer = "_DepthBuffer";

			internal static readonly string bloomDownsampleBuffer = "_BloomDownsampleBuffer";

			internal static readonly string bloomUpsampleBuffer = "_BloomUpsampleBuffer";

			internal static readonly string bloomDownsampleBufferSecond = "_BloomDownsampleBufferSecond";

			internal static readonly string bloomUpsampleBufferSecond = "_BloomUpsampleBufferSecond";

			internal static readonly string bloomDownsampleBufferEffect = "_BloomDownsampleBufferEffect";

			internal static readonly string bloomUpsampleBufferEffect = "_BloomUpsampleBufferEffect";

			internal static readonly string sourceBuffer = "_SourceBuffer";

			internal static readonly string splitThreshold = "_SPLIT_THRESHOLD";

			internal static readonly string glareDownsampleBuffer0 = "GlareDownsampleBuffer0";

			internal static readonly string glareDownsampleBuffer1 = "GlareDownsampleBuffer1";

			internal static readonly string glareDownsampleBuffer2 = "GlareDownsampleBuffer2";

			internal static readonly string glareDownsampleBuffer3 = "GlareDownsampleBuffer3";

			internal static readonly string glareUpsampleBuffer0 = "GlareUpsampleBuffer0";

			internal static readonly string glareUpsampleBuffer1 = "GlareUpsampleBuffer1";

			internal static readonly string glareUpsampleBuffer2 = "GlareUpsampleBuffer2";

			internal static readonly string glareUpsampleBuffer3 = "GlareUpsampleBuffer3";

			internal static readonly string lensFlareDownsampleBuffer = "LensFlareDownsampleBuffer";

			internal static readonly string lensFlareUpsampleBuffer = "LensFlareUpsampleBuffer";

			internal static readonly string sampleDownsample = "Downsample";

			internal static readonly string samplePreSample = "Presample";

			internal static readonly string sampleUpsample = "Upsample";

			internal static readonly string sampleComposite = "Composite";

			internal static readonly string sampleCreateBuffers = "Create Mip Buffers";

			internal static readonly string sampleClearBuffers = "Clear Mip Buffers";

			internal static readonly string sampleSetup = "Setup Constant Buffer";

			internal static readonly string sampleCopySource = "Copy Source";

			internal static readonly string sampleReplacement = "Render Replacement";

			internal static readonly string samplePrepare = "Prepare";
		}

		internal sealed class RenderContext : IDimension
		{
			private RenderTextureDescriptor _descriptor;

			public RenderTextureDescriptor descriptor
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2047))
					{
						return WrappersManagerImpl.GetPatch(2047).__Gen_Wrap_619(this);
					}
					return _descriptor;
				}
			}

			public RenderDimension renderDimension
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2055))
					{
						return WrappersManagerImpl.GetPatch(2055).__Gen_Wrap_664(this);
					}
					return new RenderDimension(_descriptor.width, _descriptor.height);
				}
			}

			public bool enableRandomWrite
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2071))
					{
						return WrappersManagerImpl.GetPatch(2071).__Gen_Wrap_0(this);
					}
					return _descriptor.enableRandomWrite;
				}
			}

			public int width
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2026))
					{
						return WrappersManagerImpl.GetPatch(2026).__Gen_Wrap_12(this);
					}
					return _descriptor.width;
				}
			}

			public int height
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2027))
					{
						return WrappersManagerImpl.GetPatch(2027).__Gen_Wrap_12(this);
					}
					return _descriptor.height;
				}
			}

			internal RenderContext()
			{
				_descriptor = default;
				_descriptor.msaaSamples = 1;
				_descriptor.useMipMap = false;
				_descriptor.autoGenerateMips = false;
				_descriptor.mipCount = 1;
			}

			internal void SinglePassStereoAdjustWidth(bool stereoEnabled)
			{
				if (WrappersManagerImpl.IsPatched(2025))
				{
					WrappersManagerImpl.GetPatch(2025).__Gen_Wrap_30(this, stereoEnabled);
				}
				else
				{
					_descriptor.width = _descriptor.width;
				}
			}

			internal void UpdateRenderContext(CameraData cameraData, RenderTextureFormat format, int depthBufferBits, bool enableRandomWrite, RenderDimension dimension)
			{
				if (WrappersManagerImpl.IsPatched(2017))
				{
					WrappersManagerImpl.GetPatch(2017).__Gen_Wrap_647(this, cameraData, format, depthBufferBits, enableRandomWrite, dimension);
					return;
				}
				_descriptor.dimension = TextureDimension.Tex2D;
				_descriptor.vrUsage = VRTextureUsage.None;
				_descriptor.volumeDepth = 1;
				_descriptor.colorFormat = format;
				_descriptor.depthBufferBits = depthBufferBits;
				_descriptor.enableRandomWrite = enableRandomWrite;
				_descriptor.width = dimension.width;
				_descriptor.height = dimension.height;
				_descriptor.memoryless = RenderTextureMemoryless.None;
				_descriptor.sRGB = true;
				_descriptor.useDynamicScale = false;
			}
		}

		internal abstract class Presets
		{
			internal static void SetLensFlarePreset(HighQualityBloom.LensFlareStyle lensFlareStyle, HighQualityBloom settings)
			{
				if (WrappersManagerImpl.IsPatched(2034))
				{
					WrappersManagerImpl.GetPatch(2034).__Gen_Wrap_653(lensFlareStyle, settings);
					return;
				}
				switch (lensFlareStyle)
				{
				case HighQualityBloom.LensFlareStyle.Average:
					settings.SetLensFlareGhostFade(7.5f);
					settings.SetLensFlareGhostCount(3);
					settings.SetLensFlareGhostDispersal(0.67f);
					settings.SetLensFlareHaloFade(7.5f);
					settings.SetLensFlareHaloSize(0.5f);
					break;
				case HighQualityBloom.LensFlareStyle.MultiAverage:
					settings.SetLensFlareGhostFade(7.5f);
					settings.SetLensFlareGhostCount(4);
					settings.SetLensFlareGhostDispersal(0.4f);
					settings.SetLensFlareHaloFade(7.5f);
					settings.SetLensFlareHaloSize(0.5f);
					break;
				case HighQualityBloom.LensFlareStyle.Old:
					settings.SetLensFlareGhostFade(7.5f);
					settings.SetLensFlareGhostCount(3);
					settings.SetLensFlareGhostDispersal(-1f);
					settings.SetLensFlareHaloFade(7.5f);
					settings.SetLensFlareHaloSize(0.5f);
					break;
				case HighQualityBloom.LensFlareStyle.OldFocused:
					settings.SetLensFlareGhostFade(7.5f);
					settings.SetLensFlareGhostCount(3);
					settings.SetLensFlareGhostDispersal(-0.75f);
					settings.SetLensFlareHaloFade(7.5f);
					settings.SetLensFlareHaloSize(0.2f);
					break;
				case HighQualityBloom.LensFlareStyle.Distorted:
					settings.SetLensFlareGhostFade(7.5f);
					settings.SetLensFlareGhostCount(3);
					settings.SetLensFlareGhostDispersal(0.62f);
					settings.SetLensFlareHaloFade(7.5f);
					settings.SetLensFlareHaloSize(0.56f);
					break;
				}
			}

			internal static void SetGlarePreset(HighQualityBloom.GlareStyle glareStyle, HighQualityBloom settings)
			{
				if (WrappersManagerImpl.IsPatched(2036))
				{
					WrappersManagerImpl.GetPatch(2036).__Gen_Wrap_655(glareStyle, settings);
					return;
				}
				switch (glareStyle)
				{
				case HighQualityBloom.GlareStyle.Line:
					settings.SetGlareStreaks(1);
					settings.SetGlareSample0Angle(90f);
					settings.SetGlareSample0Scattering(5f);
					settings.SetGlareSample0Offset(0f);
					settings.SetGlareSample0Intensity(1f);
					break;
				case HighQualityBloom.GlareStyle.Tri:
					settings.SetGlareStreaks(3);
					settings.SetGlareSample0Angle(0f);
					settings.SetGlareSample0Scattering(2.5f);
					settings.SetGlareSample0Offset(2.5f);
					settings.SetGlareSample0Intensity(1f);
					settings.SetGlareSample1Angle(120f);
					settings.SetGlareSample1Scattering(2.5f);
					settings.SetGlareSample1Offset(2.5f);
					settings.SetGlareSample1Intensity(1f);
					settings.SetGlareSample2Angle(240f);
					settings.SetGlareSample2Scattering(2.5f);
					settings.SetGlareSample2Offset(2.5f);
					settings.SetGlareSample2Intensity(1f);
					break;
				case HighQualityBloom.GlareStyle.Cross:
					settings.SetGlareStreaks(2);
					settings.SetGlareSample0Angle(45f);
					settings.SetGlareSample0Scattering(5f);
					settings.SetGlareSample0Offset(0f);
					settings.SetGlareSample0Intensity(1f);
					settings.SetGlareSample1Angle(135f);
					settings.SetGlareSample1Scattering(5f);
					settings.SetGlareSample1Offset(0f);
					settings.SetGlareSample1Intensity(1f);
					break;
				default:
					settings.SetGlareStreaks(2);
					settings.SetGlareSample0Angle(60f);
					settings.SetGlareSample0Scattering(5f);
					settings.SetGlareSample0Offset(0f);
					settings.SetGlareSample0Intensity(1f);
					settings.SetGlareSample1Angle(120f);
					settings.SetGlareSample1Scattering(5f);
					settings.SetGlareSample1Offset(0f);
					settings.SetGlareSample1Intensity(1f);
					break;
				case HighQualityBloom.GlareStyle.Star:
					settings.SetGlareStreaks(3);
					settings.SetGlareSample0Angle(0f);
					settings.SetGlareSample0Scattering(5f);
					settings.SetGlareSample0Offset(0f);
					settings.SetGlareSample0Intensity(1f);
					settings.SetGlareSample1Angle(60f);
					settings.SetGlareSample1Scattering(5f);
					settings.SetGlareSample1Offset(0f);
					settings.SetGlareSample1Intensity(1f);
					settings.SetGlareSample2Angle(120f);
					settings.SetGlareSample2Scattering(5f);
					settings.SetGlareSample2Offset(0f);
					settings.SetGlareSample2Intensity(1f);
					break;
				case HighQualityBloom.GlareStyle.Flake:
					settings.SetGlareStreaks(4);
					settings.SetGlareSample0Angle(45f);
					settings.SetGlareSample0Scattering(5f);
					settings.SetGlareSample0Offset(0f);
					settings.SetGlareSample0Intensity(1f);
					settings.SetGlareSample1Angle(90f);
					settings.SetGlareSample1Scattering(5f);
					settings.SetGlareSample1Offset(0f);
					settings.SetGlareSample1Intensity(1f);
					settings.SetGlareSample2Angle(135f);
					settings.SetGlareSample2Scattering(5f);
					settings.SetGlareSample2Offset(0f);
					settings.SetGlareSample2Intensity(1f);
					settings.SetGlareSample3Angle(180f);
					settings.SetGlareSample3Scattering(5f);
					settings.SetGlareSample3Offset(0f);
					settings.SetGlareSample3Intensity(1f);
					break;
				case HighQualityBloom.GlareStyle.Custom:
					break;
				}
			}
		}

		private RenderTextureDescriptor m_Descriptor;

		private RTHandle m_Source;

		private RTHandle m_Destination;

		private RTHandle m_Depth;

		private RTHandle m_InternalLut;

		private RTHandle m_InternalLut_Char;

		private RTHandle m_MotionVectors;

		private RTHandle m_CameraTargetHandle;

		private RTHandle m_FullCoCTexture;

		private RTHandle m_DelayFrameTexture;

		private RTHandle m_HalfCoCTexture;

		private RTHandle m_PingTexture;

		private RTHandle m_PongTexture;

		private const int k_MaxKawaseLevels = 5;

		private RTHandle[] m_KawaseMips = new RTHandle[5];

		private RTHandle[] m_BloomMipDown;

		private RTHandle[] m_BloomMipUp;

		private RTHandle m_BlendTexture;

		private RTHandle m_EdgeColorTexture;

		private RTHandle m_EdgeStencilTexture;

		private RTHandle m_TempTarget;

		private RTHandle m_TempTarget2;

		private bool FIXINGGAMMA_ENABLE;

		private const string k_RenderPostProcessingTag = "Render PostProcessing Effects";

		private const string k_RenderFinalPostProcessingTag = "Render Final PostProcessing Pass";

		private const int k_BokehLowSampleCount = 24;

		private const int k_BokehHighSampleCount = 42;

		private const string k_BokehSampleCount24Keyword = "_BOKEH_SAMPLE_COUNT_24";

		private const string k_BokehQuarterResolutionKeyword = "_BOKEH_QUARTER_RESOLUTION";

		private static readonly ProfilingSampler m_ProfilingRenderPostProcessing = new ProfilingSampler("Render PostProcessing Effects");

		private static readonly ProfilingSampler m_ProfilingRenderFinalPostProcessing = new ProfilingSampler("Render Final PostProcessing Pass");

		private MaterialLibrary m_Materials;

		private PostProcessData m_Data;

		private DepthOfField m_DepthOfField;

		private MotionBlur m_MotionBlur;

		private PaniniProjection m_PaniniProjection;

		private Bloom m_Bloom;

		private ScreenTexture m_ScreenTexture;

		private Glitch m_Glitch;

		private RGBSplitGlitch m_RGBSplitGlitch;

		private ValueCurve m_ValueCurve;

		private Twitch m_Twitch;

		private DistortCustom m_DistortCustom;

		private LensDistortion m_LensDistortion;

		private ChromaticAberration m_ChromaticAberration;

		private Vignette m_Vignette;

		private ColorLookup m_ColorLookup;

		private ColorAdjustments m_ColorAdjustments;

		private Tonemapping m_Tonemapping;

		private HableCurve m_HableCurve;

		private FilmGrain m_FilmGrain;

		private GrayScale m_GrayScale;

		private HighQualityBloom m_HighQualityBloom;

		private SecondHighQualityBloom m_SecondHighQualityBloom;

		private EffectHighQualityBloom m_EffectHighQualityBloom;

		private RadialBlurPostProcess m_RadialBlur;

		private const int k_MaxPyramidSize = 16;

		private readonly GraphicsFormat m_DefaultHDRFormat;

		private bool m_UseRGBM;

		private readonly GraphicsFormat m_SMAAEdgeFormat;

		private readonly GraphicsFormat m_GaussianCoCFormat;

		private int m_DitheringTextureIndex;

		private RenderTargetIdentifier[] m_MRT2;

		private Vector4[] m_BokehKernel;

		private int m_BokehHash;

		private int m_BokehSampleCount;

		private float m_BokehMaxRadius;

		private float m_BokehRCPAspect;

		private bool m_BokehCoCLogged;

		private bool m_IsFinalPass;

		private bool m_HasFinalPass;

		private bool m_EnableColorEncodingIfNeeded;

		private bool m_UseFastSRGBLinearConversion;

		private bool m_SupportDataDrivenLensFlare;

		private bool m_ResolveToScreen;

		private bool m_UseSwapBuffer;

		private RTHandle m_ScalingSetupTarget;

		private RTHandle m_UpscaledTarget;

		private Material m_BlitMaterial;

		private UniversalRenderPipelineAsset urpAsset;

		private int frame;

		private bool isFirstDelayFrame = true;

		internal static readonly int k_ShaderPropertyId_ViewProjM = Shader.PropertyToID("_ViewProjM");

		internal static readonly int k_ShaderPropertyId_PrevViewProjM = Shader.PropertyToID("_PrevViewProjM");

		internal static readonly int k_ShaderPropertyId_ViewProjMStereo = Shader.PropertyToID("_ViewProjMStereo");

		internal static readonly int k_ShaderPropertyId_PrevViewProjMStereo = Shader.PropertyToID("_PrevViewProjMStereo");

		private float start;

		private bool once;

		private RenderTextureDescriptor m_SceneTempRTDescriptor;

		private RenderTextureDescriptor m_EffectTempRTDescriptor;

		private RTHandle m_SceneBaseColorRT;

		private RTHandle m_SceneTempRT;

		private RTHandle m_EffectTempRT;

		private Bloom m_EffectBloomConfig;

		private Tonemapping m_EffectTonemappingConfig;

		private const string k_SceneBaseColorRT = "_SceneBaseColorRT";

		private const string k_SceneempRT = "_SceneTempRT";

		private const string k_EffectTempRT = "_EffectTempRT";

		private Material radialBlurMaterial;

		private HighQualityBloom m_currenBloom;

		private HighQualityBloomName m_BloomIndex;

		private string m_name;

		private static readonly int _glareIterationsBase = 3;

		private static readonly Vector2 _referenceResolution = new Vector2(3840f, 2160f);

		private static readonly float _referenceAspectRatio = 0.5625f;

		private static readonly Vector2 _selectiveWorkflowThreshold = new Vector2(0.1f, 10f);

		private static readonly int miplevel = 11;

		private static readonly float naturalIntensityMult = 0.1f;

		private static readonly bool _defaultHDRFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.DefaultHDR);

		private static readonly bool _11R11G10BFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float);

		private static readonly bool _2A10R10G10BFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB2101010);

		private Material _renderMaterialNoGeometry;

		private Material _renderMaterialGeometry;

		private CommandBuffer _commandBuffer;

		private CameraData _cameraData;

		private HighQualityBloom.DebugView _debugView;

		private int _bloomIterations;

		private int _lensFlareIterations;

		private int _minIterations;

		private int _glareIterations;

		private int _currentRenderIndex;

		private float bloomUpsampleSpread;

		private float _lensFlareUpsampleSpread;

		private float _glareScatteringMult;

		private Vector2 _resolutionScale;

		private Vector2[] glareAngles = new Vector2[4];

		private List<RTHandle> _renderTargetsBundle;

		private List<MaterialKeywords> _renderKeywordsBundle;

		private List<MaterialKeywords> _renderKeywordsBundleCache;

		private List<int> _rtPoolRefCount = new List<int>();

		private List<RTHandle> _rtHandlePool = new List<RTHandle>();

		private RTHandle[] _bloomDownBuffer;

		private RTHandle[] _bloomUpBuffer;

		private RTHandle[] _lensFlareDownsampleBuffer;

		private RTHandle[] _lensFlareUpsampleBuffer;

		private RTHandle[] _glareDownsampleBuffer0;

		private RTHandle[] _glareDownsampleBuffer1;

		private RTHandle[] _glareDownsampleBuffer2;

		private RTHandle[] _glareDownsampleBuffer3;

		private RTHandle[] _glareUpsampleBuffer0;

		private RTHandle[] _glareUpsampleBuffer1;

		private RTHandle[] _glareUpsampleBuffer2;

		private RTHandle[] _glareUpsampleBuffer3;

		private RTHandle _highQualityBloomOutput;

		private RTHandle _sourceFrameBuffer;

		private RTHandle _destinationFrameBuffer;

		private RTHandle _selectiveRenderTarget;

		private bool _useGeometryShaders;

		private bool _useComputeShaders;

		private bool _useLensSurface;

		private bool _useLensFlare;

		private bool _useGlare;

		private RenderContext[] _sourceContext;

		private RenderContext[] _renderContext;

		private RenderTextureFormat _renderTextureFormat;

		private RenderTargetBinding rtBinding = new RenderTargetBinding(new RenderTargetIdentifier[1], new RenderBufferLoadAction[1] { RenderBufferLoadAction.DontCare }, new RenderBufferStoreAction[1], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);

		private Matrix4x4 worldToCameraMatrix;

		private float aspect;

		private int cameraWidth;

		private int cameraHeight;

		private Keyword[] _shaderKeywords = new Keyword[20]
		{
			new Keyword("_MK_BLOOM", enabled: false),
			new Keyword("_MK_LENS_SURFACE", enabled: false),
			new Keyword("_MK_LENS_FLARE", enabled: false),
			new Keyword("_MK_GLARE_1", enabled: false),
			new Keyword("_MK_DEBUG_RAW_BLOOM", enabled: false),
			new Keyword("_MK_DEBUG_RAW_LENS_FLARE", enabled: false),
			new Keyword("_MK_DEBUG_RAW_GLARE", enabled: false),
			new Keyword("_MK_DEBUG_BLOOM", enabled: false),
			new Keyword("_MK_DEBUG_LENS_FLARE", enabled: false),
			new Keyword("_MK_DEBUG_GLARE", enabled: false),
			new Keyword("_MK_DEBUG_COMPOSITE", enabled: false),
			new Keyword("_MK_LEGACY_BLIT", enabled: false),
			new Keyword("_MK_RENDER_PRIORITY_QUALITY", enabled: false),
			new Keyword("_MK_NATURAL", enabled: false),
			new Keyword("_MK_GLARE_2", enabled: false),
			new Keyword("_MK_GLARE_3", enabled: false),
			new Keyword("_MK_GLARE_4", enabled: false),
			new Keyword("", enabled: false),
			new Keyword("_MK_RENDER_PRIORITY_BALANCED", enabled: false),
			new Keyword("_MK_HQ_ANTI_FLICKER", enabled: false)
		};

		private static Mesh _fullScreenMesh;

		private static Mesh _screenMesh;

		private int m_BloomBaseWidthOverride;

		private int m_BloomBaseHeightOverride;

		private bool m_BloomExcludeEffect;

		private bool m_BloomCompositeEffect;

		private RTHandle m_EffectBloomResultRT;

		private float m_EffectBloomIntensityCached;

		private float m_EffectBloomingCached;

		private int _renderTargetCount;

		private static RenderTargetBinding[] _mrtBindingsSRP = new RenderTargetBinding[6]
		{
			new RenderTargetBinding(new RenderTargetIdentifier[1], new RenderBufferLoadAction[1] { RenderBufferLoadAction.DontCare }, new RenderBufferStoreAction[1], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare),
			new RenderTargetBinding(new RenderTargetIdentifier[2], new RenderBufferLoadAction[2]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[2], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare),
			new RenderTargetBinding(new RenderTargetIdentifier[3], new RenderBufferLoadAction[3]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[3], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare),
			new RenderTargetBinding(new RenderTargetIdentifier[4], new RenderBufferLoadAction[4]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[4], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare),
			new RenderTargetBinding(new RenderTargetIdentifier[5], new RenderBufferLoadAction[5]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[5], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare),
			new RenderTargetBinding(new RenderTargetIdentifier[6], new RenderBufferLoadAction[6]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[6], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare)
		};

		internal Material renderMaterialNoGeometry
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2005))
				{
					return WrappersManagerImpl.GetPatch(2005).__Gen_Wrap_82(this);
				}
				return _renderMaterialNoGeometry;
			}
		}

		internal RenderTextureFormat renderTextureFormat
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2006))
				{
					return WrappersManagerImpl.GetPatch(2006).__Gen_Wrap_644(this);
				}
				return _renderTextureFormat;
			}
		}

		public static Mesh fullscreenMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2007))
				{
					return WrappersManagerImpl.GetPatch(2007).__Gen_Wrap_32();
				}
				if (_fullScreenMesh != null)
				{
					return _fullScreenMesh;
				}
				float y = 1f;
				float y2 = 0f;
				_fullScreenMesh = new Mesh
				{
					name = "Fullscreen Quad"
				};
				_fullScreenMesh.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(1f, 1f, 0f)
				});
				_fullScreenMesh.SetUVs(0, new List<Vector2>
				{
					new Vector2(0f, y2),
					new Vector2(0f, y),
					new Vector2(1f, y2),
					new Vector2(1f, y)
				});
				_fullScreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
				_fullScreenMesh.UploadMeshData(markNoLongerReadable: true);
				return _fullScreenMesh;
			}
		}

		private static Mesh screenMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2008))
				{
					return WrappersManagerImpl.GetPatch(2008).__Gen_Wrap_32();
				}
				if (_screenMesh == null)
				{
					_screenMesh = new Mesh
					{
						name = "HighQualityBloomScreenMesh"
					};
					_screenMesh.SetVertices(new List<Vector3>
					{
						new Vector3(-1f, -1f, 0f),
						new Vector3(3f, -1f, 0f),
						new Vector3(-1f, 3f, 0f)
					});
					_screenMesh.SetIndices(new int[3] { 0, 1, 2 }, MeshTopology.Triangles, 0, calculateBounds: false);
					_screenMesh.UploadMeshData(markNoLongerReadable: false);
				}
				return _screenMesh;
			}
		}

		public PostProcessPass(RenderPassEvent evt, PostProcessData data, ref PostProcessParams postProcessParams)
		{
			frame = 0;
			isFirstDelayFrame = true;
			profilingSampler = new ProfilingSampler("PostProcessPass");
			renderPassEvent = evt;
			m_Data = data;
			m_Materials = new MaterialLibrary(data);
			urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R8G8_UNorm, FormatUsage.Render) && SystemInfo.graphicsDeviceVendor.ToLowerInvariant().Contains("arm"))
			{
				m_SMAAEdgeFormat = GraphicsFormat.R8G8_UNorm;
			}
			else
			{
				m_SMAAEdgeFormat = GraphicsFormat.R8G8B8A8_UNorm;
			}
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_UNorm, FormatUsage.Blend))
			{
				m_GaussianCoCFormat = GraphicsFormat.R16_UNorm;
			}
			else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.Blend))
			{
				m_GaussianCoCFormat = GraphicsFormat.R16_SFloat;
			}
			else
			{
				m_GaussianCoCFormat = GraphicsFormat.R8_UNorm;
			}
			ShaderConstants._BloomMipUp = new int[16];
			ShaderConstants._BloomMipDown = new int[16];
			m_BloomMipUp = new RTHandle[16];
			m_BloomMipDown = new RTHandle[16];
			for (int i = 0; i < 16; i++)
			{
				ShaderConstants._BloomMipUp[i] = Shader.PropertyToID("_BloomMipUp" + i);
				ShaderConstants._BloomMipDown[i] = Shader.PropertyToID("_BloomMipDown" + i);
				m_BloomMipUp[i] = RTHandles.Alloc(ShaderConstants._BloomMipUp[i], "_BloomMipUp" + i);
				m_BloomMipDown[i] = RTHandles.Alloc(ShaderConstants._BloomMipDown[i], "_BloomMipDown" + i);
			}
			m_MRT2 = new RenderTargetIdentifier[2];
			useNativeRenderPass = false;
			m_BlitMaterial = postProcessParams.blitMaterial;
			if (SystemInfo.IsFormatSupported(postProcessParams.requestHDRFormat, FormatUsage.Blend))
			{
				m_DefaultHDRFormat = postProcessParams.requestHDRFormat;
				m_UseRGBM = false;
			}
			else if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
			{
				m_DefaultHDRFormat = GraphicsFormat.B10G11R11_UFloatPack32;
				m_UseRGBM = false;
			}
			else
			{
				m_DefaultHDRFormat = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm);
				m_UseRGBM = true;
			}
			InitSplitConfig();
			InitRadialBlur(m_Materials);
			HighQualityBloomEnable(m_Materials);
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(755))
			{
				WrappersManagerImpl.GetPatch(755).__Gen_Wrap_1(this);
			}
			else
			{
				m_Materials.Cleanup();
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(766))
			{
				WrappersManagerImpl.GetPatch(766).__Gen_Wrap_1(this);
				return;
			}
			RTHandle[] bloomMipDown = m_BloomMipDown;
			for (int i = 0; i < bloomMipDown.Length; i++)
			{
				bloomMipDown[i]?.Release();
			}
			bloomMipDown = m_BloomMipUp;
			for (int i = 0; i < bloomMipDown.Length; i++)
			{
				bloomMipDown[i]?.Release();
			}
			m_ScalingSetupTarget?.Release();
			m_UpscaledTarget?.Release();
			m_CameraTargetHandle?.Release();
			m_FullCoCTexture?.Release();
			m_DelayFrameTexture?.Release();
			frame = 0;
			isFirstDelayFrame = true;
			m_HalfCoCTexture?.Release();
			m_PingTexture?.Release();
			m_PongTexture?.Release();
			m_BlendTexture?.Release();
			m_EdgeColorTexture?.Release();
			m_EdgeStencilTexture?.Release();
			m_TempTarget?.Release();
			m_TempTarget2?.Release();
			DisposeSplitUberPost();
			HighQualityBloomDispose();
		}

		[IDTag(1)]
		public void Setup(in RenderTextureDescriptor baseDescriptor, in RTHandle source, bool resolveToScreen, in RTHandle depth, in RTHandle internalLut, in RTHandle internalLut_Char, in RTHandle motionVectors, bool hasFinalPass, bool enableColorEncoding, bool FIXINGGAMMA_ENABLE)
		{
			if (WrappersManagerImpl.IsPatched(1938))
			{
				WrappersManagerImpl.GetPatch(1938).__Gen_Wrap_620(this, ref baseDescriptor, ref source, resolveToScreen, ref depth, ref internalLut, ref internalLut_Char, ref motionVectors, hasFinalPass, enableColorEncoding, FIXINGGAMMA_ENABLE);
				return;
			}
			m_Descriptor = baseDescriptor;
			m_Descriptor.useMipMap = false;
			m_Descriptor.autoGenerateMips = false;
			m_Source = source;
			m_Depth = depth;
			m_InternalLut = internalLut;
			m_InternalLut_Char = internalLut_Char;
			m_MotionVectors = motionVectors;
			m_IsFinalPass = false;
			m_HasFinalPass = hasFinalPass;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_ResolveToScreen = resolveToScreen;
			m_Destination = ScriptableRenderPass.k_CameraTarget;
			m_UseSwapBuffer = true;
			this.FIXINGGAMMA_ENABLE = FIXINGGAMMA_ENABLE;
			InitRTDescriptor();
		}

		[IDTag(0)]
		public void Setup(in RenderTextureDescriptor baseDescriptor, in RTHandle source, RTHandle destination, in RTHandle depth, in RTHandle internalLut, in RTHandle internalLut_Char, bool hasFinalPass, bool enableColorEncoding)
		{
			if (WrappersManagerImpl.IsPatched(830))
			{
				WrappersManagerImpl.GetPatch(830).__Gen_Wrap_331(this, ref baseDescriptor, ref source, destination, ref depth, ref internalLut, ref internalLut_Char, hasFinalPass, enableColorEncoding);
				return;
			}
			m_Descriptor = baseDescriptor;
			m_Descriptor.useMipMap = false;
			m_Descriptor.autoGenerateMips = false;
			m_Source = source;
			m_Destination = destination;
			m_Depth = depth;
			m_InternalLut = internalLut;
			m_InternalLut_Char = internalLut_Char;
			m_IsFinalPass = false;
			m_HasFinalPass = hasFinalPass;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_UseSwapBuffer = true;
		}

		public void SetupFinalPass(in RTHandle source, bool FIXINGGAMMA_ENABLE, bool useSwapBuffer = false, bool enableColorEncoding = true)
		{
			if (WrappersManagerImpl.IsPatched(831))
			{
				WrappersManagerImpl.GetPatch(831).__Gen_Wrap_332(this, ref source, FIXINGGAMMA_ENABLE, useSwapBuffer, enableColorEncoding);
				return;
			}
			m_Source = source;
			m_Destination = ScriptableRenderPass.k_CameraTarget;
			m_IsFinalPass = true;
			m_HasFinalPass = false;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_UseSwapBuffer = useSwapBuffer;
			this.FIXINGGAMMA_ENABLE = FIXINGGAMMA_ENABLE;
		}

		public void SetSwapBufferEnable(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(1942))
			{
				WrappersManagerImpl.GetPatch(1942).__Gen_Wrap_30(this, enable);
			}
			else
			{
				m_UseSwapBuffer = enable;
			}
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1943))
			{
				WrappersManagerImpl.GetPatch(1943).__Gen_Wrap_29(this, cmd, ref renderingData);
			}
			else
			{
				overrideCameraTarget = true;
			}
		}

		public bool CanRunOnTile()
		{
			if (WrappersManagerImpl.IsPatched(1944))
			{
				return WrappersManagerImpl.GetPatch(1944).__Gen_Wrap_0(this);
			}
			return false;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1945))
			{
				WrappersManagerImpl.GetPatch(1945).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			VolumeStack stack = VolumeManager.instance.stack;
			m_DepthOfField = stack.GetComponent<DepthOfField>();
			Camera camera = renderingData.cameraData.camera;
			if (camera != null && camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				component.ApplyDOFOverrides(m_DepthOfField);
			}
			m_MotionBlur = stack.GetComponent<MotionBlur>();
			m_PaniniProjection = stack.GetComponent<PaniniProjection>();
			m_Bloom = stack.GetComponent<Bloom>();
			m_ScreenTexture = stack.GetComponent<ScreenTexture>();
			m_Glitch = stack.GetComponent<Glitch>();
			m_ValueCurve = stack.GetComponent<ValueCurve>();
			m_RGBSplitGlitch = stack.GetComponent<RGBSplitGlitch>();
			m_Twitch = stack.GetComponent<Twitch>();
			m_DistortCustom = stack.GetComponent<DistortCustom>();
			m_LensDistortion = stack.GetComponent<LensDistortion>();
			m_ChromaticAberration = stack.GetComponent<ChromaticAberration>();
			m_Vignette = stack.GetComponent<Vignette>();
			m_ColorLookup = stack.GetComponent<ColorLookup>();
			m_ColorAdjustments = stack.GetComponent<ColorAdjustments>();
			m_Tonemapping = stack.GetComponent<Tonemapping>();
			if (m_HableCurve == null)
			{
				m_HableCurve = new HableCurve();
			}
			m_FilmGrain = stack.GetComponent<FilmGrain>();
			m_GrayScale = stack.GetComponent<GrayScale>();
			m_HighQualityBloom = stack.GetComponent<HighQualityBloom>();
			m_SecondHighQualityBloom = stack.GetComponent<SecondHighQualityBloom>();
			m_EffectHighQualityBloom = stack.GetComponent<EffectHighQualityBloom>();
			m_RadialBlur = stack.GetComponent<RadialBlurPostProcess>();
			m_UseFastSRGBLinearConversion = renderingData.postProcessingData.useFastSRGBLinearConversion;
			m_SupportDataDrivenLensFlare = renderingData.postProcessingData.supportDataDrivenLensFlare;
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (m_IsFinalPass)
			{
				using (new ProfilingScope(commandBuffer, m_ProfilingRenderFinalPostProcessing))
				{
					RenderFinalPass(commandBuffer, ref renderingData);
					return;
				}
			}
			if (CanRunOnTile())
			{
				return;
			}
			using (new ProfilingScope(commandBuffer, m_ProfilingRenderPostProcessing))
			{
				UpscalerManager.NotifyBeforePostProcess(renderingData.commandBuffer);
				Render(commandBuffer, ref renderingData);
			}
		}

		[IDTag(2)]
		private RenderTextureDescriptor GetCompatibleDescriptor()
		{
			if (WrappersManagerImpl.IsPatched(1940))
			{
				return WrappersManagerImpl.GetPatch(1940).__Gen_Wrap_619(this);
			}
			return GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat);
		}

		[IDTag(1)]
		private RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, DepthBits depthBufferBits = DepthBits.None)
		{
			if (WrappersManagerImpl.IsPatched(1941))
			{
				return WrappersManagerImpl.GetPatch(1941).__Gen_Wrap_618(this, width, height, format, depthBufferBits);
			}
			return GetCompatibleDescriptor(m_Descriptor, width, height, format, depthBufferBits);
		}

		[IDTag(0)]
		internal static RenderTextureDescriptor GetCompatibleDescriptor(RenderTextureDescriptor desc, int width, int height, GraphicsFormat format, DepthBits depthBufferBits = DepthBits.None)
		{
			if (WrappersManagerImpl.IsPatched(829))
			{
				return WrappersManagerImpl.GetPatch(829).__Gen_Wrap_330(desc, width, height, format, depthBufferBits);
			}
			desc.depthBufferBits = (int)depthBufferBits;
			desc.msaaSamples = 1;
			desc.width = width;
			desc.height = height;
			desc.graphicsFormat = format;
			return desc;
		}

		private bool RequireSRGBConversionBlitToBackBuffer(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1953))
			{
				return WrappersManagerImpl.GetPatch(1953).__Gen_Wrap_76(this, ref cameraData);
			}
			if (cameraData.requireSrgbConversion)
			{
				return m_EnableColorEncodingIfNeeded;
			}
			return false;
		}

		private bool RequireHDROutput(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1954))
			{
				return WrappersManagerImpl.GetPatch(1954).__Gen_Wrap_76(this, ref cameraData);
			}
			if (cameraData.isHDROutputActive)
			{
				return cameraData.captureActions == null;
			}
			return false;
		}

		private void Render(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1959))
			{
				WrappersManagerImpl.GetPatch(1959).__Gen_Wrap_29(this, cmd, ref renderingData);
				return;
			}
			PostProcessPass postProcessPass = this;
			CommandBuffer cmd2 = cmd;
			ref CameraData cameraData = ref renderingData.cameraData;
			ref ScriptableRenderer renderer = ref cameraData.renderer;
			bool isSceneViewCamera = cameraData.isSceneViewCamera;
			bool flag = cameraData.renderType == CameraRenderType.Overlay;
			bool flag2 = cameraData.isStopNaNEnabled && m_Materials.stopNaN != null;
			bool flag3 = cameraData.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2 && !flag;
			Material material;
			if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
			{
				material = m_Materials.gaussianDepthOfField;
			}
			else
			{
				material = ((m_DepthOfField.mode.value == DepthOfFieldMode.BokehPro) ? m_Materials.bokehProDepthOfField : m_Materials.bokehDepthOfField);
			}
			bool flag4 = m_DepthOfField.IsActive() && !isSceneViewCamera && material != null && URPPostProcessRuntimeSwitches.DepthOfFieldEnabled;
			bool flag5 = !LensFlareCommonSRP.Instance.IsEmpty() && m_SupportDataDrivenLensFlare;
			bool flag6 = m_MotionBlur.IsActive() && !isSceneViewCamera && !flag;
			if (m_GrayScale.IsActive())
			{
				_ = !isSceneViewCamera;
			}
			else
				_ = 0;
			bool flag7 = m_PaniniProjection.IsActive() && !isSceneViewCamera;
			flag6 = flag6 && Application.isPlaying;
			bool flag8 = cameraData.IsTemporalAAEnabled() && !flag;
			bool flag9 = cameraData.IsExternalUpscalerActive();
			if (flag9)
			{
				flag8 = false;
			}
			if (cameraData.antialiasing == AntialiasingMode.TemporalAntiAliasing && !flag8 && !flag9)
			{
				TemporalAA.ValidateAndWarn(ref cameraData);
			}
			int amountOfPassesRemaining = (flag2 ? 1 : 0) + (flag3 ? 1 : 0) + (flag4 ? 1 : 0) + (flag9 ? 1 : 0) + (flag5 ? 1 : 0) + (flag8 ? 1 : 0) + (flag6 ? 1 : 0) + (flag7 ? 1 : 0);
			if (m_UseSwapBuffer && amountOfPassesRemaining > 0)
			{
				renderer.EnableSwapBufferMSAA(enable: false);
			}
			RTHandle source = (m_UseSwapBuffer ? renderer.cameraColorTargetHandle : m_Source);
			RTHandle destination = (m_UseSwapBuffer ? renderer.GetCameraColorFrontBuffer(cmd2) : null);
			cmd2.SetGlobalMatrix(ShaderConstants._FullscreenProjMat, GL.GetGPUProjectionMatrix(Matrix4x4.identity, renderIntoTexture: true));
			if (flag2)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.StopNaNs)))
				{
					Blitter.BlitCameraTexture(cmd2, GetSource(), GetDestination(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, m_Materials.stopNaN, 0);
					Swap(ref renderer);
				}
			}
			if (flag3)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.SMAA)))
				{
					DoSubpixelMorphologicalAntialiasing(ref cameraData, cmd2, GetSource(), GetDestination());
					Swap(ref renderer);
				}
			}
			if (flag4)
			{
				URPProfileId marker;
				if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
				{
					marker = URPProfileId.GaussianDepthOfField;
				}
				else if (m_DepthOfField.mode.value == DepthOfFieldMode.Simple)
				{
					marker = URPProfileId.SimpleDepthOfField;
				}
				else
				{
					marker = ((m_DepthOfField.mode.value == DepthOfFieldMode.BokehPro) ? URPProfileId.BokehProDepthOfField : URPProfileId.BokehDepthOfField);
				}
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(marker)))
				{
					DoDepthOfField(cameraData.camera, cmd2, GetSource(), GetDestination(), cameraData.pixelRect);
					Swap(ref renderer);
				}
			}
			if (flag6)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.MotionBlur)))
				{
					DoMotionBlur(cmd2, GetSource(), GetDestination(), ref cameraData);
					Swap(ref renderer);
				}
			}
			if (flag7)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.PaniniProjection)))
				{
					DoPaniniProjection(cameraData.camera, cmd2, GetSource(), GetDestination());
					Swap(ref renderer);
				}
			}
			bool flag10 = m_EffectHighQualityBloom.IsActive() && !urpAsset.UseSplitProcessingData;
			if (flag10)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.EffectHighQualityBloom)))
				{
					RTHandle rTHandle = GetSource();
					RTHandle rTHandle2 = GetDestination();
					cmd2.SetGlobalTexture("_ColorBuffer", rTHandle);
					cmd2.Blit(rTHandle, rTHandle2, m_Materials.effectMerge, 0);
				}
				Swap(ref renderer);
			}
			if (flag8)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.TemporalAA)))
				{
					TemporalAA.ExecutePass(cmd2, m_Materials.temporalAntialiasing, ref cameraData, GetSource(), GetDestination(), m_MotionVectors.rt);
					Swap(ref renderer);
				}
			}
			int num = 0;
			int num2 = 0;
			bool flag11 = false;
			if (flag9)
			{
				using (new ProfilingScope(cmd2, cameraData.activeUpscaler.Sampler))
				{
					num = cameraData.cameraTargetDescriptor.width;
					num2 = cameraData.cameraTargetDescriptor.height;
					renderer.DisableLowResPass();
					destination = renderer.GetCameraColorFrontBuffer(cmd2);
					if (cameraData.activeUpscaler.Execute(cmd2, ref cameraData, GetSource(), m_Depth, m_MotionVectors, GetDestination()))
					{
						flag11 = true;
						cameraData.pixelWidth = cameraData.camera.pixelWidth;
						cameraData.pixelHeight = cameraData.camera.pixelHeight;
						cameraData.cameraTargetDescriptor.width = cameraData.pixelWidth;
						cameraData.cameraTargetDescriptor.height = cameraData.pixelHeight;
						m_Descriptor.width = cameraData.pixelWidth;
						m_Descriptor.height = cameraData.pixelHeight;
						UniversalRenderer universalRenderer = (UniversalRenderer)renderer;
						universalRenderer.m_ActiveCameraDepthAttachment = universalRenderer.m_CameraDepthAttachment;
						Swap(ref renderer);
					}
				}
			}
			int num3 = ((num > 0) ? num : cameraData.cameraTargetDescriptor.width);
			int num4 = ((num2 > 0) ? num2 : cameraData.cameraTargetDescriptor.height);
			Vector4 value = ((((flag8 && !Shader.IsKeywordEnabled("VG_DISABLE_TAA")) | flag11) && num3 > 0 && num4 > 0) ? new Vector4(cameraData.taaJitter.x / (float)num3, cameraData.taaJitter.y / (float)num4, 0f, 0f) : Vector4.zero);
			cmd2.SetGlobalVector(ShaderConstants._EffectUnjitterUV, value);
			bool excludeEffect = flag10 && cameraData.cameraType != CameraType.Reflection && Shader.IsKeywordEnabled("_EFFECT_OFF_THE_SCREEN_ON");
			bool flag12 = m_HighQualityBloom.IsActive() && !urpAsset.UseSplitProcessingData;
			bool flag13 = m_SecondHighQualityBloom.IsActive() && !urpAsset.UseSplitProcessingData;
			bool flag14 = flag10 && (flag12 | flag13);
			if (flag10)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.EffectHighQualityBloom)))
				{
					SetupHighQualityBloom(cmd2, GetSource(), destination, ref cameraData, m_EffectHighQualityBloom, HighQualityBloomName.Effect, num, num2);
				}
			}
			if (flag12)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.HighQualityBloom)))
				{
					SetupHighQualityBloom(cmd2, source, destination, ref cameraData, m_HighQualityBloom, HighQualityBloomName.First, num, num2, excludeEffect, flag14 && !flag13);
				}
				Swap(ref renderer);
			}
			if (flag13)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.SecondHighQualityBloom)))
				{
					SetupHighQualityBloom(cmd2, source, destination, ref cameraData, m_SecondHighQualityBloom, HighQualityBloomName.Second, num, num2, excludeEffect, flag14);
				}
				Swap(ref renderer);
			}
			if (flag10 && !flag14)
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.EffectHighQualityBloom)))
				{
					RTHandle rTHandle3 = GetSource();
					RTHandle rTHandle4 = GetDestination();
					cmd2.SetGlobalTexture("_ColorBuffer", rTHandle3);
					cmd2.Blit(rTHandle3, rTHandle4, m_Materials.effectMerge, 1);
				}
				Swap(ref renderer);
			}
			if (m_RadialBlur.IsActive())
			{
				using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.RadialBlur)))
				{
					SetupRadialBlur(cmd2, source, destination, ref cameraData);
					Swap(ref renderer);
				}
			}
			using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.UberPostProcess)))
			{
				m_Materials.uber.shaderKeywords = null;
				SetupKeywords();
				if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
				{
					m_Materials.uber.EnableKeyword("_RP_QUALITY_HIGH");
				}
				if (m_Bloom.IsActive() && !m_HighQualityBloom.IsActive() && !urpAsset.UseSplitProcessingData)
				{
					using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.Bloom)))
					{
						SetupBloom(cmd2, GetSource(), m_Materials.uber);
					}
				}
				if (flag5)
				{
					bool usePanini;
					float paniniDistance;
					float paniniCropToFit;
					if (m_PaniniProjection.IsActive())
					{
						usePanini = true;
						paniniDistance = m_PaniniProjection.distance.value;
						paniniCropToFit = m_PaniniProjection.cropToFit.value;
					}
					else
					{
						usePanini = false;
						paniniDistance = 1f;
						paniniCropToFit = 1f;
					}
					using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.LensFlareDataDrivenComputeOcclusion)))
					{
						LensFlareDataDrivenComputeOcclusion(cameraData.camera, cmd2, GetSource(), usePanini, paniniDistance, paniniCropToFit);
					}
					using (new ProfilingScope(cmd2, ProfilingSampler.Get(URPProfileId.LensFlareDataDriven)))
					{
						LensFlareDataDriven(cameraData.camera, cmd2, GetSource(), usePanini, paniniDistance, paniniCropToFit);
					}
				}
				SetupGlitch(m_Materials.uber, isSceneViewCamera);
				SetupValueCurve(m_Materials.uber, isSceneViewCamera);
				SetupRGBSplitGlitch(m_Materials.uber, isSceneViewCamera);
				SetupScreenTexture(m_Materials.uber, isSceneViewCamera, cmd2, GetSource());
				SetupTwitch(m_Materials.uber, isSceneViewCamera);
				SetupDistortCustom(m_Materials.uber, isSceneViewCamera);
				SetupLensDistortion(m_Materials.uber, isSceneViewCamera);
				SetupChromaticAberration(m_Materials.uber);
				SetupVignette(m_Materials.uber, cameraData.xr);
				if (!urpAsset.UseSplitProcessingData)
				{
					SetupColorGrading(cmd2, ref renderingData, m_Materials.uber);
				}
				SetupGrayScale(m_Materials.uber);
				SetupGrain(ref cameraData, m_Materials.uber);
				SetupDithering(ref cameraData, m_Materials.uber);
				SetupSpecialContrast(m_Materials.uber);
				if (RequireSRGBConversionBlitToBackBuffer(ref cameraData))
				{
					m_Materials.uber.EnableKeyword("_LINEAR_TO_SRGB_CONVERSION");
				}
				if (RequireHDROutput(ref cameraData))
				{
					HDROutputUtils.Operation hdrOperations = ((!m_HasFinalPass && m_EnableColorEncodingIfNeeded) ? HDROutputUtils.Operation.ColorEncoding : HDROutputUtils.Operation.None);
					SetupHDROutput(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, m_Materials.uber, hdrOperations);
				}
				if (m_UseFastSRGBLinearConversion)
				{
					m_Materials.uber.EnableKeyword("_USE_FAST_SRGB_LINEAR_CONVERSION");
				}
				DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
				bool flag15 = activeDebugHandler?.WriteToDebugScreenTexture(ref cameraData) ?? false;
				RenderBufferLoadAction loadAction = RenderBufferLoadAction.DontCare;
				if (m_Destination == ScriptableRenderPass.k_CameraTarget && !cameraData.isDefaultViewport)
				{
					loadAction = RenderBufferLoadAction.Load;
				}
				RenderTargetIdentifier renderTargetIdentifier = BuiltinRenderTextureType.CameraTarget;
				if (!m_UseSwapBuffer)
				{
					m_ResolveToScreen = cameraData.resolveFinalTarget || m_Destination.nameID == renderTargetIdentifier || m_HasFinalPass;
				}
				if (m_UseSwapBuffer && !m_ResolveToScreen)
				{
					if (!m_HasFinalPass)
					{
						renderer.EnableSwapBufferMSAA(enable: true);
						destination = renderer.GetCameraColorFrontBuffer(cmd2);
					}
					Blitter.BlitCameraTexture(cmd2, GetSource(), destination, loadAction, RenderBufferStoreAction.Store, m_Materials.uber, 0);
					renderer.ConfigureCameraColorTarget(destination);
					Swap(ref renderer);
				}
				else if (!m_UseSwapBuffer)
				{
					RTHandle source2 = GetSource();
					Blitter.BlitCameraTexture(cmd2, source2, GetDestination(), loadAction, RenderBufferStoreAction.Store, m_Materials.uber, 0);
					if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
					{
						cmd2.EnableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
					}
					CommandBuffer cmd3 = cmd2;
					RTHandle source3 = GetDestination();
					RTHandle destination2 = m_Destination;
					Material blitMaterial = m_BlitMaterial;
					RenderTexture rt = m_Destination.rt;
					RenderingUtils.FinalBlit(cmd3, ref cameraData, source3, destination2, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, blitMaterial, ((object)rt != null && rt.filterMode == FilterMode.Bilinear) ? 1 : 0);
					if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
					{
						cmd2.DisableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
					}
					renderer.ConfigureCameraColorTarget(m_Destination);
				}
				else if (m_ResolveToScreen)
				{
					if (flag15)
					{
						Blitter.BlitCameraTexture(cmd2, GetSource(), activeDebugHandler.DebugScreenColorHandle, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, m_Materials.uber, 0);
						renderer.ConfigureCameraTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
					}
					else
					{
						RTHandleStaticHelpers.SetRTHandleStaticWrapper((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : renderTargetIdentifier);
						RTHandle s_RTHandleWrapper = RTHandleStaticHelpers.s_RTHandleWrapper;
						if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
						{
							cmd2.EnableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
						}
						RenderingUtils.FinalBlit(cmd2, ref cameraData, GetSource(), s_RTHandleWrapper, loadAction, RenderBufferStoreAction.Store, m_Materials.uber, 0);
						if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
						{
							cmd2.DisableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
						}
						renderer.ConfigureCameraColorTarget(s_RTHandleWrapper);
					}
				}
				if (Shader.IsKeywordEnabled("VG_PLUGIN_ON"))
				{
					VGMvdData.Depth = m_Depth;
					VGMvdData.Mv = m_MotionVectors;
					VGMvdData.MetaLongJitter = TemporalAA.JitterLongSide;
					VGMvdData.MetaShortJitter = TemporalAA.JitterShortSide;
				}
			}
			RTHandle GetDestination()
			{
				if (destination == null)
				{
					RenderingUtils.ReAllocateIfNeeded(ref m_TempTarget, GetCompatibleDescriptor(), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TempTarget");
					destination = m_TempTarget;
				}
				else if (destination == m_Source && m_Descriptor.msaaSamples > 1)
				{
					RenderingUtils.ReAllocateIfNeeded(ref m_TempTarget2, GetCompatibleDescriptor(), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TempTarget2");
					destination = m_TempTarget2;
				}
				return destination;
			}
			RTHandle GetSource()
			{
				return source;
			}
			void Swap(ref ScriptableRenderer r)
			{
				int num5 = amountOfPassesRemaining - 1;
				amountOfPassesRemaining = num5;
				if (m_UseSwapBuffer)
				{
					r.SwapColorBuffer(cmd2);
					source = r.cameraColorTargetHandle;
					if (amountOfPassesRemaining == 0 && !m_HasFinalPass)
					{
						r.EnableSwapBufferMSAA(enable: true);
					}
					destination = r.GetCameraColorFrontBuffer(cmd2);
				}
				else
				{
					CoreUtils.Swap(ref source, ref destination);
				}
			}
		}

		private void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, CommandBuffer cmd, RTHandle source, RTHandle destination)
		{
			if (WrappersManagerImpl.IsPatched(1960))
			{
				WrappersManagerImpl.GetPatch(1960).__Gen_Wrap_627(this, ref cameraData, cmd, source, destination);
				return;
			}
			Rect viewport = new Rect(Vector2.zero, new Vector2(cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height));
			Material subpixelMorphologicalAntialiasing = m_Materials.subpixelMorphologicalAntialiasing;
			RTHandle destinationDepthStencil;
			if (m_Depth.nameID == BuiltinRenderTextureType.CameraTarget || m_Descriptor.msaaSamples > 1)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_EdgeStencilTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.None, DepthBits.Depth24), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_EdgeStencilTexture");
				destinationDepthStencil = m_EdgeStencilTexture;
			}
			else
			{
				destinationDepthStencil = m_Depth;
			}
			RenderingUtils.ReAllocateIfNeeded(ref m_EdgeColorTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_SMAAEdgeFormat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_EdgeColorTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_BlendTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8G8B8A8_UNorm), FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_BlendTexture");
			Vector2Int vector2Int = (m_EdgeColorTexture.useScaling ? m_EdgeColorTexture.rtHandleProperties.currentRenderTargetSize : new Vector2Int(m_EdgeColorTexture.rt.width, m_EdgeColorTexture.rt.height));
			subpixelMorphologicalAntialiasing.SetVector(ShaderConstants._Metrics, new Vector4(1f / (float)vector2Int.x, 1f / (float)vector2Int.y, vector2Int.x, vector2Int.y));
			subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._AreaTexture, m_Data.textures.smaaAreaTex);
			subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._SearchTexture, m_Data.textures.smaaSearchTex);
			subpixelMorphologicalAntialiasing.SetFloat(ShaderConstants._StencilRef, 64f);
			subpixelMorphologicalAntialiasing.SetFloat(ShaderConstants._StencilMask, 64f);
			subpixelMorphologicalAntialiasing.shaderKeywords = null;
			switch (cameraData.antialiasingQuality)
			{
			case AntialiasingQuality.Low:
				subpixelMorphologicalAntialiasing.EnableKeyword("_SMAA_PRESET_LOW");
				break;
			case AntialiasingQuality.Medium:
				subpixelMorphologicalAntialiasing.EnableKeyword("_SMAA_PRESET_MEDIUM");
				break;
			case AntialiasingQuality.High:
				subpixelMorphologicalAntialiasing.EnableKeyword("_SMAA_PRESET_HIGH");
				break;
			}
			RenderingUtils.Blit(cmd, source, viewport, m_EdgeColorTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, destinationDepthStencil, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.ColorStencil, Color.clear, subpixelMorphologicalAntialiasing);
			RenderingUtils.Blit(cmd, m_EdgeColorTexture, viewport, m_BlendTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.Color, Color.clear, subpixelMorphologicalAntialiasing, 1);
			cmd.SetGlobalTexture(ShaderConstants._BlendTexture, m_BlendTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, subpixelMorphologicalAntialiasing, 2);
		}

		private void DoDepthOfField(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination, Rect pixelRect)
		{
			if (WrappersManagerImpl.IsPatched(1963))
			{
				WrappersManagerImpl.GetPatch(1963).__Gen_Wrap_628(this, camera, cmd, source, destination, pixelRect);
				return;
			}
			if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
			{
				DoGaussianDepthOfField(camera, cmd, source, destination, pixelRect);
			}
			else if (m_DepthOfField.mode.value == DepthOfFieldMode.Bokeh)
			{
				DoBokehDepthOfField(camera, cmd, source, destination, pixelRect);
			}
			else if (m_DepthOfField.mode.value == DepthOfFieldMode.BokehPro)
			{
				DoBokehProDepthOfField(camera, cmd, source, destination, pixelRect);
			}
			else if (m_DepthOfField.mode.value == DepthOfFieldMode.Simple)
			{
				DoSimpleDepthOfField(camera, cmd, source, destination, pixelRect);
			}
			if (m_DepthOfField.isIgnoreCharacter.value)
			{
				Shader.EnableKeyword("_ENABLE_CHARACTER_MASK");
			}
			else
			{
				Shader.DisableKeyword("_ENABLE_CHARACTER_MASK");
			}
		}

		private void DoSimpleDepthOfField(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination, Rect pixelRect)
		{
			if (WrappersManagerImpl.IsPatched(1974))
			{
				WrappersManagerImpl.GetPatch(1974).__Gen_Wrap_628(this, camera, cmd, source, destination, pixelRect);
				return;
			}
			Material simpleDepthOfField = m_Materials.simpleDepthOfField;
			if (simpleDepthOfField == null)
			{
				Blitter.BlitCameraTexture(cmd, source, destination);
				return;
			}
			int num = 2;
			int num2 = m_Descriptor.width / num;
			int num3 = m_Descriptor.height / num;
			float value = m_DepthOfField.simpleFarStart.value;
			float y = value + 10f;
			bool value2 = m_DepthOfField.simpleFarEnabled.value;
			float value3 = m_DepthOfField.simpleFarMaxRadius.value;
			float num4 = (value2 ? (value3 * ((float)num2 / 1080f)) : 0f);
			float value4 = m_DepthOfField.simpleNearEnd.value;
			float x = Mathf.Max(0f, value4 - 10f);
			bool value5 = m_DepthOfField.simpleNearEnabled.value;
			float value6 = m_DepthOfField.simpleNearMaxRadius.value;
			float num5 = (value5 ? (value6 * ((float)num2 / 1080f)) : 0f);
			float z = Mathf.Max(num4, num5);
			CoreUtils.SetKeyword(simpleDepthOfField, "_HIGH_QUALITY_SAMPLING", m_DepthOfField.simpleHighQualitySampling.value);
			simpleDepthOfField.SetVector(ShaderConstants._CoCParams, new Vector3(value, y, z));
			simpleDepthOfField.SetVector(Shader.PropertyToID("_SimpleDOFNearParams"), new Vector4(x, value4, num5, num4));
			float value7 = (m_DepthOfField.simpleFarDebugMode.value ? 1f : 0f) + (m_DepthOfField.simpleNearDebugMode.value ? 2f : 0f);
			simpleDepthOfField.SetFloat(Shader.PropertyToID("_SimpleDebugMode"), value7);
			RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_HalfCoCTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_HalfCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new Vector4(1f / (float)num, 1f / (float)num, num, num));
			Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, simpleDepthOfField, 0);
			m_MRT2[0] = m_HalfCoCTexture.nameID;
			m_MRT2[1] = m_PingTexture.nameID;
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			CoreUtils.SetRenderTarget(cmd, m_MRT2, m_HalfCoCTexture);
			Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
			Blitter.BlitTexture(cmd, source, vector, simpleDepthOfField, 1);
			int num6 = 2;
			int num7 = num2;
			int num8 = num3;
			int[] array = new int[num6];
			int[] array2 = new int[num6];
			for (int i = 0; i < num6; i++)
			{
				num7 = Mathf.Max(1, num7 / 2);
				num8 = Mathf.Max(1, num8 / 2);
				array[i] = num7;
				array2[i] = num8;
				RenderingUtils.ReAllocateIfNeeded(ref m_KawaseMips[i], GetCompatibleDescriptor(num7, num8, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_KawaseMip" + i);
			}
			RTHandle source2 = m_PingTexture;
			int num9 = num2;
			int num10 = num3;
			for (int j = 0; j < num6; j++)
			{
				cmd.SetGlobalVector(ShaderConstants._SourceSize, new Vector4(num9, num10, 1f / (float)num9, 1f / (float)num10));
				Blitter.BlitCameraTexture(cmd, source2, m_KawaseMips[j], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, simpleDepthOfField, 2);
				source2 = m_KawaseMips[j];
				num9 = array[j];
				num10 = array2[j];
			}
			for (int num11 = num6 - 2; num11 >= 0; num11--)
			{
				cmd.SetGlobalVector(ShaderConstants._SourceSize, new Vector4(array[num11 + 1], array2[num11 + 1], 1f / (float)array[num11 + 1], 1f / (float)array2[num11 + 1]));
				Blitter.BlitCameraTexture(cmd, m_KawaseMips[num11 + 1], m_KawaseMips[num11], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, simpleDepthOfField, 3);
			}
			cmd.SetGlobalVector(ShaderConstants._SourceSize, new Vector4(array[0], array2[0], 1f / (float)array[0], 1f / (float)array2[0]));
			Blitter.BlitCameraTexture(cmd, m_KawaseMips[0], m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, simpleDepthOfField, 3);
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, m_PingTexture.nameID);
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, simpleDepthOfField, 4);
		}

		private void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination, Rect pixelRect)
		{
			if (WrappersManagerImpl.IsPatched(1964))
			{
				WrappersManagerImpl.GetPatch(1964).__Gen_Wrap_628(this, camera, cmd, source, destination, pixelRect);
				return;
			}
			int num = 2;
			Material gaussianDepthOfField = m_Materials.gaussianDepthOfField;
			int num2 = m_Descriptor.width / num;
			int height = m_Descriptor.height / num;
			float value = m_DepthOfField.gaussianStart.value;
			float y = Mathf.Max(value, m_DepthOfField.gaussianEnd.value);
			float a = m_DepthOfField.gaussianMaxRadius.value * ((float)num2 / 1080f);
			a = Mathf.Min(a, 2f);
			CoreUtils.SetKeyword(gaussianDepthOfField, "_HIGH_QUALITY_SAMPLING", m_DepthOfField.highQualitySampling.value);
			gaussianDepthOfField.SetVector(ShaderConstants._CoCParams, new Vector3(value, y, a));
			RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_GaussianCoCFormat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_HalfCoCTexture, GetCompatibleDescriptor(num2, height, m_GaussianCoCFormat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_HalfCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, GetCompatibleDescriptor(num2, height, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, GetCompatibleDescriptor(num2, height, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new Vector4(1f / (float)num, 1f / (float)num, num, num));
			Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, gaussianDepthOfField, 0);
			m_MRT2[0] = m_HalfCoCTexture.nameID;
			m_MRT2[1] = m_PingTexture.nameID;
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			CoreUtils.SetRenderTarget(cmd, m_MRT2, m_HalfCoCTexture);
			Vector2 vector = (source.useScaling ? new Vector2(source.rtHandleProperties.rtHandleScale.x, source.rtHandleProperties.rtHandleScale.y) : Vector2.one);
			Blitter.BlitTexture(cmd, source, vector, gaussianDepthOfField, 1);
			cmd.SetGlobalTexture(ShaderConstants._HalfCoCTexture, m_HalfCoCTexture.nameID);
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
			Blitter.BlitCameraTexture(cmd, m_PingTexture, m_PongTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, gaussianDepthOfField, 2);
			Blitter.BlitCameraTexture(cmd, m_PongTexture, m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, gaussianDepthOfField, 3);
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, m_PingTexture.nameID);
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, gaussianDepthOfField, 4);
		}

		private void PrepareBokehKernel(int sampleCount, float maxRadius, float rcpAspect)
		{
			if (WrappersManagerImpl.IsPatched(1967))
			{
				WrappersManagerImpl.GetPatch(1967).__Gen_Wrap_630(this, sampleCount, maxRadius, rcpAspect);
				return;
			}
			if (m_BokehKernel == null)
			{
				m_BokehKernel = new Vector4[42];
			}
			int num = 0;
			float num2 = m_DepthOfField.bladeCount.value;
			float p = 1f - m_DepthOfField.bladeCurvature.value;
			float num3 = m_DepthOfField.bladeRotation.value * (MathF.PI / 180f);
			float num4 = Mathf.Cos(MathF.PI / num2);
			if (sampleCount == 24)
			{
				for (int i = 0; i < 24; i++)
				{
					float num5 = Mathf.Sqrt(((float)i + 1f) / 24f);
					float num6 = (float)i * 2.3999631f;
					float num7 = Mathf.Cos(num6 - MathF.PI * 2f / num2 * Mathf.Floor((num2 * num6 + MathF.PI) / (MathF.PI * 2f)));
					float num8 = num5 * Mathf.Pow(num4 / num7, p);
					float num9 = num8 * Mathf.Cos(num6 - num3);
					float num10 = num8 * Mathf.Sin(num6 - num3);
					float num11 = num9 * maxRadius;
					float num12 = num10 * maxRadius;
					float z = Mathf.Sqrt(num11 * num11 + num12 * num12);
					float w = num11 * rcpAspect;
					m_BokehKernel[num++] = new Vector4(num11, num12, z, w);
				}
				return;
			}
			for (int j = 1; j < 4; j++)
			{
				float num13 = 1f / 7f;
				float num14 = ((float)j + num13) / (3f + num13);
				int num15 = j * 7;
				for (int k = 0; k < num15; k++)
				{
					float num16 = MathF.PI * 2f * (float)k / (float)num15;
					float num17 = Mathf.Cos(num16 - MathF.PI * 2f / num2 * Mathf.Floor((num2 * num16 + MathF.PI) / (MathF.PI * 2f)));
					float num18 = num14 * Mathf.Pow(num4 / num17, p);
					float num19 = num18 * Mathf.Cos(num16 - num3);
					float num20 = num18 * Mathf.Sin(num16 - num3);
					float num21 = num19 * maxRadius;
					float num22 = num20 * maxRadius;
					float z2 = Mathf.Sqrt(num21 * num21 + num22 * num22);
					float w2 = num21 * rcpAspect;
					m_BokehKernel[num++] = new Vector4(num21, num22, z2, w2);
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private static float GetMaxBokehRadiusInPixels(float viewportHeight, float radiusInPixels = 14f)
		{
			if (WrappersManagerImpl.IsPatched(1966))
			{
				return WrappersManagerImpl.GetPatch(1966).__Gen_Wrap_629(viewportHeight, radiusInPixels);
			}
			return Mathf.Min(0.05f, radiusInPixels / viewportHeight);
		}

		private void DoBokehDepthOfField(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination, Rect pixelRect)
		{
			if (WrappersManagerImpl.IsPatched(1965))
			{
				WrappersManagerImpl.GetPatch(1965).__Gen_Wrap_628(this, camera, cmd, source, destination, pixelRect);
				return;
			}
			BokehQuality value = m_DepthOfField.bokehQuality.value;
			bool flag = value == BokehQuality.Low;
			bool flag2 = value != BokehQuality.High;
			int num = (flag ? 24 : 42);
			int num2 = (flag2 ? 4 : 2);
			Material bokehDepthOfField = m_Materials.bokehDepthOfField;
			int num3 = Mathf.Max(1, m_Descriptor.width / num2);
			int num4 = Mathf.Max(1, m_Descriptor.height / num2);
			float num5 = m_DepthOfField.focalLength.value / 1000f;
			float num6 = m_DepthOfField.focalLength.value / m_DepthOfField.aperture.value;
			float value2 = m_DepthOfField.focusDistance.value;
			float y = num6 * num5 / (value2 - num5);
			float maxBokehRadiusInPixels = GetMaxBokehRadiusInPixels(m_Descriptor.height);
			float num7 = 1f / ((float)num3 / (float)num4);
			CoreUtils.SetKeyword(bokehDepthOfField, "_BOKEH_SAMPLE_COUNT_24", flag);
			CoreUtils.SetKeyword(bokehDepthOfField, "_BOKEH_QUARTER_RESOLUTION", flag2);
			CoreUtils.SetKeyword(bokehDepthOfField, "_USE_FAST_SRGB_LINEAR_CONVERSION", m_UseFastSRGBLinearConversion);
			cmd.SetGlobalVector(ShaderConstants._CoCParams, new Vector4(value2, y, maxBokehRadiusInPixels, num7));
			cmd.SetGlobalVector(ShaderConstants._CoCParams2, new Vector3(m_DepthOfField.nearBlurIntensity.value, m_DepthOfField.farBlurIntensity.value, (m_DepthOfField.focusMode.value == DepthOfFieldFocusMode.FocusDistance) ? 1f : 0f));
			cmd.SetGlobalFloat(ShaderConstants._BokehDebugShowRegions, m_DepthOfField.bokehShowRegions.value ? 1f : 0f);
			int hashCode = m_DepthOfField.GetHashCode();
			if (hashCode != m_BokehHash || num != m_BokehSampleCount || maxBokehRadiusInPixels != m_BokehMaxRadius || num7 != m_BokehRCPAspect)
			{
				m_BokehHash = hashCode;
				m_BokehSampleCount = num;
				m_BokehMaxRadius = maxBokehRadiusInPixels;
				m_BokehRCPAspect = num7;
				PrepareBokehKernel(num, maxBokehRadiusInPixels, num7);
			}
			cmd.SetGlobalVectorArray(ShaderConstants._BokehKernel, m_BokehKernel);
			RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8_UNorm), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, GetCompatibleDescriptor(num3, num4, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, GetCompatibleDescriptor(num3, num4, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new Vector4(1f / (float)num2, 1f / (float)num2, num2, num2));
			float num8 = 1f / (float)m_Descriptor.height * (float)num2;
			cmd.SetGlobalVector(ShaderConstants._BokehConstants, new Vector4(num8, num8 * 2f));
			Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehDepthOfField, 0);
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehDepthOfField, 1);
			Blitter.BlitCameraTexture(cmd, m_PingTexture, m_PongTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehDepthOfField, 2);
			Blitter.BlitCameraTexture(cmd, m_PongTexture, m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehDepthOfField, 3);
			cmd.SetGlobalTexture(ShaderConstants._DofTexture, m_PingTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehDepthOfField, 4);
		}

		private void DoBokehProDepthOfField(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination, Rect pixelRect)
		{
			if (WrappersManagerImpl.IsPatched(1968))
			{
				WrappersManagerImpl.GetPatch(1968).__Gen_Wrap_628(this, camera, cmd, source, destination, pixelRect);
				return;
			}
			int num = 2;
			Material bokehProDepthOfField = m_Materials.bokehProDepthOfField;
			int num2 = m_Descriptor.width / num;
			int num3 = m_Descriptor.height / num;
			float value = m_DepthOfField.bokehProFocalLength.value;
			float value2 = m_DepthOfField.bokehProAperture.value;
			float value3 = m_DepthOfField.bokehProFocusDistance.value;
			float num4 = value * 0.001f;
			float num5 = camera.sensorSize.x * 0.001f;
			float num6 = value2 * Mathf.Max(value3 - num4, 0.001f);
			float y = num4 * num4 / (num6 * num5) * (float)num2;
			float x = 32f;
			float y2 = 32f;
			float num7 = 1f / ((float)num2 / (float)num3);
			CoreUtils.SetKeyword(bokehProDepthOfField, "_USE_FAST_SRGB_LINEAR_CONVERSION", m_UseFastSRGBLinearConversion);
			cmd.SetGlobalVector(ShaderConstants._CoCParams, new Vector4(value3, y, 0f, num7));
			float value4 = m_DepthOfField.bokehProNearBlurIntensity.value;
			float value5 = m_DepthOfField.bokehProFarBlurIntensity.value;
			cmd.SetGlobalVector(ShaderConstants._CoCParams2, new Vector3(value4, value5, (m_DepthOfField.focusMode.value == DepthOfFieldFocusMode.FocusDistance) ? 1f : 0f));
			cmd.SetGlobalVector(ShaderConstants._CoCClamp, new Vector4(x, y2, 0f, 0f));
			cmd.SetGlobalFloat(ShaderConstants._BokehDebugShowRegions, m_DepthOfField.bokehProShowRegions.value ? 1f : 0f);
			cmd.SetGlobalFloat(ShaderConstants._BokehProRcpAspect, num7);
			float x2 = m_DepthOfField.bokehProBladeCount.value;
			float y3 = 1f - m_DepthOfField.bokehProBladeCurvature.value;
			float z = m_DepthOfField.bokehProBladeRotation.value * (MathF.PI / 180f);
			cmd.SetGlobalVector(ShaderConstants._BokehProNGon, new Vector4(x2, y3, z, 0f));
			RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new Vector4(1f / (float)num, 1f / (float)num, num, num));
			float num8 = 1f;
			cmd.SetGlobalVector(ShaderConstants._BokehConstants, new Vector4(num8, num8 * 2f));
			Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehProDepthOfField, 0);
			cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, m_FullCoCTexture.nameID);
			if (m_DepthOfField.bokehProShowRegions.value && !m_BokehCoCLogged)
			{
				m_BokehCoCLogged = true;
				cmd.RequestAsyncReadback(m_FullCoCTexture.rt, 0, GraphicsFormat.R32_SFloat, (AsyncGPUReadbackRequest request) =>
				{
					if (!request.hasError)
					{
						NativeArray<float> data = request.GetData<float>();
						float num9 = float.MaxValue;
						float num10 = float.MinValue;
						for (int i = 0; i < data.Length; i++)
						{
							float num11 = data[i];
							if (num11 < num9)
							{
								num9 = num11;
							}
							if (num11 > num10)
							{
								num10 = num11;
							}
						}
						Debug.Log($"[BokehPro DOF] CoC Min: {num9:F3}, Max: {num10:F3}");
					}
				});
			}
			else if (!m_DepthOfField.bokehProShowRegions.value)
			{
				m_BokehCoCLogged = false;
			}
			Blitter.BlitCameraTexture(cmd, source, m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehProDepthOfField, 1);
			Blitter.BlitCameraTexture(cmd, m_PingTexture, m_PongTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehProDepthOfField, 2);
			Blitter.BlitCameraTexture(cmd, m_PongTexture, m_PingTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehProDepthOfField, 3);
			cmd.SetGlobalTexture(ShaderConstants._DofTexture, m_PingTexture.nameID);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bokehProDepthOfField, 4);
		}

		private static float GetLensFlareLightAttenuation(Light light, Camera cam, Vector3 wo)
		{
			if (WrappersManagerImpl.IsPatched(1973))
			{
				return WrappersManagerImpl.GetPatch(1973).__Gen_Wrap_631(light, cam, wo);
			}
			if (light != null)
			{
				return light.type switch
				{
					LightType.Directional => LensFlareCommonSRP.ShapeAttenuationDirLight(light.transform.forward, wo), 
					LightType.Point => LensFlareCommonSRP.ShapeAttenuationPointLight(), 
					LightType.Spot => LensFlareCommonSRP.ShapeAttenuationSpotConeLight(light.transform.forward, wo, light.spotAngle, light.innerSpotAngle / 180f), 
					_ => 1f, 
				};
			}
			return 1f;
		}

		private void LensFlareDataDrivenComputeOcclusion(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, bool usePanini, float paniniDistance, float paniniCropToFit)
		{
			if (WrappersManagerImpl.IsPatched(1975))
			{
				WrappersManagerImpl.GetPatch(1975).__Gen_Wrap_633(this, camera, cmd, source, usePanini, paniniDistance, paniniCropToFit);
				return;
			}
			Matrix4x4 viewProjMatrix = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix;
			cmd.SetGlobalTexture(m_Depth.name, m_Depth.nameID);
			LensFlareCommonSRP.ComputeOcclusion(m_Materials.lensFlareDataDriven, camera, m_Descriptor.width, m_Descriptor.height, usePanini, paniniDistance, paniniCropToFit, isCameraRelative: true, camera.transform.position, viewProjMatrix, cmd, taaEnabled: false, hasCloudLayer: false, null, null, ShaderConstants._FlareOcclusionTex, -1, ShaderConstants._FlareOcclusionIndex, ShaderConstants._FlareTex, ShaderConstants._FlareColorValue, -1, ShaderConstants._FlareData0, ShaderConstants._FlareData1, ShaderConstants._FlareData2, ShaderConstants._FlareData3, ShaderConstants._FlareData4);
		}

		private void LensFlareDataDriven(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, bool usePanini, float paniniDistance, float paniniCropToFit)
		{
			if (WrappersManagerImpl.IsPatched(1976))
			{
				WrappersManagerImpl.GetPatch(1976).__Gen_Wrap_633(this, camera, cmd, source, usePanini, paniniDistance, paniniCropToFit);
				return;
			}
			Matrix4x4 viewProjMatrix = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix;
			LensFlareCommonSRP.DoLensFlareDataDrivenCommon(m_Materials.lensFlareDataDriven, camera, m_Descriptor.width, m_Descriptor.height, usePanini, paniniDistance, paniniCropToFit, isCameraRelative: true, camera.transform.position, viewProjMatrix, cmd, taaEnabled: false, hasCloudLayer: false, null, null, source, (Light light, Camera cam, Vector3 wo) => GetLensFlareLightAttenuation(light, cam, wo), ShaderConstants._FlareOcclusionRemapTex, ShaderConstants._FlareOcclusionTex, ShaderConstants._FlareOcclusionIndex, 0, 0, ShaderConstants._FlareTex, ShaderConstants._FlareColorValue, ShaderConstants._FlareData0, ShaderConstants._FlareData1, ShaderConstants._FlareData2, ShaderConstants._FlareData3, ShaderConstants._FlareData4, debugView: false);
		}

		internal static void UpdateMotionBlurMatrices(ref Material material, Camera camera, XRPass xr)
		{
			if (WrappersManagerImpl.IsPatched(1977))
			{
				WrappersManagerImpl.GetPatch(1977).__Gen_Wrap_635(ref material, camera, xr);
				return;
			}
			MotionVectorsPersistentData motionVectorsPersistentData = null;
			if (camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				motionVectorsPersistentData = component.motionVectorsPersistentData;
			}
			if (motionVectorsPersistentData != null)
			{
				int num = 0;
				material.SetMatrix(k_ShaderPropertyId_PrevViewProjM, motionVectorsPersistentData.previousViewProjectionStereo[num]);
				material.SetMatrix(k_ShaderPropertyId_ViewProjM, motionVectorsPersistentData.viewProjectionStereo[num]);
			}
		}

		private void DoMotionBlur(CommandBuffer cmd, RTHandle source, RTHandle destination, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1978))
			{
				WrappersManagerImpl.GetPatch(1978).__Gen_Wrap_636(this, cmd, source, destination, ref cameraData);
				return;
			}
			Material material = m_Materials.cameraMotionBlur;
			UpdateMotionBlurMatrices(ref material, cameraData.camera, cameraData.xr);
			material.SetFloat("_Intensity", m_MotionBlur.intensity.value);
			material.SetFloat("_Clamp", m_MotionBlur.clamp.value);
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, material, (int)m_MotionBlur.quality.value);
		}

		private void DoPaniniProjection(Camera camera, CommandBuffer cmd, RTHandle source, RTHandle destination)
		{
			if (WrappersManagerImpl.IsPatched(1979))
			{
				WrappersManagerImpl.GetPatch(1979).__Gen_Wrap_361(this, camera, cmd, source, destination);
				return;
			}
			float value = m_PaniniProjection.distance.value;
			Vector2 vector = CalcViewExtents(camera);
			Vector2 vector2 = CalcCropExtents(camera, value);
			float a = vector2.x / vector.x;
			float b = vector2.y / vector.y;
			float value2 = Mathf.Min(a, b);
			float num = value;
			float w = Mathf.Lerp(1f, Mathf.Clamp01(value2), m_PaniniProjection.cropToFit.value);
			Material paniniProjection = m_Materials.paniniProjection;
			paniniProjection.SetVector(ShaderConstants._Params, new Vector4(vector.x, vector.y, num, w));
			paniniProjection.EnableKeyword((1f - Mathf.Abs(num) > float.Epsilon) ? "_GENERIC" : "_UNIT_DISTANCE");
			Blitter.BlitCameraTexture(cmd, source, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, paniniProjection, 0);
		}

		private Vector2 CalcViewExtents(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1980))
			{
				return WrappersManagerImpl.GetPatch(1980).__Gen_Wrap_637(this, camera);
			}
			float num = camera.fieldOfView * (MathF.PI / 180f);
			float num2 = (float)m_Descriptor.width / (float)m_Descriptor.height;
			float num3 = Mathf.Tan(0.5f * num);
			return new Vector2(num2 * num3, num3);
		}

		private Vector2 CalcCropExtents(Camera camera, float d)
		{
			if (WrappersManagerImpl.IsPatched(1981))
			{
				return WrappersManagerImpl.GetPatch(1981).__Gen_Wrap_638(this, camera, d);
			}
			float num = 1f + d;
			Vector2 vector = CalcViewExtents(camera);
			float num2 = Mathf.Sqrt(vector.x * vector.x + 1f);
			float num3 = 1f / num2;
			float num4 = num3 + d;
			return vector * num3 * (num / num4);
		}

		private void SetupBloom(CommandBuffer cmd, RTHandle source, Material uberMaterial)
		{
			if (WrappersManagerImpl.IsPatched(1982))
			{
				WrappersManagerImpl.GetPatch(1982).__Gen_Wrap_282(this, cmd, source, uberMaterial);
				return;
			}
			int num = 1;
			num = m_Bloom.downscale.value switch
			{
				BloomDownscaleMode.Half => 1, 
				BloomDownscaleMode.Quarter => 2, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			int num2 = m_Descriptor.width >> num;
			int num3 = m_Descriptor.height >> num;
			int num4 = Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(Mathf.Max(num2, num3), 2f) - 1f), 1, m_Bloom.maxIterations.value);
			float value = m_Bloom.clamp.value;
			float num5 = Mathf.GammaToLinearSpace(m_Bloom.threshold.value);
			float w = num5 * 0.5f;
			float num6 = Mathf.Lerp(0.05f, 0.95f, m_Bloom.scatter.value);
			Material bloom = m_Materials.bloom;
			bloom.SetVector(ShaderConstants._Params, new Vector4(num6, value, num5, w));
			CoreUtils.SetKeyword(bloom, "_BLOOM_HQ", m_Bloom.highQualityFiltering.value);
			CoreUtils.SetKeyword(bloom, "_USE_RGBM", m_UseRGBM);
			if (m_Bloom.intensityCharacterOnly.overrideState || m_Bloom.tintCharacterOnly.overrideState)
			{
				Shader.EnableKeyword("_ENABLE_BLOOM_MASK");
			}
			else
			{
				Shader.DisableKeyword("_ENABLE_BLOOM_MASK");
			}
			RenderTextureDescriptor descriptor = GetCompatibleDescriptor(num2, num3, m_DefaultHDRFormat);
			for (int i = 0; i < num4; i++)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_BloomMipUp[i], in descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_BloomMipUp[i].name);
				RenderingUtils.ReAllocateIfNeeded(ref m_BloomMipDown[i], in descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_BloomMipDown[i].name);
				descriptor.width = Mathf.Max(1, descriptor.width >> 1);
				descriptor.height = Mathf.Max(1, descriptor.height >> 1);
			}
			Blitter.BlitCameraTexture(cmd, source, m_BloomMipDown[0], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloom, 0);
			RTHandle source2 = m_BloomMipDown[0];
			for (int j = 1; j < num4; j++)
			{
				Blitter.BlitCameraTexture(cmd, source2, m_BloomMipUp[j], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloom, 1);
				Blitter.BlitCameraTexture(cmd, m_BloomMipUp[j], m_BloomMipDown[j], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloom, 2);
				source2 = m_BloomMipDown[j];
			}
			for (int num7 = num4 - 2; num7 >= 0; num7--)
			{
				RTHandle rTHandle = ((num7 == num4 - 2) ? m_BloomMipDown[num7 + 1] : m_BloomMipUp[num7 + 1]);
				RTHandle source3 = m_BloomMipDown[num7];
				RTHandle destination = m_BloomMipUp[num7];
				cmd.SetGlobalTexture(ShaderConstants._SourceTexLowMip, rTHandle);
				Blitter.BlitCameraTexture(cmd, source3, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloom, 3);
			}
			Color color = m_Bloom.tint.value.linear;
			float num8 = ColorUtils.Luminance(in color);
			color = ((num8 > 0f) ? (color * (1f / num8)) : Color.white);
			Vector4 vector = new Vector4(m_Bloom.intensity.value, color.r, color.g, color.b);
			uberMaterial.SetVector(ShaderConstants._Bloom_Params, vector);
			uberMaterial.SetFloat(ShaderConstants._Bloom_RGBM, m_UseRGBM ? 1f : 0f);
			float y = (m_Bloom.clampCharacterOnly.overrideState ? m_Bloom.clampCharacterOnly.value : value);
			float x = (m_Bloom.scatterCharacterOnly.overrideState ? Mathf.Lerp(0.05f, 0.95f, m_Bloom.scatterCharacterOnly.value) : num6);
			bloom.SetVector(ShaderConstants._Params_CharacterOnly, new Vector4(x, y, num5, w));
			Color color2 = color;
			if (m_Bloom.tintCharacterOnly.overrideState)
			{
				color2 = m_Bloom.tintCharacterOnly.value.linear;
				float num9 = ColorUtils.Luminance(in color2);
				color2 = ((num9 > 0f) ? (color2 * (1f / num9)) : Color.white);
			}
			Vector4 value2 = vector;
			if (m_Bloom.intensityCharacterOnly.overrideState)
			{
				value2 = new Vector4(m_Bloom.intensityCharacterOnly.value, color2.r, color2.g, color2.b);
			}
			uberMaterial.SetVector(ShaderConstants._Bloom_Params_CharacterOnly, value2);
			cmd.SetGlobalTexture(ShaderConstants._Bloom_Texture, m_BloomMipUp[0]);
			SetupBloomDirt(uberMaterial, m_Bloom);
		}

		private void SetupScreenTexture(Material material, bool isSceneView, CommandBuffer cmd, RTHandle source)
		{
			if (WrappersManagerImpl.IsPatched(1984))
			{
				WrappersManagerImpl.GetPatch(1984).__Gen_Wrap_639(this, material, isSceneView, cmd, source);
				return;
			}
			if (m_ScreenTexture.IsActive() && m_ScreenTexture.FrameRate.value > 1)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_DelayFrameTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_DefaultHDRFormat), FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_DelayFrameTexture");
				frame++;
				if (isFirstDelayFrame)
				{
					Shader.SetGlobalTexture("_DelayFrameTexture", source);
					isFirstDelayFrame = false;
				}
				else if (frame % m_ScreenTexture.FrameRate.value == 0)
				{
					Blitter.BlitCameraTexture(cmd, source, m_DelayFrameTexture, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, m_Materials.stopNaN, 0);
					Shader.SetGlobalTexture("_DelayFrameTexture", m_DelayFrameTexture);
				}
			}
			else
			{
				frame = 0;
				isFirstDelayFrame = true;
			}
			if (m_ScreenTexture.IsActive())
			{
				material.EnableKeyword("_SCREEN_TEXTURE");
				material.SetTexture(ShaderConstants._Glitch_Block_AddTex1, (m_ScreenTexture.AddTex1.value != null) ? m_ScreenTexture.AddTex1.value : Texture2D.whiteTexture);
				material.SetColor(ShaderConstants._Glitch_Block_Color1, m_ScreenTexture.Tex1Color.value);
				material.SetVector(value: new Vector4(m_ScreenTexture.RandomSeed01.value, m_ScreenTexture.BlockSpeed1.value, m_ScreenTexture.BlockSize.value, m_ScreenTexture.BlockOffset1.value), nameID: ShaderConstants._Glitch_Block_Params1);
				material.SetTexture(ShaderConstants._Glitch_Block_AddTex2, (m_ScreenTexture.AddTex2.value != null) ? m_ScreenTexture.AddTex2.value : Texture2D.whiteTexture);
				material.SetColor(ShaderConstants._Glitch_Block_Color2, m_ScreenTexture.Tex2Color.value);
				material.SetVector(value: new Vector4(m_ScreenTexture.RandomSeed02.value, m_ScreenTexture.BlockSpeed2.value, m_ScreenTexture.BlockSize2.value, m_ScreenTexture.BlockOffset2.value), nameID: ShaderConstants._Glitch_Block_Params2);
				material.SetVector(value: new Vector4(m_ScreenTexture.RandomSeed03.value, m_ScreenTexture.RGBOffset.value, m_ScreenTexture.BlockRGBSpeed.value, m_ScreenTexture.BlockRGBSize.value), nameID: ShaderConstants._Glitch_Block_Params3);
				material.SetVector(value: new Vector4(m_ScreenTexture.BlockRGBOffset.value, m_ScreenTexture.RandomSeed04.value, m_ScreenTexture.LinesSpeed.value, m_ScreenTexture.LinesWidth.value), nameID: ShaderConstants._Glitch_Block_Params4);
				material.SetVector(value: new Vector4(m_ScreenTexture.LinesAmount.value, m_ScreenTexture.LinesOffset.value, m_ScreenTexture.BlendMode1.value, m_ScreenTexture.BlendMode2.value), nameID: ShaderConstants._Glitch_Block_Params5);
			}
			else
			{
				material.DisableKeyword("_SCREEN_TEXTURE");
				isFirstDelayFrame = true;
			}
		}

		private void SetupValueCurve(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1985))
			{
				WrappersManagerImpl.GetPatch(1985).__Gen_Wrap_477(this, material, isSceneView);
				return;
			}
			material.SetVector("_ValueCurve_Params", new Vector4(m_ValueCurve.valueCurveToeStrength.value, m_ValueCurve.valueCurveToeLength.value, m_ValueCurve.valueCurveShoulderStrength.value, m_ValueCurve.valueCurveShoulderLength.value));
			material.SetFloat("_ValueCurve_Params2", m_ValueCurve.valueCurveShoulderAngle.value);
			if (m_ValueCurve.IsActive())
			{
				material.EnableKeyword("_VALUECURVE");
			}
			else
			{
				material.DisableKeyword("_VALUECURVE");
			}
		}

		private void SetupGlitch(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1986))
			{
				WrappersManagerImpl.GetPatch(1986).__Gen_Wrap_477(this, material, isSceneView);
				return;
			}
			float y = Mathf.Clamp01(1f - m_Glitch.jitterIntensity.value * 1.2f);
			material.SetVector(value: new Vector4(m_Glitch.jitterAmount.value, y, m_Glitch.jitterFrequency.value, m_Glitch.jitterIntensity.value), nameID: ShaderConstants._Glitch_Params1);
			if (m_Glitch.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_GLITCH");
			}
			else
			{
				material.DisableKeyword("_GLITCH");
			}
		}

		private void SetupRGBSplitGlitch(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1987))
			{
				WrappersManagerImpl.GetPatch(1987).__Gen_Wrap_477(this, material, isSceneView);
			}
			else if (m_RGBSplitGlitch.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_RGBSplitGlitch");
				material.SetVector(value: new Vector4(m_RGBSplitGlitch.speed.value, m_RGBSplitGlitch.density.value, m_RGBSplitGlitch.maxDisplace.value, m_RGBSplitGlitch.scope.value), nameID: ShaderConstants._RGB_SPLIT_Glitch_Params);
				material.SetVector(value: new Vector4(m_RGBSplitGlitch.lineSpeed.value, m_RGBSplitGlitch.lineWidth.value, m_RGBSplitGlitch.lineDistance.value, m_RGBSplitGlitch.lineScope.value), nameID: ShaderConstants._SCROLL_LINE_Params);
				material.SetVector(value: new Vector4(m_RGBSplitGlitch.maskScope.value, m_RGBSplitGlitch.minWidth.value, 0f, 0f), nameID: ShaderConstants._SCROLL_MASK_Params);
			}
			else
			{
				material.DisableKeyword("_RGBSplitGlitch");
			}
		}

		private void SetupTwitch(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1988))
			{
				WrappersManagerImpl.GetPatch(1988).__Gen_Wrap_477(this, material, isSceneView);
			}
			else if (m_Twitch.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_TWITCH");
				if (once != m_Twitch.twitchVertical.value)
				{
					start = 1f;
					once = m_Twitch.twitchVertical.value;
				}
				if (m_Twitch.twitchVertical.value)
				{
					start += Time.smoothDeltaTime;
				}
				material.SetFloat(ShaderConstants._Twitch_Params, m_Twitch.twitchVFreq.value);
			}
			else
			{
				material.DisableKeyword("_TWITCH");
			}
		}

		private void SetupDistortCustom(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1989))
			{
				WrappersManagerImpl.GetPatch(1989).__Gen_Wrap_477(this, material, isSceneView);
			}
			else if (m_DistortCustom.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_DISTORT_CUSTOM");
				material.SetVector(value: new Vector4(m_DistortCustom.uvAddOffsetX.value, m_DistortCustom.uvAddOffsetY.value, m_DistortCustom.warpIntensity.value, 0f), nameID: ShaderConstants._Distort_Custom_Params);
				material.SetTexture(ShaderConstants._Distort_Custom_WarpTex, m_DistortCustom.warpTex.value);
				material.SetVector(ShaderConstants._Distort_Custom_WarpTexTilingOffset, m_DistortCustom.warpTexTillingOffset.value);
				material.SetTexture(ShaderConstants._Distort_Custom_WarpMask, m_DistortCustom.warpMask.value);
				material.SetVector(ShaderConstants._Distort_VelocityFlow_Params, m_DistortCustom.warpVelocityFlow.value);
			}
			else
			{
				material.DisableKeyword("_DISTORT_CUSTOM");
			}
		}

		private void SetupLensDistortion(Material material, bool isSceneView)
		{
			if (WrappersManagerImpl.IsPatched(1990))
			{
				WrappersManagerImpl.GetPatch(1990).__Gen_Wrap_477(this, material, isSceneView);
				return;
			}
			float b = 1.6f * Mathf.Max(Mathf.Abs(m_LensDistortion.intensity.value * 100f), 1f);
			float num = MathF.PI / 180f * Mathf.Min(160f, b);
			float y = 2f * Mathf.Tan(num * 0.5f);
			Vector2 vector = m_LensDistortion.center.value * 2f - Vector2.one;
			Vector4 value = new Vector4(vector.x, vector.y, Mathf.Max(m_LensDistortion.xMultiplier.value, 0.0001f), Mathf.Max(m_LensDistortion.yMultiplier.value, 0.0001f));
			Vector4 value2 = new Vector4((m_LensDistortion.intensity.value >= 0f) ? num : (1f / num), y, 1f / m_LensDistortion.scale.value, m_LensDistortion.intensity.value * 100f);
			material.SetVector(ShaderConstants._Distortion_Params1, value);
			material.SetVector(ShaderConstants._Distortion_Params2, value2);
			if (m_LensDistortion.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_DISTORTION");
			}
		}

		private void SetupChromaticAberration(Material material)
		{
			if (WrappersManagerImpl.IsPatched(1991))
			{
				WrappersManagerImpl.GetPatch(1991).__Gen_Wrap_38(this, material);
				return;
			}
			material.SetVector(ShaderConstants._Chroma_Params, new Vector4(m_ChromaticAberration.offset.value.x, m_ChromaticAberration.offset.value.y, m_ChromaticAberration.intensity.value * 0.05f, 0f));
			if (m_ChromaticAberration.IsActive())
			{
				material.EnableKeyword("_CHROMATIC_ABERRATION");
			}
		}

		private void SetupVignette(Material material, XRPass xrPass)
		{
			if (WrappersManagerImpl.IsPatched(1992))
			{
				WrappersManagerImpl.GetPatch(1992).__Gen_Wrap_125(this, material, xrPass);
				return;
			}
			Color value = m_Vignette.color.value;
			Vector2 value2 = m_Vignette.center.value;
			float num = (float)m_Descriptor.width / (float)m_Descriptor.height;
			Vector4 value3 = new Vector4(value.r, value.g, value.b, m_Vignette.rounded.value ? num : 1f);
			Vector4 value4 = new Vector4(value2.x, value2.y, m_Vignette.intensity.value * 3f, m_Vignette.smoothness.value * 5f);
			material.SetVector(ShaderConstants._Vignette_Params1, value3);
			material.SetVector(ShaderConstants._Vignette_Params2, value4);
		}

		private void SetupColorGrading(CommandBuffer cmd, ref RenderingData renderingData, Material material)
		{
			if (WrappersManagerImpl.IsPatched(1993))
			{
				WrappersManagerImpl.GetPatch(1993).__Gen_Wrap_640(this, cmd, ref renderingData, material);
				return;
			}
			m_HableCurve.Init(m_Tonemapping.toeStrength.value, m_Tonemapping.toeLength.value, m_Tonemapping.shoulderStrength.value, m_Tonemapping.shoulderLength.value, m_Tonemapping.shoulderAngle.value, m_Tonemapping.gamma.value);
			ref PostProcessingData postProcessingData = ref renderingData.postProcessingData;
			bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
			int lutSize = postProcessingData.lutSize;
			int num = lutSize * lutSize;
			float w = Mathf.Pow(2f, m_ColorAdjustments.postExposure.value);
			cmd.SetGlobalTexture(ShaderConstants._InternalLut, m_InternalLut.nameID);
			if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
			{
				cmd.SetGlobalTexture(ShaderConstants._InternalLut_Char, m_InternalLut_Char.nameID);
			}
			material.SetVector(ShaderConstants._Lut_Params, new Vector4(1f / (float)num, 1f / (float)lutSize, (float)lutSize - 1f, w));
			material.SetTexture(ShaderConstants._UserLut, m_ColorLookup.texture.value);
			material.SetVector(ShaderConstants._UserLut_Params, (!m_ColorLookup.IsActive()) ? Vector4.zero : new Vector4(1f / (float)m_ColorLookup.texture.value.width, 1f / (float)m_ColorLookup.texture.value.height, (float)m_ColorLookup.texture.value.height - 1f, m_ColorLookup.contribution.value));
			if (flag)
			{
				material.EnableKeyword("_HDR_GRADING");
				return;
			}
			if (m_Tonemapping.mode.value > TonemappingMode.None)
			{
				Debug.Log("Zohar" + m_Tonemapping.mode.value);
				material.EnableKeyword("_TONEMAP_UE4");
			}
			material.SetVector(ShaderConstants._CustomToneCurve, m_HableCurve.uniforms.curve);
			material.SetVector(ShaderConstants._ToeSegmentA, m_HableCurve.uniforms.toeSegmentA);
			material.SetVector(ShaderConstants._ToeSegmentB, m_HableCurve.uniforms.toeSegmentB);
			material.SetVector(ShaderConstants._MidSegmentA, m_HableCurve.uniforms.midSegmentA);
			material.SetVector(ShaderConstants._MidSegmentB, m_HableCurve.uniforms.midSegmentB);
			material.SetVector(ShaderConstants._ShoSegmentA, m_HableCurve.uniforms.shoSegmentA);
			material.SetVector(ShaderConstants._ShoSegmentB, m_HableCurve.uniforms.shoSegmentB);
			material.SetFloat(ShaderConstants._ACESParamA, m_Tonemapping.acesParamA.value);
			material.SetFloat(ShaderConstants._ACESParamB, m_Tonemapping.acesParamB.value);
			material.SetFloat(ShaderConstants._ACESParamC, m_Tonemapping.acesParamC.value);
			material.SetFloat(ShaderConstants._ACESParamD, m_Tonemapping.acesParamD.value);
			material.SetFloat(ShaderConstants._ACESParamE, m_Tonemapping.acesParamE.value);
		}

		private void SetupGrain(ref CameraData cameraData, Material material)
		{
			if (WrappersManagerImpl.IsPatched(1949))
			{
				WrappersManagerImpl.GetPatch(1949).__Gen_Wrap_622(this, ref cameraData, material);
			}
			else if (!m_HasFinalPass && m_FilmGrain.IsActive())
			{
				material.EnableKeyword("_FILM_GRAIN");
				if (m_FilmGrain.type.value == FilmGrainLookup.Improve)
				{
					material.DisableKeyword("_FILM_GRAIN");
					material.EnableKeyword("FILM_GRAIN_IMPROVE");
				}
				else
				{
					material.DisableKeyword("FILM_GRAIN_IMPROVE");
					material.EnableKeyword("_FILM_GRAIN");
				}
				PostProcessUtils.ConfigureFilmGrain(m_Data, m_FilmGrain, cameraData.pixelWidth, cameraData.pixelHeight, material);
			}
		}

		private void SetupGrayScale(Material material)
		{
			if (WrappersManagerImpl.IsPatched(1994))
			{
				WrappersManagerImpl.GetPatch(1994).__Gen_Wrap_38(this, material);
			}
			else if (m_GrayScale.IsActive() && m_GrayScale.mode == GrayScaleMode.Enable)
			{
				material.EnableKeyword("_GRAY_SCALE");
				material.SetVector(value: new Vector4(m_GrayScale.ramapMin.value, m_GrayScale.ramapMax.value, m_GrayScale.screenColour.value, m_GrayScale.reverseColor.value), nameID: ShaderConstants._GrayScale_Params);
				material.SetVector(ShaderConstants._GrayScale_Color1, m_GrayScale.grayScaleColor1.value);
				material.SetVector(ShaderConstants._GrayScale_Color2, m_GrayScale.grayScaleColor2.value);
			}
			else
			{
				material.DisableKeyword("_GRAY_SCALE");
			}
		}

		private void SetupSpecialContrast(Material uberMaterial)
		{
			if (WrappersManagerImpl.IsPatched(1995))
			{
				WrappersManagerImpl.GetPatch(1995).__Gen_Wrap_38(this, uberMaterial);
			}
			else
			{
				uberMaterial.SetFloat(ShaderConstants._SpecialContrast, m_ColorAdjustments.specialContrast.value);
			}
		}

		private void SetupDithering(ref CameraData cameraData, Material material)
		{
			if (WrappersManagerImpl.IsPatched(1951))
			{
				WrappersManagerImpl.GetPatch(1951).__Gen_Wrap_622(this, ref cameraData, material);
			}
			else if (!m_HasFinalPass && cameraData.isDitheringEnabled)
			{
				material.EnableKeyword("_DITHERING");
				m_DitheringTextureIndex = PostProcessUtils.ConfigureDithering(m_Data, m_DitheringTextureIndex, cameraData.pixelWidth, cameraData.pixelHeight, material);
			}
		}

		private void SetupHDROutput(HDROutputUtils.HDRDisplayInformation hdrDisplayInformation, ColorGamut hdrDisplayColorGamut, Material material, HDROutputUtils.Operation hdrOperations)
		{
			if (WrappersManagerImpl.IsPatched(1955))
			{
				WrappersManagerImpl.GetPatch(1955).__Gen_Wrap_624(this, hdrDisplayInformation, hdrDisplayColorGamut, material, hdrOperations);
				return;
			}
			UniversalRenderPipeline.GetHDROutputLuminanceParameters(hdrDisplayInformation, hdrDisplayColorGamut, m_Tonemapping, out var hdrOutputParameters);
			material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, hdrOutputParameters);
			HDROutputUtils.ConfigureHDROutput(material, hdrDisplayColorGamut, hdrOperations);
		}

		private void RenderFinalPass(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1947))
			{
				WrappersManagerImpl.GetPatch(1947).__Gen_Wrap_29(this, cmd, ref renderingData);
				return;
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			Material finalPass = m_Materials.finalPass;
			finalPass.shaderKeywords = null;
			PostProcessUtils.SetSourceSize(cmd, cameraData.cameraTargetDescriptor);
			SetupGrain(ref cameraData, finalPass);
			SetupDithering(ref cameraData, finalPass);
			if (RequireSRGBConversionBlitToBackBuffer(ref cameraData))
			{
				finalPass.EnableKeyword("_LINEAR_TO_SRGB_CONVERSION");
			}
			HDROutputUtils.Operation operation = HDROutputUtils.Operation.None;
			bool flag = RequireHDROutput(ref cameraData);
			if (flag)
			{
				operation = (m_EnableColorEncodingIfNeeded ? HDROutputUtils.Operation.ColorEncoding : HDROutputUtils.Operation.None);
				if (!cameraData.postProcessEnabled)
				{
					operation |= HDROutputUtils.Operation.ColorConversion;
				}
				SetupHDROutput(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, finalPass, operation);
			}
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			bool flag2 = activeDebugHandler?.WriteToDebugScreenTexture(ref cameraData) ?? false;
			if (m_UseSwapBuffer)
			{
				m_Source = cameraData.renderer.GetCameraColorBackBuffer(cmd);
			}
			RTHandle source = m_Source;
			RenderBufferLoadAction loadAction = (cameraData.isDefaultViewport ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
			bool flag3 = cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing;
			bool flag4 = cameraData.imageScalingMode == ImageScalingMode.Upscaling && cameraData.upscalingFilter == ImageUpscalingFilter.FSR;
			bool flag5 = cameraData.IsTemporalAAEnabled() && cameraData.taaSettings.contrastAdaptiveSharpening > 0f && !flag4;
			if (cameraData.imageScalingMode != ImageScalingMode.None)
			{
				bool num = flag3 | flag4;
				RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
				descriptor.msaaSamples = 1;
				descriptor.depthBufferBits = 0;
				if (!flag)
				{
					descriptor.graphicsFormat = UniversalRenderPipeline.MakeUnormRenderTextureGraphicsFormat();
				}
				m_Materials.scalingSetup.shaderKeywords = null;
				if (num)
				{
					if (flag)
					{
						SetupHDROutput(cameraData.hdrDisplayInformation, cameraData.hdrDisplayColorGamut, m_Materials.scalingSetup, HDROutputUtils.Operation.None);
					}
					if (flag3 & flag4)
					{
						m_Materials.scalingSetup.EnableKeyword("_FXAA_AND_GAMMA_20");
					}
					else if (flag3)
					{
						m_Materials.scalingSetup.EnableKeyword("_FXAA");
					}
					else if (flag4)
					{
						m_Materials.scalingSetup.EnableKeyword("_GAMMA_20");
					}
					RenderingUtils.ReAllocateIfNeeded(ref m_ScalingSetupTarget, in descriptor, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_ScalingSetupTexture");
					Blitter.BlitCameraTexture(cmd, m_Source, m_ScalingSetupTarget, loadAction, RenderBufferStoreAction.Store, m_Materials.scalingSetup, 0);
					source = m_ScalingSetupTarget;
				}
				switch (cameraData.imageScalingMode)
				{
				case ImageScalingMode.Upscaling:
					switch (cameraData.upscalingFilter)
					{
					case ImageUpscalingFilter.Point:
						if (!flag5)
						{
							finalPass.EnableKeyword("_POINT_SAMPLING");
						}
						break;
					case ImageUpscalingFilter.FSR:
					{
						m_Materials.easu.shaderKeywords = null;
						RenderTextureDescriptor descriptor2 = descriptor;
						descriptor2.width = cameraData.pixelWidth;
						descriptor2.height = cameraData.pixelHeight;
						RenderingUtils.ReAllocateIfNeeded(ref m_UpscaledTarget, in descriptor2, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_UpscaledTexture");
						Vector2 vector = new Vector2(cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height);
						Vector2 outputImageSizeInPixels = new Vector2(cameraData.pixelWidth, cameraData.pixelHeight);
						FSRUtils.SetEasuConstants(cmd, vector, vector, outputImageSizeInPixels);
						Blitter.BlitCameraTexture(cmd, source, m_UpscaledTarget, loadAction, RenderBufferStoreAction.Store, m_Materials.easu, 0);
						float sharpnessLinear = (cameraData.fsrOverrideSharpness ? cameraData.fsrSharpness : 0.92f);
						if (cameraData.fsrSharpness > 0f)
						{
							finalPass.EnableKeyword(flag ? "_EASU_RCAS_AND_HDR_INPUT" : "_RCAS");
							FSRUtils.SetRcasConstantsLinear(cmd, sharpnessLinear);
						}
						source = m_UpscaledTarget;
						PostProcessUtils.SetSourceSize(cmd, descriptor2);
						break;
					}
					}
					break;
				case ImageScalingMode.Downscaling:
					flag5 = false;
					break;
				}
			}
			else if (flag3)
			{
				finalPass.EnableKeyword("_FXAA");
			}
			if (flag5)
			{
				finalPass.EnableKeyword("_RCAS");
				FSRUtils.SetRcasConstantsLinear(cmd, cameraData.taaSettings.contrastAdaptiveSharpening);
			}
			RenderTargetIdentifier cameraTargetIdentifier = RenderingUtils.GetCameraTargetIdentifier(ref renderingData);
			if (flag2)
			{
				Blitter.BlitCameraTexture(cmd, source, activeDebugHandler.DebugScreenColorHandle, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, finalPass, 0);
				cameraData.renderer.ConfigureCameraTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
				return;
			}
			RTHandleStaticHelpers.SetRTHandleStaticWrapper(cameraTargetIdentifier);
			RTHandle s_RTHandleWrapper = RTHandleStaticHelpers.s_RTHandleWrapper;
			if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
			{
				cmd.EnableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
			}
			RenderingUtils.FinalBlit(cmd, ref cameraData, source, s_RTHandleWrapper, loadAction, RenderBufferStoreAction.Store, finalPass, 0);
			if (renderingData.cameraData.renderType == CameraRenderType.Overlay && FIXINGGAMMA_ENABLE)
			{
				cmd.DisableShaderKeyword("_SRGB_TO_LINEAR_CONVERSION");
			}
		}

		private void InitSplitConfig()
		{
			if (WrappersManagerImpl.IsPatched(1996))
			{
				WrappersManagerImpl.GetPatch(1996).__Gen_Wrap_1(this);
			}
			else if (!(urpAsset == null) && urpAsset.UseSplitProcessingData)
			{
				LoadConfigIfNull(urpAsset.effectProcessingData.profile, ref m_EffectBloomConfig);
				LoadConfigIfNull(urpAsset.effectProcessingData.profile, ref m_EffectTonemappingConfig);
				Debug.Log("Init Split Config");
			}
		}

		private void InitRTDescriptor()
		{
			if (WrappersManagerImpl.IsPatched(1939))
			{
				WrappersManagerImpl.GetPatch(1939).__Gen_Wrap_1(this);
				return;
			}
			m_SceneTempRTDescriptor = GetCompatibleDescriptor();
			m_SceneTempRTDescriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_SRGB;
			m_EffectTempRTDescriptor = GetCompatibleDescriptor();
			m_EffectTempRTDescriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_SRGB;
		}

		private void LoadConfigIfNull<T>(VolumeProfile profile, ref T config) where T : VolumeComponent
		{
			if (profile != null && config == null)
			{
				profile.TryGet<T>(typeof(T), out config);
			}
		}

		private void DisposeSplitUberPost()
		{
			if (WrappersManagerImpl.IsPatched(767))
			{
				WrappersManagerImpl.GetPatch(767).__Gen_Wrap_1(this);
				return;
			}
			m_SceneBaseColorRT?.Release();
			m_SceneTempRT?.Release();
			m_EffectTempRT?.Release();
		}

		private void SetupKeywords()
		{
			if (WrappersManagerImpl.IsPatched(1997))
			{
				WrappersManagerImpl.GetPatch(1997).__Gen_Wrap_1(this);
			}
			else if (!(urpAsset == null))
			{
				if (urpAsset.UseSplitProcessingData)
				{
					m_Materials.uber.EnableKeyword("_USE_PROCESSING_SPLIT");
					m_Materials.uber.DisableKeyword("_BLOOM_HQ");
					m_Materials.uber.DisableKeyword("_BLOOM_HQ_DIRT");
					m_Materials.uber.DisableKeyword("_BLOOM_LQ_DIRT");
					m_Materials.uber.DisableKeyword("_TONEMAP_ACES");
					m_Materials.uber.DisableKeyword("_TONEMAP_ACESPLUS");
					m_Materials.uber.DisableKeyword("_TONEMAP_GT");
					m_Materials.uber.DisableKeyword("_TONEMAP_UE4");
				}
				else
				{
					m_Materials.uber.DisableKeyword("_USE_PROCESSING_SPLIT");
				}
			}
		}

		private void SetupSplitEffectBloom(CommandBuffer cmd, RTHandle source, Material bloomMaterial, Material uberMaterial, Bloom bloomConfig, out RTHandle bloomRTHandle, bool isEnableCharacterSplit = false)
		{
			if (WrappersManagerImpl.IsPatched(1998))
			{
				WrappersManagerImpl.GetPatch(1998).__Gen_Wrap_642(this, cmd, source, bloomMaterial, uberMaterial, bloomConfig, out bloomRTHandle, isEnableCharacterSplit);
				return;
			}
			int num = 1;
			num = bloomConfig.downscale.value switch
			{
				BloomDownscaleMode.Half => 1, 
				BloomDownscaleMode.Quarter => 2, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			int num2 = m_Descriptor.width >> num;
			int num3 = m_Descriptor.height >> num;
			int num4 = Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(Mathf.Max(num2, num3), 2f) - 1f), 1, bloomConfig.maxIterations.value);
			float value = bloomConfig.clamp.value;
			float num5 = Mathf.GammaToLinearSpace(bloomConfig.threshold.value);
			float w = num5 * 0.5f;
			float x = Mathf.Lerp(0.05f, 0.95f, bloomConfig.scatter.value);
			bloomMaterial.SetVector(ShaderConstants._Params, new Vector4(x, value, num5, w));
			CoreUtils.SetKeyword(bloomMaterial, "_BLOOM_HQ", bloomConfig.highQualityFiltering.value);
			CoreUtils.SetKeyword(bloomMaterial, "_USE_RGBM", m_UseRGBM);
			RenderTextureDescriptor descriptor = GetCompatibleDescriptor(num2, num3, m_DefaultHDRFormat);
			for (int i = 0; i < num4; i++)
			{
				RenderingUtils.ReAllocateIfNeeded(ref m_BloomMipUp[i], in descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_BloomMipUp[i].name);
				RenderingUtils.ReAllocateIfNeeded(ref m_BloomMipDown[i], in descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, m_BloomMipDown[i].name);
				descriptor.width = Mathf.Max(1, descriptor.width >> 1);
				descriptor.height = Mathf.Max(1, descriptor.height >> 1);
			}
			Blitter.BlitCameraTexture(cmd, source, m_BloomMipDown[0], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloomMaterial, 0);
			RTHandle source2 = m_BloomMipDown[0];
			for (int j = 1; j < num4; j++)
			{
				Blitter.BlitCameraTexture(cmd, source2, m_BloomMipUp[j], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloomMaterial, 1);
				Blitter.BlitCameraTexture(cmd, m_BloomMipUp[j], m_BloomMipDown[j], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloomMaterial, 2);
				source2 = m_BloomMipDown[j];
			}
			for (int num6 = num4 - 2; num6 >= 0; num6--)
			{
				RTHandle rTHandle = ((num6 == num4 - 2) ? m_BloomMipDown[num6 + 1] : m_BloomMipUp[num6 + 1]);
				RTHandle source3 = m_BloomMipDown[num6];
				RTHandle destination = m_BloomMipUp[num6];
				cmd.SetGlobalTexture(ShaderConstants._SourceTexLowMip, rTHandle);
				Blitter.BlitCameraTexture(cmd, source3, destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, bloomMaterial, 3);
			}
			bloomRTHandle = m_BloomMipUp[0];
			Color color = bloomConfig.tint.value.linear;
			float num7 = ColorUtils.Luminance(in color);
			color = ((num7 > 0f) ? (color * (1f / num7)) : Color.white);
			Vector4 vector = new Vector4(bloomConfig.intensity.value, color.r, color.g, color.b);
			uberMaterial.SetVector(ShaderConstants._Bloom_Params, vector);
			uberMaterial.SetFloat(ShaderConstants._Bloom_RGBM, m_UseRGBM ? 1f : 0f);
			if (isEnableCharacterSplit)
			{
				SetupBloomCharacterOnly(uberMaterial, bloomConfig, color, vector);
			}
			SetupBloomDirt(uberMaterial, bloomConfig);
		}

		private void SetupBloomCharacterOnly(Material uberMaterial, Bloom bloomConfig, Color tint, Vector4 bloomParams)
		{
			if (WrappersManagerImpl.IsPatched(1999))
			{
				WrappersManagerImpl.GetPatch(1999).__Gen_Wrap_641(this, uberMaterial, bloomConfig, tint, bloomParams);
				return;
			}
			Color color = tint;
			if (bloomConfig.tintCharacterOnly.overrideState)
			{
				color = bloomConfig.tintCharacterOnly.value.linear;
				float num = ColorUtils.Luminance(in color);
				color = ((num > 0f) ? (color * (1f / num)) : Color.white);
			}
			Vector4 value = bloomParams;
			if (bloomConfig.intensityCharacterOnly.overrideState)
			{
				value = new Vector4(bloomConfig.intensityCharacterOnly.value, color.r, color.g, color.b);
			}
			uberMaterial.SetVector(ShaderConstants._Bloom_Params_CharacterOnly, value);
		}

		private void SetupBloomDirt(Material uberMaterial, Bloom bloomConfig)
		{
			if (WrappersManagerImpl.IsPatched(1983))
			{
				WrappersManagerImpl.GetPatch(1983).__Gen_Wrap_125(this, uberMaterial, bloomConfig);
				return;
			}
			Texture texture = ((bloomConfig.dirtTexture.value == null) ? Texture2D.blackTexture : bloomConfig.dirtTexture.value);
			float num = (float)texture.width / (float)texture.height;
			float num2 = (float)m_Descriptor.width / (float)m_Descriptor.height;
			Vector4 value = new Vector4(1f, 1f, 0f, 0f);
			float value2 = bloomConfig.dirtIntensity.value;
			if (num > num2)
			{
				value.x = num2 / num;
				value.z = (1f - value.x) * 0.5f;
			}
			else if (num2 > num)
			{
				value.y = num / num2;
				value.w = (1f - value.y) * 0.5f;
			}
			uberMaterial.SetVector(ShaderConstants._LensDirt_Params, value);
			uberMaterial.SetFloat(ShaderConstants._LensDirt_Intensity, value2);
			uberMaterial.SetTexture(ShaderConstants._LensDirt_Texture, texture);
			if (bloomConfig.highQualityFiltering.value)
			{
				uberMaterial.EnableKeyword((value2 > 0f) ? "_BLOOM_HQ_DIRT" : "_BLOOM_HQ");
			}
			else
			{
				uberMaterial.EnableKeyword((value2 > 0f) ? "_BLOOM_LQ_DIRT" : "_BLOOM_LQ");
			}
		}

		private void InitRadialBlur(MaterialLibrary m_Materials)
		{
			if (WrappersManagerImpl.IsPatched(2000))
			{
				WrappersManagerImpl.GetPatch(2000).__Gen_Wrap_38(this, m_Materials);
			}
			else
			{
				radialBlurMaterial = m_Materials.radialBlur;
			}
		}

		private void SetShaderParams()
		{
			if (WrappersManagerImpl.IsPatched(2001))
			{
				WrappersManagerImpl.GetPatch(2001).__Gen_Wrap_1(this);
				return;
			}
			radialBlurMaterial.SetVector(RadialBlurShaderParams.center, m_RadialBlur.GetCenter());
			radialBlurMaterial.SetFloat(RadialBlurShaderParams.intensity, m_RadialBlur.GetIntensity());
			radialBlurMaterial.SetFloat(RadialBlurShaderParams.delay, m_RadialBlur.GetDelay());
			radialBlurMaterial.SetInt(RadialBlurShaderParams.sampleCount, m_RadialBlur.GetSampleCount());
		}

		public void SetupRadialBlur(CommandBuffer cmd, RTHandle source, RTHandle destination, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2002))
			{
				WrappersManagerImpl.GetPatch(2002).__Gen_Wrap_636(this, cmd, source, destination, ref cameraData);
				return;
			}
			SetShaderParams();
			cmd.SetGlobalTexture("_Source", source);
			Blitter.BlitCameraTexture(cmd, source, destination, radialBlurMaterial, 0);
		}

		private void SetupSplitVignette(Material material, Vignette vignette, XRPass xrPass)
		{
			if (WrappersManagerImpl.IsPatched(2003))
			{
				WrappersManagerImpl.GetPatch(2003).__Gen_Wrap_282(this, material, vignette, xrPass);
				return;
			}
			Color value = vignette.color.value;
			Vector2 value2 = vignette.center.value;
			float num = (float)m_Descriptor.width / (float)m_Descriptor.height;
			Vector4 value3 = new Vector4(value.r, value.g, value.b, vignette.rounded.value ? num : 1f);
			Vector4 value4 = new Vector4(value2.x, value2.y, vignette.intensity.value * 3f, vignette.smoothness.value * 5f);
			material.SetVector(ShaderConstants._Vignette_Params1, value3);
			material.SetVector(ShaderConstants._Vignette_Params2, value4);
		}

		private void SetupSplitColorGrading(CommandBuffer cmd, ref RenderingData renderingData, Material material, Tonemapping tonemapping)
		{
			if (WrappersManagerImpl.IsPatched(2004))
			{
				WrappersManagerImpl.GetPatch(2004).__Gen_Wrap_643(this, cmd, ref renderingData, material, tonemapping);
				return;
			}
			m_HableCurve.Init(tonemapping.toeStrength.value, tonemapping.toeLength.value, tonemapping.shoulderStrength.value, tonemapping.shoulderLength.value, tonemapping.shoulderAngle.value, tonemapping.gamma.value);
			ref PostProcessingData postProcessingData = ref renderingData.postProcessingData;
			bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
			int lutSize = postProcessingData.lutSize;
			int num = lutSize * lutSize;
			float w = Mathf.Pow(2f, m_ColorAdjustments.postExposure.value);
			cmd.SetGlobalTexture(ShaderConstants._InternalLut, m_InternalLut.nameID);
			material.SetVector(ShaderConstants._Lut_Params, new Vector4(1f / (float)num, 1f / (float)lutSize, (float)lutSize - 1f, w));
			material.SetTexture(ShaderConstants._UserLut, m_ColorLookup.texture.value);
			material.SetVector(ShaderConstants._UserLut_Params, (!m_ColorLookup.IsActive()) ? Vector4.zero : new Vector4(1f / (float)m_ColorLookup.texture.value.width, 1f / (float)m_ColorLookup.texture.value.height, (float)m_ColorLookup.texture.value.height - 1f, m_ColorLookup.contribution.value));
			if (flag)
			{
				material.EnableKeyword("_HDR_GRADING");
				return;
			}
			material.DisableKeyword("_TONEMAP_ACES");
			material.DisableKeyword("_TONEMAP_ACESPLUS");
			material.DisableKeyword("_TONEMAP_UE4");
			material.DisableKeyword("_TONEMAP_GT");
			material.DisableKeyword("_TONEMAP_GENSHIN");
			if (tonemapping.mode.value == TonemappingMode.MixPro)
			{
				material.EnableKeyword("_TONEMAP_UE4");
			}
			else
			{
				material.DisableKeyword("_TONEMAP_ACES");
				material.DisableKeyword("_TONEMAP_ACESPLUS");
				material.DisableKeyword("_TONEMAP_UE4");
				material.DisableKeyword("_TONEMAP_GT");
				material.DisableKeyword("_TONEMAP_GENSHIN");
			}
			material.SetVector(ShaderConstants._CustomToneCurve, m_HableCurve.uniforms.curve);
			material.SetVector(ShaderConstants._ToeSegmentA, m_HableCurve.uniforms.toeSegmentA);
			material.SetVector(ShaderConstants._ToeSegmentB, m_HableCurve.uniforms.toeSegmentB);
			material.SetVector(ShaderConstants._MidSegmentA, m_HableCurve.uniforms.midSegmentA);
			material.SetVector(ShaderConstants._MidSegmentB, m_HableCurve.uniforms.midSegmentB);
			material.SetVector(ShaderConstants._ShoSegmentA, m_HableCurve.uniforms.shoSegmentA);
			material.SetVector(ShaderConstants._ShoSegmentB, m_HableCurve.uniforms.shoSegmentB);
		}

		public static bool CheckLensFlareFeatureSupport()
		{
			if (WrappersManagerImpl.IsPatched(2009))
			{
				return WrappersManagerImpl.GetPatch(2009).__Gen_Wrap_40();
			}
			return false;
		}

		public static bool CheckGlareFeatureSupport()
		{
			if (WrappersManagerImpl.IsPatched(2010))
			{
				return WrappersManagerImpl.GetPatch(2010).__Gen_Wrap_40();
			}
			return false;
		}

		internal RenderTextureFormat CheckSupportedRenderTextureFormat()
		{
			if (WrappersManagerImpl.IsPatched(2011))
			{
				return WrappersManagerImpl.GetPatch(2011).__Gen_Wrap_644(this);
			}
			if (!_11R11G10BFormatSupported)
			{
				if (!_2A10R10G10BFormatSupported)
				{
					if (!_defaultHDRFormatSupported)
					{
						return RenderTextureFormat.Default;
					}
					return RenderTextureFormat.DefaultHDR;
				}
				return RenderTextureFormat.ARGB2101010;
			}
			return RenderTextureFormat.RGB111110Float;
		}

		private void CheckFeatureSupport()
		{
			if (WrappersManagerImpl.IsPatched(2012))
			{
				WrappersManagerImpl.GetPatch(2012).__Gen_Wrap_1(this);
				return;
			}
			if (m_currenBloom.GetAllowLensSurface())
			{
				_useLensSurface = true;
			}
			else
			{
				_useLensSurface = false;
			}
			if (m_currenBloom.GetAllowLensFlare() && CheckLensFlareFeatureSupport() && HighQualityBloom.quality.value <= HighQualityBloom.Quality.Medium)
			{
				_useLensFlare = true;
			}
			else
			{
				_useLensFlare = false;
			}
			if (m_currenBloom.GetAllowGlare() && CheckGlareFeatureSupport() && HighQualityBloom.quality.value <= HighQualityBloom.Quality.Medium)
			{
				_useGlare = true;
			}
			else
			{
				_useGlare = false;
			}
			if (_debugView != HighQualityBloom.DebugView.None && ((!_useLensFlare && (_debugView == HighQualityBloom.DebugView.LensFlare || _debugView == HighQualityBloom.DebugView.RawLensFlare)) || (!_useGlare && (_debugView == HighQualityBloom.DebugView.Glare || _debugView == HighQualityBloom.DebugView.RawGlare))))
			{
				_debugView = HighQualityBloom.DebugView.None;
			}
			_useComputeShaders = false;
			_useGeometryShaders = false;
		}

		private RTHandle[] CreateRTHandlesMip(int mipLevel, string name)
		{
			if (WrappersManagerImpl.IsPatched(2013))
			{
				return WrappersManagerImpl.GetPatch(2013).__Gen_Wrap_645(this, mipLevel, name);
			}
			RTHandle[] array = new RTHandle[mipLevel];
			for (int i = 0; i < mipLevel; i++)
			{
				string name2 = name + i;
				array[i] = RTHandles.Alloc(1, 1, 1, DepthBits.None, GraphicsFormat.R8G8B8A8_UNorm, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, VRTextureUsage.None, name2);
			}
			return array;
		}

		private void HighQualityBloomEnable(MaterialLibrary m_Materials)
		{
			if (WrappersManagerImpl.IsPatched(2014))
			{
				WrappersManagerImpl.GetPatch(2014).__Gen_Wrap_38(this, m_Materials);
				return;
			}
			_renderTextureFormat = CheckSupportedRenderTextureFormat();
			_sourceContext = new RenderContext[1]
			{
				new RenderContext()
			};
			_renderContext = new RenderContext[miplevel];
			for (int i = 0; i < miplevel; i++)
			{
				_renderContext[i] = new RenderContext();
			}
			_renderMaterialNoGeometry = m_Materials.highqualityBloom35;
			_renderMaterialGeometry = m_Materials.highqualityBloom35;
			_renderTargetsBundle = new List<RTHandle>();
			_renderKeywordsBundle = new List<MaterialKeywords>();
			_bloomDownBuffer = new RTHandle[miplevel * 3];
			_bloomUpBuffer = new RTHandle[miplevel * 3];
		}

		private void HighQualityBloomRTHandleRelease(RTHandle[] rthandles)
		{
			if (WrappersManagerImpl.IsPatched(769))
			{
				WrappersManagerImpl.GetPatch(769).__Gen_Wrap_38(this, rthandles);
				return;
			}
			for (int i = 0; i < rthandles.Length; i++)
			{
				rthandles[i]?.Release();
			}
		}

		private void HighQualityBloomDispose()
		{
			if (WrappersManagerImpl.IsPatched(768))
			{
				WrappersManagerImpl.GetPatch(768).__Gen_Wrap_1(this);
				return;
			}
			HighQualityBloomRTHandleRelease(_bloomUpBuffer);
			HighQualityBloomRTHandleRelease(_bloomDownBuffer);
			_highQualityBloomOutput?.Release();
			_sourceFrameBuffer?.Release();
			_destinationFrameBuffer?.Release();
			_selectiveRenderTarget?.Release();
			m_EffectBloomResultRT = null;
			_rtHandlePool.Clear();
			_rtPoolRefCount.Clear();
		}

		private void PrepareScattering(float Scattering, float scale, ref int iterations, ref float spread)
		{
			if (WrappersManagerImpl.IsPatched(2015))
			{
				WrappersManagerImpl.GetPatch(2015).__Gen_Wrap_646(this, Scattering, scale, ref iterations, ref spread);
				return;
			}
			float num = scale + Mathf.Clamp(Scattering, 1f, 10f) - 10f;
			iterations = Mathf.Max(Mathf.FloorToInt(num), 1);
			spread = ((num > 1f) ? (0.5f + num - (float)iterations) : 0.5f);
		}

		private void UpdateMipRenderContext(CameraData cameraData, RenderContext[] renderContexts, RenderDimension rawDimension, int levels, RenderTextureFormat format, int depthBufferBits, bool enableRandomWrite)
		{
			if (WrappersManagerImpl.IsPatched(2016))
			{
				WrappersManagerImpl.GetPatch(2016).__Gen_Wrap_649(this, cameraData, renderContexts, rawDimension, levels, format, depthBufferBits, enableRandomWrite);
				return;
			}
			for (int i = 0; i < levels; i++)
			{
				renderContexts[i].UpdateRenderContext(cameraData, format, depthBufferBits, enableRandomWrite, rawDimension);
				rawDimension.width = Mathf.Max(SinglePassStereoDownscale(cameraIsStereo: false, rawDimension.width, 2), 1);
				rawDimension.height = Mathf.Max(rawDimension.height / 2, 1);
			}
		}

		private static int SinglePassStereoDownscale(bool cameraIsStereo, int size, int scale)
		{
			if (WrappersManagerImpl.IsPatched(2020))
			{
				return WrappersManagerImpl.GetPatch(2020).__Gen_Wrap_648(cameraIsStereo, size, scale);
			}
			return size / scale;
		}

		private void SetupHighQualityBloom(CommandBuffer cmd, RTHandle source, RTHandle destination, ref CameraData cameraData, HighQualityBloom m_HighQualityBloom, HighQualityBloomName bloomIndex = HighQualityBloomName.First, int overrideBaseWidth = 0, int overrideBaseHeight = 0, bool excludeEffect = false, bool compositeEffectBloom = false)
		{
			if (WrappersManagerImpl.IsPatched(2023))
			{
				WrappersManagerImpl.GetPatch(2023).__Gen_Wrap_667(this, cmd, source, destination, ref cameraData, m_HighQualityBloom, bloomIndex, overrideBaseWidth, overrideBaseHeight, excludeEffect, compositeEffectBloom);
				return;
			}
			if (source == null)
			{
				Debug.LogError("SetupHighQualityBloom: source RTHandle is null, skipping bloom processing");
				return;
			}
			m_BloomBaseWidthOverride = overrideBaseWidth;
			m_BloomBaseHeightOverride = overrideBaseHeight;
			m_BloomExcludeEffect = excludeEffect;
			m_BloomCompositeEffect = compositeEffectBloom;
			m_currenBloom = m_HighQualityBloom;
			m_BloomIndex = bloomIndex;
			switch (m_BloomIndex)
			{
			case HighQualityBloomName.First:
				m_name = "_First";
				break;
			case HighQualityBloomName.Second:
				m_name = "_Second";
				break;
			case HighQualityBloomName.Effect:
				m_name = "_Effect";
				break;
			}
			cameraWidth = Mathf.RoundToInt(cameraData.cameraTargetDescriptor.width);
			cameraHeight = Mathf.RoundToInt(cameraData.cameraTargetDescriptor.height);
			if (cameraData.camera.allowDynamicResolution)
			{
				cameraWidth = Mathf.RoundToInt((float)cameraData.cameraTargetDescriptor.width * ScalableBufferManager.widthScaleFactor);
				cameraHeight = Mathf.RoundToInt((float)cameraData.cameraTargetDescriptor.height * ScalableBufferManager.widthScaleFactor);
			}
			aspect = cameraData.camera.aspect;
			worldToCameraMatrix = cameraData.camera.worldToCameraMatrix;
			_ = cameraData.camera.targetTexture != null;
			RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.msaaSamples = 1;
			cameraTargetDescriptor.depthBufferBits = 0;
			_cameraData = cameraData;
			_commandBuffer = cmd;
			CheckFeatureSupport();
			_sourceFrameBuffer = source;
			_destinationFrameBuffer = destination;
			UpdateRenderBuffer();
			_resolutionScale = new Vector2((float)_renderContext[0].width / _referenceResolution.x * (float)_renderContext[0].height / (float)_renderContext[0].width / _referenceAspectRatio, (float)_renderContext[0].height / _referenceResolution.y);
			UpdateConstantBuffers();
			SetMaterialKeywords();
			PreSample();
			Downsample();
			Upsample();
			if (m_BloomIndex == HighQualityBloomName.Effect)
			{
				int num = (int)m_BloomIndex * miplevel;
				m_EffectBloomResultRT = ((_bloomIterations <= 1) ? _bloomDownBuffer[num + 1] : _bloomUpBuffer[num + 1]);
				m_EffectBloomIntensityCached = ConvertGammaValue(m_currenBloom.GetBloomIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f));
				m_EffectBloomingCached = m_currenBloom.GetBlooming();
				if (m_EffectBloomResultRT != null && m_EffectBloomResultRT.rt != null)
				{
					SetTexture(ShaderProperties.bloomTex, m_EffectBloomResultRT, forcePixelShader: true);
				}
			}
			else
			{
				Composte();
			}
		}

		private void UpdateRenderBuffer()
		{
			if (WrappersManagerImpl.IsPatched(2024))
			{
				WrappersManagerImpl.GetPatch(2024).__Gen_Wrap_1(this);
				return;
			}
			RenderContext renderContext = _sourceContext[0];
			renderContext.UpdateRenderContext(dimension: new RenderDimension(_cameraData.cameraTargetDescriptor.width, _cameraData.cameraTargetDescriptor.height), cameraData: _cameraData, format: _renderTextureFormat, depthBufferBits: 16, enableRandomWrite: false);
			renderContext.SinglePassStereoAdjustWidth(stereoEnabled: false);
			int num = ((m_BloomBaseWidthOverride > 0 && m_BloomBaseWidthOverride < renderContext.width) ? m_BloomBaseWidthOverride : renderContext.width);
			int num2 = ((m_BloomBaseHeightOverride > 0 && m_BloomBaseHeightOverride < renderContext.height) ? m_BloomBaseHeightOverride : renderContext.height);
			Vector2 vector = new Vector2((m_currenBloom.GetAnamorphicRatio() < 0f) ? (0f - m_currenBloom.GetAnamorphicRatio()) : 0f, (m_currenBloom.GetAnamorphicRatio() > 0f) ? m_currenBloom.GetAnamorphicRatio() : 0f);
			RenderDimension rawDimension = new RenderDimension(Mathf.CeilToInt((float)num / (1f - vector.x / 2f)), Mathf.CeilToInt((float)num2 / (1f - vector.y / 2f)));
			switch (HighQualityBloom.quality.value)
			{
			case HighQualityBloom.Quality.High:
				rawDimension.width /= 2;
				rawDimension.height /= 2;
				break;
			case HighQualityBloom.Quality.Medium:
				rawDimension.width /= 4;
				rawDimension.height /= 4;
				break;
			case HighQualityBloom.Quality.Low:
				rawDimension.width /= 8;
				rawDimension.height /= 8;
				break;
			case HighQualityBloom.Quality.VeryLow:
				rawDimension.width /= 12;
				rawDimension.height /= 12;
				break;
			}
			rawDimension.width = Mathf.Min(rawDimension.width, renderContext.width);
			rawDimension.height = Mathf.Min(rawDimension.height, renderContext.height);
			if (m_BloomIndex == HighQualityBloomName.Effect)
			{
				rawDimension.width = Mathf.Max(1, rawDimension.width / 2);
				rawDimension.height = Mathf.Max(1, rawDimension.height / 2);
			}
			float scale = Mathf.Log(Mathf.FloorToInt(Mathf.Max(rawDimension.width, rawDimension.height)), 2f);
			PrepareScattering(m_currenBloom.GetBloomScattering(), scale, ref _bloomIterations, ref bloomUpsampleSpread);
			_minIterations = _bloomIterations;
			if (_useLensFlare)
			{
				PrepareScattering(m_currenBloom.GetLensFlareScattering(), scale, ref _lensFlareIterations, ref _lensFlareUpsampleSpread);
				if (_lensFlareIterations > _minIterations)
				{
					_minIterations = _lensFlareIterations;
				}
			}
			if (_useGlare)
			{
				HighQualityBloom.Quality value = HighQualityBloom.quality.value;
				if (value == HighQualityBloom.Quality.High || value == HighQualityBloom.Quality.Medium || value == HighQualityBloom.Quality.Low)
				{
					_glareIterations = _glareIterationsBase;
					_glareScatteringMult = 1f;
				}
				else
				{
					_glareIterations = _glareIterationsBase;
					_glareScatteringMult = 1f;
				}
				if (_glareIterations > _minIterations)
				{
					_minIterations = _glareIterations;
				}
			}
			UpdateMipRenderContext(_cameraData, _renderContext, rawDimension, _minIterations + 1, _renderTextureFormat, 0, enableRandomWrite: false);
		}

		private void UpdateConstantBuffers()
		{
			if (WrappersManagerImpl.IsPatched(2028))
			{
				WrappersManagerImpl.GetPatch(2028).__Gen_Wrap_1(this);
				return;
			}
			SetVector(ShaderProperties.screenSize, new Vector2(cameraWidth, cameraHeight), forcePixelShader: true);
			SetFloat(ShaderProperties.singlePassStereoScale, 1f);
			SetFloat(ShaderProperties.lumaScale, m_currenBloom.GetLumaScale());
			SetFloat(ShaderProperties.blooming, m_currenBloom.GetBlooming(), forcePixelShader: true);
			SetFloat(ShaderProperties.bloomingChar, m_currenBloom.GetBloomingChar(), forcePixelShader: true);
			SetVector(ShaderProperties.resolutionScale, _resolutionScale);
			SetVector(ShaderProperties.resolutionScale, _resolutionScale, forcePixelShader: true);
			SetVector(ShaderProperties.renderTargetSize, new Vector2(cameraWidth, cameraHeight), forcePixelShader: true);
			Matrix4x4 value = worldToCameraMatrix;
			Shader.SetGlobalMatrix(ShaderProperties.viewMatrix.id, value);
			SetFloat(ShaderProperties.bloomIntensity, ConvertGammaValue(m_currenBloom.GetBloomIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
			SetFloat(ShaderProperties.bloomIntensityChar, ConvertGammaValue(m_currenBloom.GetBloomIntensityChar() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
			SetFloat(ShaderProperties.bloomSpread, bloomUpsampleSpread);
			SetFloat(ShaderProperties.bloomSpread, bloomUpsampleSpread, forcePixelShader: true);
			SetVector(ShaderProperties.bloomThreshold, (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(m_currenBloom.GetBloomThreshold().minValue), ConvertGammaValue(m_currenBloom.GetBloomThreshold().maxValue)), _debugView == HighQualityBloom.DebugView.RawBloom);
			SetVector(ShaderProperties.bloomThresholdChar, (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(m_currenBloom.GetBloomThresholdChar().minValue), ConvertGammaValue(m_currenBloom.GetBloomThresholdChar().maxValue)), _debugView == HighQualityBloom.DebugView.RawBloom);
			SetVector(ShaderProperties.bloomTint, m_currenBloom.GetBloomTint().linear);
			if (_useLensSurface)
			{
				SetFloat(ShaderProperties.lensSurfaceDirtIntensity, ConvertGammaValue(m_currenBloom.GetLensSurfaceDirtIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
				SetFloat(ShaderProperties.lensSurfaceDiffractionIntensity, ConvertGammaValue(m_currenBloom.GetLensSurfaceDiffractionIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
				float num = (float)(m_currenBloom.GetLensSurfaceDirtTexture() ? m_currenBloom.GetLensSurfaceDirtTexture().width : 512) / (float)(m_currenBloom.GetLensSurfaceDirtTexture() ? m_currenBloom.GetLensSurfaceDirtTexture().height : 512);
				float num2 = aspect / num;
				float num3 = num / aspect;
				SetVector(ShaderProperties.lensSurfaceDirtTexST, (num > aspect) ? new Vector4(num2, 1f, (1f - num2) * 0.5f, 0f) : new Vector4(1f, num3, 0f, (1f - num3) * 0.5f), forcePixelShader: true);
			}
			if (_useLensFlare)
			{
				Presets.SetLensFlarePreset(m_currenBloom.GetLensFlareStyle(), m_currenBloom);
				SetVector(ShaderProperties.lensFlareThreshold, (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(m_currenBloom.GetLensFlareThreshold().minValue), ConvertGammaValue(m_currenBloom.GetLensFlareThreshold().maxValue)), _debugView == HighQualityBloom.DebugView.RawLensFlare);
				SetVector(ShaderProperties.lensFlareGhostParams, new Vector4(m_currenBloom.GetLensFlareGhostCount(), m_currenBloom.GetLensFlareGhostDispersal(), m_currenBloom.GetLensFlareGhostFade(), ConvertGammaValue(m_currenBloom.GetLensFlareGhostIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f))));
				SetVector(ShaderProperties.lensFlareHaloParams, new Vector3(m_currenBloom.GetLensFlareHaloSize(), m_currenBloom.GetLensFlareHaloFade(), ConvertGammaValue(m_currenBloom.GetLensFlareHaloIntensity() * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f))));
				SetFloat(ShaderProperties.lensFlareSpread, _lensFlareUpsampleSpread);
				SetFloat(ShaderProperties.lensFlareChromaticAberration, m_currenBloom.GetLensFlareChromaticAberration(), forcePixelShader: true);
			}
			if (_useGlare)
			{
				Presets.SetGlarePreset(m_currenBloom.GetGlareStyle(), m_currenBloom);
				SetVector(ShaderProperties.glareThreshold, (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(m_currenBloom.GetGlareThreshold().minValue), ConvertGammaValue(m_currenBloom.GetGlareThreshold().maxValue)), _debugView == HighQualityBloom.DebugView.RawGlare);
				SetFloat(ShaderProperties.glareBlend, m_currenBloom.GetGlareBlend(), forcePixelShader: true);
				SetVector(ShaderProperties.glareIntensity, ConvertGammaValue(new Vector4(m_currenBloom.GetGlareSample0Intensity(), m_currenBloom.GetGlareSample1Intensity(), m_currenBloom.GetGlareSample2Intensity(), m_currenBloom.GetGlareSample3Intensity())), forcePixelShader: true);
				Vector4 value2 = new Vector4(m_currenBloom.GetGlareSample0Scattering() * _glareScatteringMult * m_currenBloom.GetGlareScattering(), m_currenBloom.GetGlareSample1Scattering() * _glareScatteringMult * m_currenBloom.GetGlareScattering(), m_currenBloom.GetGlareSample2Scattering() * _glareScatteringMult * m_currenBloom.GetGlareScattering(), m_currenBloom.GetGlareSample3Scattering() * _glareScatteringMult * m_currenBloom.GetGlareScattering());
				glareAngles[0] = AngleToDirection(m_currenBloom.GetGlareSample0Angle() + m_currenBloom.GetGlareAngle());
				glareAngles[1] = AngleToDirection(m_currenBloom.GetGlareSample1Angle() + m_currenBloom.GetGlareAngle());
				glareAngles[2] = AngleToDirection(m_currenBloom.GetGlareSample2Angle() + m_currenBloom.GetGlareAngle());
				glareAngles[3] = AngleToDirection(m_currenBloom.GetGlareSample3Angle() + m_currenBloom.GetGlareAngle());
				Vector4 value3 = new Vector4(glareAngles[0].x, glareAngles[0].y, glareAngles[1].x, glareAngles[1].y);
				Vector4 value4 = new Vector4(glareAngles[2].x, glareAngles[2].y, glareAngles[3].x, glareAngles[3].y);
				Vector4 value5 = new Vector4(m_currenBloom.GetGlareSample0Offset(), m_currenBloom.GetGlareSample1Offset(), m_currenBloom.GetGlareSample2Offset(), m_currenBloom.GetGlareSample3Offset());
				SetVector(ShaderProperties.glareScattering, value2);
				SetVector(ShaderProperties.glareDirection01, value3);
				SetVector(ShaderProperties.glareDirection23, value4);
				SetVector(ShaderProperties.glareOffset, value5);
				SetVector(ShaderProperties.glareScattering, value2, forcePixelShader: true);
				SetVector(ShaderProperties.glareDirection01, value3, forcePixelShader: true);
				SetVector(ShaderProperties.glareDirection23, value4, forcePixelShader: true);
				SetVector(ShaderProperties.glareOffset, value5, forcePixelShader: true);
				SetFloat(ShaderProperties.glareGlobalIntensity, ConvertGammaValue(m_currenBloom.GetGlareIntensity()) * ((m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural) ? naturalIntensityMult : 1f), forcePixelShader: true);
			}
		}

		private void UpdateRenderIndex(int v)
		{
			if (WrappersManagerImpl.IsPatched(2052))
			{
				WrappersManagerImpl.GetPatch(2052).__Gen_Wrap_14(this, v);
			}
			else
			{
				_currentRenderIndex = v;
			}
		}

		internal void SetRenderTargetContext(CommandBuffer cmd, List<RTHandle> renderTargets)
		{
			if (WrappersManagerImpl.IsPatched(2061))
			{
				WrappersManagerImpl.GetPatch(2061).__Gen_Wrap_125(this, cmd, renderTargets);
				return;
			}
			_renderTargetCount = renderTargets.Count - 1;
			for (int i = 0; i <= _renderTargetCount; i++)
			{
				_mrtBindingsSRP[_renderTargetCount].colorRenderTargets[i] = renderTargets[i];
			}
			_mrtBindingsSRP[_renderTargetCount].depthRenderTarget = _mrtBindingsSRP[_renderTargetCount].colorRenderTargets[0];
			cmd.SetRenderTarget(_mrtBindingsSRP[_renderTargetCount], 0, CubemapFace.Unknown, -1);
		}

		private bool AreKeywordListsEqual(List<MaterialKeywords> list1, List<MaterialKeywords> list2)
		{
			if (WrappersManagerImpl.IsPatched(2043))
			{
				return WrappersManagerImpl.GetPatch(2043).__Gen_Wrap_128(this, list1, list2);
			}
			if (list1 == null && list2 == null)
			{
				return true;
			}
			if (list1 == null || list2 == null)
			{
				return false;
			}
			if (list1.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list1.Count; i++)
			{
				if (!list2.Contains(list1[i]))
				{
					return false;
				}
			}
			return true;
		}

		private void SetMaterialKeywords()
		{
			if (WrappersManagerImpl.IsPatched(2039))
			{
				WrappersManagerImpl.GetPatch(2039).__Gen_Wrap_1(this);
				return;
			}
			_renderKeywordsBundle.Clear();
			SetRenderPriority();
			switch (m_BloomIndex)
			{
			case HighQualityBloomName.First:
				SetKeyword(_commandBuffer, CommandBufferProperties.splitThreshold, enable: true);
				_commandBuffer.SetGlobalFloat(ShaderProperties.suppressCharacterOutlineBloom.id, m_currenBloom.suppressCharacterOutlineBloom.value ? 1f : 0f);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomPhoneMaskEnabled.id, 1f);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomExcludeEffectEnabled.id, m_BloomExcludeEffect ? 1f : 0f);
				break;
			case HighQualityBloomName.Second:
				SetKeyword(_commandBuffer, CommandBufferProperties.splitThreshold, enable: false);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomPhoneMaskEnabled.id, 1f);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomExcludeEffectEnabled.id, m_BloomExcludeEffect ? 1f : 0f);
				break;
			case HighQualityBloomName.Effect:
				SetKeyword(_commandBuffer, CommandBufferProperties.splitThreshold, enable: false);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomPhoneMaskEnabled.id, 0f);
				_commandBuffer.SetGlobalFloat(ShaderProperties.bloomExcludeEffectEnabled.id, 0f);
				break;
			}
			if (m_currenBloom.GetAntiFlickerMode() == HighQualityBloom.AntiFlickerMode.Strong)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.HQAntiFlickerFilter);
			}
			_renderKeywordsBundle.Add(MaterialKeywords.Bloom);
			if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.Natural);
			}
			if (_useLensFlare)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
			}
			if (_useGlare)
			{
				_renderKeywordsBundle.Add(GetGlareKeyword(m_currenBloom.GetGlareStreaks()));
			}
			if (_useLensSurface)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.LensSurface);
			}
			if (AreKeywordListsEqual(_renderKeywordsBundleCache, _renderKeywordsBundle))
			{
				return;
			}
			DisableRenderKeywords();
			_renderKeywordsBundleCache = new List<MaterialKeywords>(_renderKeywordsBundle);
			foreach (MaterialKeywords item in _renderKeywordsBundle)
			{
				SetKeyword(item, enable: true);
			}
		}

		[IDTag(0)]
		internal void SetKeyword(CommandBuffer cmd, string keyword, bool enable)
		{
			if (WrappersManagerImpl.IsPatched(2041))
			{
				WrappersManagerImpl.GetPatch(2041).__Gen_Wrap_658(this, cmd, keyword, enable);
			}
			else if (enable)
			{
				cmd.EnableShaderKeyword(keyword);
			}
			else
			{
				cmd.DisableShaderKeyword(keyword);
			}
		}

		[IDTag(1)]
		private void SetVector(ShaderProperties.CBufferProperty property, Vector4 value, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2033))
			{
				WrappersManagerImpl.GetPatch(2033).__Gen_Wrap_652(this, property, value, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
		}

		[IDTag(2)]
		private void SetVector(ShaderProperties.CBufferProperty property, Vector3 value, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2035))
			{
				WrappersManagerImpl.GetPatch(2035).__Gen_Wrap_654(this, property, value, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(0)]
		private void SetVector(ShaderProperties.CBufferProperty property, Vector2 value, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2029))
			{
				WrappersManagerImpl.GetPatch(2029).__Gen_Wrap_650(this, property, value, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void SetFloat(ShaderProperties.CBufferProperty property, float value, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2031))
			{
				WrappersManagerImpl.GetPatch(2031).__Gen_Wrap_651(this, property, value, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalFloat(property.id, value);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(0)]
		private void SetTexture(ShaderProperties.DefaultProperty property, RTHandle rt, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2053))
			{
				WrappersManagerImpl.GetPatch(2053).__Gen_Wrap_658(this, property, rt, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalTexture(property.id, rt.rt);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(1)]
		private void SetTexture(ShaderProperties.DefaultProperty property, Texture tex, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2054))
			{
				WrappersManagerImpl.GetPatch(2054).__Gen_Wrap_658(this, property, tex, forcePixelShader);
			}
			else
			{
				_commandBuffer.SetGlobalTexture(property.id, tex);
			}
		}

		[IDTag(0)]
		private float ConvertGammaValue(float gammaSpacedValue)
		{
			if (WrappersManagerImpl.IsPatched(2032))
			{
				return WrappersManagerImpl.GetPatch(2032).__Gen_Wrap_60(this, gammaSpacedValue);
			}
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				return Mathf.GammaToLinearSpace(gammaSpacedValue);
			}
			return gammaSpacedValue;
		}

		[IDTag(1)]
		private Vector4 ConvertGammaValue(Vector4 gammaSpacedVector)
		{
			if (WrappersManagerImpl.IsPatched(2037))
			{
				return WrappersManagerImpl.GetPatch(2037).__Gen_Wrap_656(this, gammaSpacedVector);
			}
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				gammaSpacedVector.x = ConvertGammaValue(gammaSpacedVector.x);
				gammaSpacedVector.y = ConvertGammaValue(gammaSpacedVector.y);
				gammaSpacedVector.z = ConvertGammaValue(gammaSpacedVector.z);
				gammaSpacedVector.w = ConvertGammaValue(gammaSpacedVector.w);
				return gammaSpacedVector;
			}
			return gammaSpacedVector;
		}

		private Vector2 AngleToDirection(float angleDegree)
		{
			if (WrappersManagerImpl.IsPatched(2038))
			{
				return WrappersManagerImpl.GetPatch(2038).__Gen_Wrap_657(this, angleDegree);
			}
			return new Vector2(Mathf.Sin(angleDegree * (MathF.PI / 180f)), Mathf.Cos(angleDegree * (MathF.PI / 180f)));
		}

		[IDTag(1)]
		private void SetKeyword(MaterialKeywords keyword, bool enable)
		{
			if (WrappersManagerImpl.IsPatched(2045))
			{
				WrappersManagerImpl.GetPatch(2045).__Gen_Wrap_660(this, keyword, enable);
				return;
			}
			SetKeyword(_commandBuffer, _shaderKeywords[(int)keyword].name, enable);
			_shaderKeywords[(int)keyword].enabled = enable;
		}

		[IDTag(0)]
		private void PrepareDraw(int variant, RenderDimension renderDimension, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2062))
			{
				WrappersManagerImpl.GetPatch(2062).__Gen_Wrap_668(this, variant, renderDimension, forcePixelShader);
			}
			else
			{
				UpdateRenderIndex(variant);
			}
		}

		[IDTag(1)]
		private void PrepareDraw(int materialPass, bool enableBloom, bool enableLensflare, bool enableGlare, RenderDimension renderDimension)
		{
			if (WrappersManagerImpl.IsPatched(2063))
			{
				WrappersManagerImpl.GetPatch(2063).__Gen_Wrap_669(this, materialPass, enableBloom, enableLensflare, enableGlare, renderDimension);
			}
			else
			{
				UpdateRenderIndex(materialPass);
			}
		}

		[IDTag(0)]
		internal void Draw(CommandBuffer cmd, RTHandle destination, Material material, bool useGeometryShader, int pass, Rect viewport)
		{
			if (WrappersManagerImpl.IsPatched(2057))
			{
				WrappersManagerImpl.GetPatch(2057).__Gen_Wrap_665(this, cmd, destination, material, useGeometryShader, pass, viewport);
				return;
			}
			rtBinding.depthRenderTarget = (rtBinding.colorRenderTargets[0] = destination);
			cmd.SetRenderTarget(rtBinding, 0, CubemapFace.Unknown, -1);
			cmd.SetViewport(viewport);
			if (useGeometryShader)
			{
				cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Points, 1);
			}
			else
			{
				cmd.DrawMesh(screenMesh, Matrix4x4.identity, material, 0, pass);
			}
		}

		[IDTag(1)]
		private void Draw(RTHandle destination, RenderDimension dimension, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2056))
			{
				WrappersManagerImpl.GetPatch(2056).__Gen_Wrap_666(this, destination, dimension, forcePixelShader);
			}
			else
			{
				Draw(_commandBuffer, destination, _useGeometryShaders ? _renderMaterialGeometry : _renderMaterialNoGeometry, _useGeometryShaders, _currentRenderIndex, new Rect(0f, 0f, dimension.width, dimension.height));
			}
		}

		[IDTag(2)]
		internal void Draw(CommandBuffer cmd, List<RTHandle> destinations, Material material, bool useGeometryShader, int pass, Rect viewport)
		{
			if (WrappersManagerImpl.IsPatched(2064))
			{
				WrappersManagerImpl.GetPatch(2064).__Gen_Wrap_665(this, cmd, destinations, material, useGeometryShader, pass, viewport);
				return;
			}
			SetRenderTargetContext(cmd, destinations);
			cmd.SetViewport(viewport);
			if (useGeometryShader)
			{
				cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Points, 1);
			}
			else
			{
				cmd.DrawMesh(screenMesh, Matrix4x4.identity, material, 0, pass);
			}
		}

		[IDTag(3)]
		private void Draw(RenderDimension dimension, bool forcePixelShader = false)
		{
			if (WrappersManagerImpl.IsPatched(2065))
			{
				WrappersManagerImpl.GetPatch(2065).__Gen_Wrap_670(this, dimension, forcePixelShader);
				return;
			}
			Draw(_commandBuffer, _renderTargetsBundle, _useGeometryShaders ? _renderMaterialGeometry : _renderMaterialNoGeometry, _useGeometryShaders, _currentRenderIndex, new Rect(0f, 0f, dimension.width, dimension.height));
			_renderTargetsBundle.Clear();
		}

		private void SetRenderPriority()
		{
			if (WrappersManagerImpl.IsPatched(2040))
			{
				WrappersManagerImpl.GetPatch(2040).__Gen_Wrap_1(this);
			}
			else if (HighQualityBloom.renderPriority.value == HighQualityBloom.RenderPriority.Quality)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.RenderPriorityQuality);
			}
			else if (HighQualityBloom.renderPriority.value == HighQualityBloom.RenderPriority.Balanced)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.RenderPriorityBalanced);
			}
		}

		private MaterialKeywords GetGlareKeyword(int streaks)
		{
			if (WrappersManagerImpl.IsPatched(2042))
			{
				return WrappersManagerImpl.GetPatch(2042).__Gen_Wrap_659(this, streaks);
			}
			return streaks switch
			{
				1 => MaterialKeywords.Glare1, 
				2 => MaterialKeywords.Glare2, 
				3 => MaterialKeywords.Glare3, 
				4 => MaterialKeywords.Glare4, 
				_ => MaterialKeywords.Null, 
			};
		}

		private void DisableDebugKeywords()
		{
			if (WrappersManagerImpl.IsPatched(2066))
			{
				WrappersManagerImpl.GetPatch(2066).__Gen_Wrap_1(this);
				return;
			}
			SetKeyword(MaterialKeywords.DebugRawBloom, enable: false);
			SetKeyword(MaterialKeywords.DebugRawLensFlare, enable: false);
			SetKeyword(MaterialKeywords.DebugRawGlare, enable: false);
			SetKeyword(MaterialKeywords.DebugBloom, enable: false);
			SetKeyword(MaterialKeywords.DebugLensFlare, enable: false);
			SetKeyword(MaterialKeywords.DebugGlare, enable: false);
			SetKeyword(MaterialKeywords.DebugComposite, enable: false);
		}

		private void DisableRenderKeywords()
		{
			if (WrappersManagerImpl.IsPatched(2044))
			{
				WrappersManagerImpl.GetPatch(2044).__Gen_Wrap_1(this);
				return;
			}
			SetKeyword(MaterialKeywords.Bloom, enable: false);
			SetKeyword(MaterialKeywords.LensSurface, enable: false);
			SetKeyword(MaterialKeywords.LensFlare, enable: false);
			SetKeyword(MaterialKeywords.Glare1, enable: false);
			SetKeyword(MaterialKeywords.Glare2, enable: false);
			SetKeyword(MaterialKeywords.Glare3, enable: false);
			SetKeyword(MaterialKeywords.Glare4, enable: false);
			SetKeyword(MaterialKeywords.RenderPriorityBalanced, enable: false);
			SetKeyword(MaterialKeywords.RenderPriorityQuality, enable: false);
			SetKeyword(MaterialKeywords.Natural, enable: false);
			SetKeyword(MaterialKeywords.HQAntiFlickerFilter, enable: false);
		}

		internal static bool RTHandleNeedsReAlloc(RTHandle handle, in RenderTextureDescriptor descriptor, string name)
		{
			if (WrappersManagerImpl.IsPatched(2049))
			{
				return WrappersManagerImpl.GetPatch(2049).__Gen_Wrap_661(handle, ref descriptor, name);
			}
			if (handle == null || handle.rt == null)
			{
				return true;
			}
			if (handle.rt.width != descriptor.width || handle.rt.height != descriptor.height)
			{
				return true;
			}
			RenderTextureDescriptor descriptor2 = handle.rt.descriptor;
			if ((descriptor2.depthBufferBits != 0 || descriptor2.graphicsFormat == descriptor.graphicsFormat) && descriptor2.dimension == descriptor.dimension && descriptor2.enableRandomWrite == descriptor.enableRandomWrite && descriptor2.useMipMap == descriptor.useMipMap && descriptor2.autoGenerateMips == descriptor.autoGenerateMips && descriptor2.msaaSamples == descriptor.msaaSamples && descriptor2.bindMS == descriptor.bindMS && descriptor2.useDynamicScale == descriptor.useDynamicScale && descriptor2.memoryless == descriptor.memoryless)
			{
				return handle.name != name;
			}
			return true;
		}

		private bool ReAllocateIfNeeded(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(2048))
			{
				return WrappersManagerImpl.GetPatch(2048).__Gen_Wrap_663(this, ref handle, ref descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			}
			if (RTHandleNeedsReAlloc(handle, in descriptor, name))
			{
				ReleasePoolRT(handle);
				handle = GetFromPool(in descriptor, name);
				if (handle != null)
				{
					return true;
				}
				handle = RTHandles.Alloc(in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
				_rtHandlePool.Add(handle);
				_rtPoolRefCount.Add(1);
				return true;
			}
			return false;
		}

		private RTHandle GetFromPool(in RenderTextureDescriptor descriptor, string name)
		{
			if (WrappersManagerImpl.IsPatched(2051))
			{
				return WrappersManagerImpl.GetPatch(2051).__Gen_Wrap_662(this, ref descriptor, name);
			}
			for (int i = 0; i < _rtHandlePool.Count; i++)
			{
				if (!RTHandleNeedsReAlloc(_rtHandlePool[i], in descriptor, name))
				{
					_rtPoolRefCount[i] += 1;
					return _rtHandlePool[i];
				}
			}
			return null;
		}

		private void ReleasePoolRT(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(2050))
			{
				WrappersManagerImpl.GetPatch(2050).__Gen_Wrap_38(this, handle);
			}
			else
			{
				if (handle == null || handle.rt == null)
				{
					return;
				}
				for (int i = 0; i < _rtHandlePool.Count; i++)
				{
					if (_rtHandlePool[i] == handle)
					{
						_rtPoolRefCount[i] -= 1;
						if (_rtPoolRefCount[i] == 0)
						{
							handle.Release();
							_rtHandlePool.RemoveAt(i);
							_rtPoolRefCount.RemoveAt(i);
						}
						break;
					}
				}
			}
		}

		private void PreSample()
		{
			if (WrappersManagerImpl.IsPatched(2046))
			{
				WrappersManagerImpl.GetPatch(2046).__Gen_Wrap_1(this);
				return;
			}
			RenderContext renderContext = _renderContext[0];
			int num = (int)m_BloomIndex * miplevel;
			ReAllocateIfNeeded(ref _bloomDownBuffer[num], renderContext.descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, CommandBufferProperties.bloomDownsampleBuffer);
			UpdateRenderIndex(0);
			if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective)
			{
				SetTexture(ShaderProperties.sourceTex, _selectiveRenderTarget);
			}
			else if (m_BloomIndex == HighQualityBloomName.Effect)
			{
				_commandBuffer.SetGlobalTexture(ShaderProperties.sourceTex.id, "_EffectColorRT");
			}
			else
			{
				SetTexture(ShaderProperties.sourceTex, _sourceFrameBuffer);
			}
			if (_useLensFlare)
			{
				SetTexture(ShaderProperties.lensFlareColorRamp, m_currenBloom.GetLensFlareColorRamp() ? m_currenBloom.GetLensFlareColorRamp() : Texture2D.whiteTexture);
			}
			_ = _useGlare;
			Draw(_bloomDownBuffer[num], renderContext.renderDimension);
			if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective)
			{
				RenderTexture.ReleaseTemporary(_selectiveRenderTarget);
			}
		}

		private void Downsample()
		{
			if (WrappersManagerImpl.IsPatched(2058))
			{
				WrappersManagerImpl.GetPatch(2058).__Gen_Wrap_1(this);
				return;
			}
			int num = (int)m_BloomIndex * miplevel;
			for (int i = 0; i < _minIterations; i++)
			{
				bool flag = i < _bloomIterations;
				bool flag2 = _useLensFlare && i < _lensFlareIterations;
				bool flag3 = _useGlare && i < _glareIterations;
				RenderContext renderContext = _renderContext[i + 1];
				if (flag)
				{
					ReAllocateIfNeeded(name: (m_BloomIndex == HighQualityBloomName.Effect && _bloomIterations <= 1 && i == 0) ? CommandBufferProperties.bloomDownsampleBufferEffect : CommandBufferProperties.bloomDownsampleBuffer, handle: ref _bloomDownBuffer[num + i + 1], descriptor: renderContext.descriptor, filterMode: FilterMode.Bilinear, wrapMode: TextureWrapMode.Clamp);
				}
				UpdateRenderIndex(1);
				if (flag)
				{
					SetTexture(ShaderProperties.bloomTex, _bloomDownBuffer[num + i]);
					if (_useComputeShaders)
					{
						SetTexture(ShaderProperties.bloomTargetTex, _bloomDownBuffer[num + i + 1]);
					}
				}
				if (flag2)
				{
					SetTexture(ShaderProperties.lensFlareTex, _lensFlareDownsampleBuffer[i]);
					if (_useComputeShaders)
					{
						SetTexture(ShaderProperties.lensFlareTargetTex, _lensFlareDownsampleBuffer[i + 1]);
					}
				}
				if (flag3)
				{
					SetTexture(ShaderProperties.glare0Tex, _glareDownsampleBuffer0[i]);
					SetTexture(ShaderProperties.glare1Tex, _glareDownsampleBuffer1[i]);
					SetTexture(ShaderProperties.glare2Tex, _glareDownsampleBuffer2[i]);
					SetTexture(ShaderProperties.glare3Tex, _glareDownsampleBuffer3[i]);
					if (_useComputeShaders)
					{
						SetTexture(ShaderProperties.glare0TargetTex, _glareDownsampleBuffer0[i + 1]);
						SetTexture(ShaderProperties.glare1TargetTex, _glareDownsampleBuffer1[i + 1]);
						SetTexture(ShaderProperties.glare2TargetTex, _glareDownsampleBuffer2[i + 1]);
						SetTexture(ShaderProperties.glare3TargetTex, _glareDownsampleBuffer3[i + 1]);
					}
				}
				Draw(_bloomDownBuffer[num + i + 1], renderContext.renderDimension);
			}
		}

		private void Upsample()
		{
			if (WrappersManagerImpl.IsPatched(2059))
			{
				WrappersManagerImpl.GetPatch(2059).__Gen_Wrap_1(this);
				return;
			}
			int num = (int)m_BloomIndex * miplevel;
			int num2 = ((m_BloomIndex == HighQualityBloomName.Effect) ? 1 : 0);
			for (int num3 = _minIterations; num3 > num2; num3--)
			{
				bool flag = num3 <= _bloomIterations;
				bool flag2 = _useLensFlare && num3 <= _lensFlareIterations;
				bool flag3 = _useGlare && num3 <= _glareIterations;
				RenderContext renderContext = _renderContext[num3 - 1];
				if (flag)
				{
					ReAllocateIfNeeded(name: (m_BloomIndex == HighQualityBloomName.Effect && num3 == 2) ? CommandBufferProperties.bloomUpsampleBufferEffect : CommandBufferProperties.bloomUpsampleBuffer, handle: ref _bloomUpBuffer[num + num3 - 1], descriptor: renderContext.descriptor, filterMode: FilterMode.Bilinear, wrapMode: TextureWrapMode.Clamp);
				}
				UpdateRenderIndex(2);
				if (flag)
				{
					SetTexture(ShaderProperties.higherMipBloomTex, _bloomDownBuffer[num + num3 - 1]);
					SetTexture(ShaderProperties.bloomTex, (num3 >= _bloomIterations) ? _bloomDownBuffer[num + num3] : _bloomUpBuffer[num + num3]);
					if (_useComputeShaders)
					{
						SetTexture(ShaderProperties.bloomTargetTex, _bloomUpBuffer[num + num3 - 1]);
					}
				}
				if (flag2)
				{
					SetTexture(ShaderProperties.lensFlareTex, (num3 >= _lensFlareIterations) ? _lensFlareDownsampleBuffer[num3] : _lensFlareUpsampleBuffer[num3]);
					if (_useComputeShaders)
					{
						SetTexture(ShaderProperties.lensFlareTargetTex, _lensFlareUpsampleBuffer[num3 - 1]);
					}
				}
				if (flag3)
				{
					if (m_currenBloom.GetGlareStreaks() >= 1)
					{
						SetTexture(ShaderProperties.glare0Tex, (num3 >= _glareIterations) ? _glareDownsampleBuffer0[num3] : _glareUpsampleBuffer0[num3]);
					}
					if (m_currenBloom.GetGlareStreaks() >= 2)
					{
						SetTexture(ShaderProperties.glare1Tex, (num3 >= _glareIterations) ? _glareDownsampleBuffer1[num3] : _glareUpsampleBuffer1[num3]);
					}
					if (m_currenBloom.GetGlareStreaks() >= 3)
					{
						SetTexture(ShaderProperties.glare2Tex, (num3 >= _glareIterations) ? _glareDownsampleBuffer2[num3] : _glareUpsampleBuffer2[num3]);
					}
					if (m_currenBloom.GetGlareStreaks() >= 4)
					{
						SetTexture(ShaderProperties.glare3Tex, (num3 >= _glareIterations) ? _glareDownsampleBuffer3[num3] : _glareUpsampleBuffer3[num3]);
					}
					if (_useComputeShaders)
					{
						if (m_currenBloom.GetGlareStreaks() >= 1)
						{
							SetTexture(ShaderProperties.glare0TargetTex, _glareUpsampleBuffer0[num3 - 1]);
						}
						if (m_currenBloom.GetGlareStreaks() >= 2)
						{
							SetTexture(ShaderProperties.glare1TargetTex, _glareUpsampleBuffer1[num3 - 1]);
						}
						if (m_currenBloom.GetGlareStreaks() >= 3)
						{
							SetTexture(ShaderProperties.glare2TargetTex, _glareUpsampleBuffer2[num3 - 1]);
						}
						if (m_currenBloom.GetGlareStreaks() >= 4)
						{
							SetTexture(ShaderProperties.glare3TargetTex, _glareUpsampleBuffer3[num3 - 1]);
						}
					}
				}
				Draw(_bloomUpBuffer[num + num3 - 1], renderContext.renderDimension);
			}
		}

		private void Composte()
		{
			if (WrappersManagerImpl.IsPatched(2060))
			{
				WrappersManagerImpl.GetPatch(2060).__Gen_Wrap_1(this);
				return;
			}
			_commandBuffer.BeginSample(CommandBufferProperties.sampleComposite);
			int v;
			switch (_debugView)
			{
			case HighQualityBloom.DebugView.RawBloom:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawBloom);
				v = 4;
				break;
			case HighQualityBloom.DebugView.RawLensFlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawLensFlare);
				v = 4;
				break;
			case HighQualityBloom.DebugView.RawGlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawGlare);
				v = 4;
				break;
			case HighQualityBloom.DebugView.Bloom:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugBloom);
				v = 4;
				break;
			case HighQualityBloom.DebugView.LensFlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugLensFlare);
				v = 4;
				break;
			case HighQualityBloom.DebugView.Glare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugGlare);
				_renderKeywordsBundle.Add(GetGlareKeyword(m_currenBloom.GetGlareStreaks()));
				v = 4;
				break;
			case HighQualityBloom.DebugView.Composite:
				if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.Natural);
				}
				if (_useLensSurface)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensSurface);
				}
				if (_useLensFlare)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
				}
				if (_useGlare)
				{
					_renderKeywordsBundle.Add(GetGlareKeyword(m_currenBloom.GetGlareStreaks()));
				}
				_renderKeywordsBundle.Add(MaterialKeywords.DebugComposite);
				v = 4;
				break;
			default:
				if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Natural)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.Natural);
				}
				if (_useLensSurface)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensSurface);
				}
				if (_useLensFlare)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
				}
				if (_useGlare)
				{
					_renderKeywordsBundle.Add(GetGlareKeyword(m_currenBloom.GetGlareStreaks()));
				}
				v = 3;
				break;
			}
			UpdateRenderIndex(v);
			if (m_currenBloom.GetWorkflow() == HighQualityBloom.Workflow.Selective && (_debugView == HighQualityBloom.DebugView.RawBloom || _debugView == HighQualityBloom.DebugView.RawLensFlare || _debugView == HighQualityBloom.DebugView.RawGlare))
			{
				SetTexture(ShaderProperties.sourceTex, _sourceFrameBuffer.rt, forcePixelShader: true);
			}
			else
			{
				SetTexture(ShaderProperties.sourceTex, _sourceFrameBuffer, forcePixelShader: true);
				int num = (int)m_BloomIndex * miplevel;
				SetTexture(ShaderProperties.bloomTex, _bloomUpBuffer[num], forcePixelShader: true);
			}
			if (_useLensSurface)
			{
				SetTexture(ShaderProperties.lensSurfaceDirtTex, m_currenBloom.GetLensSurfaceDirtTexture() ? m_currenBloom.GetLensSurfaceDirtTexture() : Texture2D.whiteTexture, forcePixelShader: true);
				SetTexture(ShaderProperties.lensSurfaceDiffractionTex, m_currenBloom.GetLensSurfaceDiffractionTexture() ? m_currenBloom.GetLensSurfaceDiffractionTexture() : Texture2D.whiteTexture, forcePixelShader: true);
			}
			if (_useLensFlare)
			{
				SetTexture(ShaderProperties.lensFlareTex, _lensFlareUpsampleBuffer[0], forcePixelShader: true);
			}
			if (_useGlare)
			{
				if (m_currenBloom.GetGlareStreaks() >= 1)
				{
					SetTexture(ShaderProperties.glare0Tex, _glareUpsampleBuffer0[0], forcePixelShader: true);
				}
				if (m_currenBloom.GetGlareStreaks() >= 2)
				{
					SetTexture(ShaderProperties.glare1Tex, _glareUpsampleBuffer1[0], forcePixelShader: true);
				}
				if (m_currenBloom.GetGlareStreaks() >= 3)
				{
					SetTexture(ShaderProperties.glare2Tex, _glareUpsampleBuffer2[0], forcePixelShader: true);
				}
				if (m_currenBloom.GetGlareStreaks() >= 4)
				{
					SetTexture(ShaderProperties.glare3Tex, _glareUpsampleBuffer3[0], forcePixelShader: true);
				}
			}
			bool flag = m_BloomCompositeEffect && m_EffectBloomResultRT != null && m_EffectBloomResultRT.rt != null;
			_commandBuffer.SetGlobalFloat(ShaderProperties.effectBloomCompositeEnabled.id, flag ? 1f : 0f);
			if (flag)
			{
				SetTexture(ShaderProperties.bloomTexEffect, m_EffectBloomResultRT, forcePixelShader: true);
				_commandBuffer.SetGlobalFloat(ShaderProperties.effectBloomIntensity.id, m_EffectBloomIntensityCached);
				_commandBuffer.SetGlobalFloat(ShaderProperties.effectBlooming.id, m_EffectBloomingCached);
			}
			Draw(_destinationFrameBuffer, _sourceContext[0].renderDimension, forcePixelShader: true);
			_commandBuffer.EndSample(CommandBufferProperties.sampleComposite);
		}

		public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
		{
			base.OnCameraSetup(P0, ref P1);
		}
	}
}

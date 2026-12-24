namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Depth Of Field", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class DepthOfField : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Use \"Gaussian\" for a faster but non physical depth of field; \"Bokeh\" for a more realistic but slower depth of field.")]
		public DepthOfFieldModeParameter mode = new DepthOfFieldModeParameter(DepthOfFieldMode.Off);

		[Tooltip("\"FocusObject\" for a custom focus distance by gameObject.")]
		public DepthOfFieldFocusModeParameter focusMode = new DepthOfFieldFocusModeParameter(DepthOfFieldFocusMode.FocusDistance);

		[Tooltip("Bokeh quality. Low: quarter resolution and 24 samples. Medium: quarter resolution and 42 samples. High: half resolution and 42 samples.")]
		public BokehQualityParameter bokehQuality = new BokehQualityParameter(BokehQuality.High);

		[Tooltip("The distance at which the blurring will start.")]
		public MinFloatParameter gaussianStart = new MinFloatParameter(10f, 0f);

		[Tooltip("The distance at which the blurring will reach its maximum radius.")]
		public MinFloatParameter gaussianEnd = new MinFloatParameter(30f, 0f);

		[Tooltip("The maximum radius of the gaussian blur. Values above 1 may show under-sampling artifacts.")]
		public ClampedFloatParameter gaussianMaxRadius = new ClampedFloatParameter(1f, 0.5f, 1.5f);

		[Tooltip("Use higher quality sampling to reduce flickering and improve the overall blur smoothness.")]
		public BoolParameter highQualitySampling = new BoolParameter(value: false);

		[Tooltip("The distance to the point of focus.")]
		public MinFloatParameter focusDistance = new MinFloatParameter(10f, 0.1f);

		[Tooltip("The ratio of aperture (known as f-stop or f-number). The smaller the value is, the shallower the depth of field is.")]
		public ClampedFloatParameter aperture = new ClampedFloatParameter(5.6f, 1f, 32f);

		[Tooltip("The distance between the lens and the film. The larger the value is, the shallower the depth of field is.")]
		public ClampedFloatParameter focalLength = new ClampedFloatParameter(50f, 1f, 300f);

		[Tooltip("The number of aperture blades.")]
		public ClampedIntParameter bladeCount = new ClampedIntParameter(5, 3, 9);

		[Tooltip("The curvature of aperture blades. The smaller the value is, the more visible aperture blades are. A value of 1 will make the bokeh perfectly circular.")]
		public ClampedFloatParameter bladeCurvature = new ClampedFloatParameter(1f, 0f, 1f);

		[Tooltip("The rotation of aperture blades in degrees.")]
		public ClampedFloatParameter bladeRotation = new ClampedFloatParameter(0f, -180f, 180f);

		[Tooltip("Multiplier for foreground CoC. 0 = disable foreground blur.")]
		public ClampedFloatParameter nearBlurIntensity = new ClampedFloatParameter(1f, 0f, 2f);

		[Tooltip("Multiplier for background CoC. 0 = disable background blur.")]
		public ClampedFloatParameter farBlurIntensity = new ClampedFloatParameter(1f, 0f, 2f);

		public BoolParameter isIgnoreCharacter = new BoolParameter(value: false);

		[Tooltip("Debug: show foreground(green)/background(blue) regions (Bokeh mode).")]
		public BoolParameter bokehShowRegions = new BoolParameter(value: false);

		[Tooltip("Enable far (background) blur.")]
		public BoolParameter simpleFarEnabled = new BoolParameter(value: true);

		[Tooltip("Distance at which far (background) blur starts.")]
		public MinFloatParameter simpleFarStart = new MinFloatParameter(10f, 0f);

		[Tooltip("Maximum blur radius for far (background).")]
		public ClampedFloatParameter simpleFarMaxRadius = new ClampedFloatParameter(1f, 0f, 10f);

		[Tooltip("Debug: visualize far blur region as blue overlay.")]
		public BoolParameter simpleFarDebugMode = new BoolParameter(value: false);

		[Tooltip("Enable near (foreground) blur.")]
		public BoolParameter simpleNearEnabled = new BoolParameter(value: true);

		[Tooltip("Distance at which near (foreground) blur ends — objects closer than this are blurred.")]
		public MinFloatParameter simpleNearEnd = new MinFloatParameter(3f, 0f);

		[Tooltip("Maximum blur radius for near (foreground).")]
		public ClampedFloatParameter simpleNearMaxRadius = new ClampedFloatParameter(1f, 0f, 10f);

		[Tooltip("Debug: visualize near blur region as green overlay.")]
		public BoolParameter simpleNearDebugMode = new BoolParameter(value: false);

		[Tooltip("Use higher quality sampling (Simple mode).")]
		public BoolParameter simpleHighQualitySampling = new BoolParameter(value: false);

		[Tooltip("The distance to the point of focus (BokehPro mode).")]
		public MinFloatParameter bokehProFocusDistance = new MinFloatParameter(10f, 0.1f);

		[Tooltip("The ratio of aperture / f-stop (BokehPro mode). Smaller = shallower DOF.")]
		public ClampedFloatParameter bokehProAperture = new ClampedFloatParameter(5.6f, 1f, 32f);

		[Tooltip("The focal length in mm (BokehPro mode). Larger = shallower DOF.")]
		public ClampedFloatParameter bokehProFocalLength = new ClampedFloatParameter(50f, 1f, 300f);

		[Tooltip("The number of aperture blades (BokehPro mode).")]
		public ClampedIntParameter bokehProBladeCount = new ClampedIntParameter(5, 3, 9);

		[Tooltip("The curvature of aperture blades (BokehPro mode). 1 = perfectly circular.")]
		public ClampedFloatParameter bokehProBladeCurvature = new ClampedFloatParameter(1f, 0f, 1f);

		[Tooltip("The rotation of aperture blades in degrees (BokehPro mode).")]
		public ClampedFloatParameter bokehProBladeRotation = new ClampedFloatParameter(0f, -180f, 180f);

		[Tooltip("Foreground CoC Factor (BokehPro mode). 0 = disable foreground blur.")]
		public ClampedFloatParameter bokehProNearBlurIntensity = new ClampedFloatParameter(1f, 0f, 2f);

		[Tooltip("Background CoC Factor (BokehPro mode). 0 = disable background blur.")]
		public ClampedFloatParameter bokehProFarBlurIntensity = new ClampedFloatParameter(1f, 0f, 2f);

		[Tooltip("Maximum background CoC in half-res pixels (BokehPro mode).")]
		public ClampedFloatParameter bokehProMaxBackgroundCoc = new ClampedFloatParameter(16f, 4f, 32f);

		[Tooltip("Maximum foreground CoC in half-res pixels (BokehPro mode).")]
		public ClampedFloatParameter bokehProMaxForegroundCoc = new ClampedFloatParameter(16f, 4f, 32f);

		[Tooltip("Debug: show foreground(green)/background(blue) regions (BokehPro mode).")]
		public BoolParameter bokehProShowRegions = new BoolParameter(value: false);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1849))
			{
				return WrappersManagerImpl.GetPatch(1849).__Gen_Wrap_0(this);
			}
			if (mode.value == DepthOfFieldMode.Off || SystemInfo.graphicsShaderLevel < 35)
			{
				return false;
			}
			if (mode.value == DepthOfFieldMode.BokehPro || mode.value == DepthOfFieldMode.Simple)
			{
				return true;
			}
			if (mode.value == DepthOfFieldMode.Gaussian)
			{
				return SystemInfo.supportedRenderTargetCount > 1;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1850))
			{
				return WrappersManagerImpl.GetPatch(1850).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}

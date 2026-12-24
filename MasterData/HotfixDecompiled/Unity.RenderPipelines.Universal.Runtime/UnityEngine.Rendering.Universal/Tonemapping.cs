namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Tonemapping", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class Tonemapping : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Select a tonemapping algorithm to use for the color grading process.")]
		public TonemappingModeParameter mode = new TonemappingModeParameter(TonemappingMode.None);

		[Tooltip("RRT saturation factor")]
		public ClampedFloatParameter rrtSatFactor = new ClampedFloatParameter(0.96f, 0.96f, 2f);

		[Tooltip("ODT saturation factor")]
		public ClampedFloatParameter odtSatFactor = new ClampedFloatParameter(0.93f, 0.93f, 2f);

		[Tooltip("Controls the transition between the toe and the mid section of the curve. A value of 0 results in no transition and a value of 1 results in a very hard transition.")]
		public ClampedFloatParameter toeStrength = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Controls how much of the dynamic range is in the toe. Higher values result in longer toes and therefore contain more of the dynamic range.")]
		public ClampedFloatParameter toeLength = new ClampedFloatParameter(0.5f, 0f, 1f);

		[Tooltip("Controls the transition between the midsection and the shoulder of the curve. A value of 0 results in no transition and a value of 1 results in a very hard transition.")]
		public ClampedFloatParameter shoulderStrength = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Sets how many F-stops (EV) to add to the dynamic range of the curve.")]
		public MinFloatParameter shoulderLength = new MinFloatParameter(0.5f, 0f);

		[Tooltip("Controls how much overshoot to add to the shoulder.")]
		public ClampedFloatParameter shoulderAngle = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Sets a gamma correction value that HDRP applies to the whole curve.")]
		public MinFloatParameter gamma = new MinFloatParameter(1f, 0.001f);

		public ClampedFloatParameter acesParamA = new ClampedFloatParameter(2.3f, 0f, 3f);

		public ClampedFloatParameter acesParamB = new ClampedFloatParameter(0.9f, 0f, 1f);

		public ClampedFloatParameter acesParamC = new ClampedFloatParameter(1.9f, 0f, 2f);

		public ClampedFloatParameter acesParamD = new ClampedFloatParameter(0.6f, 0f, 1f);

		public ClampedFloatParameter acesParamE = new ClampedFloatParameter(1.4f, 0f, 2f);

		[Tooltip("Specifies the range reduction mode used when HDR output is enabled and Neutral tonemapping is enabled.")]
		[AdditionalProperty]
		public NeutralRangeReductionModeParameter neutralHDRRangeReductionMode = new NeutralRangeReductionModeParameter(NeutralRangeReductionMode.BT2390);

		[Tooltip("Use the ACES preset for HDR displays.")]
		public HDRACESPresetParameter acesPreset = new HDRACESPresetParameter(HDRACESPreset.ACES1000Nits);

		[Tooltip("Specify how much hue to preserve. Values closer to 0 are likely to preserve hue. As values get closer to 1, Unity doesn't correct hue shifts.")]
		public ClampedFloatParameter hueShiftAmount = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Enable to use values detected from the output device as paper white. When enabled, output images might differ between SDR and HDR. For best accuracy, set this value manually.")]
		public BoolParameter detectPaperWhite = new BoolParameter(value: false);

		[Tooltip("The reference brightness of a paper white surface. This property determines the maximum brightness of UI. The brightness of the scene is scaled relative to this value. The value is in nits.")]
		public ClampedFloatParameter paperWhite = new ClampedFloatParameter(300f, 0f, 400f);

		[Tooltip("Enable to use the minimum and maximum brightness values detected from the output device. For best accuracy, considering calibrating these values manually.")]
		public BoolParameter detectBrightnessLimits = new BoolParameter(value: true);

		[Tooltip("The minimum brightness of the screen (in nits). This value is assumed to be 0.005f with ACES Tonemap.")]
		public ClampedFloatParameter minNits = new ClampedFloatParameter(0.005f, 0f, 50f);

		[Tooltip("The maximum brightness of the screen (in nits). This value is defined by the preset when using ACES Tonemap.")]
		public ClampedFloatParameter maxNits = new ClampedFloatParameter(1000f, 0f, 5000f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1875))
			{
				return WrappersManagerImpl.GetPatch(1875).__Gen_Wrap_0(this);
			}
			return mode.value != TonemappingMode.None;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1876))
			{
				return WrappersManagerImpl.GetPatch(1876).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}

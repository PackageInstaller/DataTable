[Serializable]
[VolumeComponentMenu("Post-processing/Auto Exposure")]
public sealed class AutoExposureOverride : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Set to On to enable auto exposure processing. This effect automatically overrides the Color Adjustments \"Post Exposure\" Setting.")]
	public AutoExposureModeParameter mode = new AutoExposureModeParameter((AutoExposureMode)(0), (byte)(0) != 0);

	[Tooltip("You can clamp the lower bound of exposure values. Clamping the lower bound to a high value such as 1 will cause darker scenes to be overexposed. Refer to documentation for more detail on understanding EV values.")]
	public FloatParameter evMin = new FloatParameter(1913848805, (byte)(0) != 0);

	[Tooltip("You can clamp the upper bound of exposure values. Clamping the upper bound to a low value such as 5 will cause brighter scenes to be underexposed. Refer to documentation for more detail on understanding EV values.")]
	public FloatParameter evMax = new FloatParameter(1270270880, (byte)(0) != 0);

	[Tooltip("You can use the Exposure Compensation setting to adjust the baseline exposure for your shots. Exposure Compensation follows a power curve. -2 is one-fourth as bright, -1 is one-half as bright, 0 is default, +1 is twice as bright, +2 is four times as bright, and so on.")]
	public FloatParameter evCompensation = new FloatParameter(1913848805, (byte)(0) != 0);

	[Tooltip("You can configure an additional Exposure Compensation Curve that is applied on top of the fixed Exposure Compensation setting. Your curve should at least include the range of the EV Min to EV Max values. Exposure Compensation follows a power curve. -2 is one-fourth as bright, -1 is one-half as bright, 0 is default, +1 is twice as bright, +2 is four times as bright, and so on.")]
	public TextureCurveParameter compensationCurveParameter;

	[InspectorName("Mode")]
	[Tooltip("The mode that will be used to adjust exposure over time. Progressive animates the exposure over time. Instant jumps the exposure to the target value instantly.")]
	public AutoExposureAdapationModeParameter adaptationMode;

	[Tooltip("The rate (in f-stops) at which the Auto Exposure will adjust from dark to light scenes. Eyes are faster to adapt when moving from a dark to a light environment, so this value should generally be larger than the Light to Dark Speed.")]
	public FloatParameter darkToLightSpeed;

	[Tooltip("The rate (in f-stops) at which the Auto Exposure will adjust from light to dark scenes. Eyes are slower to adapt when moving from a light to a dark environment, so this value should generally be smaller than the Dark to Light Speed.")]
	public FloatParameter lightToDarkSpeed;

	[Tooltip("Set whether the metering mask should be sampled from a procedural radial falloff or a texture mask (to be provided by user). Textural mode with no texture results in no metering mask being applied.")]
	public AutoExposureMeteringMaskModeParameter meteringMaskMode;

	[Tooltip("A texture mask used to weight the relative importance of samples taken from various positions on screen. Automatically stretched to fit. Greyscale texture is expected and only the red channel is sampled.")]
	public TextureParameter meteringMaskTexture;

	[Tooltip("Controls the radial importance falloff for procedural metering masks. A higher value means that the importance decreases more rapidly as you approach the screen edges.")]
	public MinFloatParameter meteringProceduralFalloff;

	[Tooltip("Set the method used to calculate and apply the auto exposure. Compute is faster and more accurate, but only works on Compute-capable systems (SM4.5+).")]
	public AutoExposureRenderingModeParameter renderingMode;

	[Tooltip("Controls the number of samples taken to estimate the screen brightness. Higher sample counts increase the performance cost.")]
	public ClampedIntParameter sampleCount;

	[Tooltip("Set to On to randomize the sample positions each frame. Creates jitter when enabled. Set to Off to use fixed sample positions. Creates sudden jumps in exposure when disabled.")]
	public AutoExposureModeParameter animateSamplePositions;

	[Tooltip("Sets the temporal filtering applied to the screen brightness estimate. A higher value means that more recent samples are weighted more strongly.")]
	public ClampedFloatParameter response;

	[Tooltip("Set to On to enable sample clamping. Sample clamping reduces the variance of results in high-variance screen conditions at the cost of lower responsiveness and less accurate results.")]
	public AutoExposureModeParameter clampingEnabled;

	[Tooltip("Controls the size of the clamping bracket in luminance units. A value of 1 corresponds to a bracket equal to the trailing luminance +/- 1.")]
	public FloatParameter clampingBracket;

	public bool IsActive()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				return (byte)(0) != 0;
			case 0:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			num = ((((VolumeParameter<AutoExposureMode>)(mode)).value != AutoExposureMode.Off) ? 0 : 1);
		}
	}

	public bool IsTileCompatible()
	{
		return (byte)(0) != 0;
	}

	public AutoExposureOverride()
	{
		Keyframe[] array = new Keyframe[2];
		array[0] = new Keyframe(1913848805, 1913848805);
		array[ExprUtility.Xor((-2097817526), (-2097817525))] = new Keyframe(1908845755, 1913848805);
		compensationCurveParameter = new TextureCurveParameter(new TextureCurve(array, 1913848805, (byte)(0) != 0, new Vector2(1913848805, 1908845755)), (byte)(0) != 0);
		adaptationMode = new AutoExposureAdapationModeParameter((AutoExposureAdaptationMode)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0);
		darkToLightSpeed = new FloatParameter(-875652431, (byte)(0) != 0);
		lightToDarkSpeed = new FloatParameter(1908845755, (byte)(0) != 0);
		meteringMaskMode = new AutoExposureMeteringMaskModeParameter((AutoExposureMeteringMaskMode)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		meteringMaskTexture = new TextureParameter(null, (byte)(0) != 0);
		meteringProceduralFalloff = new MinFloatParameter(-1492999995, 1913848805, (byte)(0) != 0);
		renderingMode = new AutoExposureRenderingModeParameter((AutoExposureRenderingMode)(1), (byte)(0) != 0);
		sampleCount = new ClampedIntParameter(0x23965891 ^ 597055631, ExprUtility.Xor((-2097817526), (-2097817525)), 256, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		animateSamplePositions = new AutoExposureModeParameter((AutoExposureMode)(0), (byte)(0) != 0);
		response = new ClampedFloatParameter(-1860229462, 1913848805, 1908845755, (byte)(0) != 0);
		clampingEnabled = new AutoExposureModeParameter((AutoExposureMode)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0);
		clampingBracket = new FloatParameter(-1492999995, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		base..ctor();
	}
}

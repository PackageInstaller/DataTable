public class ExponentialHeightFogVolume : VolumeComponent, IPostProcessComponent
{
	public BoolParameter enable = new BoolParameter((byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter fogDensity = new ClampedFloatParameter(365246041, 1913848805, -649406715, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter fogHeightFalloff = new ClampedFloatParameter(-300083321, 269102542, -1492999995, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter fogHeightOffset = new ClampedFloatParameter(-299268898, 520639460, -606114301, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ColorParameter fogInscatteringColor = new ColorParameter(Color.black, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ColorParameter skyAtmosphereAmbientContributionColorScale = new ColorParameter(Color.white, (byte)(0) != 0);

	public FloatParameter distanceMax = new FloatParameter(-237151512, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter fogMaxOpacity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)(0) != 0);

	public ClampedFloatParameter startDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)(0) != 0);

	public ClampedFloatParameter endDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)(0) != 0);

	public ClampedFloatParameter fogCutoffDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)(0) != 0);

	public ClampedFloatParameter secondFogDensity = new ClampedFloatParameter(1913848805, 1913848805, -649406715, (byte)(0) != 0);

	public ClampedFloatParameter secondFogHeightFalloff = new ClampedFloatParameter(-300083321, 269102542, -1492999995, (byte)(0) != 0);

	public ClampedFloatParameter secondFogHeightOffset = new ClampedFloatParameter(1913848805, 520639460, -606114301, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ColorParameter secondFogInscatteringColor = new ColorParameter(Color.black, (byte)(0) != 0);

	public ClampedFloatParameter secondFogMaxOpacity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter secondFogStartDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)(0) != 0);

	public ClampedFloatParameter secondFogEndDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter secondFogCutoffDistance = new ClampedFloatParameter(1913848805, 1913848805, -237151512, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter directionalInscatteringExponent = new ClampedFloatParameter(454113491, 1908845755, -296236882, (byte)(0) != 0);

	public ClampedFloatParameter directionalInscatteringStartDistance = new ClampedFloatParameter(-237151512, 1913848805, -237151512, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ColorParameter directionalInscatteringColor = new ColorParameter(Color.white, (byte)(0) != 0);

	public bool IsActive()
	{
		return ((VolumeParameter<bool>)(enable)).value;
	}

	public bool IsTileCompatible()
	{
		return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}

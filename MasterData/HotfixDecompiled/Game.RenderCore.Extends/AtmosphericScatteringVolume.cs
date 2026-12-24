[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/LightShaft", new Type[] { typeof(UniversalRenderPipeline) })]
public class AtmosphericScatteringVolume : VolumeComponent, IPostProcessComponent
{
	public BoolParameter enable = new BoolParameter((byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("Light Shaft Intensity")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(1908845755, 1913848805, -1492999995, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("Light Shaft Darkness Area Minimum Darkness Value")]
	public ClampedFloatParameter minDarkness = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);

	[Tooltip("Light Shaft Contrast")]
	public ClampedFloatParameter contrast = new ClampedFloatParameter(1908845755, 755033775, -1492999995, (byte)(0) != 0);

	public bool IsActive()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
				return ((VolumeParameter<float>)(intensity)).value > 269102542;
			case 1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			num = ((!((VolumeParameter<bool>)(enable)).value) ? 1 : 0);
		}
	}

	public bool IsTileCompatible()
	{
		return (byte)(1) != 0;
	}
}

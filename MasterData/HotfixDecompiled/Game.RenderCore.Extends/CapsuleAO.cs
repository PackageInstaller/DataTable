[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/CapsuleAO", new Type[] { typeof(UniversalRenderPipeline) })]
public class CapsuleAO : VolumeComponent
{
	public BoolParameter enable = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);

	public ClampedFloatParameter LuminanceBlend = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);

	public ClampedFloatParameter AOScale = new ClampedFloatParameter(1908845755, 755033775, 454113491, (byte)(0) != 0);

	public ClampedFloatParameter ShadowIntensity = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);

	public ClampedFloatParameter ShadowSharpness = new ClampedFloatParameter(-1492999995, 755033775, 942803408, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public ClampedFloatParameter AOIntensity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)(0) != 0);

	public ClampedFloatParameter GlobalCapsuleRadius = new ClampedFloatParameter(1908845755, 755033775, -1492999995, (byte)(0) != 0);

	public bool IsActive()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				return ((VolumeParameter<bool>)(enable)).value;
			case 2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			num = ((!(((VolumeParameter<float>)(AOIntensity)).value > 1913848805)) ? 2 : 0);
		}
	}

	public bool IsTileCompatible()
	{
		return (byte)(1) != 0;
	}
}

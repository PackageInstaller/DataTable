[Serializable]
[VolumeComponentMenuForRenderPipeline("VGame/Value Curve", new Type[] { typeof(UniversalRenderPipeline) })]
public class ValueCurve : VolumeComponent, IPostProcessComponent
{
	public enum ValueCurveMode
	{
		None,
		ValueCurveOn
	}

	[Serializable]
	public sealed class ValueCurveModeParameter : VolumeParameter<ValueCurveMode>
	{
		public ValueCurveModeParameter(ValueCurveMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	public ValueCurveModeParameter mode = new ValueCurveModeParameter(ValueCurveMode.None);

	public ClampedFloatParameter valueCurveToeStrength = new ClampedFloatParameter(2.3f, -5f, 5f, overrideState: true);

	public ClampedFloatParameter valueCurveToeLength = new ClampedFloatParameter(0.9f, -5f, 5f, overrideState: true);

	public ClampedFloatParameter valueCurveShoulderStrength = new ClampedFloatParameter(1.9f, -5f, 5f, overrideState: true);

	public ClampedFloatParameter valueCurveShoulderLength = new ClampedFloatParameter(0.6f, -5f, 5f, overrideState: true);

	public ClampedFloatParameter valueCurveShoulderAngle = new ClampedFloatParameter(1.4f, -5f, 5f, overrideState: true);

	public bool IsActive()
	{
		if (WrappersManagerImpl.IsPatched(110))
		{
			return WrappersManagerImpl.GetPatch(110).__Gen_Wrap_0(this);
		}
		return mode.value == ValueCurveMode.ValueCurveOn;
	}

	public bool IsTileCompatible()
	{
		if (WrappersManagerImpl.IsPatched(111))
		{
			return WrappersManagerImpl.GetPatch(111).__Gen_Wrap_0(this);
		}
		return true;
	}
}

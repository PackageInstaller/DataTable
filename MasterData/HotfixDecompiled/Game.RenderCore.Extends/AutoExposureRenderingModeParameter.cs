[Serializable]
public sealed class AutoExposureRenderingModeParameter : VolumeParameter<AutoExposureRenderingMode>
{
	public AutoExposureRenderingModeParameter(AutoExposureRenderingMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}

[Serializable]
public sealed class AutoExposureModeParameter : VolumeParameter<AutoExposureMode>
{
	public AutoExposureModeParameter(AutoExposureMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}

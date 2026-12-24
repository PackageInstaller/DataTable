[Serializable]
public sealed class AutoExposureAdapationModeParameter : VolumeParameter<AutoExposureAdaptationMode>
{
	public AutoExposureAdapationModeParameter(AutoExposureAdaptationMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}

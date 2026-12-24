[Serializable]
public sealed class AutoExposureMeteringMaskModeParameter : VolumeParameter<AutoExposureMeteringMaskMode>
{
	public AutoExposureMeteringMaskModeParameter(AutoExposureMeteringMaskMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}

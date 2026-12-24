public static class PostProcessExtensions
{
	public static void UpdateParam<T>(this VolumeParameter<T> param, T newValue, bool newOverride)
	{
		if (!EqualityComparer<T>.Default.Equals(param.value, newValue) || ((VolumeParameter)(param)).overrideState != newOverride)
		{
			param.value = newValue;
			((VolumeParameter)(param)).overrideState = ((newOverride ? ((byte)1) : ((byte)0))) != 0;
		}
	}

	public static void UpdateFloatParam(this VolumeParameter<float> param, float newValue, bool newOverride, float epsilon = 0.0001f)
	{
				goto __obf_state_4_default;
		__obf_state_4_default:
			if (!(Mathf.Abs((((VolumeParameter<float>)(param)).value - newValue)) > epsilon))
			{
				goto __obf_state_4_2;
			}
			goto IL_0022;
		__obf_state_4_1:
			((VolumeParameter<float>)(param)).value = (newValue);
			((VolumeParameter)(param)).overrideState = ((newOverride ? ((byte)1) : ((byte)0))) != 0;
			return;
		__obf_state_4_2:
			{
				if (((VolumeParameter)(param)).overrideState != newOverride)
				{
					goto IL_0022;
				}
				return;
			}
		IL_0022:
			goto __obf_state_4_1;


	}
}

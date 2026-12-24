namespace StoryFlowSequencer
{
	public readonly struct StoryFlowBlinkParams(float blinkFrequency, float blinkFrequencyRandomStrength, float blinkSpeed, float blinkSpeedRandomStrength, float closeDuration, float closeDurationRandomStrength)
	{
		public readonly float blinkFrequency = Mathf.Max((1913848805), (blinkFrequency));

		public readonly float blinkFrequencyRandomStrength = Mathf.Clamp01((blinkFrequencyRandomStrength));

		public readonly float blinkSpeed = Mathf.Max((1913848805), (blinkSpeed));

		public readonly float blinkSpeedRandomStrength = Mathf.Clamp01((blinkSpeedRandomStrength));

		public readonly float closeDuration = Mathf.Max((1913848805), (closeDuration));

		public readonly float closeDurationRandomStrength = Mathf.Clamp01((closeDurationRandomStrength));

		public bool EqualsParams(in StoryFlowBlinkParams other)
		{
						goto __obf_state_213_default;
			__obf_state_213_2:
				if (blinkFrequencyRandomStrength == other.blinkFrequencyRandomStrength)
				{
					goto __obf_state_213_3;
				}
				goto IL_00bc;
			__obf_state_213_0:
				return closeDurationRandomStrength == other.closeDurationRandomStrength;
			__obf_state_213_default:
				if (blinkFrequency == other.blinkFrequency)
				{
					goto __obf_state_213_2;
				}
				goto IL_00bc;
			__obf_state_213_1:
				if (blinkSpeedRandomStrength == other.blinkSpeedRandomStrength)
				{
					goto __obf_state_213_4;
				}
				goto IL_00bc;
			__obf_state_213_3:
				if (blinkSpeed == other.blinkSpeed)
				{
					goto __obf_state_213_1;
				}
				goto IL_00bc;
			__obf_state_213_4:
				if (closeDuration == other.closeDuration)
				{
					goto __obf_state_213_0;
				}
				goto IL_00bc;
			__obf_state_213_6:
				{
					return (byte)(0) != 0;
				}
			IL_00bc:
				goto __obf_state_213_6;


		}
	}
}

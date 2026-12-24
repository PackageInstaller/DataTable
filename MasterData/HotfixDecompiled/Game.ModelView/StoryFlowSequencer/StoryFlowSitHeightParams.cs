namespace StoryFlowSequencer
{
	public readonly struct StoryFlowSitHeightParams(float heightOffset, bool useFootPin, bool useFootPinWhenBodyUp)
	{
		public readonly float heightOffset = heightOffset;

		public readonly bool useFootPin = useFootPin;

		public readonly bool useFootPinWhenBodyUp = useFootPinWhenBodyUp;

		public bool Equals(StoryFlowSitHeightParams other)
		{
						goto __obf_state_222_default;
			__obf_state_222_default:
				if (Mathf.Approximately((heightOffset), (other.heightOffset)))
				{
					goto __obf_state_222_0;
				}
				goto IL_0057;
			__obf_state_222_2:
				return useFootPinWhenBodyUp == other.useFootPinWhenBodyUp;
			__obf_state_222_0:
				if (useFootPin == other.useFootPin)
				{
					goto __obf_state_222_2;
				}
				goto IL_0057;
			__obf_state_222_3:
				{
					return (byte)(0) != 0;
				}
			IL_0057:
				goto __obf_state_222_3;


		}
	}
}

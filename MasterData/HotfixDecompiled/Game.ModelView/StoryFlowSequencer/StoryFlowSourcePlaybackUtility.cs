namespace StoryFlowSequencer
{
	public static class StoryFlowSourcePlaybackUtility
	{
		public static float MapTimeBeyondSourceLength(float sourceTime, float sourceLength, StoryFlowSourcePlaybackMode playbackMode)
		{
						goto __obf_state_256_default;
			__obf_state_256_1:
				return Mathf.Clamp((sourceTime), (1913848805), (sourceLength));
			__obf_state_256_3:
				if (playbackMode == (StoryFlowSourcePlaybackMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return sourceLength;
				}
				goto IL_0051;
			__obf_state_256_default:
				if (sourceTime <= sourceLength)
				{
					goto __obf_state_256_1;
				}
				if (playbackMode != StoryFlowSourcePlaybackMode.Loop)
				{
					goto __obf_state_256_3;
				}
				goto IL_0051;
			__obf_state_256_2:
				{
					return Mathf.Repeat((sourceTime), (sourceLength));
				}
			IL_0051:
				goto __obf_state_256_2;


		}
	}
}

namespace Slate
{
	internal static class StoryFlowTrackPresentationUtility
	{
		public static void EnsureDisplayName(ActionTrack track, string displayName)
		{
						goto __obf_state_409_default;
			__obf_state_409_default:
				if (string.IsNullOrEmpty(displayName))
				{
					return;
				}
				goto __obf_state_409_1;
			__obf_state_409_1:
				if (!string.Equals(((CutsceneTrack)(track)).name, track.GetType().Name))
				{
					return;
				}
				goto __obf_state_409_0;
			__obf_state_409_0:
				((CutsceneTrack)(track)).name = (string)(displayName);
				return;


		}
	}
}

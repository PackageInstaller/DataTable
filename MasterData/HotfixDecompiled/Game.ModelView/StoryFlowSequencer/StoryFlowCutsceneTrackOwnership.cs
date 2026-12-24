namespace StoryFlowSequencer
{
	public static class StoryFlowCutsceneTrackOwnership
	{
		public static void ReleaseTrackOwners(object cutsceneOwner)
		{
			int num3 = default;
			Cutscene cutscene = default;
			CutsceneGroup cutsceneGroup = default;
			StoryFlowSequencerTrackBase storyFlowSequencerTrackBase = default;
			List<CutsceneTrack> list = default;
			int num2 = default;
						goto __obf_state_55_default;
			__obf_state_55_2:
				if (num3 >= cutscene.groups.Count)
				{
					return;
				}
				goto __obf_state_55_4;
			__obf_state_55_4:
				cutsceneGroup = cutscene.groups[num3];
				if (!(UnityEngine.Object)(cutsceneGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_55_10;
				}
				goto IL_00bd;
			__obf_state_55_6:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0160;
			__obf_state_55_5:
				storyFlowSequencerTrackBase = list[num2] as StoryFlowSequencerTrackBase;
				if ((object)storyFlowSequencerTrackBase != null)
				{
					goto __obf_state_55_9;
				}
				goto IL_008b;
			__obf_state_55_0:
				list = ((CutsceneGroup)(cutsceneGroup)).tracks;
				num2 = 0;
				goto IL_00b1;
			__obf_state_55_7:
				if (cutscene.groups == null)
				{
					return;
				}
				goto __obf_state_55_6;
			__obf_state_55_10:
				if (((CutsceneGroup)(cutsceneGroup)).tracks != null)
				{
					goto __obf_state_55_0;
				}
				goto IL_00bd;
			__obf_state_55_default:
				cutscene = cutsceneOwner as Cutscene;
				if ((object)cutscene != null)
				{
					goto __obf_state_55_7;
				}
				return;
			__obf_state_55_1:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0160;
			__obf_state_55_11:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00b1;
			__obf_state_55_3:
				if (num2 >= list.Count)
				{
					goto IL_00bd;
				}
				goto __obf_state_55_5;
			__obf_state_55_9:
				{
					((StoryFlowSequencerTrackBase)(storyFlowSequencerTrackBase)).ReleaseOwnerForCutsceneStop();
					goto IL_008b;
				}
			IL_0160:
				goto __obf_state_55_2;
			IL_00b1:
				goto __obf_state_55_3;
			IL_00bd:
				goto __obf_state_55_1;
			IL_008b:
				goto __obf_state_55_11;


		}
	}
}

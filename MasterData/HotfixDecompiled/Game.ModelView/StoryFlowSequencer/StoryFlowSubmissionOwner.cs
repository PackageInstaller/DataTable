namespace StoryFlowSequencer
{
	public sealed class StoryFlowSubmissionOwner
	{
		public readonly UnityEngine.Object sourceCutscene;

		public readonly UnityEngine.Object sourceTrack;

		public StoryFlowSubmissionOwner(UnityEngine.Object sourceCutscene, UnityEngine.Object sourceTrack)
		{
			this.sourceCutscene = sourceCutscene;
			this.sourceTrack = sourceTrack;
		}

		public static object Normalize(object owner)
		{
			switch (0)
			{
			default:
			{
				object obj = StoryFlowSubmissionOwner.Resolve((owner));
				if (obj == null)
				{
					obj = owner;
				}
				return obj;
			}
			}
		}

		public static StoryFlowSubmissionOwner Resolve(object owner)
		{
			IStoryFlowSubmissionKeySource storyFlowSubmissionKeySource = default;
						goto __obf_state_240_default;
			__obf_state_240_0:
				return ((IStoryFlowSubmissionKeySource)(storyFlowSubmissionKeySource)).submissionOwnerKey;
			__obf_state_240_default:
				if (!(owner is StoryFlowSubmissionOwner result))
				{
					goto __obf_state_240_1;
				}
				return result;
			__obf_state_240_1:
				storyFlowSubmissionKeySource = owner as IStoryFlowSubmissionKeySource;
				if (storyFlowSubmissionKeySource != null)
				{
					goto __obf_state_240_0;
				}
				return null;


		}
	}
}

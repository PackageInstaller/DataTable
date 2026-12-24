namespace StoryFlowSequencer
{
	internal static class StoryFlowAnimationSubmissionPriority
	{
		internal static bool IsPreferred(in StoryFlowAnimationContext.StoredAnimationSubmission candidate, in StoryFlowAnimationContext.StoredAnimationSubmission current)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return candidate.submission.layerPriority > current.submission.layerPriority;
				case 1:
					return ((candidate.submitOrder < current.submitOrder) ? 1 : 0) == 0;
				}
				num = ((candidate.submission.layerPriority != current.submission.layerPriority) ? 2 : 1);
			}
		}
	}
}

namespace StoryFlowSequencer
{
	internal interface IStoryFlowChannelWritePorts
	{
		void SubmitAnimation(StoryFlowAnimationSubmission submission, object owner);

		void ReleaseAnimationOwner(object owner);

		void SetHandheldDerivedOverride(StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft);

		void SetEyesOverrideOutput(AnimationClip clip, float frameTime, float weight);
	}
}

namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationLayerTransitionDebugEntry
	{
		public readonly StoryFlowAnimationLayerType layerType;

		public readonly int submissionIndex;

		public readonly bool hasNewSubmission;

		public readonly bool frameHasSubmission;

		public readonly StoryFlowTransitionMode producedMode;

		public readonly bool usesRealtimeSampling;

		public readonly bool isLayerTransitioning;

		public readonly StoryFlowTransitionMode effectiveMode;

		public readonly int frameCount;

		public readonly StoryFlowTransitionPipelineDebugSnapshot pipeline;

		public StoryFlowAnimationLayerTransitionDebugEntry(StoryFlowAnimationLayerType layerType, int submissionIndex, bool hasNewSubmission, bool frameHasSubmission, StoryFlowTransitionMode producedMode, bool usesRealtimeSampling, bool isLayerTransitioning, StoryFlowTransitionMode effectiveMode, int frameCount, StoryFlowTransitionPipelineDebugSnapshot pipeline)
		{
			this.layerType = layerType;
			this.submissionIndex = submissionIndex;
			this.hasNewSubmission = hasNewSubmission;
			this.frameHasSubmission = frameHasSubmission;
			this.producedMode = producedMode;
			this.usesRealtimeSampling = usesRealtimeSampling;
			this.isLayerTransitioning = isLayerTransitioning;
			this.effectiveMode = effectiveMode;
			this.frameCount = frameCount;
			this.pipeline = pipeline;
		}

		public StoryFlowAnimationLayerTransitionDebugEntry(StoryFlowAnimationLayerType layerType, int submissionIndex, StoryFlowTransitionPipelineDebugSnapshot pipeline)
		{
			this.layerType = layerType;
			this.submissionIndex = submissionIndex;
			hasNewSubmission = (byte)(0) != 0;
			frameHasSubmission = (byte)(0) != 0;
			producedMode = (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));
			usesRealtimeSampling = (byte)(0) != 0;
			isLayerTransitioning = (byte)(0) != 0;
			effectiveMode = (StoryFlowTransitionMode)(0);
			frameCount = 0;
			this.pipeline = pipeline;
		}
	}
}

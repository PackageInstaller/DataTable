namespace StoryFlowSequencer
{
	internal interface IStoryFlowAnimationGraphLayer
	{
		StoryFlowAnimationLayerType layerType { get; }

		int layerMixerIndex { get; set; }

		bool hasValidPose { get; }

		float layerWeight { get; }

		int transitionDepth { get; }

		int activeClipCount { get; }

		void Build(in StoryFlowAnimationGraphBuildContext context);

		void Clear();

		void ApplySettings(StoryFlowAnimationLayerSettings settings);

		void Reconnect(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer);

		void Disconnect(AnimationLayerMixerPlayable layerMixer);

		void ApplyInputWeight(AnimationLayerMixerPlayable layerMixer);

		void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results);

		void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results);
	}
}

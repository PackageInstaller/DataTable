namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationTrackProfile
	{
		public readonly string defaultTrackName;

		public readonly string infoClipLabel;

		public readonly StoryFlowTrackStateKind stateKind;

		public readonly StoryFlowAnimationLayerType layerType;

		public readonly int layerPriority;

		public readonly bool keepLastPoseWhenNoClipCoverage;

		public readonly StoryFlowAnimationSampleClock sampleClock;

		public readonly AnimationBlendMode defaultBlendMode;

		public static StoryFlowAnimationTrackProfile Body => new StoryFlowAnimationTrackProfile("StoryFlow 肢体层轨道", "肢体层 Clip", (StoryFlowTrackStateKind)(0), (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (StoryFlowAnimationSampleClock)ExprUtility.Multiply((-1691519837), (0)));

		public static StoryFlowAnimationTrackProfile FaceUpper => new StoryFlowAnimationTrackProfile("StoryFlow 眉眼层轨道", "眉眼层 Clip", (StoryFlowTrackStateKind)2, (StoryFlowAnimationLayerType)ExprUtility.Add((2018297415), (-2018297411)), (byte)(0) != 0, (StoryFlowAnimationSampleClock)(0));

		public static StoryFlowAnimationTrackProfile FaceMouth => new StoryFlowAnimationTrackProfile("StoryFlow 嘴部层轨道", "嘴部层 Clip", (StoryFlowTrackStateKind)3, (StoryFlowAnimationLayerType)5, (byte)(0) != 0, (StoryFlowAnimationSampleClock)(0));

		public static StoryFlowAnimationTrackProfile Breathing => new StoryFlowAnimationTrackProfile("StoryFlow 呼吸层轨道", "呼吸层 Clip", (StoryFlowTrackStateKind)(1), (StoryFlowAnimationLayerType)ExprUtility.Xor((-2121671537), (-2121671549)), (byte)(0) != 0, (StoryFlowAnimationSampleClock)(1));

		public static StoryFlowAnimationTrackProfile HandOverrideRight => new StoryFlowAnimationTrackProfile("StoryFlow 右手覆写轨道", "右手覆写 Clip", (StoryFlowTrackStateKind)(4), (StoryFlowAnimationLayerType)8, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (StoryFlowAnimationSampleClock)(0));

		public static StoryFlowAnimationTrackProfile HandOverrideLeft => new StoryFlowAnimationTrackProfile("StoryFlow 左手覆写轨道", "左手覆写 Clip", (StoryFlowTrackStateKind)(4), (StoryFlowAnimationLayerType)9, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (StoryFlowAnimationSampleClock)ExprUtility.Multiply((-1691519837), (0)));

		public StoryFlowAnimationTrackProfile(string defaultTrackName, string infoClipLabel, StoryFlowTrackStateKind stateKind, StoryFlowAnimationLayerType layerType, bool keepLastPoseWhenNoClipCoverage, StoryFlowAnimationSampleClock sampleClock)
		{
			StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)layerType));
			this.defaultTrackName = defaultTrackName;
			this.infoClipLabel = infoClipLabel;
			this.stateKind = stateKind;
			this.layerType = layerType;
			layerPriority = storyFlowAnimationLayerDescriptor.defaultPriority;
			this.keepLastPoseWhenNoClipCoverage = keepLastPoseWhenNoClipCoverage;
			this.sampleClock = sampleClock;
			defaultBlendMode = storyFlowAnimationLayerDescriptor.defaultBlendMode;
		}
	}
}

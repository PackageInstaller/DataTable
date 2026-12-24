namespace StoryFlowSequencer
{
	public struct StoryFlowAnimationLayerSettings
	{
		public StoryFlowAnimationLayerType layerType;

		public int priority;

		public float weight;

		public AvatarMask mask;

		public AnimationBlendMode blendMode;

		public bool applyFootIK;

		public bool normalizeOverlappedClipWeights;

		public StoryFlowFaceBlendShapeMaskProfile faceBlendShapeMaskProfile;

		public float bodyFaceOverrideWeight;
	}
}

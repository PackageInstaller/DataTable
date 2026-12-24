namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedFullBodyIK(StoryFlowFullBodyIKParams parameters, Transform pelvisBone, Transform leftHandBone, Transform rightHandBone, Transform leftFootBone, Transform rightFootBone)
	{
		public readonly StoryFlowFullBodyIKParams parameters = parameters;

		public readonly Transform pelvisBone = pelvisBone;

		public readonly Transform leftHandBone = leftHandBone;

		public readonly Transform rightHandBone = rightHandBone;

		public readonly Transform leftFootBone = leftFootBone;

		public readonly Transform rightFootBone = rightFootBone;
	}
}

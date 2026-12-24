namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowResolvedLookAtFrame
	{
		public readonly bool isValid;

		public readonly Transform singleTarget;

		public readonly StoryFlowClipIdentity singleClipKey;

		public readonly StoryFlowLookAtParams singleParams;

		public readonly bool singleRecaptureReferencePose;

		private StoryFlowResolvedLookAtFrame(bool isValid, Transform singleTarget, StoryFlowClipIdentity singleClipKey, StoryFlowLookAtParams singleParams, bool singleRecaptureReferencePose)
		{
			this.isValid = isValid;
			this.singleTarget = singleTarget;
			this.singleClipKey = singleClipKey;
			this.singleParams = singleParams;
			this.singleRecaptureReferencePose = singleRecaptureReferencePose;
		}

		public static StoryFlowResolvedLookAtFrame CreateSingle(Transform target, StoryFlowClipIdentity clipKey, StoryFlowLookAtParams lookAtParams, bool recaptureReferencePose = false)
		{
			return new StoryFlowResolvedLookAtFrame((byte)(1) != 0, target, clipKey, lookAtParams, recaptureReferencePose);
		}

		public static StoryFlowResolvedLookAtFrame CreateInvalid()
		{
			return default;
		}
	}
}

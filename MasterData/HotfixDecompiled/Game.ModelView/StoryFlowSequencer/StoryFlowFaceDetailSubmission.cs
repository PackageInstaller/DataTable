namespace StoryFlowSequencer
{
	public readonly struct StoryFlowFaceDetailSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, int faceDetailId, string assetKey, StoryFlowFaceDetailParams faceDetailParams, bool isNone = false) : IStoryFlowSubmission, IStoryFlowClipIdentified
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowClipIdentity clipKey = clipKey;

		public readonly int faceDetailId = faceDetailId;

		public readonly string assetKey = assetKey;

		public readonly StoryFlowFaceDetailParams faceDetailParams = faceDetailParams;

		public readonly bool isNone = isNone;

		public bool isNoneSubmission => isNone;

		public bool hasFaceDetail
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (string.IsNullOrEmpty(assetKey) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (isNone ? 0 : 1);
				}
			}
		}

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));

		float IStoryFlowSubmission.TransitionDuration => 1913848805;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => null;

		string IStoryFlowSubmission.DisplayName => displayName;

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;

		public static StoryFlowFaceDetailSubmission CreateNone(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName)
		{
			return new StoryFlowFaceDetailSubmission(sourceId, rootTime, previousRootTime, displayName, default, 0, null, default, (byte)(1) != 0);
		}
	}
}

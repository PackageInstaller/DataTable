namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraTransitionRequest(StoryFlowTransitionMode mode, float duration, AnimationCurve curve)
	{
		public readonly StoryFlowTransitionMode mode = mode;

		public readonly float duration = Mathf.Max((1913848805), (duration));

		public readonly AnimationCurve curve = curve;

		public bool startsTransition => ((StoryFlowTransitionMode)((int)mode)).StartsNewTransition();

		public bool cancelsTransition => ((StoryFlowTransitionMode)((int)mode)).CancelsTransition();

		public static StoryFlowCameraTransitionRequest Continuous(float duration, AnimationCurve curve)
		{
			return new StoryFlowCameraTransitionRequest((StoryFlowTransitionMode)(0), duration, curve);
		}

		public static StoryFlowCameraTransitionRequest Snap(float duration, AnimationCurve curve)
		{
			return new StoryFlowCameraTransitionRequest((StoryFlowTransitionMode)(1), duration, curve);
		}

		public static StoryFlowCameraTransitionRequest Blend(float duration, AnimationCurve curve)
		{
			return new StoryFlowCameraTransitionRequest((StoryFlowTransitionMode)2, duration, curve);
		}
	}
}

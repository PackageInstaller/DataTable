namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationTransitionDebugSnapshot(int transitionIndex, float fromInputWeight, float targetInputWeight, float fromLayerWeight, float targetLayerWeight)
	{
		public readonly int transitionIndex = transitionIndex;

		public readonly float fromInputWeight = fromInputWeight;

		public readonly float targetInputWeight = targetInputWeight;

		public readonly float fromLayerWeight = fromLayerWeight;

		public readonly float targetLayerWeight = targetLayerWeight;

		public readonly float blendedLayerWeight = Mathf.Lerp((fromLayerWeight), (targetLayerWeight), (Mathf.Clamp01((targetInputWeight))));
	}
}

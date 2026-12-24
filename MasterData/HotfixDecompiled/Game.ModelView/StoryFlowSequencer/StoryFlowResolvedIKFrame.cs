namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedIKFrame(bool hasSitHeight, StoryFlowSitHeightParams sitHeightParams, float sitWeight, bool hasHandCorrection, StoryFlowHandCorrectionParams handCorrectionParams, float handWeight, bool hasFullBody, StoryFlowResolvedFullBodyIK resolvedFullBody, float fullBodyWeight, bool hasAdditive, float additiveWeight, StoryFlowIKAdditiveParams additiveOffsets)
	{
		public readonly bool hasSitHeight = hasSitHeight;

		public readonly StoryFlowSitHeightParams sitHeightParams = sitHeightParams;

		public readonly float sitWeight = sitWeight;

		public readonly bool hasHandCorrection = hasHandCorrection;

		public readonly StoryFlowHandCorrectionParams handCorrectionParams = handCorrectionParams;

		public readonly float handWeight = handWeight;

		public readonly bool hasFullBody = hasFullBody;

		public readonly StoryFlowResolvedFullBodyIK resolvedFullBody = resolvedFullBody;

		public readonly float fullBodyWeight = fullBodyWeight;

		public readonly bool hasAdditive = hasAdditive;

		public readonly float additiveWeight = additiveWeight;

		public readonly StoryFlowIKAdditiveParams additiveOffsets = additiveOffsets;

		public static StoryFlowResolvedIKFrame Empty => new StoryFlowResolvedIKFrame((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, 1913848805, (byte)(0) != 0, default, 1913848805, (byte)(0) != 0, default, 1913848805, (byte)(0) != 0, 1913848805, default);

		public StoryFlowResolvedIKFrame WithDynamicLayerStates(StoryFlowSitHeightParams newSitParams, float newSitWeight, float newHandWeight, float newFullBodyWeight, float newAdditiveWeight, StoryFlowIKAdditiveParams newAdditiveOffsets)
		{
			return new StoryFlowResolvedIKFrame(hasSitHeight, newSitParams, newSitWeight, hasHandCorrection, handCorrectionParams, newHandWeight, hasFullBody, resolvedFullBody, newFullBodyWeight, hasAdditive, newAdditiveWeight, newAdditiveOffsets);
		}
	}
}

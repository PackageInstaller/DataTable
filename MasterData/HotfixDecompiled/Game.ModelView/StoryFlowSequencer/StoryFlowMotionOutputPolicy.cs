namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowMotionOutputPolicy
	{
		public readonly bool animationRequestsAnimatorRootMotionDisabled;

		public readonly bool hasStoryFlowTransformSpatialSource;

		public readonly bool disableAnimatorRootMotion;

		public readonly bool allowAnimatorRootMotionDelta;

		public StoryFlowMotionOutputPolicy(bool animationRequestsAnimatorRootMotionDisabled, bool hasStoryFlowTransformSpatialSource)
		{
			this.animationRequestsAnimatorRootMotionDisabled = animationRequestsAnimatorRootMotionDisabled;
			this.hasStoryFlowTransformSpatialSource = hasStoryFlowTransformSpatialSource;
			disableAnimatorRootMotion = animationRequestsAnimatorRootMotionDisabled | hasStoryFlowTransformSpatialSource;
			allowAnimatorRootMotionDelta = (disableAnimatorRootMotion ? 1 : 0) == 0;
		}

		public static StoryFlowMotionOutputPolicy Resolve(IList<StoryFlowResolvedAnimationLayerFrame> animationFrames, bool hasStoryFlowTransformSpatialSource)
		{
			return new StoryFlowMotionOutputPolicy(StoryFlowMotionOutputPolicy.HasAnimationRootMotionDisableRequest((IList<StoryFlowResolvedAnimationLayerFrame>)(animationFrames)), hasStoryFlowTransformSpatialSource);
		}

		private static bool HasAnimationRootMotionDisableRequest(IList<StoryFlowResolvedAnimationLayerFrame> animationFrames)
		{
			int num = ((animationFrames != null) ? 4 : 7);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a6;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a6;
				case 5:
					if (animationFrames[num2].disableAnimatorRootMotion)
					{
						num = 2;
						break;
					}
					goto IL_00d7;
				case 3:
					num = ((num2 < animationFrames.Count) ? 0 : 6);
					break;
				case 0:
					if (animationFrames[num2].hasSubmission)
					{
						num = 5;
						break;
					}
					goto IL_00d7;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00a6:
					num = 3;
					break;
					IL_00d7:
					num = 1;
					break;
				}
			}
		}
	}
}

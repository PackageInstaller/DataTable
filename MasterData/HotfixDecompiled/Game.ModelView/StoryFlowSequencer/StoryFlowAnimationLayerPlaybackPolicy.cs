namespace StoryFlowSequencer
{
	public static class StoryFlowAnimationLayerPlaybackPolicy
	{
		public static StoryFlowTransitionMode ResolveEffectiveLayerTransitionMode(StoryFlowResolvedAnimationLayerFrame frame, bool hasNewSubmission, bool isLayerTransitioning)
		{
						goto __obf_state_200_default;
			__obf_state_200_3:
				if (((StoryFlowTransitionMode)((int)frame.transitionMode)).CancelsTransition())
				{
					goto __obf_state_200_2;
				}
				if (!isLayerTransitioning)
				{
					goto __obf_state_200_5;
				}
				goto IL_00a1;
			__obf_state_200_5:
				if (StoryFlowAnimationLayerPlaybackPolicy.ShouldApplyPoseImmediately((frame), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, ((isLayerTransitioning ? ((byte)1) : ((byte)0))) != 0))
				{
					goto __obf_state_200_1;
				}
				goto IL_00a1;
			__obf_state_200_default:
				if (StoryFlowAnimationLayerPlaybackPolicy.ShouldStartPoseTransition((frame), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0))
				{
					return (StoryFlowTransitionMode)2;
				}
				goto __obf_state_200_3;
			__obf_state_200_1:
				return (StoryFlowTransitionMode)(1);
			__obf_state_200_2:
				return (StoryFlowTransitionMode)(1);
			__obf_state_200_4:
				{
					return (StoryFlowTransitionMode)(0);
				}
			IL_00a1:
				goto __obf_state_200_4;


		}

		private static bool ShouldStartPoseTransition(StoryFlowResolvedAnimationLayerFrame frame, bool hasNewSubmission)
		{
			return ((!hasNewSubmission) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((StoryFlowTransitionMode)((int)frame.transitionMode)).StartsNewTransition(), 
			};
		}

		private static bool ShouldApplyPoseImmediately(StoryFlowResolvedAnimationLayerFrame frame, bool hasNewSubmission, bool startPoseTransition, bool isLayerTransitioning)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((frame.usesRealtimeSampling && !startPoseTransition) ? 4 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					if (StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)frame.layerType)).useRuntimeWeightTransition)
					{
						num = ((!startPoseTransition) ? 5 : 6);
					}
					else
					{
						num = ((!hasNewSubmission) ? 1 : 2);
					}
					break;
				case 2:
					return (((StoryFlowTransitionMode)((int)frame.transitionMode)).StartsNewTransition() ? 1 : 0) == 0;
				case 5:
					return (isLayerTransitioning ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}

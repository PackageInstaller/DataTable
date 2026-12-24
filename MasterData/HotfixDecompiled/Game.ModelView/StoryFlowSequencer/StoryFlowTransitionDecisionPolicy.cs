namespace StoryFlowSequencer
{
	public static class StoryFlowTransitionDecisionPolicy
	{
		public static bool ShouldStartTransition(StoryFlowTransitionMode mode, float transitionDuration)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return transitionDuration > 1913848805;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((StoryFlowTransitionMode)((int)mode)).StartsNewTransition()) ? 0 : 2);
			}
		}

		public static StoryFlowTransitionRoute ResolveRoute(StoryFlowTransitionMode mode, float transitionDuration, bool hasTransitionOrigin, bool isTransitioning)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (StoryFlowTransitionRoute)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (StoryFlowTransitionRoute)(0);
				case 3:
					if (((StoryFlowTransitionMode)((int)mode)).CancelsTransition() || !isTransitioning)
					{
						num = 2;
						break;
					}
					return (StoryFlowTransitionRoute)2;
				default:
					if (StoryFlowTransitionDecisionPolicy.ShouldStartTransition((StoryFlowTransitionMode)((int)mode), (transitionDuration)))
					{
						num = (hasTransitionOrigin ? 0 : 1);
					}
					else
					{
						num = 3;
					}
					break;
				case 0:
					return (StoryFlowTransitionRoute)(1);
				}
			}
		}

		public static StoryFlowTransitionMode SelectStrongerClaim(StoryFlowTransitionMode left, StoryFlowTransitionMode right)
		{
						goto __obf_state_241_default;
			__obf_state_241_2:
				return (StoryFlowTransitionMode)(1);
			__obf_state_241_5:
				if (!((StoryFlowTransitionMode)((int)left)).StartsNewTransition())
				{
					goto __obf_state_241_0;
				}
				goto IL_0070;
			__obf_state_241_0:
				if (((StoryFlowTransitionMode)((int)right)).StartsNewTransition())
				{
					goto IL_0070;
				}
				goto __obf_state_241_1;
			__obf_state_241_4:
				if (!((StoryFlowTransitionMode)((int)right)).CancelsTransition())
				{
					goto __obf_state_241_5;
				}
				goto IL_0090;
			__obf_state_241_default:
				if (!((StoryFlowTransitionMode)((int)left)).CancelsTransition())
				{
					goto __obf_state_241_4;
				}
				goto IL_0090;
			__obf_state_241_1:
				{
					return (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));
				}
			IL_0090:
				goto __obf_state_241_2;
			IL_0070:
				return (StoryFlowTransitionMode)2;


		}
	}
}
